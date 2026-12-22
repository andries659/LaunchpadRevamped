using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.GameEnd;
using MiraAPI.Translation;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.GameOver;

public sealed class BeholderGameOver : CustomGameOver
{
    public override bool VerifyCondition(PlayerControl playerControl, NetworkedPlayerInfo[] winners)
    {
        return winners is [{ Role: BeholderRole }];
    }

    public override void AfterEndGameSetup(EndGameManager endGameManager)
    {
        endGameManager.WinText.text = MiraLocaleManager.Get("launchpad.gameover.beholder.win");
        endGameManager.WinText.color = LaunchpadPalette.BeholderColor;
        endGameManager.BackgroundBar.material.SetColor(ShaderID.Color, LaunchpadPalette.BeholderColor);
    }
}
