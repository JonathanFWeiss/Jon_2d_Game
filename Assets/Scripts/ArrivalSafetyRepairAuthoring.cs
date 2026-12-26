#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

/// <summary>Apply individually reviewed, explicitly positioned room repairs.
/// No automatic relocation from the audit. Keep the old demo and existing IDs,
/// health, economy, encounters, gates, geometry and all unrelated markers.</summary>
public static class ArrivalSafetyRepairAuthoring
{
    [Serializable] sealed class Plan{public Move[] moves;}
    [Serializable] sealed class Move{public string scene,kind,name,why;public Vector3 from,to;public float leash=-1;}
    const string PlanPath="Docs/ArrivalSafetyRepairPlan.json",MigrationPath="Assets/Resources/CheckpointAnchorMigrations.json";
    static T[] All<T>(Scene scene)where T:Component=>scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static void Record(Component x){EditorUtility.SetDirty(x);if(PrefabUtility.IsPartOfPrefabInstance(x))PrefabUtility.RecordPrefabInstancePropertyModifications(x);}
    [MenuItem("Tools/Opening Chapter/Apply Reviewed Arrival Safety Repairs")]
    static void Run(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty)return;
        if(!File.Exists(PlanPath)){Debug.LogError("Missing specifically reviewed arrival repair plan.");return;}
        var plan=JsonUtility.FromJson<Plan>(File.ReadAllText(PlanPath));if(plan?.moves==null||plan.moves.Length==0||plan.moves.Any(m=>m==null||string.IsNullOrWhiteSpace(m.scene)||string.IsNullOrWhiteSpace(m.name)||string.IsNullOrWhiteSpace(m.why)||!(m.kind=="enemy"||m.kind=="entry"||m.kind=="rest"))){Debug.LogError("Invalid reviewed arrival repair plan.");return;}
        var names=SceneMapDataLoader.Load().GetReachableSceneNames();if(plan.moves.Any(m=>!names.Contains(m.scene))||plan.moves.GroupBy(m=>m.scene+"|"+m.kind+"|"+m.name).Any(g=>g.Count()!=1)){Debug.LogError("Arrival repair plan has a noncampaign or duplicate target.");return;}
        var prior=SceneManager.GetActiveScene().path;string backup=Path.Combine("Backups","ArrivalSafetyRepairs-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);File.Copy(PlanPath,Path.Combine(backup,"ArrivalSafetyRepairPlan.json"),false);
        var migrations=File.Exists(MigrationPath)?JsonUtility.FromJson<CheckpointAnchorMigrationTable.Data>(File.ReadAllText(MigrationPath)):new CheckpointAnchorMigrationTable.Data();if(File.Exists(MigrationPath))File.Copy(MigrationPath,Path.Combine(backup,"CheckpointAnchorMigrations.json"),false);
        if(migrations?.entries==null)throw new InvalidOperationException("Invalid existing migration table.");var completed=new List<CheckpointAnchorMigrationTable.Entry>(migrations.entries);int count=0;
        try{foreach(var g in plan.moves.GroupBy(m=>m.scene)){
            string path="Assets/Scenes/"+g.Key+".unity";File.Copy(path,Path.Combine(backup,g.Key+".unity"),false);var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);Physics2D.SyncTransforms();var enclosure=All<RoomBoundaryEnclosure>(scene).Single();int mask=LayerMask.GetMask("Ground");
            var doors=All<RoomTransition>(scene).ToDictionary(d=>d,d=>(EditorJsonUtility.ToJson(d),d.transform.position));var grounds=All<Tilemap>(scene).Where(t=>t.GetComponent<TilemapCollider2D>()!=null).ToDictionary(t=>t,t=>EditorJsonUtility.ToJson(t));
            var markers=All<RoomEntryPoint>(scene).Cast<Component>().Concat(All<Checkpoint>(scene)).ToDictionary(m=>m,m=>EditorJsonUtility.ToJson(m));var markerPositions=All<RoomEntryPoint>(scene).Cast<Component>().Concat(All<Checkpoint>(scene)).ToDictionary(m=>m,m=>(m.transform.position,m is Checkpoint c&&c.FixedRespawnAnchor!=null?c.FixedRespawnAnchor.position:m.transform.position));
            var enemies=All<EnemyBase>(scene);var foeState=enemies.ToDictionary(e=>e,e=>(EditorJsonUtility.ToJson(e),e.transform.position,e.hp,e.coinDropCount,e.GetType()));var zones=All<EncounterActivationZone>(scene).ToDictionary(z=>z,z=>(EditorJsonUtility.ToJson(z),z.transform.position));
            var changedFoes=new HashSet<EnemyBase>();var changedMarkers=new HashSet<Component>();var newRows=new List<CheckpointAnchorMigrationTable.Entry>();
            foreach(var m in g){if(!enclosure.ContainsPlayablePosition(m.to,1f)||Vector3.Distance(m.from,m.to)>.1f&&!Floor(mask,m.to,m.kind=="enemy"?2.1f:2.25f))throw new InvalidOperationException("Target needs real solid support within enclosure: "+g.Key+"/"+m.name+" "+m.to);
                if(m.kind=="enemy"){
                    var e=enemies.SingleOrDefault(x=>x.name==m.name&&BestiaryCatalog.Resolve(x)!=null&&!BestiaryCatalog.Resolve(x).UniqueEncounter);if(e==null||Vector3.Distance(e.transform.position,m.from)>.075f)throw new InvalidOperationException("Enemy location changed "+m.name);
                    e.transform.position=m.to;Record(e.transform);if(m.leash>=0){if(e is GroundCrow)throw new InvalidOperationException("GroundCrow movement bypasses the inherited leash: use separate physical placement until scoped clamp is implemented.");else if(e is GroundPersuerEnemy pursuer){pursuer.pursuitLeash=m.leash;Record(pursuer);}else if(e is RocketPack flying){flying.patrolRadius=m.leash;Record(flying);}else throw new InvalidOperationException("Unsupported optional enemy leash "+m.name);}changedFoes.Add(e);
                }else if(m.kind=="entry"){
                    var e=All<RoomEntryPoint>(scene).SingleOrDefault(x=>x.entryId==m.name);if(e==null||Vector3.Distance(e.transform.position,m.from)>.075f)throw new InvalidOperationException("Entry location changed "+m.name);e.transform.position=m.to;Record(e.transform);changedMarkers.Add(e);
                }else{
                    var c=All<Checkpoint>(scene).SingleOrDefault(x=>x.name==m.name&&x.FixedRespawnAnchor!=null);if(c==null||Vector3.Distance(c.FixedRespawnAnchor.position,m.from)>.075f)throw new InvalidOperationException("Checkpoint location changed "+m.name);
                    var oldAnchor=c.FixedRespawnAnchor.position;var delta=m.to-oldAnchor;c.transform.position+=delta;Record(c.transform);if(Vector3.Distance(c.FixedRespawnAnchor.position,m.to)>.025f){c.FixedRespawnAnchor.position=m.to;Record(c.FixedRespawnAnchor);}if(Vector3.Distance(c.FixedRespawnAnchor.position,m.to)>.025f)throw new InvalidOperationException("Checkpoint anchor did not follow "+m.name);
                    if(Vector3.Distance(m.from,m.to)>.06f){var oldRows=completed.Concat(newRows).Where(r=>r.scene==g.Key&&r.marker==m.name).ToArray();if(oldRows.Length>0)throw new InvalidOperationException("Existing migration needs explicit final remap before moving the same marker twice: "+m.name);newRows.Add(new CheckpointAnchorMigrationTable.Entry{scene=g.Key,marker=m.name,from=oldAnchor,to=m.to});}changedMarkers.Add(c);
                }
                Debug.Log($"REVIEWED ARRIVAL REPAIR: {g.Key} {m.kind} {m.name} {m.from} -> {m.to}; {m.why}");count++;
            }
            Physics2D.SyncTransforms();
            if(doors.Any(p=>EditorJsonUtility.ToJson(p.Key)!=p.Value.Item1||p.Key.transform.position!=p.Value.Item2)||grounds.Any(p=>EditorJsonUtility.ToJson(p.Key)!=p.Value)||markers.Any(p=>EditorJsonUtility.ToJson(p.Key)!=p.Value)||markerPositions.Any(p=>!changedMarkers.Contains(p.Key)&&(p.Key.transform.position!=p.Value.Item1||(p.Key is Checkpoint c&&c.FixedRespawnAnchor!=null&&c.FixedRespawnAnchor.position!=p.Value.Item2)))||zones.Any(p=>EditorJsonUtility.ToJson(p.Key)!=p.Value.Item1||p.Key.transform.position!=p.Value.Item2)||foeState.Any(p=>p.Key.hp!=p.Value.Item3||p.Key.coinDropCount!=p.Value.Item4||p.Key.GetType()!=p.Value.Item5||!changedFoes.Contains(p.Key)&&(EditorJsonUtility.ToJson(p.Key)!=p.Value.Item1||p.Key.transform.position!=p.Value.Item2))||All<EnemyBase>(scene).Length!=enemies.Length)throw new InvalidOperationException("Unrelated door/terrain/marker/foe/activation data changed in "+g.Key);
            var all=completed.Concat(newRows).ToArray();if(all.Any(r=>all.Count(q=>q.scene==r.scene&&Vector3.Distance(q.from,r.from)<.12f)!=1||all.Any(q=>q.scene==r.scene&&Vector3.Distance(q.from,r.to)<.06f)))throw new InvalidOperationException("Overlapping or chained legacy anchor mapping.");
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot save "+path);completed.AddRange(newRows);
            if(newRows.Count>0)File.WriteAllText(MigrationPath,JsonUtility.ToJson(new CheckpointAnchorMigrationTable.Data{entries=completed.ToArray()},true));
            Debug.Log($"ARRIVAL REPAIR SCENE SAVED: {g.Key}; {g.Count()} explicit changes, {newRows.Count} exact legacy mappings, original doors/ground/encounters/rewards retained.");
        }AssetDatabase.Refresh();Debug.Log($"REVIEWED ARRIVAL SAFETY REPAIR AUTHORED: {count} changes. {backup}. Run the actual selected enemy-on retests before declaring safe.");}
        catch(Exception ex){Debug.LogError("REVIEWED ARRIVAL SAFETY REPAIR FAILED: "+ex+"; backups "+backup);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    static bool Floor(int mask,Vector3 p,float distance)=>Physics2D.RaycastAll((Vector2)p+Vector2.up*.06f,Vector2.down,distance,mask).Any(h=>h.collider!=null&&!h.collider.isTrigger&&h.normal.y>.55f&&h.collider.GetComponentInParent<MovingPlatform2D>()==null);
}
#endif
