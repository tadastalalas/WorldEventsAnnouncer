using TaleWorlds.Localization;
using WorldEventsAnnouncer.Core;
using static TaleWorlds.CampaignSystem.CampaignTime;

namespace WorldEventsAnnouncer.Data;

// Saved type: class name and definer id never change.
public class CustomWorldEventsAnnouncerWinterMapNotification(TextObject description) : WeaSeasonNotification(description)
{
    internal override Seasons Season => Seasons.Winter;
    public override TextObject TitleText => Texts.NotifWinter;
}
