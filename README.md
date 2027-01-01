# World Events Announcer

A mod for Mount & Blade II: Bannerlord. At the end of every season, a map notification opens an announcement of everything that happened in Calradia: deaths, marriages, births, wars, peace treaties, allegiance changes, kingdoms founded and destroyed.

The mod adds data to the save. It can be added anytime. Before removing it, open every season announcement that waits on the map, then save.

- **Download:** [Nexus Mods](https://www.nexusmods.com/mountandblade2bannerlord/mods/12730)
- **Game version:** 1.5.8
- **Required:** nothing
- **Optional:** [Mod Configuration Menu](https://www.nexusmods.com/mountandblade2bannerlord/mods/612), for changing the settings in game

## Features

All features are described on the [Nexus page](https://www.nexusmods.com/mountandblade2bannerlord/mods/12730).

## Building

Create a file `supported-game-versions.txt` one folder above this one, with the single line `v1.5.8`. Then:

```
dotnet build WorldEventsAnnouncer.csproj -c Release
```

## License

MIT, see [LICENSE.txt](_Module/LICENSE.txt).
