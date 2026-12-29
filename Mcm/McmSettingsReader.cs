using WorldEventsAnnouncer.Core;
using WorldEventsAnnouncer.Data;

namespace WorldEventsAnnouncer.Mcm;

// Created by McmBridge.Load. Reads the live values, players change them in the middle of a game.
internal sealed class McmSettingsReader : McmBridge
{
    internal override bool HasSettings() => MCMSettings.Instance != null;

    internal override string NotificationSound() => MCMSettings.Instance?.NotificationSound?.SelectedValue ?? ModConfiguration.NotificationSoundDefault;

    internal override bool HideMinorFactionWars() => MCMSettings.Instance?.HideMinorFactionWars ?? ModConfiguration.HideMinorFactionWarsDefault;

    internal override bool ShowDeaths() => MCMSettings.Instance?.ShowDeaths ?? ModConfiguration.ShowDeathsDefault;

    internal override bool ShowMarriages() => MCMSettings.Instance?.ShowMarriages ?? ModConfiguration.ShowMarriagesDefault;

    internal override bool ShowComeOfAge() => MCMSettings.Instance?.ShowComeOfAge ?? ModConfiguration.ShowComeOfAgeDefault;

    internal override bool ShowBirths() => MCMSettings.Instance?.ShowBirths ?? ModConfiguration.ShowBirthsDefault;

    internal override bool ShowWars() => MCMSettings.Instance?.ShowWars ?? ModConfiguration.ShowWarsDefault;

    internal override bool ShowPeace() => MCMSettings.Instance?.ShowPeace ?? ModConfiguration.ShowPeaceDefault;

    internal override bool ShowDefections() => MCMSettings.Instance?.ShowDefections ?? ModConfiguration.ShowDefectionsDefault;

    internal override bool ShowKingdoms() => MCMSettings.Instance?.ShowKingdoms ?? ModConfiguration.ShowKingdomsDefault;

    internal override bool LoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;
}
