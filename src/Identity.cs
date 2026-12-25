/*---------------------------------------------------------------------------------------------
 *  Copyright (c) Ian Lucas. All rights reserved.
 *  Licensed under the MIT License. See License.txt in the project root for license information.
 *--------------------------------------------------------------------------------------------*/

using SwiftlyS2.Shared;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Plugins;

namespace Identity;

[PluginMetadata(
    Id = "Identity",
    Version = "1.0.0",
    Name = "Identity",
    Author = "Ian Lucas",
    Description = "A SwiftlyS2 plugin for authenticating users"
)]
public partial class Identity(ISwiftlyCore core) : BasePlugin(core)
{
    public override void Load(bool hotReload)
    {
        Runtime.Initialize();
        ConVars.Initialize();
        Core.GameData.ApplyPatch("CompetitiveRankingPatch");
        Core.GameData.ApplyPatch("CompetitiveRankingResetPatch");
        Core.GameData.ApplyPatch("CompetitiveRankTypePatch");
        Core.Event.OnTick += OnTick;
        Core.Event.OnConVarValueChanged += OnConVarValueChanged;
        Core.Event.OnClientSteamAuthorize += OnClientSteamAuthorize;
        Core.GameHooks.Controller.ProcessUsercmds.Pre += OnClientProcessUsercmds;
        Core.GameEvent.HookPre<EventPlayerConnectFull>(OnPlayerConnectFull);
        Core.GameEvent.HookPre<EventPlayerDisconnect>(OnPlayerDisconnect);
        Natives.CBasePlayerController_SetPlayerName.AddHook(OnSetPlayerName);
        Natives.CBasePlayerController_Reconnect.AddHook(OnReconnect);
        Natives.CBasePlayerController_Spawn.AddHook(OnSpawn);
        Natives.CBasePlayerController_ClientSettingsChanged.AddHook(OnClientSettingsChanged);
        Avatars.LoadFallbackAsync();
    }

    public override void Unload() { }
}
