# Map Loader

Map Loader is a [SMAPI](https://smapi.io/) framework mod for Stardew Valley 1.6.
It gets a map you made in [Tiled](https://www.mapeditor.org/) into the game,
configured with a few JSON files, and checks those files before the game
uses them.

It does more than [Content Patcher](https://github.com/Pathoschild/StardewMods/tree/develop/ContentPatcher)
alone can for custom farms and locations. For example, it can place barns
with animals already in them, furnish the farmhouse and set the starting
gift. If a config value is wrong, the SMAPI console tells you which value
and why, instead of the game failing quietly later.

## For players

1. Install [SMAPI](https://smapi.io/) 4.1.0 or later.
2. Unzip Map Loader into your `Mods` folder.
3. Unzip any Map Loader content packs into your `Mods` folder.
4. Launch the game through SMAPI.

A content pack that adds a farm appears as a new farm type when you create a
new save.

## For map makers

Each Map Loader content pack holds **one map**. That map is either a
**farm** (a new farm type) or a **location** (a new place you can warp to).

### Folder structure

```
📂 Mods
 ┗ 📂 [ML] Your Map
    ┣ 📜 manifest.json
    ┣ 📂 assets
    ┃  ┣ 🗺️ YourMap.tmx
    ┃  ┗ 🌆 tilesheets, icon.png, ...
    ┗ 📂 config
       ┣ 📜 Map.json          (always)
       ┣ 📜 Farm.json         (farms only)
       ┗ 📜 Farmhouse.json    (farms only, optional)
```

`manifest.json` is a normal SMAPI content pack manifest:

```json
{
  "Name": "Your Map",
  "Author": "You",
  "Version": "1.0.0",
  "UniqueID": "You.YourMap",
  "MinimumApiVersion": "4.1.0",
  "ContentPackFor": {
    "UniqueID": "Spakov.MapLoader"
  }
}
```

A location's in-game name is its content pack's `UniqueID` (here
`You.YourMap`). Use that name for warps to it, from config or from Tiled
(for example `Action: Warp 5 8 You.YourMap`).

### Config files

| File | Required fields | Configures |
| --- | --- | --- |
| `Map.json` | `MapFile` (and `Name` for non-farm maps) | Warps, default entry point, music, lighting, lamps, ground items, artifact spots, forage, debris, weeds, grass, trees, fences, fishing areas, quarry, daily stumps, map logic and overrides |
| `Farm.json` | `Name`, `Description` | Farm type name, description, icon and world map image; where the farmhouse, greenhouse, shipping bin, shrine, pet bowl and spouse area go; entry points; extra forage; night monsters; prebuilt buildings (barns, coops and fish ponds with animals or fish, slime hutches, sheds, silos, obelisks, and so on) |
| `Farmhouse.json` | none | Flooring and wallpaper, starting gift items, furniture, music |

Many sections have an `AppendMode` of `Append` or `Replace`. It decides
whether your config adds to what the `.tmx` map properties already define
or replaces it.

A minimal location:

```json
{
  "Name": "Abandoned Building",
  "MapFile": "AbandonedBuilding.tmx",
  "DefaultEntryPoint": { "X": 5, "Y": 8 },
  "Warps": {
    "AppendMode": "Replace",
    "WarpLocations": [
      {
        "To": "Farm",
        "WarpPairs": [
          { "From": { "X": 5, "Y": 9 }, "To": { "X": 12, "Y": 1 } }
        ]
      }
    ]
  }
}
```

For complete examples, see the
[Highlands Terrace](https://github.com/spakov/ML.HighlandsTerrace) content
packs: a farm, with configured farmhouse, plus a separate location.

### Documentation in the game

The full reference ships with the mod. Type these in the SMAPI console:

| Command | What it does |
| --- | --- |
| `ml` | Lists the subcommands. `MapLoader` works as well as `ml`. |
| `ml Info` | Explains the config format and shows a map of every config path. |
| `ml Info <path>` | Describes the config at `<path>` (for example `.Map.Outdoors.Trees`) and prints a JSON template with each field's type, whether it's required and its allowed values. |
| `ml Runtime` | Lists the loaded Map Loader content packs. |
| `ml Runtime <pack> <path>` | Shows the config that was actually loaded for a content pack, marking what was patched into the game. |
| `ml Schema <path>` | Prints the JSON Schema for `<path>`. |

### JSON Schema

The [`schema`](schema) folder has JSON Schemas for `Map.json`, `Farm.json`
and `Farmhouse.json`. Point your editor at them to get autocompletion,
descriptions of each field and validation while you write configs.

## Building from source

You need the [.NET SDK](https://dotnet.microsoft.com/download) (6.0 or
later) and a copy of Stardew Valley with SMAPI installed.
[ModBuildConfig](https://www.nuget.org/packages/Pathoschild.Stardew.ModBuildConfig)
finds the game on its own; see its documentation if it doesn't.

```sh
dotnet build                          # builds, copies the mod into Mods/ and makes a .zip
dotnet build -c Release               # the same, as a Release build
dotnet build -p:EnableModDeploy=false # builds without copying to Mods/
```

Works on Windows and Linux.

To publish a release, see [docs/RELEASING.md](docs/RELEASING.md).

## Mod details
* **Nexus Mods**: Coming soon
* **GitHub**: [Link](https://github.com/spakov/MapLoader)
* **`UniqueID`**: `Spakov.MapLoader`

## See also
* [Release notes](https://github.com/spakov/MapLoader/blob/main/release-notes.md)
* [Source code](https://github.com/spakov/MapLoader)

## License

[MIT](LICENSE) © spakov
