using TaleWorlds.Localization;
using WorldEventsAnnouncer.Core;
using static TaleWorlds.CampaignSystem.CampaignTime;

namespace WorldEventsAnnouncer.Data;

// Saved type: class name and definer id never change.
public class CustomWorldEventsAnnouncerSummerMapNotification(TextObject description) : WeaSeasonNotification(description)
{
    internal override Seasons Season => Seasons.Summer;
    public override TextObject TitleText => Texts.NotifSummer;
}
