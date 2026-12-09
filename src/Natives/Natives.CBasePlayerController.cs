/*---------------------------------------------------------------------------------------------
 *  Copyright (c) Ian Lucas. All rights reserved.
 *  Licensed under the MIT License. See License.txt in the project root for license information.
 *--------------------------------------------------------------------------------------------*/

using SwiftlyS2.Shared.Memory;

namespace Identity;

public static partial class Natives
{
    public delegate void CBasePlayerController_SetPlayerNameDelegate(nint thisPtr, nint name);

    public static readonly IUnmanagedFunction<CBasePlayerController_SetPlayerNameDelegate> CBasePlayerController_SetPlayerName =
        ResolveFunction<CBasePlayerController_SetPlayerNameDelegate>(
            "CBasePlayerController::SetPlayerName"
        );

    public delegate nint CBasePlayerController_ReconnectDelegate(
        nint thisPtr,
        nint name,
        byte isFakeClient,
        nint steamID
    );

    public static readonly IUnmanagedFunction<CBasePlayerController_ReconnectDelegate> CBasePlayerController_Reconnect =
        ResolveFunction<CBasePlayerController_ReconnectDelegate>(
            "CBasePlayerController::Reconnect"
        );

    public delegate nint CBasePlayerController_SpawnDelegate(nint thisPtr, nint keyValues);

    public static readonly IUnmanagedFunction<CBasePlayerController_SpawnDelegate> CBasePlayerController_Spawn =
        ResolveFunction<CBasePlayerController_SpawnDelegate>("CBasePlayerController::Spawn");

    public delegate nint CBasePlayerController_ClientSettingsChangedDelegate(nint thisPtr);

    public static readonly IUnmanagedFunction<CBasePlayerController_ClientSettingsChangedDelegate> CBasePlayerController_ClientSettingsChanged =
        ResolveFunction<CBasePlayerController_ClientSettingsChangedDelegate>(
            "CBasePlayerController::ClientSettingsChanged"
        );
}
