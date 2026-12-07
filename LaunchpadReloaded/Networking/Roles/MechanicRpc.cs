using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Crewmate;
using LaunchpadRevamped.Utilities;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;
using System.Collections.Generic;

namespace LaunchpadRevamped.Networking.Roles;

public static class MechanicRpc
{
    /// <summary>
    /// Changes a Mechanic's uses by an amount on every client. The Mechanic sends a gain when they finish a task and the host
    /// sends a loss when a sabotage is fixed.
    /// </summary>
    [MethodRpc((uint)LaunchpadRpc.MechanicUses)]
    public static void RpcMechanicUses(this PlayerControl mechanic, float delta)
    {
        if (mechanic.Data.Role is not MechanicRole)
        {
            return;
        }

        MechanicUtilities.AddUses(mechanic.PlayerId, delta);

        if (delta < 0f && mechanic.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.GetParsed("launchpad.mechanic.fixed", new Dictionary<string, string>
                {
                    ["{uses}"] = MechanicUtilities.GetUses(mechanic.PlayerId).ToString("0.#"),
                }),
                LaunchpadPalette.MechanicColor);
        }
    }
}
