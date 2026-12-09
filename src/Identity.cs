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
        Core.GameData.ApplyPatch("CCSPlayerController::m_iCompetitiveRanking1");
        Core.GameData.ApplyPatch("CCSPlayerController::m_iCompetitiveRanking2");
        Core.GameData.ApplyPatch("CCSPlayerController::m_iCompetitiveRankType1");
        Core.Event.OnTick += OnTick;
        Core.Event.OnClientSteamAuthorize += OnClientSteamAuthorize;
        Core.GameHooks.Controller.ProcessUsercmds.Pre += OnClientProcessUsercmds;
        Core.GameEvent.HookPre<EventPlayerDisconnect>(OnPlayerDisconnect);
        Natives.CBasePlayerController_SetPlayerName.AddHook(OnSetPlayerName);
        Natives.CBasePlayerController_Reconnect.AddHook(OnReconnect);
        Natives.CBasePlayerController_Spawn.AddHook(OnSpawn);
        Natives.CBasePlayerController_ClientSettingsChanged.AddHook(OnClientSettingsChanged);
    }

    public override void Unload() { }
}
