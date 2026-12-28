#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CampaignCheckpointPruningAuthoring
{
    const string PlanPath="Docs/CampaignCheckpointPruningPlan.json",DataPath="Assets/Resources/CampaignCheckpointPruningMigrations.json",AtlasPath="Assets/Resources/RoomFootprints.json";
    [Serializable] sealed class Plan { public int version,removed;public Room[] rooms;public CampaignCheckpointPruningMigration.Entry[] entries; }
    [Serializable] sealed class Room {public string scene,path,keep,keepName,reason;public Vector3 target;public CampaignCheckpointAudit.Marker[] before;public string[] remove;}
    static void Require(bool ok,string why)=>CampaignCheckpointAudit.Require(ok,why);
    static Plan Load()
    {
        var p=JsonUtility.FromJson<Plan>(File.ReadAllText(PlanPath));
        Require(p!=null&&p.version==1&&p.rooms.Length==70&&p.removed==221&&p.entries.Length==221&&p.rooms.Sum(r=>r.remove.Length)==221&&p.rooms.Count(r=>r.remove.Length>0)==45&&p.rooms.Count(r=>!string.IsNullOrEmpty(r.keep))==68,"Invalid reviewed pruning plan");
        Require(p.rooms.Select(r=>r.path).OrderBy(x=>x).SequenceEqual(CampaignCheckpointAudit.ScenePaths().OrderBy(x=>x)),"Campaign room set changed");
        foreach(var r in p.rooms)Require(r.before.Length==r.remove.Length+(string.IsNullOrEmpty(r.keep)?0:1)&&r.remove.Distinct().Count()==r.remove.Length&&r.before.Select(m=>m.id).OrderBy(x=>x).SequenceEqual(r.remove.Concat(string.IsNullOrEmpty(r.keep)?Array.Empty<string>():new[]{r.keep}).OrderBy(x=>x)),"Unexpected checkpoint identities: "+r.scene);
        foreach(var e in p.entries)
        {
            Require(e!=null&&!string.IsNullOrWhiteSpace(e.scene)&&!string.IsNullOrWhiteSpace(e.marker)&&Vector3.Distance(e.from,e.to)>.06f,"Invalid retired point");
            Require(!p.entries.Any(other=>CampaignCheckpointPruningMigration.Matches(other,e.scene,e.to)),"Retained target overlaps a retired marker: "+e.scene+" / "+e.marker);
        }
        return p;
    }
    static string Id(Checkpoint c)=>CampaignCheckpointAudit.Id(c);
    static string Hash(string f){using var sha=SHA256.Create();using var s=File.OpenRead(f);return BitConverter.ToString(sha.ComputeHash(s));}
    static void Backup(string f,string folder)
    {
        Require(File.Exists(f),"Missing backup source "+f);var dst=Path.Combine(folder,f);Directory.CreateDirectory(Path.GetDirectoryName(dst));File.Copy(f,dst,false);Require(Hash(f)==Hash(dst),"Backup checksum mismatch "+f);
    }
    static Dictionary<string,Checkpoint> Check(Scene s,Room r,bool pruned)
    {
        var all=CampaignCheckpointAudit.All(s);
        var a=all.Where(CampaignCheckpointAudit.Enabled).ToDictionary(Id);
        var expected=pruned?(string.IsNullOrEmpty(r.keep)?Array.Empty<string>():new[]{r.keep}):r.before.Select(m=>m.id).ToArray();
        Require(a.Keys.OrderBy(x=>x).SequenceEqual(expected.OrderBy(x=>x)),"Active checkpoint set differs: "+r.scene);
        foreach(var m in r.before)
        {
            var c=all.SingleOrDefault(x=>Id(x)==m.id);Require(c!=null,"Reviewed marker no longer exists "+r.scene+" / "+m.name);
            var live=CampaignCheckpointAudit.Inspect(c);
            Require(live.name==m.name&&live.components==m.components&&live.fixedAnchor==m.fixedAnchor&&live.rest==m.rest&&live.visible==m.visible&&live.trigger==m.trigger&&Mathf.Abs(live.minimumDistance-m.minimumDistance)<.0001f&&Vector3.Distance(live.anchor,m.anchor)<.002f&&Vector3.Distance(live.root,m.root)<.002f&&Vector3.Distance(live.triggerCenter,m.triggerCenter)<.002f&&Vector3.Distance(live.triggerSize,m.triggerSize)<.002f,"Marker serialized properties changed "+r.scene+" / "+m.name);
            if(pruned&&r.remove.Contains(m.id))Require(!c.gameObject.activeSelf&&!c.gameObject.activeInHierarchy,"Old point not fully inactive "+r.scene+" / "+m.name);
        }
        return a;
    }
    static string Fingerprint(Scene s,HashSet<GameObject> markers)
    {
        var b=new StringBuilder();
        foreach(var c in s.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Component>(true)).Where(x=>x!=null&&(x is Collider2D||x is RoomTransition||x is EnemyBase||x is RoomEntryPoint)))
        {
            if(markers.Any(g=>c.transform==g.transform||c.transform.IsChildOf(g.transform)))continue;
            b.Append(GlobalObjectId.GetGlobalObjectIdSlow(c)).Append('|').Append(c.gameObject.activeInHierarchy).Append('|').Append(c.transform.position.ToString("F7")).Append('|').Append(c.transform.lossyScale.ToString("F7")).Append('|').Append(EditorJsonUtility.ToJson(c)).AppendLine();
        }
        return b.ToString();
    }
    [MenuItem("Tools/Room Design/Apply Approved Campaign Checkpoint Pruning")]
    public static void Apply()
    {
        CampaignCheckpointAudit.Clean();Require(!File.Exists(DataPath),"Pruning migration already exists; use verification instead");var p=Load();string original=SceneManager.GetActiveScene().path;
        var prior=SceneManager.GetActiveScene();if(p.rooms.Any(r=>r.path==original&&r.remove.Length>0))prior=EditorSceneManager.OpenScene("Assets/Scenes/CastleMillAnnex.unity",OpenSceneMode.Single);
        var report=new StringBuilder("# Campaign checkpoint pruning - December 26\\n\\nJoe approved one save point of any kind per room, no extra recovery anchors, difficulty retained.\\n");
        string backup="Backups/CampaignCheckpointPruning-"+DateTime.Now.ToString("yyyyMMdd-HHmmss");
        var changed=p.rooms.Where(r=>r.remove.Length>0).ToArray();var saved=new List<Room>();
        try
        {
            foreach(var r in p.rooms)
            {
                var s=prior.path==r.path?prior:EditorSceneManager.OpenScene(r.path,OpenSceneMode.Additive);
                try{Check(s,r,false);}finally{if(s!=prior)EditorSceneManager.CloseScene(s,true);}
            }
            Directory.CreateDirectory(backup);foreach(var path in changed.Select(r=>r.path).Concat(new[]{AtlasPath,"Docs/ROOM_MAP_FOOTPRINTS.md",PlanPath,"Docs/CampaignCheckpointAudit.json","Assets/Resources/CheckpointAnchorMigrations.json"}))Backup(path,backup);
            report.AppendLine("SHA-256 verified original scene/map backup: "+backup);
            report.AppendLine("\\n| Room | Retained | Former points removed from play |\\n| --- | --- | ---: |");
            foreach(var r in changed)
            {
                var s=EditorSceneManager.OpenScene(r.path,OpenSceneMode.Additive);
                try
                {
                    var a=Check(s,r,false);var markerRoots=a.Values.Select(c=>c.gameObject).ToHashSet();var fingerprint=Fingerprint(s,markerRoots);
                    int count=s.GetRootGameObjects().Sum(g=>g.GetComponentsInChildren<Transform>(true).Length);
                    foreach(var id in r.remove)
                    {
                        var c=a[id];Require(c.GetComponents<Component>().All(x=>x is Transform||x is SpriteRenderer||x is Collider2D||x is Checkpoint),"Unexpected other gameplay on checkpoint root "+c.name);
                        Require(c.GetComponentsInChildren<Checkpoint>(true).Length==1,"Nested checkpoint root "+c.name);
                        c.gameObject.SetActive(false);
                        if(PrefabUtility.IsPartOfPrefabInstance(c.gameObject))PrefabUtility.RecordPrefabInstancePropertyModifications(c.gameObject);
                    }
                    Check(s,r,true);Require(Fingerprint(s,markerRoots)==fingerprint&&s.GetRootGameObjects().Sum(g=>g.GetComponentsInChildren<Transform>(true).Length)==count,"Non-marker physics/door/enemy content or object count changed: "+r.scene);
                    EditorSceneManager.MarkSceneDirty(s);Require(EditorSceneManager.SaveScene(s),"Save failed "+r.scene);saved.Add(r);
                }
                finally{EditorSceneManager.CloseScene(s,true);}
                var reopen=EditorSceneManager.OpenScene(r.path,OpenSceneMode.Additive);try{Check(reopen,r,true);}finally{EditorSceneManager.CloseScene(reopen,true);}
                report.AppendLine("| "+r.scene+" | "+r.keepName+" "+r.target+" | "+r.remove.Length+" |");
            }
            var data=new CampaignCheckpointPruningMigration.Data{entries=p.entries};File.WriteAllText(DataPath,JsonUtility.ToJson(data,true),new UTF8Encoding(false));AssetDatabase.ImportAsset(DataPath,ImportAssetOptions.ForceSynchronousImport);CampaignCheckpointPruningMigration.Invalidate();
            foreach(var e in p.entries)
            {
                Require(CampaignCheckpointPruningMigration.TryResolve(e.scene,e.from,out var v)&&Vector3.Distance(v,e.to)<.01f&&CampaignCheckpointPruningMigration.Resolve(e.scene,e.to)==e.to&&CampaignCheckpointPruningMigration.Resolve("UnrelatedRoom",e.from)==e.from,"Retired-point compatibility check failed: "+e.scene+" / "+e.marker);
            }
            report.AppendLine("\\nApplied "+saved.Count+" of 45 changed scenes, each independently reopened. 221 surplus beacons inactive (not deleted), 68 retained in 70 rooms. Existing collision, enemies, doorways, geometry and object identities preserved. Legacy migration asset contains exact fixed anchors and bounded former variable-trigger coordinates. No user saves accessed. Map and live tests pending.");
            Debug.Log("CAMPAIGN CHECKPOINT PRUNING APPLIED: 221 inactive, 68 retained; "+saved.Count+" scenes verified. Backup "+backup);
            SessionState.SetString("BreakfastWar.CampaignPruningBackup",backup);
        }
        catch(Exception e)
        {
            report.AppendLine("\\nFAILED after "+saved.Count+" saves: "+e+". Original scenes are backed up.");
            if(saved.Count>0){foreach(var r in saved)File.Copy(Path.Combine(backup,r.path),r.path,true);if(File.Exists(DataPath)){File.Move(DataPath,Path.Combine(backup,"FailedPruningMigrations.json"));if(File.Exists(DataPath+".meta"))File.Move(DataPath+".meta",Path.Combine(backup,"FailedPruningMigrations.json.meta"));}CampaignCheckpointPruningMigration.Invalidate();AssetDatabase.Refresh();report.AppendLine("Previously saved scenes restored from their verified backups.");}
            throw;
        }
        finally
        {
            if(prior.IsValid()&&prior.isLoaded)SceneManager.SetActiveScene(prior);
            if(SceneManager.GetActiveScene().path!=original)EditorSceneManager.OpenScene(original,OpenSceneMode.Single);
            File.WriteAllText("Docs/CAMPAIGN_CHECKPOINT_PRUNING_IMPLEMENTATION.md",report.ToString().Replace("\\n","\n"),new UTF8Encoding(false));
        }
    }
    public static bool ValidateSavedCap()
    {
        var prior=SceneManager.GetActiveScene();
        try
        {
            CampaignCheckpointAudit.Clean();var p=Load();var migration=CampaignCheckpointPruningMigration.Read();
            Require(migration?.entries?.Length==p.removed,"Missing retired checkpoint migration data");
            var atlas=JsonUtility.FromJson<RoomMapAtlasData>(File.ReadAllText(AtlasPath));
            Require(atlas.rooms.Count==70,"Missing updated 70-room atlas");int n=0;
            foreach(var r in p.rooms)
            {
                var s=prior.path==r.path?prior:EditorSceneManager.OpenScene(r.path,OpenSceneMode.Additive);
                try{var active=Check(s,r,true);n+=active.Count;var marks=atlas.rooms.Single(x=>x.scene==r.scene).landmarks.Where(m=>m.kind=="rest"||m.kind=="recovery").ToArray();Require(marks.Length==active.Count,"Stale checkpoint atlas "+r.scene);}
                finally{if(s!=prior)EditorSceneManager.CloseScene(s,true);}
            }
            Require(n==68,"Checkpoint total drifted");
            Debug.Log("CAMPAIGN CHECKPOINT BUILD GUARD PASSED: 70 rooms, at most one active point each, migration and matching atlas.");return true;
        }
        catch(Exception e){Debug.LogError("CAMPAIGN CHECKPOINT BUILD GUARD FAILED: "+e);return false;}
        finally{if(prior.IsValid()&&prior.isLoaded)SceneManager.SetActiveScene(prior);}
    }

    [MenuItem("Tools/Room Design/Verify Campaign Checkpoint Cap and Rebuild Map")]
    public static void Verify()
    {
        CampaignCheckpointAudit.Clean();var p=Load();var prior=SceneManager.GetActiveScene();int n=0,rest=0,rec=0;
        foreach(var r in p.rooms)
        {
            var s=prior.path==r.path?prior:EditorSceneManager.OpenScene(r.path,OpenSceneMode.Additive);
            try{var a=Check(s,r,true);n+=a.Count;rest+=a.Values.Count(c=>c.RestoresHealth);rec+=a.Values.Count(c=>!c.RestoresHealth);}
            finally{if(s!=prior)EditorSceneManager.CloseScene(s,true);}
        }
        Require(n==68&&rest==65&&rec==3,"Unexpected active checkpoint totals "+n+"/"+rest+"/"+rec);
        SceneManager.SetActiveScene(prior);
        var backup=SessionState.GetString("BreakfastWar.CampaignPruningBackup","");Require(!string.IsNullOrEmpty(backup)&&File.Exists(Path.Combine(backup,AtlasPath)),"Known pre-pruning atlas backup required");
        RoomMapAtlasBaker.Bake();
        var old=JsonUtility.FromJson<RoomMapAtlasData>(File.ReadAllText(Path.Combine(backup,AtlasPath)));var updated=JsonUtility.FromJson<RoomMapAtlasData>(File.ReadAllText(AtlasPath));
        Require(old.rooms.Count==70&&updated.rooms.Count==70,"Atlas room set changed");
        foreach(var r in updated.rooms)
        {
            var before=old.rooms.Single(x=>x.scene==r.scene);var plan=p.rooms.Single(x=>x.scene==r.scene);
            var markers=r.landmarks.Where(x=>x.kind=="rest"||x.kind=="recovery").ToArray();
            Require(markers.Length==(string.IsNullOrEmpty(plan.keep)?0:1),"Mapped checkpoint cap mismatch "+r.scene);
            if(markers.Length==1){var m=plan.before.Single(x=>x.id==plan.keep);Require(Vector2.Distance(markers[0].position,m.anchor)<.01f&&markers[0].kind==(m.rest?"rest":"recovery"),"Wrong retained landmark "+r.scene);}
            // Removing a landmark must not change non-checkpoint geometry,
            // doors, moving platforms or other gameplay marker data.
            before.landmarks.RemoveAll(m=>m.kind=="rest"||m.kind=="recovery");r.landmarks.RemoveAll(m=>m.kind=="rest"||m.kind=="recovery");
            Require(JsonUtility.ToJson(before)==JsonUtility.ToJson(r),"Non-checkpoint map data changed: "+r.scene);
        }
        File.AppendAllText("Docs/CAMPAIGN_CHECKPOINT_PRUNING_IMPLEMENTATION.md","\nAtlas verification PASSED: all 70 rooms, 65 REST plus 3 sole RECOVERY checkpoints, 2 rooms with none, identical non-checkpoint map data. All checkpoint caps verified by actual scene components, not names.\n");
        Debug.Log("CAMPAIGN CHECKPOINT CAP VERIFIED: 70 rooms; 65 REST + 3 sole RECOVERY; 221 removed from play; exact non-checkpoint atlas data unchanged.");
    }
}
#endif
