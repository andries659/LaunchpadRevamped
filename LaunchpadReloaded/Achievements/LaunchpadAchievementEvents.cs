using AchievementsAPI.API;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Player;

namespace LaunchpadRevamped.Achievements;

public static class LaunchpadAchievementEvents
{
    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        var killer = @event.Source;
        if (!killer || !killer.AmOwner || killer == @event.Target) return;

        var tab = AchievementsTabSingleton<LaunchpadTab>.Instance;
        if (!tab.FirstBlood.Unlocked) tab.FirstBlood.Unlock();
        if (!tab.SerialOffender.Unlocked) tab.SerialOffender.Increment(1);
    }

    [RegisterEvent]
    public static void OnTaskCompleted(CompleteTaskEvent @event)
    {
        var player = @event.Player;
        if (!player || !player.AmOwner) return;

        var tab = AchievementsTabSingleton<LaunchpadTab>.Instance;
        if (!tab.HardWorker.Unlocked) tab.HardWorker.Increment(1);
    }
}
