/*---------------------------------------------------------------------------------------------
 *  Copyright (c) Ian Lucas. All rights reserved.
 *  Licensed under the MIT License. See License.txt in the project root for license information.
 *--------------------------------------------------------------------------------------------*/

using SwiftlyS2.Shared.SchemaDefinitions;

namespace Identity;

public partial class Identity
{
    public Natives.CBasePlayerController_SetPlayerNameDelegate OnSetPlayerName(
        Func<Natives.CBasePlayerController_SetPlayerNameDelegate> next
    )
    {
        return (a1, a2) =>
        {
            next()(a1, a2);
            var controller = Runtime.Core.Memory.ToSchemaClass<CCSPlayerController>(a1);
            if (controller.IsValid)
                controller.EnforceNickname();
        };
    }

    public Natives.CBasePlayerController_ReconnectDelegate OnReconnect(
        Func<Natives.CBasePlayerController_ReconnectDelegate> next
    )
    {
        return (a1, a2, a3, a4) =>
        {
            var ret = next()(a1, a2, a3, a4);
            var controller = Runtime.Core.Memory.ToSchemaClass<CCSPlayerController>(a1);
            if (controller.IsValid)
                controller.EnforceNickname();
            return ret;
        };
    }

    public Natives.CBasePlayerController_SpawnDelegate OnSpawn(
        Func<Natives.CBasePlayerController_SpawnDelegate> next
    )
    {
        return (a1, a2) =>
        {
            var ret = next()(a1, a2);
            var controller = Runtime.Core.Memory.ToSchemaClass<CCSPlayerController>(a1);
            if (controller.IsValid)
                controller.EnforceNickname();
            return ret;
        };
    }

    public Natives.CBasePlayerController_ClientSettingsChangedDelegate OnClientSettingsChanged(
        Func<Natives.CBasePlayerController_ClientSettingsChangedDelegate> next
    )
    {
        return (a1) =>
        {
            var ret = next()(a1);
            var controller = Runtime.Core.Memory.ToSchemaClass<CCSPlayerController>(a1);
            if (controller.IsValid)
                controller.EnforceNickname();
            return ret;
        };
    }
}
