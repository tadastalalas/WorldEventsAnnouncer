using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using WorldEventsAnnouncer.Behaviors;
using WorldEventsAnnouncer.Core;
using WorldEventsAnnouncer.UI;

namespace WorldEventsAnnouncer;

public class SubModule : MBSubModuleBase
{
    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        McmBridge.Load();
        MapNotificationRegistration.Enable();
    }

    protected override void OnSubModuleUnloaded()
    {
        base.OnSubModuleUnloaded();
        MapNotificationRegistration.Disable();
    }

    protected override void InitializeGameStarter(Game game, IGameStarter starterObject)
    {
        if (starterObject is CampaignGameStarter starter)
            starter.AddBehavior(new WorldEventsBehavior());
    }

    protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
    {
        base.OnGameStart(game, gameStarterObject);
        if (gameStarterObject is CampaignGameStarter)
            ModSettings.Reload();
    }

    // Layer statics must not outlive the campaign, otherwise the popup can never reopen.
    public override void OnGameEnd(Game game)
    {
        base.OnGameEnd(game);
        WeaPopupLayer.ResetPopupStatics();
    }

    protected override void OnApplicationTick(float dt)
    {
        base.OnApplicationTick(dt);
        WeaPopupLayer.TickPopupInput();
    }
}
