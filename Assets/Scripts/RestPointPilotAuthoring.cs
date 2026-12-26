#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Joe's expressly approved five-room REST pacing pilot, bounded to five checkpoint roles.
/// No trigger, root transform, save anchor, prefab, enemy, doorway or encounter edit.</summary>
public static class RestPointPilotAuthoring
{
    const string AtlasPath="Assets/Resources/RoomFootprints.json";
    const string ReportPath="Docs/REST_POINT_PILOT_IMPLEMENTATION.md";
    const string BackupSessionKey="BreakfastWar.RestPointPilotBackup";
    sealed class Spec
    {
        public readonly string Scene;public readonly Vector2 Keep,Convert;
        public Spec(string scene,float kx,float ky,float cx,float cy){Scene=scene;Keep=new Vector2(kx,ky);Convert=new Vector2(cx,cy);}
        public string Path=>"Assets/Scenes/"+Scene+".unity";
    }
    static readonly Spec[] Pilot={new Spec("CastleStart",54.2f,5.7f,3.2f,10.4f),new Spec("Castle4",-74f,2.3f,-21.3f,16.4f),new Spec("Castle9",-74f,2.3f,18.6f,18.4f),new Spec("SyrupworksRailhead",-74f,2.3f,7.5f,2.3f),new Spec("SyrupworksPressureLock",-74f,2.3f,-25.5f,20.4f)};
    static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException(why);}
    static void Clean()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode&&!EditorApplication.isPlaying&&!EditorApplication.isCompiling&&string.IsNullOrEmpty(SessionState.GetString("BreakfastWar.QA.SaveRoot","")),"Finish all isolated playtests and wait for clean Edit Mode.");
        Require(SceneManager.sceneCount==1&&!SceneManager.GetActiveScene().isDirty&&!Pilot.Any(s=>s.Scene==SceneManager.GetActiveScene().name),"Open one clean non-pilot scene; never modify an already-open authored target.");
    }
    static Checkpoint[] All(Scene s)=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Checkpoint>(true)).ToArray();
    static Vector2 Anchor(Checkpoint c)=>c.FixedRespawnAnchor!=null?c.FixedRespawnAnchor.position:c.transform.position;
    static Checkpoint At(Checkpoint[] all,Vector2 anchor)
    {
        var a=all.Where(c=>Vector2.Distance(Anchor(c),anchor)<.16f).ToArray();Require(a.Length==1,"Expected one specific checkpoint anchor at "+anchor+", found "+a.Length);return a[0];
    }
    static string Finger(Checkpoint c)
    {
        var t=c.GetComponent<Collider2D>();var so=new SerializedObject(c);Require(t!=null,"Checkpoint collider missing");
        return GlobalObjectId.GetGlobalObjectIdSlow(c)+"|"+c.name+"|"+c.transform.position.ToString("F6")+"|"+c.transform.rotation.ToString("F6")+"|"+c.transform.lossyScale.ToString("F6")+"|"+c.gameObject.activeSelf+"|"+EditorJsonUtility.ToJson(t)+"|"+so.FindProperty("minimumSpawnUpdateDistance").floatValue.ToString("R")+"|"+so.FindProperty("messageDuration").floatValue.ToString("R")+"|"+(c.FixedRespawnAnchor==null?"none":GlobalObjectId.GetGlobalObjectIdSlow(c.FixedRespawnAnchor)+"@"+c.FixedRespawnAnchor.position.ToString("F6"));
    }
    static TextMeshPro Label(Checkpoint c)=>c.transform.Find(CheckpointBeaconVisual.LabelChildName)?.GetComponent<TextMeshPro>();
    static void CheckPair(Checkpoint[] all,Spec spec,bool before)
    {
        var keep=At(all,spec.Keep);var change=At(all,spec.Convert);
        Require(keep!=change&&keep.RestoresHealth&&change.RestoresHealth==before&&all.Count(c=>c.RestoresHealth)==(before?2:1),"Unexpected checkpoint roles for "+spec.Scene);
        foreach(var c in new[]{keep,change})Require(c.gameObject.activeInHierarchy&&c.GetComponent<Collider2D>()?.enabled==true&&c.GetComponent<SpriteRenderer>()?.enabled==true&&c.transform.Find(CheckpointBeaconVisual.BeaconChildName)?.GetComponent<SpriteRenderer>()!=null&&Label(c)!=null,"Checkpoint marker or trigger missing for "+spec.Scene+"/"+c.name);
        Require(Label(keep).text=="REST"&&Label(change).text==(before?"REST":"RECOVERY"),"Incorrect saved preview label for "+spec.Scene);
    }
    static void Preview(Checkpoint c)
    {
        var art=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        Require(art!=null&&font!=null&&mat!=null,"Original checkpoint art missing");Require(CheckpointBeaconVisual.ConfigureEditorPreview(c,art,font,mat),"Checkpoint preview failed");
        foreach(var r in c.GetComponentsInChildren<SpriteRenderer>(true))if(PrefabUtility.IsPartOfPrefabInstance(r))PrefabUtility.RecordPrefabInstancePropertyModifications(r);
        foreach(var name in new[]{CheckpointBeaconVisual.BeaconChildName,CheckpointBeaconVisual.LabelChildName})
        {
            var child=c.transform.Find(name);Require(child!=null,"Expected existing visual child");
            foreach(var component in child.GetComponents<Component>())if(component!=null&&PrefabUtility.IsPartOfPrefabInstance(component))PrefabUtility.RecordPrefabInstancePropertyModifications(component);
        }
    }
    static string Backup()
    {
        var dir=Path.Combine("Backups","RestPointPilot-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Require(!Directory.Exists(dir),"Backup destination already exists");Directory.CreateDirectory(dir);
        foreach(var src in Pilot.Select(s=>s.Path).Concat(new[]{AtlasPath,"Docs/ROOM_MAP_FOOTPRINTS.md"}))
        {
            Require(File.Exists(src),"Missing backup source "+src);string dest=Path.Combine(dir,src);Directory.CreateDirectory(Path.GetDirectoryName(dest));File.Copy(src,dest,false);Require(new FileInfo(src).Length==new FileInfo(dest).Length,"Backup byte count mismatch "+src);
        }
        return dir;
    }
    [MenuItem("Tools/Room Design/Apply Approved Five-Room Rest Pilot")]
    public static void Apply()
    {
        Clean();var prior=SceneManager.GetActiveScene();var report=new StringBuilder("# Approved five-room restorative REST pilot\n\n");
        report.AppendLine("Approval: December 26 9:54 ET, five specified rooms; no checkpoints removed. Pre-pilot Gallery baseline 095628: physical lift and lower quiet vent passed; thrower interrupted next jump.");
        foreach(var spec in Pilot){Require(EditorBuildSettings.scenes.Any(s=>s.enabled&&s.path==spec.Path),"Scene not enabled: "+spec.Path);var scene=EditorSceneManager.OpenScene(spec.Path,OpenSceneMode.Additive);try{CheckPair(All(scene),spec,true);}finally{EditorSceneManager.CloseScene(scene,true);}}
        SceneManager.SetActiveScene(prior);var backup=Backup();SessionState.SetString(BackupSessionKey,backup);report.AppendLine("Backup: "+backup);report.AppendLine("\n| Scene | Retained REST | Converted RECOVERY | Anchor preserved |\n| --- | --- | --- | --- |");
        int written=0;
        try
        {
            foreach(var spec in Pilot)
            {
                var scene=EditorSceneManager.OpenScene(spec.Path,OpenSceneMode.Additive);
                try
                {
                    var all=All(scene);CheckPair(all,spec,true);var keep=At(all,spec.Keep);var change=At(all,spec.Convert);
                    var stable=all.ToDictionary(c=>c,c=>Finger(c));var originalCount=scene.GetRootGameObjects().Sum(g=>g.GetComponentsInChildren<Transform>(true).Length);
                    var so=new SerializedObject(change);var f=so.FindProperty("restoreHealthOnActivate");Require(f!=null&&f.boolValue,"Rest flag missing or stale");f.boolValue=false;so.ApplyModifiedPropertiesWithoutUndo();if(PrefabUtility.IsPartOfPrefabInstance(change))PrefabUtility.RecordPrefabInstancePropertyModifications(change);
                    Preview(change);CheckPair(all,spec,false);
                    Require(stable.All(k=>k.Key!=null&&Finger(k.Key)==k.Value)&&All(scene).Length==all.Length&&scene.GetRootGameObjects().Sum(g=>g.GetComponentsInChildren<Transform>(true).Length)==originalCount,"Checkpoint identity, transform, collider, timing, anchor or object count changed unexpectedly");
                    EditorSceneManager.MarkSceneDirty(scene);Require(EditorSceneManager.SaveScene(scene),"Scene save failed: "+spec.Path);written++;
                    report.AppendLine("| "+spec.Scene+" | "+keep.name+" "+Anchor(keep)+" | "+change.name+" "+Anchor(change)+" | yes; original GlobalObjectId, collider, root transform and respawn anchor | ");
                }
                finally{EditorSceneManager.CloseScene(scene,true);}
                var reopened=EditorSceneManager.OpenScene(spec.Path,OpenSceneMode.Additive);try{CheckPair(All(reopened),spec,false);}finally{EditorSceneManager.CloseScene(reopened,true);}
            }
            report.AppendLine("\nAll five authored scenes saved and independently reopened; exactly one full-heal rest per room; unchanged original physical checkpoint identities and anchors; only five restoration flags and their original role previews converted. Gameplay and save-reload regressions still pending. No user save was accessed.");
            Debug.Log("REST PILOT AUTHORING PASSED: "+written+" rooms, five exact restorative flags converted, preserved all checkpoint triggers/anchors.");
        }
        catch(Exception e){report.AppendLine("\nPARTIAL OR FAILED: "+written+" saved before failure. Refer to backups; do not treat as verified. "+e);throw;}
        finally{SceneManager.SetActiveScene(prior);File.WriteAllText(ReportPath,report.ToString(),new UTF8Encoding(false));}
    }
    [MenuItem("Tools/Room Design/Verify Rest Pilot and Rebuild Map")]
    public static void BakeAndVerify()
    {
        Clean();var prior=SceneManager.GetActiveScene();var backup=SessionState.GetString(BackupSessionKey,"");Require(!string.IsNullOrEmpty(backup)&&File.Exists(Path.Combine(backup,AtlasPath)),"Pilot backup not found in this editor session");
        foreach(var spec in Pilot){var scene=EditorSceneManager.OpenScene(spec.Path,OpenSceneMode.Additive);try{CheckPair(All(scene),spec,false);}finally{EditorSceneManager.CloseScene(scene,true);}}
        SceneManager.SetActiveScene(prior);RoomMapAtlasBaker.Bake();
        var old=JsonUtility.FromJson<RoomMapAtlasData>(File.ReadAllText(Path.Combine(backup,AtlasPath)));var updated=JsonUtility.FromJson<RoomMapAtlasData>(File.ReadAllText(AtlasPath));Require(old.rooms.Count==70&&updated.rooms.Count==70,"Atlas room count changed");
        Require(updated.rooms.Sum(r=>r.landmarks.Count(m=>m.kind=="rest"))==265&&updated.rooms.Sum(r=>r.landmarks.Count(m=>m.kind=="recovery"))==24,"Atlas REST/RECOVERY totals mismatch");
        foreach(var spec in Pilot){var r=updated.rooms.Single(x=>x.scene==spec.Scene);Require(r.landmarks.Count(m=>m.kind=="rest")==1,"Mapped REST cap failed: "+spec.Scene);var m=r.landmarks.Single(x=>x.kind=="recovery"&&Vector2.Distance(x.position,spec.Convert)<.16f);m.kind="rest";m.label="Rest beacon";}
        Require(JsonUtility.ToJson(old)==JsonUtility.ToJson(updated),"Map geometry/other landmarks changed beyond approved role conversions; inspect differences before building");
        File.AppendAllText(ReportPath,"\nAtlas rebaked and verified 70 rooms; 265 REST (five fewer), 24 RECOVERY (five more); after normalizing exactly those five roles, all baked geometry, caches, doors and other landmarks byte-equivalent as serialized data.\n");Debug.Log("REST PILOT MAP VERIFY PASSED: 70 rooms, 265 RESTs, 24 RECOVERY; exact other atlas data unchanged.");
    }
}
#endif