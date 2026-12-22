using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.GameEnd;
using MiraAPI.Translation;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.GameOver;

public sealed class PelicanGameOver : CustomGameOver
{
    public override bool VerifyCondition(PlayerControl playerControl, NetworkedPlayerInfo[] winners)
    {
        return winners is [{ Role: PelicanRole }];
    }

    public override void AfterEndGameSetup(EndGameManager endGameManager)
    {
        endGameManager.WinText.text = MiraLocaleManager.Get("launchpad.gameover.pelican.win");
        endGameManager.WinText.color = LaunchpadPalette.PelicanColor;
        endGameManager.BackgroundBar.material.SetColor(ShaderID.Color, LaunchpadPalette.PelicanColor);
    }
}
