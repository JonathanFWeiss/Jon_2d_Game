#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>Build the actual validated adventure, not reference-only editor scenes.
/// All development scenes and prior builds remain intact in the project.</summary>
public static class OpeningChapterBuild
{
    [Serializable] sealed class AuthoredGraph { public string startSceneName; public SceneMapConnection[] connections; }
    static readonly string[] ReferenceScenes={"SampleScene","Mario1-1","AllTheMechanics"};
    static readonly string[] ReferenceAssets={"Assets/Sounds/07 Monoco (Release Date Reveal).mp3","Assets/Sounds/pilgrim 05 jump.wav","Assets/Art/Atlas/Lace - atlas0 #94504.png","Assets/Art/LaceIdle.png","Assets/Art/lace_weaver_scene_npc0009.png"};

    [MenuItem("Tools/Opening Chapter/Build Windows QA Copy")]
    private static void BuildWindows()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling){Debug.LogWarning("Exit Play Mode and finish compilation before building.");return;}
        if(!SyrupTerrainAuthoring.ValidateSavedVisuals()||!SyrupTerrainAuthoring.ValidateHarvestSavedVisuals()||!SyrupTerrainAuthoring.ValidateYeastSavedVisuals()||!SyrupTerrainAuthoring.ValidateArchiveSavedVisuals()||!SyrupTerrainAuthoring.ValidateGarrisonSavedVisuals()||!SyrupTerrainAuthoring.ValidateDropfieldsSavedVisuals()||!SyrupTerrainAuthoring.ValidateExportSavedVisuals()||!SyrupTerrainAuthoring.ValidateSiegeSavedVisuals()){Debug.LogError("Build refuses stale original regional terrain visuals. Refresh the terrain authoring and validate before building.");return;}
        if(!LegacyTerrainAuthoring.ValidateSaved()||!LegacyOpeningArtAuthoring.ValidateSaved()||!LegacyRemainingArtAuthoring.ValidateSaved()){Debug.LogError("Build refuses stale shape-preserving original legacy terrain visuals.");return;}
        if(!OpeningPlayabilityGuard.ValidateSaved()){Debug.LogError("Build refuses stale opening playability authoring.");return;}
        if(!CampaignCheckpointPruningAuthoring.ValidateSavedCap()){Debug.LogError("Build refuses extra active checkpoints or stale checkpoint migration/map data.");return;}
        if(!CampaignSafetyGuard.ValidateSaved()){Debug.LogError("Build refuses an unsealed campaign room or missing original hazard appearance.");return;}
        var enabled=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
        if(enabled.Length==0||Path.GetFileNameWithoutExtension(enabled[0])!="MainMenu"){Debug.LogError("Expected MainMenu as first enabled scene.");return;}
        var asset=AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/SceneNetworkMap.json");
        var data=asset!=null?JsonUtility.FromJson<AuthoredGraph>(asset.text):null;
        if(data==null||data.startSceneName!="CastleStart"||data.connections==null||data.connections.Length==0){Debug.LogError("Build refuses a missing or stale authored campaign graph. Refresh and validate world first.");return;}
        var graph=SceneMapDataLoader.CreateGraph(data.startSceneName,data.connections);var reachable=graph.GetReachableSceneNames();
        var expected=enabled.Skip(1).Select(p=>Path.GetFileNameWithoutExtension(p)).Where(n=>!ReferenceScenes.Contains(n)).ToArray();
        if(reachable.Count!=expected.Length||expected.Any(n=>!reachable.Contains(n))||reachable.Any(n=>ReferenceScenes.Contains(n))){Debug.LogError("Build refuses mismatched enabled campaign/graph scenes. Refresh and validate the graph before creating a campaign copy.");return;}
        var scenes=enabled.Where(p=>Path.GetFileNameWithoutExtension(p)=="MainMenu"||reachable.Contains(Path.GetFileNameWithoutExtension(p))).ToArray();
        if(scenes.Length!=reachable.Count+1){Debug.LogError("Build refuses incomplete campaign scene selection.");return;}
        var excluded=enabled.Except(scenes).ToArray();Debug.Log("CAMPAIGN QA BUILD SELECTION: "+reachable.Count+" reachable rooms plus MainMenu; excluded editor references: "+string.Join(", ",excluded));

        string root=Path.GetFullPath(Path.Combine(Application.dataPath,"..","Builds"));string output=Path.Combine(root,"BreakfastWar-Opening-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        if(Directory.Exists(output)){Debug.LogError("Refusing to overwrite an existing QA build.");return;}
        Directory.CreateDirectory(output);
        var options=new BuildPlayerOptions{scenes=scenes,locationPathName=Path.Combine(output,"BreakfastWar.exe"),target=BuildTarget.StandaloneWindows64,options=BuildOptions.DetailedBuildReport|BuildOptions.CleanBuildCache};
        BuildReport report=BuildPipeline.BuildPlayer(options);
        if(report.summary.result!=BuildResult.Succeeded){Debug.LogError($"OPENING QA BUILD FAILED: {report.summary.result}, {report.summary.totalErrors} errors. Output: {output}");return;}
        File.WriteAllLines(Path.Combine(output,"campaign-scenes.txt"),scenes);
        var packed=report.packedAssets.SelectMany(x=>x.contents).Select(x=>x.sourceAssetPath).Where(x=>!string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.Ordinal).OrderBy(x=>x,StringComparer.Ordinal).ToArray();
        File.WriteAllLines(Path.Combine(output,"packed-asset-paths.txt"),packed);
        var legacy=packed.Where(x=>ReferenceAssets.Contains(x,StringComparer.OrdinalIgnoreCase)).ToArray();
        if(packed.Length==0)Debug.LogWarning("CAMPAIGN PACKED ASSET AUDIT UNAVAILABLE: BuildReport had no asset paths; check build's used asset log.");
        else if(legacy.Length==0)Debug.Log("CAMPAIGN PACKED ASSET AUDIT PASSED: "+packed.Length+" unique asset paths; all five known reference-only media files excluded.");
        else Debug.LogWarning("CAMPAIGN PACKED ASSET AUDIT FOUND REFERENCE MEDIA: "+string.Join(", ",legacy));
        Debug.Log($"OPENING QA BUILD PASSED: {report.summary.totalSize/1048576f:F1} MiB at {options.locationPathName}");
    }
}
#endif
