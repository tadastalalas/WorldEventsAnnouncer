using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using WorldEventsAnnouncer.Core;
using static TaleWorlds.CampaignSystem.CampaignTime;

namespace WorldEventsAnnouncer.Data;

// Saved map notice: each one keeps its own season's records (record formats in Core\RecordFormat.cs).
public abstract class WeaSeasonNotification(TextObject description) : InformationData(description)
{
    [SaveableField(10)] internal int Year;
    [SaveableField(11)] internal int NotableDeathsCount;
    [SaveableField(12)] internal List<string>? LordDeaths;
    [SaveableField(13)] internal List<string>? Marriages;
    [SaveableField(14)] internal List<string>? ComingOfAge;
    [SaveableField(15)] internal List<string>? Births;
    [SaveableField(16)] internal List<string>? Wars;
    [SaveableField(17)] internal List<string>? Peaces;
    [SaveableField(18)] internal List<string>? Defections;
    [SaveableField(19)] internal List<string>? Kingdoms;

    internal abstract Seasons Season { get; }

    public override string SoundEventPath => ModSettings.NotificationSound;

    internal void Fill(int year, List<string> lordDeaths, int notableDeaths, List<string> marriages, List<string> comingOfAge,
        List<string> births, List<string> wars, List<string> peaces, List<string> defections, List<string> kingdoms)
    {
        Year = year;
        NotableDeathsCount = notableDeaths;
        LordDeaths = [.. lordDeaths];
        Marriages = [.. marriages];
        ComingOfAge = [.. comingOfAge];
        Births = [.. births];
        Wars = [.. wars];
        Peaces = [.. peaces];
        Defections = [.. defections];
        Kingdoms = [.. kingdoms];
    }
}
