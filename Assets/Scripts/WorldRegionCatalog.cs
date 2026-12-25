using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>Region membership is derived from the authored scene namespace, not a
/// second graph. Only reachable enabled scenes can appear on the exploration map.</summary>
public static class WorldRegionCatalog
{
    public const string Castle = "Siege Castle";
    public const string Syrupworks = "Syrupworks";
    public const string Garrison = "Donut Garrison";
    public static string RegionFor(string scene)
    {
        if (string.IsNullOrWhiteSpace(scene)) return null;
        // The legacy scene filenames predate named adventure regions.
        if (scene=="Castle6"||scene=="CastleMillAnnex"||scene=="CastleGarrisonBattlements") return Garrison;
        if (scene=="Castle7") return Syrupworks;
        if (scene.StartsWith("Castle", StringComparison.Ordinal)) return Castle;
        if (scene.StartsWith("Syrupworks", StringComparison.Ordinal)) return Syrupworks;
        if (scene.StartsWith("Garrison", StringComparison.Ordinal)) return Garrison;
        if (scene.StartsWith("Yeast", StringComparison.Ordinal)) return "Yeast Warrens";
        if (scene.StartsWith("Dropfield", StringComparison.Ordinal)) return "Pancake Dropfields";
        if (scene.StartsWith("Harvest", StringComparison.Ordinal)) return "Harvestworks";
        if (scene.StartsWith("Archive", StringComparison.Ordinal)) return "Waffle Archive";
        if (scene.StartsWith("Export", StringComparison.Ordinal)) return "Export Gate";
        return null;
    }

    public static List<string> AvailableRegions(SceneMapGraph graph)
    {
        if (graph == null) return new List<string>();
        return graph.GetReachableSceneNames().Select(RegionFor)
            .Where(region=>!string.IsNullOrEmpty(region)).Distinct().OrderBy(region=>Array.IndexOf(new[]{Castle,"Donut Garrison",Syrupworks,"Yeast Warrens","Waffle Archive","Pancake Dropfields","Harvestworks","Export Gate"},region)).ToList();
    }

    public static SceneMapGraph GetRegionGraph(SceneMapGraph graph, string region)
    {
        if (graph==null || string.IsNullOrEmpty(region)) return graph;
        var scenes=graph.GetReachableSceneNames().Where(scene=>RegionFor(scene)==region).ToList();
        if(scenes.Count==0) return graph;
        var connections=graph.GetReachableConnections().Where(link=>
            RegionFor(link.fromScene)==region && RegionFor(link.toScene)==region&&!MarginLensReveal.IsHiddenRoute(link.requiredInventoryItem)&&
            !MarginLensReveal.IsHiddenScene(link.fromScene)&&!MarginLensReveal.IsHiddenScene(link.toScene));
        string entry = region==Garrison&&scenes.Contains("Castle6")?"Castle6":region==Syrupworks && scenes.Contains("SyrupworksRailhead") ? "SyrupworksRailhead" : region=="Pancake Dropfields" && scenes.Contains("DropfieldCrosswind") ? "DropfieldCrosswind" : region=="Harvestworks"&&scenes.Contains("HarvestReceivingHall")?"HarvestReceivingHall":region=="Waffle Archive"&&scenes.Contains("ArchiveFootnotes")?"ArchiveFootnotes":scenes[0];
        return new SceneMapGraph(entry,connections);
    }

    public static string NextRegion(SceneMapGraph graph,string selected)
    {
        List<string> regions=AvailableRegions(graph);
        if(regions.Count==0) return null;
        return regions[(regions.IndexOf(selected)+1)%regions.Count];
    }

    public static string DescribeRegionExits(SceneMapGraph graph,string region)
    {
        if(graph==null||string.IsNullOrEmpty(region))return string.Empty;
        var descriptions=graph.GetReachableConnections()
            .Where(link=>RegionFor(link.fromScene)==region && RegionFor(link.toScene)!=region &&
                RegionFor(link.toScene)!=null&&!MarginLensReveal.IsHiddenRoute(link.requiredInventoryItem)&&
                !MarginLensReveal.IsHiddenScene(link.fromScene)&&!MarginLensReveal.IsHiddenScene(link.toScene))
            .Select(link=>$"{SceneMapOverlay.GetDisplaySceneName(link.fromScene)} -> {RegionFor(link.toScene)}" +
                (!string.IsNullOrWhiteSpace(link.requiredInventoryItem)&&!PlayerData.HasInventoryItem(link.requiredInventoryItem)?" (locked)":""))
            .Distinct().ToArray();
        return descriptions.Length==0?"": "Region exits: "+string.Join("  |  ",descriptions);
    }
}
