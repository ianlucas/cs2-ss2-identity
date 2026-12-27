/*---------------------------------------------------------------------------------------------
 *  Copyright (c) Ian Lucas. All rights reserved.
 *  Licensed under the MIT License. See License.txt in the project root for license information.
 *--------------------------------------------------------------------------------------------*/

using System.Text.Json;
using IanLucas;
using Microsoft.Extensions.Logging;

namespace Identity;

public static class Api
{
    private static readonly HttpClient _httpClient = new() { Timeout = TimeSpan.FromSeconds(5) };

    private static bool IsUrlConfigured => ConVars.Url.Value.Contains("{userId}");

    public static bool IsConfigured => IsUrlConfigured || ServerManager.Current != null;

    public static async Task<UserResponse> FetchUserAsync(ulong steamId) =>
        ServerManager.Current is IServerManager serverManager && !IsUrlConfigured
            ? await AskUserAsync(serverManager, steamId)
            : new(await GetUserAsync(steamId));

    private static async Task<UserResponse> AskUserAsync(
        IServerManager serverManager,
        ulong steamId
    )
    {
        try
        {
            var data = new { steam_id = steamId.ToString() };
            return new(await serverManager.Ask<User>("identity:user", data));
        }
        catch (QuestionRefusedException refusal)
        {
            Runtime.Core.Logger.LogInformation(
                "Player (id: {Id}) was refused ({Code}): {Message}",
                steamId,
                refusal.Code,
                refusal.Message
            );
            return new(null, refusal.Message);
        }
        catch (Exception error)
        {
            Runtime.Core.Logger.LogError(
                "Asking for player (id: {Id}) failed: {Message}",
                steamId,
                error.Message
            );
            return new(null);
        }
    }

    private static async Task<User?> GetUserAsync(ulong steamId)
    {
        var url = ConVars.Url.Value.Replace("{userId}", steamId.ToString());
        try
        {
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var jsonContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<User>(jsonContent);
        }
        catch (Exception error)
        {
            Runtime.Core.Logger.LogError("GET {Url} failed: {Message}", url, error.Message);
            return null;
        }
    }
}
