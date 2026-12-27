/*---------------------------------------------------------------------------------------------
 *  Copyright (c) Ian Lucas. All rights reserved.
 *  Licensed under the MIT License. See License.txt in the project root for license information.
 *--------------------------------------------------------------------------------------------*/

using System.Buffers.Binary;
using Microsoft.Extensions.Logging;
using SwiftlyS2.Shared.StringTable;

namespace Identity;

public static class Avatars
{
    private const int MaxBytes = 16 * 1024;
    private const int RecommendedSize = 64;
    private const string TableName = "ServerAvatarOverrides";
    private const string DefaultKey = "default";

    private static readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(5),
        MaxResponseContentBufferSize = MaxBytes,
    };

    private static byte[]? _fallback;
    private static int _fallbackVersion;

    public static async void LoadFallbackAsync()
    {
        var version = ++_fallbackVersion;
        var source = ConVars.FallbackAvatar.Value.Trim();
        var avatar = source switch
        {
            "" => null,
            _ when IsUrl(source) => await FetchAsync(source),
            _ => ReadFile(source),
        };
        Runtime.Core.Scheduler.NextWorldUpdate(() =>
        {
            if (version != _fallbackVersion)
                return;
            var isChanged = _fallback != null || avatar != null;
            _fallback = avatar;
            if (isChanged)
                ApplyFallback();
        });
    }

    public static async Task<byte[]?> FetchAsync(string url)
    {
        try
        {
            if (!IsUrl(url))
                throw new InvalidDataException("not an HTTP(S) URL.");
            return Validate(await _httpClient.GetByteArrayAsync(url), url);
        }
        catch (Exception error)
        {
            Runtime.Core.Logger.LogError("Avatar {Url} failed: {Message}", url, error.Message);
            return null;
        }
    }

    public static byte[]? Read(byte[] data, ulong steamId)
    {
        try
        {
            if (data.Length > MaxBytes)
                throw new InvalidDataException($"larger than {MaxBytes} bytes.");
            return Validate(data, $"of player {steamId}");
        }
        catch (Exception error)
        {
            Runtime.Core.Logger.LogError(
                "Avatar of player {Id} failed: {Message}",
                steamId,
                error.Message
            );
            return null;
        }
    }

    public static void Apply(ulong steamId, byte[]? avatar)
    {
        var table = Runtime.Core.StringTable.FindTable(TableName);
        if (table == null)
            return;
        var key = steamId.ToString();
        var isReset = avatar == null && table.FindStringIndex(key) != null;
        if (avatar == null && _fallback == null && !isReset)
            return;
        if (_fallback != null || table.FindStringIndex(DefaultKey) == null)
            Set(table, DefaultKey, _fallback);
        if (avatar != null || isReset)
            Set(table, key, avatar ?? _fallback);
        Enable();
    }

    private static void ApplyFallback()
    {
        var table = Runtime.Core.StringTable.FindTable(TableName);
        if (table == null)
            return;
        Set(table, DefaultKey, _fallback);
        if (_fallback != null)
            Enable();
        foreach (var player in Runtime.Core.PlayerManager.GetAllPlayers())
            if (!player.IsFakeClient)
                player.ApplyAvatar();
    }

    private static void Set(IStringTable table, string key, byte[]? avatar)
    {
        table.SetOrAddStringUserData(
            key,
            StringTableUserData.FromRaw(avatar ?? []),
            forceOverride: false
        );
    }

    private static void Enable()
    {
        var isEnabled = Runtime.Core.ConVar.Find<bool>("sv_reliableavatardata");
        if (isEnabled?.Value == false)
            isEnabled.Value = true;
    }

    private static byte[]? ReadFile(string filename)
    {
        try
        {
            var path = Path.Combine(Runtime.Core.GameFilesDirectory, filename);
            if (new FileInfo(path).Length > MaxBytes)
                throw new InvalidDataException($"larger than {MaxBytes} bytes.");
            return Validate(File.ReadAllBytes(path), filename);
        }
        catch (Exception error)
        {
            Runtime.Core.Logger.LogError(
                "Avatar {File} failed: {Message}",
                filename,
                error.Message
            );
            return null;
        }
    }

    private static byte[] Validate(byte[] data, string source)
    {
        ReadOnlySpan<byte> signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        if (data.Length < 24 || !data.AsSpan().StartsWith(signature))
            throw new InvalidDataException("not a PNG image.");
        var width = BinaryPrimitives.ReadUInt32BigEndian(data.AsSpan(16));
        var height = BinaryPrimitives.ReadUInt32BigEndian(data.AsSpan(20));
        if (width != RecommendedSize || height != RecommendedSize)
            Runtime.Core.Logger.LogWarning(
                "Avatar {Source} is {Width}x{Height}, {Size}x{Size} is recommended.",
                source,
                width,
                height,
                RecommendedSize,
                RecommendedSize
            );
        return data;
    }

    private static bool IsUrl(string source) =>
        Uri.TryCreate(source, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
}
