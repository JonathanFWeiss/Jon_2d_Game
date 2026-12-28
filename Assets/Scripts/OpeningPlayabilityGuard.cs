#if UNITY_EDITOR
using System;
using System.Linq;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Prevent reintroducing the verified off-camera original pickups,
/// shared reference boss configuration or missing local rest in a QA build.
/// Read-only inspection of actual saved scenes; no player or save data.</summary>
public static class OpeningPlayabilityGuard
{
    [MenuItem("Tools/Adventure QA/Validate Opening Playability")]
    static void Menu()=>ValidateSaved();
    public static bool ValidateSaved()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return false;
        var old=SceneManager.GetActiveScene();
        try
        {
            var shared=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/StackWarrior.prefab");var captain=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/FirstStackCaptain.prefab");
            if(shared==null||captain==null||captain==shared||shared.GetComponent<BossBase>().hp!=30||captain.GetComponent<BossBase>().hp<=0||captain.GetComponent<FirstStackCaptainRules>()==null||PrefabUtility.GetPrefabAssetType(captain)!=PrefabAssetType.Variant)throw new InvalidOperationException("Original shared boss and scene-specific captain variant are not intact.");
            Inspect("CastleStart",scene=>
            {
                var conf=All<CinemachineConfiner2D>(scene).Single().BoundingShape2D;Physics2D.SyncTransforms();
                var wall=All<WallJumpPickup>(scene).Single();if(All<DoubleJumpPickup>(scene).Length!=0)throw new InvalidOperationException("Double Jump must no longer be granted in CastleStart.");var cache=All<CoinPickup>(scene).Single(c=>c.PersistentPickupId=="castlestart-former-dash-cache-01");
                foreach(var pickup in new[]{(Component)wall,cache})if(!conf.OverlapPoint(pickup.transform.position+Vector3.up))throw new InvalidOperationException("Original movement reward is outside actual camera polygon: "+pickup.name+" at "+pickup.transform.position);
                if(cache.coinValue!=8)throw new InvalidOperationException("Original converted reserve value changed.");
                var mid=All<Checkpoint>(scene).Single(c=>c.name=="Central crossing rest");var east=All<Checkpoint>(scene).Single(c=>c.name=="Eastern crossing recovery");
                var transfer=All<Checkpoint>(scene).Single(c=>c.name=="Ferry transfer recovery");
                foreach(var point in new[]{mid,east,transfer})
                {
                    if(point.FixedRespawnAnchor==null||!conf.OverlapPoint(point.FixedRespawnAnchor.position)||point.gameObject.activeSelf!=(point==east)||point.GetComponent<SpriteRenderer>()==null||!point.GetComponent<SpriteRenderer>().enabled||point.transform.Find(CheckpointBeaconVisual.BeaconChildName)==null)throw new InvalidOperationException("Original crossing anchor or approved active role drifted: "+point.name);
                    var p=point.FixedRespawnAnchor.position;var floor=Physics2D.RaycastAll((Vector2)p,Vector2.down,2.2f,LayerMask.GetMask("Ground")).FirstOrDefault(hit=>hit.collider!=null&&hit.collider.gameObject.scene==scene);
                    if(floor.collider==null||Mathf.Abs(p.y-floor.point.y-1.74f)>.15f)throw new InvalidOperationException("Crossing checkpoint no longer stands on actual original floor: "+point.name);
                }
                var landing=scene.GetRootGameObjects().Single(g=>g.name=="Central ferry transfer landing").GetComponent<BoxCollider2D>();
                var movers=All<MovingPlatform2D>(scene);var west=movers.Single(m=>m.name=="Moving Platform (2)");var eastFerry=movers.Single(m=>m.name=="Moving Platform");
                if(landing==null||landing.isTrigger||Mathf.Abs(landing.size.x-4)>.05f||movers.Length!=3||movers.Any(m=>Mathf.Abs(m.speed-2)>.05f)||transfer.RestoresHealth||west.waypoint3==null||eastFerry.waypoint1==null||west.waypoint3.position.x>=landing.bounds.min.x||eastFerry.waypoint1.position.x<=landing.bounds.max.x)throw new InvalidOperationException("Separated real ferry routes or safe transfer drifted.");
                var oldSpikes=scene.GetRootGameObjects().Where(g=>g.name=="SpikeTile (6)"||g.name=="SpikeTile (7)").ToArray();
                if(oldSpikes.Length!=2||oldSpikes.Any(g=>g.transform.position.y>=landing.bounds.min.y-1f))throw new InvalidOperationException("Original underside hazards missing or overlapping recovery.");
                var eastPatrol=All<EnemyBase>(scene).Single(e=>e.name=="PancakeWarrior (1)");var eastZone=All<EncounterActivationZone>(scene).Single(z=>z.name=="Eastern post-arena patrol approach");
                var eastTargets=new SerializedObject(eastZone).FindProperty("encounterTargets");
                if(eastPatrol.hp!=3||eastPatrol.gameObject.activeSelf||eastPatrol.transform.position.x<73.4f||!(eastPatrol is GroundPersuerEnemy eastLeashed)||Mathf.Abs(eastLeashed.pursuitLeash-1.6f)>.05f||All<RoomEntryPoint>(scene).Single(e=>e.entryId=="Castle2ToCastleStart").transform.position.x-eastPatrol.transform.position.x<5.5f||eastTargets.arraySize!=1||eastTargets.GetArrayElementAtIndex(0).objectReferenceValue!=eastPatrol.gameObject)throw new InvalidOperationException("Eastern landing patrol pacing drifted.");
                var recruit=All<GroundPersuerEnemy>(scene).Single(e=>e.name=="Recruit pancake");
                var tutorialFlyer=All<RocketPack>(scene).Single(e=>e.name.Trim()=="Jetpack Pancake");
                if(Mathf.Abs(tutorialFlyer.patrolRadius-10f)>.05f||Mathf.Abs(tutorialFlyer.transform.position.x+54f)>.1f)throw new InvalidOperationException("Original tutorial flyer must retain its local encounter airspace.");
                if(recruit.hp!=1||Mathf.Abs(recruit.pursuitLeash-1.25f)>.05f)throw new InvalidOperationException("Original visible tutorial recruit no longer protects the spike landing.");
                var patrol=All<EnemyBase>(scene).Single(e=>e.name=="PancakeWarrior");
                var patrolZone=All<EncounterActivationZone>(scene).Single(z=>z.name=="Central parapet patrol approach");
                var targets=new SerializedObject(patrolZone).FindProperty("encounterTargets");
                if(mid.RestoresHealth||!east.RestoresHealth||All<Checkpoint>(scene).Count(c=>c.RestoresHealth)!=1||patrol.hp!=3||patrol.gameObject.activeSelf||patrol.transform.position.x<7f||patrol.transform.position.x>9f||!(patrol is GroundPersuerEnemy centralLeashed)||Mathf.Abs(centralLeashed.pursuitLeash-1.3f)>.05f||targets.arraySize!=1||targets.GetArrayElementAtIndex(0).objectReferenceValue!=patrol.gameObject)throw new InvalidOperationException("Central patrol or crossing rest pacing has drifted.");
            });
            Inspect("Castle2",scene=>
            {
                var westFlyer=All<RocketPack>(scene).Single(e=>e.name.Trim()=="Jetpack Pancake");
                if(Mathf.Abs(westFlyer.patrolRadius-7f)>.05f)throw new InvalidOperationException("Crossroads flyer no longer respects the recovery apron.");
                Physics2D.SyncTransforms();
                var cp=All<Checkpoint>(scene).Single(c=>c.name=="Junction shelf beacon");
                var hazard=All<WaterHazard>(scene).Single(h=>h.name.Trim()=="LavaHazard");var bounds=hazard.GetComponent<Collider2D>().bounds;
                var p=cp.FixedRespawnAnchor.position;var floor=Physics2D.RaycastAll((Vector2)p,Vector2.down,2.3f,LayerMask.GetMask("Ground")).FirstOrDefault(hit=>hit.collider!=null&&hit.collider.gameObject.scene==scene);
                if(cp.RestoresHealth||Vector2.Distance(p,new Vector2(-49.1f,10.74f))>.1f||floor.collider==null||Mathf.Abs(p.y-floor.point.y-1.74f)>.15f||
                   bounds.min.x-p.x<.65f||Vector2.Distance(hazard.transform.position,new Vector2(-45.4406f,7.8444f))>.05f)
                    throw new InvalidOperationException("Crossroads original lava or safe western junction anchor drifted.");
                var slab=scene.GetRootGameObjects().Single(g=>g.name=="Junction lava stepping stone").GetComponent<BoxCollider2D>();
                var art=hazard.GetComponent<SpriteRenderer>().sharedMaterial;
                if(slab==null||slab.isTrigger||Mathf.Abs(slab.bounds.size.x-2f)>.05f||Mathf.Abs(slab.bounds.max.y-9f)>.05f||
                   slab.bounds.min.x<=bounds.min.x+.9f||slab.bounds.max.x>=bounds.max.x-.9f||
                   art==null||art.name!="Castle2JunctionLavaVisual"||art.shader.name!="BreakfastWar/Legacy Surface Presentation"||ShaderUtil.ShaderHasError(art.shader))
                    throw new InvalidOperationException("Original lava visual or verified physical crossing step drifted.");
            });
            Inspect("Castle3",scene=>
            {
                var gauntlet=All<EnemyGauntletRoom>(scene).Single();var so=new SerializedObject(gauntlet);
                if(so.FindProperty("completionLogKey").stringValue!="castle3-first-stack"||so.FindProperty("waves").GetArrayElementAtIndex(0).FindPropertyRelative("enemies").GetArrayElementAtIndex(0).FindPropertyRelative("enemyPrefab").objectReferenceValue!=captain||All<DashPickup>(scene).Length!=1)throw new InvalidOperationException("Actual First Stack reward/identity is stale.");
                var rest=All<Checkpoint>(scene).Single(c=>c.name=="First Stack rest before duel");Physics2D.SyncTransforms();
                if(!rest.RestoresHealth||rest.FixedRespawnAnchor==null||rest.GetComponent<Collider2D>().bounds.max.x>=gauntlet.GetComponent<Collider2D>().bounds.min.x)throw new InvalidOperationException("Missing safe rest before original arena.");
                var doors=so.FindProperty("doors");if(doors.arraySize!=2)throw new InvalidOperationException("Original gauntlet doors missing.");
                for(int i=0;i<2;i++){var gate=(GameObject)doors.GetArrayElementAtIndex(i).objectReferenceValue;var renderer=gate.GetComponent<SpriteRenderer>();var mat=renderer.sharedMaterial;
                    if(gate.GetComponent<Collider2D>()==null||mat==null||mat.shader.name!="BreakfastWar/First Stack Arena Gate"||!mat.shader.isSupported||ShaderUtil.ShaderHasError(mat.shader))throw new InvalidOperationException("Original closed arena gate visual is missing.");}
            });
            Inspect("YeastStarterVault",scene=>
            {
                var reward=All<DoubleJumpPickup>(scene).Single();var keeper=All<SourdoughKeeper>(scene).Single();
                var conf=All<CinemachineConfiner2D>(scene).Single().BoundingShape2D;
                Physics2D.SyncTransforms();
                if(reward.RequiredInventoryItem!=SourdoughKeeper.PassageItem||reward.transform.position.x<=keeper.rightLimit||
                    Vector2.Distance(reward.transform.position,LaterDoubleJumpAuthoring.RewardPosition)>.12f||
                    !conf.OverlapPoint(reward.transform.position+Vector3.up))throw new InvalidOperationException("Unique later Double Jump is not physically placed and gated after the Keeper.");
            });
                        // Joe explicitly approved exactly this five-room pacing pilot.
            // Keep each original recovery anchor and exactly one full-heal REST;
            // all preceding enemy, original reward, collider and arena checks remain mandatory.
            foreach(var pair in new[]{
                (scene:"CastleStart",keep:new Vector2(54.2f,5.74f),recover:new Vector2(3.15f,10.368f)),
                (scene:"Castle4",keep:new Vector2(-74f,2.35f),recover:new Vector2(-21.3f,16.35f)),
                (scene:"Castle9",keep:new Vector2(-74f,2.35f),recover:new Vector2(18.6f,18.35f)),
                (scene:"SyrupworksRailhead",keep:new Vector2(-74f,2.35f),recover:new Vector2(7.5f,2.35f)),
                (scene:"SyrupworksPressureLock",keep:new Vector2(-74f,2.35f),recover:new Vector2(-25.5f,20.35f))})
            {
                Inspect(pair.scene,scene=>{
                    var points=All<Checkpoint>(scene);
                    Vector2 At(Checkpoint c)=>c.FixedRespawnAnchor!=null?c.FixedRespawnAnchor.position:c.transform.position;
                    var keep=points.Single(c=>Vector2.Distance(At(c),pair.keep)<.16f);
                    var recovery=points.Single(c=>Vector2.Distance(At(c),pair.recover)<.16f);
                    if(points.Count(c=>c.RestoresHealth)!=1||!keep.RestoresHealth||recovery.RestoresHealth||
                        !keep.gameObject.activeSelf||recovery.gameObject.activeSelf||points.Count(c=>c.isActiveAndEnabled&&c.GetComponent<Collider2D>()?.enabled==true)!=1||keep.GetComponent<Collider2D>()==null||recovery.GetComponent<Collider2D>()==null||
                        keep.transform.Find(CheckpointBeaconVisual.BeaconChildName)==null||recovery.transform.Find(CheckpointBeaconVisual.BeaconChildName)==null)
                        throw new InvalidOperationException("Approved REST pacing, original checkpoint positions or visible beacons drifted: "+pair.scene);
                });
            }
            Debug.Log("APPROVED FIVE-ROOM REST PILOT GUARD PASSED: one restorative active REST; original surplus recovery anchors inactive in all five rooms.");
            Debug.Log("OPENING PLAYABILITY GUARD PASSED: unique visible movement pickups, persistent reserve, distinct captain variant, pre-duel rest, unique Dash, original solid gate visuals, sole crossing checkpoint, original safe ferry landing and original patrol.");return true;
        }
        catch(Exception e){Debug.LogError("OPENING PLAYABILITY GUARD FAILED: "+e);return false;}
        finally{if(old.IsValid()&&old.isLoaded)SceneManager.SetActiveScene(old);}
    }
    static void Inspect(string name,Action<Scene> action)
    {string path="Assets/Scenes/"+name+".unity";var scene=SceneManager.GetSceneByPath(path);bool added=!scene.IsValid()||!scene.isLoaded;try{if(added)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);action(scene);}finally{if(added&&scene.IsValid()&&scene.isLoaded)EditorSceneManager.CloseScene(scene,true);}}
    static T[] All<T>(Scene s) where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
}
#endif

