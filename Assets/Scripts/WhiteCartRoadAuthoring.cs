#if UNITY_EDITOR
using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static partial class CastleOpeningAuthoring
{
    const string WhiteCartRoom="GarrisonWhiteCartRoad",WhiteCartOpen="WhiteCartRoadOpen",WhiteCartReturn="WhiteCartRoadReturn";
    [MenuItem("Tools/Adventure QA/Polish White Cart Lower Road Clearance")]
    static void PolishWhiteCartLowerRoad()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/GarrisonWhiteCartRoad.unity",OpenSceneMode.Single);
        var g=scene.GetRootGameObjects().Single(o=>o.name=="Ground").GetComponentsInChildren<Tilemap>(true).Single(m=>m.GetComponent<TilemapCollider2D>()!=null);
        var floor=g.GetTile(new Vector3Int(20,2,0));
        if(floor==null||Enumerable.Range(20,4).Any(x=>g.GetTile(new Vector3Int(x,2,0))!=floor||g.HasTile(new Vector3Int(x,4,0))))throw new InvalidOperationException("Observed low road pinch shelf changed.");
        Undo.RegisterCompleteObjectUndo(g,"Raise the four east deck landing tiles to clear lower road");
        for(int x=20;x<=23;x++){g.SetTile(new Vector3Int(x,2,0),null);g.SetTile(new Vector3Int(x,4,0),floor);}
        RefreshSyrupCollision(g);EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene))return;
        SyrupTerrainAuthoring.ApplyGarrison();
        Debug.Log("WHITE CART CLEARANCE POLISHED: raise four east deck dismount tiles, preserving continuous lower road and reachable deck landing.");
    }
    [MenuItem("Tools/Adventure QA/Author White Cart Road")]
    static void AuthorWhiteCartRoad()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string acre="GarrisonQuietAcre",depot="Castle9",artPath="Assets/Art/WhiteCartRoadBackdrop.png";
        string P(string n)=>"Assets/Scenes/"+n+".unity";
        var imp=AssetImporter.GetAtPath(artPath) as TextureImporter;if(imp==null)throw new InvalidOperationException("White Cart Road original panorama missing.");
        imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.spritePixelsPerUnit=100;imp.maxTextureSize=2048;imp.filterMode=FilterMode.Point;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.mipmapEnabled=false;imp.SaveAndReimport();
        var vista=AssetDatabase.LoadAssetAtPath<Sprite>(artPath);
        var coveredCart=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/CleanPlateCart.png");
        var winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");
        var beacon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
        var door=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        var rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        var coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        var warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");
        var thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");
        var crow=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Crow.prefab");
        var beetle=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Beetle 1.prefab");
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(vista==null||coveredCart==null||winch==null||beacon==null||door==null||rest==null||coin==null||warrior==null||thrower==null||crow==null||beetle==null||font==null||outline==null)throw new InvalidOperationException("White Cart Road dependency missing.");
        Tilemap Ground(Scene s)=>s.GetRootGameObjects().Single(x=>x.name=="Ground").GetComponentsInChildren<Tilemap>(true).Single(x=>x.GetComponent<TilemapCollider2D>()!=null);
        // Preflight both connector alcoves. Do not alter any original collision.
        var scene=EditorSceneManager.OpenScene(P(acre),OpenSceneMode.Single);var root=scene.GetRootGameObjects().Single(x=>x.name=="Garrison - Quiet Acre");var g=Ground(scene);
        var state=root.GetComponentInChildren<CleanPlateScene>(true);if(state==null||state.ring==null)throw new InvalidOperationException("Author the original Collector first.");
        if(Enumerable.Range(-65,7).Any(x=>!g.HasTile(new Vector3Int(x,0,0))||Enumerable.Range(1,3).Any(y=>g.HasTile(new Vector3Int(x,y,0)))))throw new InvalidOperationException("Quiet Acre ring shelf changed.");
        scene=EditorSceneManager.OpenScene(P(depot),OpenSceneMode.Single);root=scene.GetRootGameObjects().Single(x=>x.name=="Freight Depot");g=Ground(scene);
        if(Enumerable.Range(1,5).Any(x=>!g.HasTile(new Vector3Int(x,0,0))||g.HasTile(new Vector3Int(x,1,0))||g.HasTile(new Vector3Int(x,2,0))||g.HasTile(new Vector3Int(x,3,0))))throw new InvalidOperationException("Freight Depot lower alcove changed; no existing floor touched.");
        if(root.GetComponentsInChildren<RoomTransition>(true).Any(d=>d.sceneToLoad!=WhiteCartRoom&&Vector2.Distance(d.transform.position,new Vector2(3.4f,3.55f))<7f))throw new InvalidOperationException("Proposed Depot door overlaps a prior route.");

        string path=P(WhiteCartRoom);if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset(P("Castle8"),path))throw new InvalidOperationException("Could not create new road scene.");
        scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();
        if(!roots.Any(o=>o.name=="Garrison - White Cart Road"))
        {
            g=Ground(scene);var bounds=roots.Single(x=>x.name=="CameraBounds").GetComponent<PolygonCollider2D>();
            var f=g.GetTile(new Vector3Int(-64,0,0));var wall=g.GetTile(new Vector3Int(-87,3,0));var sprite=g.GetSprite(new Vector3Int(-64,0,0));if(f==null||wall==null||sprite==null)throw new InvalidOperationException("New scene base source changed.");
            Undo.DestroyObjectImmediate(roots.Single(x=>x.name=="Sky Archive"));RebuildFlatChapterTerrain(g,bounds,f,wall,48);root=NewObject("Garrison - White Cart Road",null,Vector3.zero);
            foreach(var o in roots.Where(x=>x!=null&&(x.name=="WaterHazard"||x.name=="Swimmable Water"||x.name=="Revolving Platform"||x.name=="SpikeTile")))o.SetActive(false);
            // The road is a quiet, enclosed industrial passage. Do not import a new soundtrack.
            foreach(var a in roots.Where(x=>x!=null&&x.name=="Main Camera").SelectMany(x=>x.GetComponents<AudioSource>())){a.clip=null;a.playOnAwake=false;}
            for(int x=-87;x<=48;x++)g.SetTile(new Vector3Int(x,12,0),null);
            RailLedge(g,f,-87,48,46);for(int y=12;y<=46;y++){g.SetTile(new Vector3Int(-87,y,0),wall);g.SetTile(new Vector3Int(48,y,0),wall);}
            // Long lower cart road interrupted by two shallow, recoverable freight trenches.
            foreach(var pit in new[]{(-70,-61),(-8,2)})
            {
                for(int x=pit.Item1;x<=pit.Item2;x++)g.SetTile(new Vector3Int(x,0,0),null);
                RailLedge(g,f,pit.Item1,pit.Item2,-3);RailLedge(g,f,pit.Item1,pit.Item1+2,-1);RailLedge(g,f,pit.Item2-2,pit.Item2,-1);
            }
            // Clear shafts at x=-50 and x=18. Stepped side routes do not intersect
            // the moving deck volume, including player headroom at endpoints.
            foreach(var l in new[]{(-76,-72,3),(-67,-63,5),(-60,-55,7),(-57,-54,11),(-57,-54,15),(-57,-53,19),(-48,-44,19),(-42,-38,21),(-36,-32,23),(-30,-26,25),(0,5,23),(8,13,21),(14,16,19),(20,25,19),(27,31,17),(33,37,15),(39,44,13),(-42,-36,4),(-33,-28,6),(-24,-18,8),(-14,-10,10),(-9,-5,13),(0,5,15),(8,14,17),(20,23,4),(25,29,4),(32,36,6),(39,44,9),(-47,-43,14),(-37,-32,13),(-28,-23,15),(-20,-15,17),(-11,-6,19),(27,32,24),(34,39,26),(40,44,28),(33,37,31),(25,29,33),(17,21,35),(9,13,37),(1,5,39),(-7,-3,37),(-15,-11,35),(-23,-19,33),(-31,-27,31),(-38,-34,29)})RailLedge(g,f,l.Item1,l.Item2,l.Item3);
            RefreshSyrupCollision(g);Undo.RecordObject(bounds,"Fit White Cart Road camera");bounds.pathCount=1;bounds.SetPath(0,new[]{new Vector2(-87,-5),new Vector2(49,-5),new Vector2(49,47),new Vector2(-87,47)}.Select(p=>(Vector2)bounds.transform.InverseTransformPoint(p)).ToArray());
            CreateDropfieldVista(root.transform,vista,new Vector3(-19,21,0),136,52,false);root.transform.Find("Original dropfield vista").GetComponent<SpriteRenderer>().color=new Color(.77f,.75f,.69f);
            AddFreightDoor(root.transform,door,new Vector3(-83.8f,3.55f,0),new Vector3(-79.2f,2.8f,0),acre,WhiteCartRoom+"to"+acre,acre+"to"+WhiteCartRoom,false);
            AddFreightDoor(root.transform,door,new Vector3(44f,3.55f,0),new Vector3(40.1f,2.8f,0),depot,WhiteCartRoom+"to"+depot,depot+"to"+WhiteCartRoom,false);SetRegionDoorRequirement(root,depot,WhiteCartReturn);
            var latch=CreateHarvestControl(root.transform,winch,font,outline,new Vector3(38f,2.35f,0),"White Cart Road depot release","DEPOT INSPECTION HATCH",WhiteCartReturn,FreightPermitTerminal.PermitItemName);
            latch.secondaryRequiredItem=MillhandPullSwitch.AbilityItemName;latch.lockedText="The existing Freight Depot permit and Millhand are required.";latch.readyText="E / north: release the inspection hatch.";latch.doneText="Freight Depot pedestrian return open both ways.";
            var westLow=new Vector2(-49.8f,2.5f);var westHigh=new Vector2(-49.8f,19.5f);var eastLow=new Vector2(18.3f,2.5f);var eastHigh=new Vector2(18.3f,19.5f);
            NewLiftWorksMover(root.transform,sprite,g.gameObject.layer,"White Cart west counterweight deck",westLow,westHigh,2.8f);
            NewLiftWorksMover(root.transform,sprite,g.gameObject.layer,"White Cart east counterweight deck",eastHigh,eastLow,2.8f);
            var west=root.GetComponentsInChildren<MovingPlatform2D>().Single(x=>x.name=="White Cart west counterweight deck");var east=root.GetComponentsInChildren<MovingPlatform2D>().Single(x=>x.name=="White Cart east counterweight deck");
            var drive=Undo.AddComponent<CounterweightDeckDrive>(NewObject("Shared counterweight governor",root.transform,Vector3.zero));drive.westDeck=west;drive.eastDeck=east;drive.westLow=westLow;drive.westHigh=westHigh;drive.eastLow=eastLow;drive.eastHigh=eastHigh;west.pairedDrive=east.pairedDrive=drive;
            foreach(var deck in new[]{west,east}){deck.GetComponent<BoxCollider2D>().size=new Vector2(2.4f,1);var sr=deck.GetComponent<SpriteRenderer>();sr.size=new Vector2(2.4f,1);var prop=NewObject("Covered cart load",deck.transform,deck.transform.position+new Vector3(0,.9f,0));var pr=Undo.AddComponent<SpriteRenderer>(prop);pr.sprite=coveredCart;pr.sortingLayerID=sr.sortingLayerID;pr.sortingOrder=sr.sortingOrder-1;prop.transform.localScale=Vector3.one*(1.2f/coveredCart.bounds.size.y);}
            NewLiftWorksMover(root.transform,sprite,g.gameObject.layer,"White Cart upper inspection ferry",new Vector2(-23,25.5f),new Vector2(-2,25.5f),3.7f);
            var ferry=root.GetComponentsInChildren<MovingPlatform2D>().Single(x=>x.name=="White Cart upper inspection ferry");ferry.GetComponent<BoxCollider2D>().size=new Vector2(3.4f,1);ferry.GetComponent<SpriteRenderer>().size=new Vector2(3.4f,1);
            CreateLabel(root.transform,"White Cart Road title",new Vector3(-79,7.2f,0),"<color=#F3C77A><b>WHITE CART ROAD</b></color>\n<size=76%>The old inspection line beneath the field.</size>",font,outline,3.4f,14);
            CreateLabel(root.transform,"West paired deck sign",new Vector3(-53,7.2f,0),"<color=#F3C77A>COUNTERWEIGHT WEST</color>\n<size=76%>One cart rises as the other descends.</size>",font,outline,3.0f,12);
            CreateLabel(root.transform,"East paired deck sign",new Vector3(21,9.4f,0),"<color=#F3C77A>COUNTERWEIGHT EAST</color>\n<size=76%>The lower road remains open.</size>",font,outline,3.0f,12);
            foreach(var r in new[]{(-79f,2.35f,"Arrival rest"),(-71.6f,2.35f,"First trench recovery"),(-53.5f,2.35f,"West deck rest"),(-46f,21.35f,"Upper inspection rest"),(-10.6f,2.35f,"Second trench recovery"),(13.5f,2.35f,"East deck rest"),(23f,21.35f,"Eastern gallery rest"),(36.5f,2.35f,"Return rest")})AddHarvestBeacon(root.transform,rest,new Vector3(r.Item1,r.Item2,0),r.Item3,true,beacon,font,outline);
            CreateRailEncounter(root.transform,beetle,"West cart trench crawlers",new Vector3(-65,-.75f,0),new Vector3(-65,-.6f,0),new Vector2(8,5),2,1.35f);
            CreateRailEncounter(root.transform,warrior,"West road sentry",new Vector3(-58,2.25f,0),new Vector3(-58,2.4f,0),new Vector2(8,5),1,1.3f);
            CreateRailEncounter(root.transform,thrower,"West inspection guard",new Vector3(-55,17.25f,0),new Vector3(-55,17.4f,0),new Vector2(8,5),1,1.25f);
            CreateRailEncounter(root.transform,crow,"Upper inspection scavengers",new Vector3(-35,25.8f,0),new Vector3(-35,25.4f,0),new Vector2(10,7),2,1.6f);
            CreateRailEncounter(root.transform,warrior,"Central road inspector",new Vector3(-23,2.25f,0),new Vector3(-23,2.4f,0),new Vector2(9,5),1,1.4f);
            CreateRailEncounter(root.transform,thrower,"Middle overlook",new Vector3(-19,19.25f,0),new Vector3(-19,19.4f,0),new Vector2(8,5),1,1.3f);
            CreateRailEncounter(root.transform,beetle,"East cart trench crawlers",new Vector3(-3,-.75f,0),new Vector3(-3,-.6f,0),new Vector2(8,5),2,1.3f);
            CreateRailEncounter(root.transform,warrior,"East road sentry",new Vector3(8,2.25f,0),new Vector3(8,2.4f,0),new Vector2(8,5),1,1.3f);
            CreateRailEncounter(root.transform,thrower,"East loading guard",new Vector3(28,19.25f,0),new Vector3(28,19.4f,0),new Vector2(8,5),1,1.25f);
            CreateRailEncounter(root.transform,crow,"Old weight-room scavenger",new Vector3(11,40f,0),new Vector3(11,39.4f,0),new Vector2(10,7),1,1.5f);
            CreateRailEncounter(root.transform,warrior,"Depot hatch guard",new Vector3(30,2.25f,0),new Vector3(30,2.4f,0),new Vector2(8,5),1,1.3f);
            ArchiveCache(root.transform,coin,"Western axle reserve","white-cart-west",new Vector3(-65,-.26f,0),30);
            ArchiveCache(root.transform,coin,"Inspection platform reserve","white-cart-upper",new Vector3(-28.5f,27.74f,0),40);
            ArchiveCache(root.transform,coin,"Eastern axle reserve","white-cart-east",new Vector3(-2,-.26f,0),30);
            ArchiveCache(root.transform,coin,"Old weights reserve","white-cart-high",new Vector3(3,41.74f,0),60);
            ArchiveCache(root.transform,coin,"Sealed hatch reserve","white-cart-return",new Vector3(40,2.74f,0),40);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        // The ring is a separate genuine control; the saved active door is
        // concealed by the same route-visibility system as the Archive seam.
        scene=EditorSceneManager.OpenScene(P(acre),OpenSceneMode.Single);root=scene.GetRootGameObjects().Single(x=>x.name=="Garrison - Quiet Acre");state=root.GetComponentInChildren<CleanPlateScene>(true);
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(x=>x.sceneToLoad==WhiteCartRoom))
        {
            var reach=NewObject("Physical ring interaction",state.ring.transform,new Vector3(-65.1f,2.74f,0));
            var pull=Undo.AddComponent<HarvestMachineControl>(reach);pull.grantedItem=WhiteCartOpen;pull.requiredItem=MillhandPullSwitch.AbilityItemName;pull.requiredJournalClue="clean-plate-under-road";pull.interactionRadius=1.2f;pull.controlName="BRASS PULL RING";pull.readyText="E / north: lift the road hatch.";pull.doneText="The white cart road is open.";pull.lockedText="Speak to the Collector and earn Millhand.";pull.statusLabel=state.ring.GetComponentInChildren<TextMeshPro>(true);
            AddFreightDoor(root.transform,door,new Vector3(-61.3f,3.0f,0),new Vector3(-64.0f,2.8f,0),WhiteCartRoom,acre+"to"+WhiteCartRoom,WhiteCartRoom+"to"+acre,false);SetRegionDoorRequirement(root,WhiteCartRoom,WhiteCartOpen);
            var roadDoor=root.GetComponentsInChildren<RoomTransition>(true).Single(x=>x.sceneToLoad==WhiteCartRoom);Undo.RecordObject(roadDoor.transform,"Fit lower concealed doorway beneath palisade");roadDoor.transform.localScale=new Vector3(3.2f,4.0f,1);PrefabUtility.RecordPrefabInstancePropertyModifications(roadDoor.transform);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        scene=EditorSceneManager.OpenScene(P(depot),OpenSceneMode.Single);root=scene.GetRootGameObjects().Single(x=>x.name=="Freight Depot");
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(x=>x.sceneToLoad==WhiteCartRoom))
        {
            AddFreightDoor(root.transform,door,new Vector3(3.4f,3.55f,0),new Vector3(5.7f,2.8f,0),WhiteCartRoom,depot+"to"+WhiteCartRoom,WhiteCartRoom+"to"+depot,false);SetRegionDoorRequirement(root,WhiteCartRoom,WhiteCartReturn);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int idx=build.FindIndex(x=>x.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx]=new EditorBuildSettingsScene(path,true);EditorBuildSettings.scenes=build.ToArray();EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        Debug.Log("WHITE CART ROAD AUTHORED: original large cart route, paired counterweight decks, optional gallery, hidden entry and earned reciprocal Freight Depot hatch.");
    }
}
#endif
