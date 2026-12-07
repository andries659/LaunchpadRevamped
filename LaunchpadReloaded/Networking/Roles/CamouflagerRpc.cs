using LaunchpadRevamped.Roles.Impostor;
using LaunchpadRevamped.Utilities;
using Reactor.Networking.Attributes;

namespace LaunchpadRevamped.Networking.Roles;

public static class CamouflagerRpc
{
    /// <summary>
    /// Sent by the Camouflager when they turn the camouflage on or off. It runs on every client. Only a Camouflager can turn it on,
    /// and only the one who turned it on can turn it off.
    /// </summary>
    [MethodRpc((uint)LaunchpadRpc.CamouflageSet)]
    public static void RpcCamouflage(this PlayerControl camouflager, bool on)
    {
        if (!on)
        {
            if (CamouflageUtilities.OwnerId == camouflager.PlayerId)
            {
                CamouflageUtilities.Clear();
            }

            return;
        }

        if (camouflager.Data.Role is not CamouflagerRole)
        {
            camouflager.KickForCheating();
            return;
        }

        if (!camouflager.Data.IsDead && !MeetingHud.Instance)
        {
            CamouflageUtilities.Apply(camouflager.PlayerId);
        }
    }
}
