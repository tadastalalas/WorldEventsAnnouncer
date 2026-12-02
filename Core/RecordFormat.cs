namespace WorldEventsAnnouncer.Core;

// Saved record formats (StringIds and fixed tags only, never display names). They are in released saves:
// never change a tag, a field count or the field order.
//  lord death:  heroId|cause|clanId|kingdomId|killerId   (cause: executed/battle/oldage/labor/other)
//  marriage:    heroId1|clanId1|kingdomId1|heroId2|clanId2|kingdomId2
//  came of age: heroId|clanId|kingdomId
//  birth:       clanId|kingdomId|motherId
//  war/peace:   factionId1|factionId2|minor               (minor: 1 if a rebel/minor clan is involved)
//  defection:   clanId|oldKingdomId|newKingdomId|kind     (kind: defect/join/leave/rebel)
//  kingdom:     kingdomId|kind                            (kind: created/destroyed)
internal static class RecordFormat
{
    private const char Separator = '|';
    private const string SeparatorText = "|";

    internal const string CauseExecuted = "executed";
    internal const string CauseBattle = "battle";
    internal const string CauseOldAge = "oldage";
    internal const string CauseLabor = "labor";
    internal const string CauseOther = "other";

    internal const string KindDefect = "defect";
    internal const string KindJoin = "join";
    internal const string KindLeave = "leave";
    internal const string KindRebel = "rebel";

    internal const string KingdomCreated = "created";
    internal const string KingdomDestroyed = "destroyed";

    internal const string MinorFlag = "1";
    internal const string NotMinorFlag = "0";

    internal const int LordDeathFields = 5;
    internal const int MarriageFields = 6;
    internal const int ComeOfAgeFields = 3;
    internal const int BirthFields = 3;
    internal const int FactionPairFields = 3;
    internal const int DefectionFields = 4;
    internal const int KingdomFields = 2;

    internal static string Join(params string[] fields) => string.Join(SeparatorText, fields);

    // Pads short (legacy-format) records so index access never throws.
    internal static string[] Split(string record, int count)
    {
        string[] parts = record.Split(Separator);
        if (parts.Length >= count)
            return parts;
        string[] padded = new string[count];
        for (int i = 0; i < count; i++)
            padded[i] = i < parts.Length ? parts[i] : string.Empty;
        return padded;
    }
}
