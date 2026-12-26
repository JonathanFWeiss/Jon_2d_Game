#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Read-only candidate audit of authored arrival and checkpoint
/// distances now that enemies prewarm beyond the live camera.</summary>
public static class EncounterArrivalSafetyAudit
{
    [MenuItem("Tools/Opening Chapter/Audit Prewarmed Encounter Arrival Clearances")]
    static void Run()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||
           SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty)return;
        string prior=SceneManager.GetActiveScene().path;
        var names=SceneMapDataLoader.Load().GetReachableSceneNames();
        var paths=EditorBuildSettings.scenes.Where(s=>s.enabled&&names.Contains(Path.GetFileNameWithoutExtension(s.path))).Select(s=>s.path).ToArray();
        int entries=0,rests=0,foes=0,close=0,sameDeck=0;
        var report=new List<string>{"# Camera-prewarm arrival clearance audit","","Candidates only; vertical separation and solid cover may protect arrivals. Investigate real game contact before altering authored locations.",""};
        try
        {
            foreach(var path in paths)
            {
                var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);Physics2D.SyncTransforms();
                var receivers=All<RoomEntryPoint>(scene).Where(e=>!string.IsNullOrWhiteSpace(e.entryId)).Select(e=>(e.entryId,e.transform.position,false)).ToList();entries+=receivers.Count;
                var anchors=All<Checkpoint>(scene).Where(c=>c.FixedRespawnAnchor!=null&&c.gameObject.activeInHierarchy).Select(c=>(c.name,c.FixedRespawnAnchor.position,true)).ToArray();rests+=anchors.Length;receivers.AddRange(anchors);
                var enemies=All<EnemyBase>(scene).Where(e=>e.hp>0&&BestiaryCatalog.Resolve(e)!=null&&!BestiaryCatalog.Resolve(e).UniqueEncounter).ToArray();foes+=enemies.Length;
                foreach(var target in receivers)
                {
                    foreach(var enemy in enemies)
                    {
                        var delta=enemy.transform.position-target.Item2;
                        if(Mathf.Abs(delta.x)>=5.5f||Mathf.Abs(delta.y)>=3f)continue;
                        close++;bool risky=Mathf.Abs(delta.y)<1.4f&&Mathf.Abs(delta.x)<4f;if(risky)sameDeck++;
                        report.Add($"- {(risky?"SAME DECK":"CHECK COVER")}: {scene.name} / {(target.Item3?"rest ":"entry ")}{target.Item1} at {target.Item2} → {enemy.name} / {BestiaryCatalog.Resolve(enemy).Name} at {enemy.transform.position}; delta {delta}.");
                    }
                }
            }
            report.Insert(2,$"Audited {paths.Length} campaign scenes, {entries} entry markers, {rests} fixed checkpoint anchors, {foes} ordinary foes. {close} close pairs; {sameDeck} same-deck candidates.");
            string file=Path.Combine("Docs","QA-EncounterArrivalClearance-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".md");
            File.WriteAllLines(file,report);
            Debug.Log("ENCOUNTER ARRIVAL CLEARANCE AUDIT COMPLETE: "+paths.Length+" rooms, "+entries+" entries, "+rests+" rests, "+foes+" ordinary foes, "+close+" close pairs / "+sameDeck+" same-deck candidates. "+file);
        }
        catch(Exception ex){Debug.LogError("ENCOUNTER ARRIVAL CLEARANCE AUDIT FAILED: "+ex);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    static T[] All<T>(Scene s)where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
}
#endif