#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

/// <summary>Read-only inspection of playable scene content. The report is a planning aid, not a quality or reachability verdict.</summary>
public static class RoomGameplayAudit
{
    private const string ReportPath="Docs/ROOM_GAMEPLAY_AUDIT.md";
    private static readonly HashSet<string> Refuge = new HashSet<string>(StringComparer.Ordinal){
        "Castle6","Castle8","Castle12","CastleMillAnnex","SyrupworksServiceTunnel","YeastRestOven","DropfieldWatchPost","DropfieldDispatchLanding","HarvestInspectionOffice","HarvestServiceOutlet","ArchiveQuillCourt","ArchiveErasedAnnex","HarvestFreightJunction","HarvestKitchenVestibule","HarvestPersonnelOffice","HarvestMotherKitchen","ExportYard","ExportEndingSchool","ExportEndingWatch","ExportEndingGranaries"};
    private static readonly HashSet<string> Arena = new HashSet<string>(StringComparer.Ordinal){
        "Castle3","Castle11","SyrupworksPumpHall","DropfieldRoyalDispatch","ArchiveSpecialCollections"};
    private struct Metrics{
        public float width,height,area,screens;public int runs,enemy,activeEnemy,waveSpawns,beacon,moving,doors,coins;
        public int ordinaryRoster,majorRoster,unmatched,unmatchedContact,plannedRoster,plannedMajor,plannedUnmatched,heal,nonHeal;
        public string rosterTypes,unmatchedTypes;
    }
    [MenuItem("Tools/Room Design/Audit Reachable Gameplay Rooms")]
    public static void Audit()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))
        {Debug.LogWarning("Exit Play Mode and save any current scene edits before auditing.");return;}
        var graph=SceneMapDataLoader.Load();if(graph==null){Debug.LogError("Rebuild scene map before auditing.");return;}
        var reachable=graph.GetReachableSceneNames();var paths=EditorBuildSettings.scenes.Where(x=>x.enabled).ToDictionary(x=>Path.GetFileNameWithoutExtension(x.path),x=>x.path,StringComparer.Ordinal);
        var report=new StringBuilder("# Reachable room gameplay audit\n\n");
        report.Append("Generated from enabled reachable Unity scenes, ").Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm",CultureInfo.InvariantCulture)).Append(" local time.\n\n");
        report.Append("The room-design target is 3–8 camera-screen equivalents, several meaningful traversal/combat beats and roughly 4–10 individually placed enemies for most adventure rooms. Refuge, reward, combat-arena and deliberately short traversal connector rooms are intentional exceptions. Cargo Lift is a post-sorting-hall traversal connector with its own moving carriage, not a second dense combat room. The values below are approximate diagnostics, not proof of a playable route, enemy fairness, actual encounter count, or quality. Camera area uses the authored confiner polygon and a 16:9 gameplay camera; some disconnected or unused space may be included. Exposed ledge runs count contiguous tile-top surfaces two cells or longer, including boundary surfaces; Enemy placements include active objects and targets referenced by enabled encounter zones, excluding unrelated inactive template enemies. Moving platform count includes mechanisms activated by a persistent sluice valve. Planned gauntlet spawns are separate; bounce creatures and combat helpers may still count as EnemyBase placements.\n\n");
        report.Append("| Area | Room | Kind | World W × H | Approx. screens | Top runs | Enemy placements (active) | Planned gauntlet spawns | Checkpoints | Moving platforms | Doors | Coin components | Review |\n");
        report.Append("| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | --- |\n");
        var combat=new StringBuilder("# Room combat and recovery pacing audit\n\n");
        combat.Append("Generated alongside the geometry audit from the actual reachable Unity scene actors. Ordinary roster and majors use exact BestiaryCatalog.Resolve concrete classes; unmatched EnemyBase subclasses may be hazards, helpers or genuinely undocumented enemies. Contact-damage settings identify review candidates, not proof of a hostile encounter. Gauntlets count the planned prefab roster separately. Full-healing REST anchors and non-healing RECOVERY anchors are distinguished by actual Checkpoint.RestoresHealth. No changes to scenes, save data or the existing geometry report.\n\n");
        combat.Append("| Region | Room | Kind | Screens | Ordinary | Major | Unmatched (contact) | Planned ordinary/major/unmatched | REST | RECOVERY | Ordinary / REST | Roster | Unmatched types |\n| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | --- | --- |\n");
        int rooms=0,review=0,substantial=0;var prior=SceneManager.GetActiveScene();var flagged=new List<string>();var pacing=new List<string>();
        try{
            foreach(string name in reachable){
                if(!paths.TryGetValue(name,out string path)){report.Append("| — | ").Append(name).Append(" | Missing build path | — | — | — | — | — | — | — | — | — | Verify |\n");continue;}
                Scene scene=SceneManager.GetSceneByPath(path);bool opened=!scene.IsValid()||!scene.isLoaded;
                try{
                    if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                    var m=Inspect(scene);string kind=Refuge.Contains(name)?"Refuge / reward":Arena.Contains(name)?"Arena":name=="Castle10"?"Traversal connector":"Adventure";
                    string flag=kind!="Adventure"?"Purposeful exception":m.screens<3||m.enemy<4?"Review room depth":"Geometry / enemy baseline";
                    if(kind=="Adventure"&&(m.screens<3||m.enemy<4)){review++;flagged.Add(SceneMapOverlay.GetDisplaySceneName(name));}
                    else if(kind=="Adventure")substantial++;
                    if(kind=="Adventure"&&(m.screens>14||m.enemy>14||(m.screens>8&&m.beacon==0)))pacing.Add(SceneMapOverlay.GetDisplaySceneName(name));
                    string region=name=="Castle6"||name=="CastleMillAnnex"||name=="CastleGarrisonBattlements"?"Donut Garrison":WorldRegionCatalog.RegionFor(name);
                    report.AppendFormat(CultureInfo.InvariantCulture,"| {0} | {1} | {2} | {3:F0} × {4:F0} | {5:F1} | {6} | {7} ({8}) | {9} | {10} | {11} | {12} | {13} | {14} |\n",region,SceneMapOverlay.GetDisplaySceneName(name),kind,m.width,m.height,m.screens,m.runs,m.enemy,m.activeEnemy,m.waveSpawns,m.beacon,m.moving,m.doors,m.coins,flag);rooms++;
                    string ratio=m.heal>0?((float)m.ordinaryRoster/m.heal).ToString("F1",CultureInfo.InvariantCulture):"-";
                    combat.AppendFormat(CultureInfo.InvariantCulture,"| {0} | {1} | {2} | {3:F1} | {4} | {5} | {6} ({7}) | {8}/{9}/{10} | {11} | {12} | {13} | {14} | {15} |\n",region,SceneMapOverlay.GetDisplaySceneName(name),kind,m.screens,m.ordinaryRoster,m.majorRoster,m.unmatched,m.unmatchedContact,m.plannedRoster,m.plannedMajor,m.plannedUnmatched,m.heal,m.nonHeal,ratio,m.rosterTypes,m.unmatchedTypes);
                }finally{if(opened&&scene.IsValid()&&scene.isLoaded)EditorSceneManager.CloseScene(scene,true);}
            }
        }finally{if(prior.IsValid()&&prior.isLoaded)SceneManager.SetActiveScene(prior);}
        report.Append("\n").Append(rooms).Append(" rooms measured; ").Append(substantial).Append(" adventure rooms meet the approximate size/enemy baseline, ").Append(review).Append(" flagged for review.\n");
        report.Append("\n**Review first:** ").Append(flagged.Count==0?"None by these metrics":string.Join(", ",flagged)).Append(".\n");
        report.Append("\n**Large-room pacing check:** ").Append(pacing.Count==0?"None flagged.":string.Join(", ",pacing)).Append(". Verify long routes, checkpoint spacing and true enemy-on difficulty rather than assuming more enemies are better.\n");
        report.Append("\nRecommended next step: review flagged rooms in gameplay, add differentiated routes and properly spaced combat rather than increasing count alone. Keep safe narrative stops small when that improves pacing. Only actual-input playtesting establishes traversability.\n");
        Directory.CreateDirectory(Path.GetDirectoryName(ReportPath));File.WriteAllText(ReportPath,report.ToString(),new UTF8Encoding(false));
        combat.Append("\nCompare representative rooms using actual uninterrupted enemy-on runs and human feedback before changing REST anchors or encounter density. Keep all respawn anchors; a recovery-only change is a separate balance decision.\n");
        File.WriteAllText("Docs/ROOM_COMBAT_PACING_AUDIT.md",combat.ToString(),new UTF8Encoding(false));
        Debug.Log($"ROOM GAMEPLAY AUDIT COMPLETE: {rooms} reachable rooms; {substantial} adventure baselines; {review} review candidates. Report: {ReportPath}");
    }
    private static Metrics Inspect(Scene scene){
        var roots=scene.GetRootGameObjects();T[] All<T>() where T:Component=>roots.SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
        var m=new Metrics();
        var terrainLayers=roots.SingleOrDefault(x=>x.name=="Ground")?.GetComponentsInChildren<Tilemap>(true);
        var terrain=terrainLayers?.FirstOrDefault(t=>t.GetComponent<TilemapCollider2D>()!=null)??terrainLayers?.FirstOrDefault();
        var confiner=roots.SingleOrDefault(x=>x.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
        var camera=All<Camera>().FirstOrDefault(c=>c.CompareTag("MainCamera")&&c.orthographic)??All<Camera>().FirstOrDefault(c=>c.orthographic);
        if(confiner!=null&&confiner.pathCount>0){
            var points=confiner.GetPath(0).Select(p=>(Vector2)confiner.transform.TransformPoint(p)).ToArray();
            if(points.Length>2){m.width=points.Max(p=>p.x)-points.Min(p=>p.x);m.height=points.Max(p=>p.y)-points.Min(p=>p.y);
                float sum=0;for(int i=0;i<points.Length;i++){var a=points[i];var b=points[(i+1)%points.Length];sum+=a.x*b.y-b.x*a.y;}m.area=Mathf.Abs(sum)*.5f;}
        }
        if(terrain!=null){
            var bounds=terrain.cellBounds;Vector3 min=new Vector3(float.PositiveInfinity,float.PositiveInfinity,0),max=new Vector3(float.NegativeInfinity,float.NegativeInfinity,0);
            for(int y=bounds.yMin;y<bounds.yMax;y++){
                int run=0;
                for(int x=bounds.xMin;x<bounds.xMax;x++){
                    var c=new Vector3Int(x,y,0);bool tile=terrain.HasTile(c);
                    if(tile){
                        var p=terrain.CellToWorld(c);var q=terrain.CellToWorld(c+new Vector3Int(1,1,0));min=Vector3.Min(min,p);max=Vector3.Max(max,q);
                    }
                    if(tile&&!terrain.HasTile(c+Vector3Int.up)){run++;}else{if(run>=2)m.runs++;run=0;}
                }
                if(run>=2)m.runs++;
            }
            if(m.area<=0&&!float.IsInfinity(min.x)){m.width=max.x-min.x;m.height=max.y-min.y;m.area=m.width*m.height;}
        }
        m.runs+=All<BoxCollider2D>().Count(c=>c.gameObject.activeInHierarchy&&!c.isTrigger&&c.name.StartsWith("Hub deck | ",StringComparison.Ordinal));
        float height=camera!=null?camera.orthographicSize*2:11; // 16:9 target viewport
        if(height>0)m.screens=m.area/(height*height*(16f/9f));
        var activeEnemies=All<EnemyBase>().Where(e=>e.gameObject.activeInHierarchy).ToArray();
        var placed=new HashSet<EnemyBase>(activeEnemies);
        foreach(var zone in All<EncounterActivationZone>().Where(z=>z.gameObject.activeInHierarchy)){
            var targets=new SerializedObject(zone).FindProperty("encounterTargets");if(targets==null)continue;
            for(int i=0;i<targets.arraySize;i++){
                var target=targets.GetArrayElementAtIndex(i).objectReferenceValue as GameObject;
                if(target!=null)foreach(var e in target.GetComponentsInChildren<EnemyBase>(true))placed.Add(e);
            }
        }
        m.enemy=placed.Count;m.activeEnemy=activeEnemies.Length;
        var typed=placed.Where(e=>e!=null).Select(e=>new{enemy=e,species=BestiaryCatalog.Resolve(e)}).ToArray();
        m.ordinaryRoster=typed.Count(t=>t.species!=null&&!t.species.UniqueEncounter);m.majorRoster=typed.Count(t=>t.species!=null&&t.species.UniqueEncounter);
        m.unmatched=typed.Count(t=>t.species==null);m.unmatchedContact=typed.Count(t=>t.species==null&&t.enemy.contactDamage>0);
        m.rosterTypes=string.Join(", ",typed.Where(t=>t.species!=null).GroupBy(t=>t.species.Name).OrderBy(t=>t.Key).Select(t=>$"{t.Key}: {t.Count()}"));
        m.unmatchedTypes=string.Join(", ",typed.Where(t=>t.species==null).GroupBy(t=>t.enemy.GetType()==typeof(EnemyBase)&&t.enemy.name=="SpikeBall"&&t.enemy.GetComponentInParent<Thrower>(true)!=null?"Thrower child SpikeBall (projectile)":t.enemy.GetType().Name).OrderBy(t=>t.Key).Select(t=>$"{t.Key}: {t.Count()}"));
        foreach(var gauntlet in All<EnemyGauntletRoom>().Where(g=>g.gameObject.activeInHierarchy)){
            var waves=new SerializedObject(gauntlet).FindProperty("waves");if(waves==null)continue;
            for(int w=0;w<waves.arraySize;w++){
                var spawns=waves.GetArrayElementAtIndex(w).FindPropertyRelative("enemies");if(spawns==null)continue;
                for(int i=0;i<spawns.arraySize;i++){
                    var spawn=spawns.GetArrayElementAtIndex(i);var prefab=spawn.FindPropertyRelative("enemyPrefab");
                    var count=spawn.FindPropertyRelative("count");if(prefab?.objectReferenceValue!=null&&count!=null)
                    {
                        int n=Mathf.Max(0,count.intValue);m.waveSpawns+=n;var go=prefab.objectReferenceValue as GameObject;var enemy=go!=null?go.GetComponentInChildren<EnemyBase>(true):null;var species=BestiaryCatalog.Resolve(enemy);
                        if(species==null)m.plannedUnmatched+=n;else if(species.UniqueEncounter)m.plannedMajor+=n;else m.plannedRoster+=n;
                    }
                }
            }
        }
        var anchors=All<Checkpoint>().Where(x=>x.gameObject.activeInHierarchy).ToArray();m.beacon=anchors.Length;m.heal=anchors.Count(x=>x.RestoresHealth);m.nonHeal=m.beacon-m.heal;
                var moving=new HashSet<MovingPlatform2D>(All<MovingPlatform2D>().Where(x=>x.gameObject.activeInHierarchy));
        foreach(var valve in All<SyrupworksSluiceControl>().Where(x=>x.gameObject.activeInHierarchy)){
            var powered=new SerializedObject(valve).FindProperty("raisedDecks")?.objectReferenceValue as GameObject;
            if(powered!=null)foreach(var platform in powered.GetComponentsInChildren<MovingPlatform2D>(true))moving.Add(platform);
        }
        foreach(var balance in All<SyrupEqualizationChamber>().Where(x=>x.gameObject.activeInHierarchy))
            foreach(var lowDeck in new[]{balance.westLowDeck,balance.eastLowDeck})if(lowDeck!=null)moving.Add(lowDeck);
        m.moving=moving.Count+All<CircularMovingPlatform2D>().Count(x=>x.gameObject.activeInHierarchy);
        m.doors=All<RoomTransition>().Count(x=>x.gameObject.activeInHierarchy);
        // Count by component identity (older demo coins and authored unique caches both use CoinPickup).
        m.coins=All<CoinPickup>().Length;
        return m;
    }
}
#endif
