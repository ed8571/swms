# swms

A RimWorld 1.7 mod. Search the whole world, not just the named spots.

Deliberately minimalistic: one small Harmony-patched feature set, no settings,
no dependencies beyond Harmony itself.

Vanilla's world search dialog only looks at a handful of tile names. This mod
adds **every world tile** to the search set and matches against what actually
matters when you are picking a landing site:

- biome and wild plant labels (including plants added by tile mutators)
- world features
- hilliness and rock types
- coastal tiles (`coastal`)
- growing period, spelled out the way you'd say it: `growing never`,
  `growing 20/60`, `growing always`

Matching tiles are highlighted on the planet with a cyan overlay while the
search dialog is open, and unnamed tiles show their biome instead of coming up
blank.

Queries shorter than 3 characters only match vanilla tile names; the extended
per-tile text search kicks in from 3 characters up.

## Requirements

- RimWorld **1.7**
- [Harmony](https://github.com/pardeike/HarmonyRimWorld/releases/latest) (must load before this mod)

## Installation (Windows)

1. Grab the latest release zip (`swms-<version>.zip`) from the
   [Releases page](../../releases/latest).
2. Extract it into the game's `Mods` folder, e.g. for a Steam install:

   ```
   C:\Program Files (x86)\Steam\steamapps\common\RimWorld\Mods\
   ```

   The zip already contains a single `swms` folder, so after
   extraction you should have `Mods\swms\About\About.xml` (use
   *Extract All…* and move the folder in if your extractor adds its own
   wrapper).
3. In RimWorld's mod list, enable **Harmony** first, then **swms**.

Local mods can also go in `%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Mods` if you prefer not to touch the game folder.

## Building from source

Any machine with the .NET SDK (see `Source/SmurphWorldMapSearch/global.json`) -
the game itself is not needed to compile:

```
git clone https://github.com/ed8571/swms
cd swms\Source\SmurphWorldMapSearch
dotnet build SmurphWorldMapSearch.sln --configuration Release
```

The built assembly lands in `Assemblies/`. CI builds and publishes a release
zip on every `X.Y.Z` tag.

## Acknowledgements

- The initial version of this mod was inspired by
  [kathanon/RimWorld-GroupedMapSearch](https://github.com/kathanon/RimWorld-GroupedMapSearch).
- Co-authored with [Mistral AI](https://mistral.ai).
