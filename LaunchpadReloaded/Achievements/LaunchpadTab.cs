using AchievementsAPI.API;
using Reactor.Localization.Utilities;
using UnityEngine;

namespace LaunchpadRevamped.Achievements;

public class LaunchpadTab : AchievementsTab
{
    private const string Icons = "LaunchpadRevamped.Resources.Icons.";

    private static readonly StringNames TabName = CustomStringName.CreateAndRegister("Launchpad");

    public override StringNames Name => TabName;

    // Load from this assembly, otherwise the API looks for the image in its own DLL.
    public override Sprite GetIcon() =>
        AchievementsAPI.SpriteTools.LoadSpriteFromPath(Icons + "Lucky.png", typeof(LaunchpadTab).Assembly, 100);

    public BaseAchievement FirstBlood { get; set; } =
        new("First Blood", "Kill a player.", Icons + "Bomber.png");

    public CountAchievement SerialOffender { get; set; } =
        new("Serial Offender", "Kill 25 players.", Icons + "Bomber.png", 0, 25, rarity: 2);

    public CountAchievement HardWorker { get; set; } =
        new("Hard Worker", "Complete 50 tasks.", Icons + "Snitch.png", 0, 50, rarity: 1);
}
