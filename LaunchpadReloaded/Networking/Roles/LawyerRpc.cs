using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Neutral;
using LaunchpadRevamped.Utilities;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;

namespace LaunchpadRevamped.Networking.Roles;

public static class LawyerRpc
{
    /// <summary>
    /// Sent by the host when it picks a Lawyer's client. Every client records it, so everyone agrees. Only a Lawyer can be given
    /// a client, and the client has to be another living player.
    /// </summary>
    [MethodRpc((uint)LaunchpadRpc.LawyerTarget)]
    public static void RpcSetLawyerClient(this PlayerControl lawyer, byte clientId)
    {
        var client = AbilityUtils.GetPlayer(clientId);
        if (lawyer.Data.Role is not LawyerRole || !client || client == lawyer || client!.Data.IsDead)
        {
            return;
        }

        LawyerUtilities.SetClient(lawyer.PlayerId, clientId);

        if (lawyer.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                LocaleFormat.Parsed("launchpad.lawyer.assigned", ("{name}", client.Data.PlayerName)), LaunchpadPalette.LawyerColor);
        }
    }
}
