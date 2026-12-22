using AmongUs.GameOptions;
using LaunchpadRevamped.Roles.Neutral;

namespace LaunchpadRevamped.Utilities;

public static class AmnesiacUtilities
{
    /// <summary>The role an Amnesiac would remember from this body, or false if it cannot be remembered.</summary>
    public static bool TryResolve(byte bodyId, out RoleTypes role)
    {
        if (DeadRoleUtilities.TryGet(bodyId, out role))
        {
            var behaviour = RoleManager.Instance.GetRole(role);
            if (behaviour && !behaviour.IsDead && behaviour is not AmnesiacRole)
            {
                return true;
            }
        }

        role = default;
        return false;
    }
}
