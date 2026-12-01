using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace SmurphWorldMapSearch;

[StaticConstructorOnStartup]
public static class SmurphWorldMapSearchMod
{
    static SmurphWorldMapSearchMod()
    {
        new Harmony("anonymous.SmurphWorldMapSearch").PatchAll(typeof(SmurphWorldMapSearchMod).Assembly);
    }
}

[HarmonyPatch]
public static class WorldSearchAllTiles
{
    private const int MinQueryLength = 3;

    private static readonly Dictionary<PlanetTile, List<string>> _textCache = new();

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Dialog_WorldSearch), "InitializeSearchSet")]
    public static void InitializeSearchSet([HarmonyArgument("___searchSet")] List<WorldSearchElement> searchSet)
    {
        _textCache.Clear();
        WorldDrawLayerHighlight.Clear();
        HashSet<PlanetTile> present = searchSet.Select(e => e.tile).ToHashSet();
        foreach (Tile tile in Find.WorldGrid.Surface.Tiles)
        {
            if (!present.Contains(tile.tile))
            {
                searchSet.Add(new WorldSearchElement { tile = tile.tile, mutators = tile.mutatorsNullable });
            }
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(WorldSearchElement), "DisplayLabel", MethodType.Getter)]
    public static void DisplayLabel([HarmonyArgument("__instance")] WorldSearchElement element, [HarmonyArgument("__result")] ref string? result)
    {
        if (result == null && element.tile.Valid)
        {
            result = element.tile.Tile!.PrimaryBiome.LabelCap;
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Dialog_WorldSearch), "Notify_CommonSearchChanged")]
    public static void NotifyCommonSearchChanged()
    {
        WorldDrawLayerHighlight.Clear();
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Dialog_WorldSearch), "ElementMatch")]
    public static void ElementMatch(WorldSearchElement element, [HarmonyArgument("__result")] ref bool result, [HarmonyArgument("__instance")] Dialog_WorldSearch instance)
    {
        if (result)
        {
            if (element.tile.Valid)
            {
                WorldDrawLayerHighlight.Add(element.tile);
            }
            return;
        }
        string? query = instance.CommonSearchWidget?.filter?.Text;
        if (string.IsNullOrEmpty(query) || query.Length < MinQueryLength || !element.tile.Valid)
        {
            return;
        }
        foreach (string text in TextsFor(element.tile))
        {
            if (text.IndexOf(query, StringComparison.InvariantCultureIgnoreCase) >= 0)
            {
                result = true;
                WorldDrawLayerHighlight.Add(element.tile);
                return;
            }
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Window), "PostClose")]
    public static void PostClose([HarmonyArgument("__instance")] Window instance)
    {
        if (instance is Dialog_WorldSearch)
        {
            WorldDrawLayerHighlight.Clear();
        }
    }

    private static List<string> TextsFor(PlanetTile planetTile)
    {
        if (_textCache.TryGetValue(planetTile, out List<string>? cached))
        {
            return cached;
        }
        Tile tile = planetTile.Tile!;
        List<string> texts = [];
        foreach (BiomeDef biome in tile.Biomes)
        {
            texts.Add(biome.label);
            foreach (ThingDef plant in biome.AllWildPlants)
            {
                texts.Add(plant.label);
            }
        }
        foreach (TileMutatorDef mutator in tile.Mutators)
        {
            foreach (BiomePlantRecord record in mutator.additionalWildPlants)
            {
                texts.Add(record.plant.label);
            }
        }
        // ReSharper disable once RedundantCast — survives "always true" from a wrong NRT annotation; feature is null-assigned in WorldFeatures.ExposeData
        if ((object?)tile.feature != null)
        {
            texts.Add(tile.feature.name);
        }
        texts.Add(tile.hilliness.ToString());
        texts.Add(GrowingPeriodText(tile));
        foreach (ThingDef rock in Find.World.NaturalRockTypesIn(planetTile))
        {
            texts.Add(rock.label);
        }
        if (tile.IsCoastal)
        {
            texts.Add("coastal");
        }
        _textCache[planetTile] = texts;
        return texts;
    }

    private static string GrowingPeriodText(Tile tile)
    {
        const float cold = 6f;
        const float hot = 42f;
        float variation = TemperatureTuning.SeasonalTempVariationCurve.Evaluate(
            Find.WorldGrid.DistanceFromEquatorNormalized(tile.tile));
        float coldest = tile.temperature - variation;
        float hottest = tile.temperature + variation;
        bool coldWinter = coldest < cold;
        bool hotSummer = hottest > hot;
        if (!coldWinter && !hotSummer)
        {
            return "growing always";
        }
        if (hottest < cold || coldest > hot)
        {
            return "growing never";
        }
        float fraction = 0f;
        if (coldWinter)
        {
            fraction += Mathf.Acos(1f - (cold - coldest) / variation) / (float)Math.PI;
        }
        if (hotSummer)
        {
            fraction += Mathf.Acos(1f - (hottest - hot) / variation) / (float)Math.PI;
        }
        return $"growing {Mathf.Round(12f * (1f - fraction)) * 5}/60";
    }
}
