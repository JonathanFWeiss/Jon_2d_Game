#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Explicit visual migration of the old star checkpoint. The backup
/// contains the original prefab, component scripts and affected scene files.</summary>
public static class CheckpointLandmarkAuthoring
{
    private const string PrefabPath="Assets/Prefabs/Checkpoint.prefab";
    private const string BackupPath="Backups/CheckpointArt-20261224-005330";
    private const string ReportPath="Docs/CHECKPOINT_ART_MIGRATION.md";
    private static Sprite GetArt()=>AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
    private static TMP_FontAsset Font()=>AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
    private static Material Outline()=>AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
    private static bool CleanEditor()=>!EditorApplication.isPlayingOrWillChangePlaymode&&!Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty);
    private static IEnumerable<string> Paths()=>EditorBuildSettings.scenes.Where(s=>s.enabled&&s.path.StartsWith("Assets/Scenes/",StringComparison.Ordinal)).Select(s=>s.path).Distinct();
    private static Checkpoint[] Checkpoints(Scene scene)=>scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Checkpoint>(true)).ToArray();
    private static string Fingerprint(Checkpoint checkpoint)
    {
        var trigger=checkpoint.GetComponent<Collider2D>();
        var data=new SerializedObject(checkpoint);
        return checkpoint.transform.position.ToString("F6")+"|"+checkpoint.transform.lossyScale.ToString("F6")+"|"+
            trigger.enabled+"|"+trigger.isTrigger+"|"+trigger.offset.ToString("F6")+"|"+
            (trigger is BoxCollider2D box?box.size.ToString("F6"):trigger.bounds.size.ToString("F6"))+"|"+
            data.FindProperty("minimumSpawnUpdateDistance").floatValue.ToString("R")+"|"+
            data.FindProperty("messageDuration").floatValue.ToString("R")+"|"+checkpoint.RestoresHealth+"|"+
            (checkpoint.FixedRespawnAnchor!=null?checkpoint.FixedRespawnAnchor.GetInstanceID().ToString():"none");
    }
    private static bool LegacySprite(SpriteRenderer r)
    {
        if(r==null||r.sprite==null)return false;
        var asset=AssetDatabase.GetAssetPath(r.sprite);
        return !string.IsNullOrEmpty(asset)&&asset.IndexOf("Pentagram",StringComparison.OrdinalIgnoreCase)>=0;
    }

    [MenuItem("Tools/Room Design/Replace Star Checkpoint Landmarks")]
    private static void Migrate()
    {
        if(!CleanEditor()){Debug.LogWarning("Save open scene edits and exit Play Mode before checkpoint migration.");return;}
        var art=GetArt();var font=Font();var material=Outline();
        if(art==null||font==null||material==null||!File.Exists(Path.Combine(BackupPath,PrefabPath))){Debug.LogError("Required checkpoint art or verified backup missing.");return;}
        var prefab=PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            var cp=prefab.GetComponent<Checkpoint>();if(cp==null)throw new InvalidOperationException("Checkpoint prefab component missing.");
            string original=Fingerprint(cp);
            if(!CheckpointBeaconVisual.ConfigureEditorPreview(cp,art,font,material)||Fingerprint(cp)!=original)
                throw new InvalidOperationException("Prefab checkpoint mechanics changed during visual migration.");
            if(prefab.GetComponentsInChildren<SpriteRenderer>(true).Any(LegacySprite))throw new InvalidOperationException("Prefab still references the legacy star.");
            if(PrefabUtility.SaveAsPrefabAsset(prefab,PrefabPath)==null)throw new InvalidOperationException("Could not save checkpoint visual prefab.");
        }
        finally{PrefabUtility.UnloadPrefabContents(prefab);}
        AssetDatabase.SaveAssets();

        int count=0,rest=0,recovery=0,hidden=0,scenes=0;
        Scene prior=SceneManager.GetActiveScene();
        var report=new StringBuilder("# Checkpoint landmark visual migration\n\n");
        report.Append("Original checkpoint prefab/script/scene snapshots preserved in ").Append(BackupPath).Append(".\n\n");
        report.Append("| Scene | Visible rest | Visible recovery | Hidden checkpoint |\n| --- | ---: | ---: | ---: |\n");
        try
        {
            foreach(string path in Paths())
            {
                Scene scene=SceneManager.GetSceneByPath(path);bool added=!scene.IsValid()||!scene.isLoaded;
                if(added)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                try
                {
                    var checkpoints=Checkpoints(scene);if(checkpoints.Length==0)continue;
                    if(!File.Exists(Path.Combine(BackupPath,path)))throw new InvalidOperationException("Missing scene backup: "+path);
                    int rests=0,recovers=0,hides=0;
                    foreach(var cp in checkpoints)
                    {
                        var before=Fingerprint(cp);
                        var marker=cp.GetComponent<SpriteRenderer>();var trigger=cp.GetComponent<Collider2D>();
                        bool visible=marker!=null&&marker.enabled&&trigger!=null&&trigger.enabled;
                        bool changed=CheckpointBeaconVisual.ConfigureEditorPreview(cp,art,font,material);
                        // A checkpoint without a root marker was already intentionally nonvisual.
                        if(!changed&&!visible){hides++;count++;continue;}
                        if(!changed||Fingerprint(cp)!=before)
                            throw new InvalidOperationException("Checkpoint mechanics fingerprint changed: "+scene.name+"/"+cp.name);
                        if(cp.GetComponentsInChildren<SpriteRenderer>(true).Any(LegacySprite))
                            throw new InvalidOperationException("Legacy star sprite remains: "+scene.name+"/"+cp.name);
                        RecordPreviewOverrides(cp);
                        if(!visible)hides++;else if(cp.RestoresHealth)rests++;else recovers++;
                        count++;
                    }
                    EditorSceneManager.MarkSceneDirty(scene);
                    if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("Unable to save migrated scene "+path);
                    rest+=rests;recovery+=recovers;hidden+=hides;scenes++;
                    report.Append("| ").Append(scene.name).Append(" | ").Append(rests).Append(" | ").Append(recovers).Append(" | ").Append(hides).Append(" |\n");
                }
                finally{if(added&&scene.IsValid()&&scene.isLoaded)EditorSceneManager.CloseScene(scene,true);}
            }
        }
        finally{if(prior.IsValid()&&prior.isLoaded)SceneManager.SetActiveScene(prior);}
        report.Append("\n**").Append(count).Append(" checkpoint instances in ").Append(scenes).Append(" scenes:** ").Append(rest).Append(" visible rest beacons, ").Append(recovery).Append(" visible recovery markers and ").Append(hidden).Append(" intentionally hidden. All migrated checkpoint trigger, transform, respawn, restoration and timing fingerprints were compared before and after.\n");
        report.Append("\nRuntime role and active-state presentation use the existing saved checkpoint position and original world-appropriate field beacon. No save schema or checkpoint behavior was changed.\n");
        File.WriteAllText(ReportPath,report.ToString(),new UTF8Encoding(false));
        AssetDatabase.SaveAssets();
        Debug.Log($"CHECKPOINT LANDMARK MIGRATION COMPLETE: prefab and {count} instances across {scenes} scenes; {rest} rest, {recovery} recovery, {hidden} hidden. Mechanics unchanged.");
    }

    private static void RecordPreviewOverrides(Checkpoint cp)
    {
        // Only visual components are recorded. Existing root/trigger transforms are never edited.
        foreach(var r in cp.GetComponentsInChildren<SpriteRenderer>(true))
            if(PrefabUtility.IsPartOfPrefabInstance(r))PrefabUtility.RecordPrefabInstancePropertyModifications(r);
        foreach(string name in new[]{CheckpointBeaconVisual.BeaconChildName,CheckpointBeaconVisual.LabelChildName})
        {
            var t=cp.transform.Find(name);if(t==null)continue;
            if(PrefabUtility.IsPartOfPrefabInstance(t))PrefabUtility.RecordPrefabInstancePropertyModifications(t);
            foreach(var c in t.GetComponents<Component>())if(c!=null&&PrefabUtility.IsPartOfPrefabInstance(c))PrefabUtility.RecordPrefabInstancePropertyModifications(c);
        }
    }

    [MenuItem("Tools/Room Design/Validate Checkpoint Landmarks")]
    private static void Validate()
    {
        if(!CleanEditor()){Debug.LogWarning("Save open scenes and exit Play Mode before validation.");return;}
        var issues=new List<string>();int checkpoints=0,visible=0,hidden=0;
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if(prefab==null||prefab.GetComponentsInChildren<SpriteRenderer>(true).Any(LegacySprite))issues.Add("Checkpoint prefab still references a star.");
        Scene prior=SceneManager.GetActiveScene();
        try
        {
            foreach(string path in Paths())
            {
                Scene scene=SceneManager.GetSceneByPath(path);bool added=!scene.IsValid()||!scene.isLoaded;
                if(added)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                try
                {
                    foreach(var cp in Checkpoints(scene))
                    {
                        checkpoints++;
                        var marker=cp.GetComponent<SpriteRenderer>();var trigger=cp.GetComponent<Collider2D>();
                        bool expected=marker!=null&&marker.enabled&&trigger!=null&&trigger.enabled;
                        var visual=cp.transform.Find(CheckpointBeaconVisual.BeaconChildName)?.GetComponent<SpriteRenderer>();
                        var label=cp.transform.Find(CheckpointBeaconVisual.LabelChildName)?.GetComponent<TextMeshPro>();
                        if(cp.GetComponentsInChildren<SpriteRenderer>(true).Any(LegacySprite))issues.Add(scene.name+"/"+cp.name+" has legacy sprite");
                        if(marker!=null&&marker.sprite!=null)issues.Add(scene.name+"/"+cp.name+" root still renders placeholder");
                        if(expected)
                        {
                            visible++;
                            if(visual==null||!visual.enabled||visual.sprite==null||label==null||!label.enabled||
                                label.text!=(cp.RestoresHealth?"REST":"RECOVERY"))
                                issues.Add(scene.name+"/"+cp.name+" missing authored role/landmark");
                        }
                        else
                        {
                            hidden++;
                            if((visual!=null&&visual.enabled)||(label!=null&&label.enabled))issues.Add(scene.name+"/"+cp.name+" hidden checkpoint visual exposed");
                        }
                    }
                }
                finally{if(added&&scene.IsValid()&&scene.isLoaded)EditorSceneManager.CloseScene(scene,true);}
            }
        }
        finally{if(prior.IsValid()&&prior.isLoaded)SceneManager.SetActiveScene(prior);}
        if(issues.Count==0)Debug.Log($"CHECKPOINT LANDMARK VALIDATION PASSED: {checkpoints} checkpoints, {visible} visible and {hidden} hidden; no star references and correct editor roles.");
        else Debug.LogError($"CHECKPOINT LANDMARK VALIDATION FAILED: {issues.Count} issues\n"+string.Join("\n",issues));
    }
}
#endif

