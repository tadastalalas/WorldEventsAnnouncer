using TaleWorlds.Localization;
using WorldEventsAnnouncer.Core;
using static TaleWorlds.CampaignSystem.CampaignTime;

namespace WorldEventsAnnouncer.Data;

// Saved type: class name and definer id never change.
public class CustomWorldEventsAnnouncerSpringMapNotification(TextObject description) : WeaSeasonNotification(description)
{
    internal override Seasons Season => Seasons.Spring;
    public override TextObject TitleText => Texts.NotifSpring;
}
