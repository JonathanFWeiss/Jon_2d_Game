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
    const string EqualizationRoom="SyrupworksEqualizationHall",EqualizationEntry="SyrupDecanterBasinFilled";
    [MenuItem("Tools/Adventure QA/Author Syrupworks Equalization Hall")]
    static void AuthorEqualizationHall()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string decanting="SyrupworksDecantingGallery",railhead="SyrupworksRailhead",artPath="Assets/Art/SyrupEqualizationBackdrop.png";
        string P(string n)=>"Assets/Scenes/"+n+".unity";
        var imp=AssetImporter.GetAtPath(artPath) as TextureImporter;if(imp==null)return;
        imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.spritePixelsPerUnit=100;imp.maxTextureSize=2048;imp.filterMode=FilterMode.Point;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.mipmapEnabled=false;imp.SaveAndReimport();
        var vista=AssetDatabase.LoadAssetAtPath<Sprite>(artPath);
        var lantern=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/SyrupworksSiltLantern.png").OfType<Sprite>().SingleOrDefault(x=>x.name=="SiltLantern");
        var winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");
        var beacon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
        var door=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        var rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        var coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        var warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");
        var thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");
        var crow=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Crow.prefab");
        var beetle=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Beetle 1.prefab");
        var flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");
        var waterPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Swimmable Water.prefab");
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(vista==null||lantern==null||winch==null||beacon==null||door==null||rest==null||coin==null||warrior==null||thrower==null||crow==null||beetle==null||flyer==null||waterPrefab==null||font==null||outline==null){Debug.LogError("Equalization art, actor or control missing.");return;}
        void Fit(PolygonCollider2D b,params Vector2[] points){Undo.RecordObject(b,"Equalization camera");b.pathCount=1;b.SetPath(0,points.Select(p=>(Vector2)b.transform.InverseTransformPoint(p)).ToArray());}
        Tilemap Ground(Scene s)=>s.GetRootGameObjects().Single(x=>x.name=="Ground").GetComponentInChildren<Tilemap>();
        PolygonCollider2D Bounds(Scene s)=>s.GetRootGameObjects().Single(x=>x.name=="CameraBounds").GetComponent<PolygonCollider2D>();
        // Check both prospective extensions before saving any destination changes.
        var scene=EditorSceneManager.OpenScene(P(decanting),OpenSceneMode.Single);var root=scene.GetRootGameObjects().Single(x=>x.name=="Syrupworks - Decanting Gallery");var g=Ground(scene);
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(x=>x.sceneToLoad==EqualizationRoom))
        {
            if(g.GetTile(new Vector3Int(40,26,0))==null||g.GetTile(new Vector3Int(42,28,0))==null||
               Enumerable.Range(43,14).Any(x=>g.HasTile(new Vector3Int(x,26,0))))
            {Debug.LogError("Decanting outer shelf differs from plan; do not overwrite.");return;}
        }
        scene=EditorSceneManager.OpenScene(P(railhead),OpenSceneMode.Single);root=scene.GetRootGameObjects().Single(x=>x.name=="Syrupworks - North Railhead");g=Ground(scene);
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(x=>x.sceneToLoad==EqualizationRoom))
        {
            if(g.GetTile(new Vector3Int(14,0,0))==null||g.GetTile(new Vector3Int(16,3,0))==null||
               Enumerable.Range(17,14).Any(x=>g.HasTile(new Vector3Int(x,0,0))))
            {Debug.LogError("North Railhead east wall differs from plan; do not overwrite.");return;}
        }
        string path=P(EqualizationRoom);if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset(P("Castle8"),path))return;
        scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();
        if(!roots.Any(x=>x.name=="Syrupworks - Equalization Hall"))
        {
            g=Ground(scene);var b=Bounds(scene);var f=g.GetTile(new Vector3Int(-64,0,0));var w=g.GetTile(new Vector3Int(-87,3,0));var tile=g.GetSprite(new Vector3Int(-64,0,0));
            if(f==null||w==null||tile==null)throw new InvalidOperationException("Equalization template terrain missing.");
            Undo.DestroyObjectImmediate(roots.Single(x=>x.name=="Sky Archive"));RebuildFlatChapterTerrain(g,b,f,w,42);root=NewObject("Syrupworks - Equalization Hall",null,Vector3.zero);
            foreach(var o in roots.Where(x=>x!=null&&(x.name=="WaterHazard"||x.name=="Swimmable Water"||x.name=="Revolving Platform"||x.name=="SpikeTile")))o.SetActive(false);
            for(int x=-87;x<=42;x++)g.SetTile(new Vector3Int(x,12,0),null);
            RailLedge(g,f,-87,42,48);for(int y=12;y<=48;y++){g.SetTile(new Vector3Int(-87,y,0),w);g.SetTile(new Vector3Int(42,y,0),w);}
            // The two same-width tanks have identical physical boundaries. No invisible floor or gate.
            foreach(var tank in new[]{(-66,-39),(-8,19)})
            {
                for(int x=tank.Item1;x<=tank.Item2;x++)g.SetTile(new Vector3Int(x,0,0),null);
                RailLedge(g,f,tank.Item1,tank.Item2,-5);
                for(int y=-5;y<=13;y++){g.SetTile(new Vector3Int(tank.Item1-1,y,0),w);g.SetTile(new Vector3Int(tank.Item2+1,y,0),w);}
            }
            // Bank stairways and upper dry catwalk. Broad central lanes remain swimmable.
            foreach(var l in new[]{(-76,-74,2),(-84,-80,7),(-82,-78,10),(-79,-75,12),(-70,-68,13),(-65,-60,16),(-56,-50,18),(-46,-40,16),(-35,-29,15),(-24,-17,15),(-13,-10,13)})RailLedge(g,f,l.Item1,l.Item2,l.Item3);
            // Alternating catch shelves in each tank: never a softlock when one side drains.
            // Clear the high-water cross-lanes: the four inward y=12 shelves
            // previously pinched a full-height swimmer against y=10 ledges.
            foreach(var l in new[]{(-66,-62,-2),(-61,-57,0),(-66,-62,2),(-61,-57,4),(-66,-62,6),(-61,-57,8),(-66,-62,10),(-44,-39,-2),(-47,-43,0),(-43,-39,2),(-47,-44,4),(-43,-39,6),(-47,-44,8),(-43,-39,10),(-8,-4,-2),(-3,1,0),(-8,-4,2),(-3,1,4),(-8,-4,6),(-3,1,8),(-8,-4,10),(15,19,-2),(11,14,0),(15,19,2),(11,14,4),(15,19,6),(11,14,8),(15,19,10),(-38,-36,13),(20,23,13)})RailLedge(g,f,l.Item1,l.Item2,l.Item3);
            // Dry middle manifold and independent eastern recovery lift/upper gantry.
            foreach(var l in new[]{(-36,-32,2),(-30,-25,4),(-23,-18,6),(-16,-11,8),(-23,-18,10),(-30,-25,12),(21,23,2),(29,34,4),(35,40,6),(29,34,8),(21,23,22),(29,34,24),(36,40,26),(30,34,28),(36,41,30),(30,34,34),(23,28,36),(16,21,38),(8,13,40),(0,5,42),(-8,-3,40),(-16,-11,38),(-24,-19,36),(-32,-27,34)})RailLedge(g,f,l.Item1,l.Item2,l.Item3);
            RefreshSyrupCollision(g);Fit(b,new Vector2(-87,-6),new Vector2(43,-6),new Vector2(43,49),new Vector2(-87,49));
            CreateDropfieldVista(root.transform,vista,new Vector3(-22,21.5f,0),130,55,false);
            var panorama=root.transform.Find("Original dropfield vista").GetComponent<SpriteRenderer>();panorama.color=new Color(.74f,.78f,.80f);
            var balance=NewObject("Shared equalization manifold",root.transform,Vector3.zero);
            var chamber=Undo.AddComponent<SyrupEqualizationChamber>(balance);
            var source=waterPrefab.GetComponent<SpriteRenderer>();
            (GameObject water,Transform rim) Pool(string name,float center,float surface)
            {
                var water=NewObject(name+" physical swimming volume",balance.transform,new Vector3(center,(-4+surface)*.5f,0));water.transform.localScale=new Vector3(28,surface+4,1);
                var wr=Undo.AddComponent<SpriteRenderer>(water);wr.sprite=source.sprite;wr.sharedMaterial=source.sharedMaterial;wr.color=new Color(.62f,.42f,.19f,.25f);wr.sortingLayerName=source.sortingLayerName;wr.sortingOrder=source.sortingOrder;
                var box=Undo.AddComponent<BoxCollider2D>(water);box.isTrigger=true;box.size=Vector2.one;EnableDeepSwimming(Undo.AddComponent<SwimmableWater>(water));
                var rim=NewObject(name+" actual waterline",balance.transform,new Vector3(center,surface,0));var rr=Undo.AddComponent<SpriteRenderer>(rim);rr.sprite=wr.sprite;rr.sharedMaterial=wr.sharedMaterial;rr.sortingLayerName=wr.sortingLayerName;rr.sortingOrder=wr.sortingOrder+1;rr.color=new Color(.96f,.74f,.29f,.85f);rim.transform.localScale=new Vector3(28/rr.sprite.bounds.size.x,.13f/rr.sprite.bounds.size.y,1);
                return(water,rim.transform);
            }
            var west=Pool("West settling tank",-52,14);var east=Pool("East receiving tank",6,2);
            chamber.westWater=west.water;chamber.westRim=west.rim;chamber.eastWater=east.water;chamber.eastRim=east.rim;
            chamber.statusLabel=CreateLabel(root.transform,"Shared water level gauge",new Vector3(-20,22.4f,0),"WEST 18 / EAST 6",font,outline,3.3f,17).GetComponent<TextMeshPro>();
            var valve=CreateHarvestControl(root.transform,winch,font,outline,new Vector3(-20.5f,17.35f,0),"Equalization balance valve","BALANCE MANIFOLD",SyrupEqualizationChamber.TransferItem,MillhandPullSwitch.AbilityItemName);
            valve.lockedText="Millhand required to turn the balance manifold.";valve.readyText="E / north: send syrup from west to east.";valve.doneText="Transfer authorized; watch both waterlines.";valve.interactionRadius=2.8f;
            var latch=CreateHarvestControl(root.transform,winch,font,outline,new Vector3(37.2f,32.35f,0),"Equalization rail return wheel","NORTH RAILHEAD RETURN",SyrupEqualizationChamber.PassageItem,SyrupEqualizationChamber.StableItem);
            latch.secondaryRequiredItem=SyrupEqualizationChamber.TransferItem;latch.lockedText="Balance both tanks before opening this return.";latch.readyText="E / north: release the old return hatch.";latch.doneText="North Railhead passage open both ways.";latch.interactionRadius=2.7f;
            AddFreightDoor(root.transform,door,new Vector3(-83.8f,3.55f,0),new Vector3(-79.2f,2.8f,0),decanting,EqualizationRoom+"to"+decanting,decanting+"to"+EqualizationRoom,false);
            AddFreightDoor(root.transform,door,new Vector3(40.0f,33.55f,0),new Vector3(38.6f,32.8f,0),railhead,EqualizationRoom+"to"+railhead,railhead+"to"+EqualizationRoom,false);
            SetRegionDoorRequirement(root,railhead,SyrupEqualizationChamber.PassageItem);
            NewLiftWorksMover(root.transform,tile,g.gameObject.layer,"Equalization west inspection hoist",new Vector2(-71.6f,2.5f),new Vector2(-71.6f,13.5f),2.3f);
            var westMover=root.GetComponentsInChildren<MovingPlatform2D>().Single(x=>x.name=="Equalization west inspection hoist");westMover.GetComponent<BoxCollider2D>().size=new Vector2(2.4f,1);westMover.GetComponent<SpriteRenderer>().size=new Vector2(2.4f,1);
            NewLiftWorksMover(root.transform,tile,g.gameObject.layer,"Equalization east recovery cage",new Vector2(26.3f,2.5f),new Vector2(26.3f,22.5f),2.8f);
            var mover=root.GetComponentsInChildren<MovingPlatform2D>().Single(x=>x.name=="Equalization east recovery cage");mover.GetComponent<BoxCollider2D>().size=new Vector2(2.4f,1);mover.GetComponent<SpriteRenderer>().size=new Vector2(2.4f,1);
            foreach(var r in new[]{(-79f,2.35f,"Arrival rest"),(-69.5f,15.35f,"West rim rest"),(-49.6f,-2.65f,"West tank rest"),(-23.2f,17.35f,"Manifold rest"),(-11.5f,15.35f,"East rim rest"),(8.6f,-2.65f,"East tank rest"),(22.7f,4.35f,"Cage approach rest"),(31f,26.35f,"High gallery rest"),(32.5f,30.35f,"Rail return rest")})AddHarvestBeacon(root.transform,rest,new Vector3(r.Item1,r.Item2,0),r.Item3,true,beacon,font,outline);
            CreateLabel(root.transform,"Equalization title",new Vector3(-78.8f,7.2f,0),"<color=#F6D68E><b>EQUALIZATION HALL</b></color>\n<size=76%>The two tanks share one supply.</size>",font,outline,3.4f,14);
            CreateLabel(root.transform,"West pool sign",new Vector3(-63,22.4f,0),"<color=#D4E7DE>WEST SETTLING TANK</color>\n<size=76%>Dive for the sunk reserve.</size>",font,outline,3.0f,12);
            CreateLabel(root.transform,"West inspection hoist sign",new Vector3(-71.9f,9.0f,0),"<color=#F6D68E>INSPECTION HOIST</color>\n<size=76%>Ride to the west tank rim.</size>",font,outline,2.9f,11);
            CreateLabel(root.transform,"East pool sign",new Vector3(5,17.5f,0),"<color=#D4E7DE>EAST RECEIVING TANK</color>\n<size=76%>The new waterline restores the high swim path.</size>",font,outline,3.0f,12);
            CreateLabel(root.transform,"Recovery cage sign",new Vector3(31,7.0f,0),"<color=#F6D68E>RECOVERY CAGE</color>\n<size=76%>Independent east lift.</size>",font,outline,3.0f,10);
            // Original existing enemy roster, localized to different routes and depths.
            CreateRailEncounter(root.transform,warrior,"West bank sentry",new Vector3(-74.4f,4.25f,0),new Vector3(-74.4f,4.4f,0),new Vector2(7,5),1,1.3f);
            CreateRailEncounter(root.transform,thrower,"West catwalk thrower",new Vector3(-62,18.25f,0),new Vector3(-62,18.4f,0),new Vector2(7,5),1,1.2f);
            CreateSiltLantern(root.transform,lantern,coin,"West equalization lantern",new Vector3(-54.7f,-2.2f,0),new Vector3(-54.7f,-2.2f,0),new Vector2(8,6));
            CreateSiltLantern(root.transform,lantern,coin,"West settling lantern",new Vector3(-48.6f,.2f,0),new Vector3(-48.6f,.2f,0),new Vector2(8,6));
            CreateRailEncounter(root.transform,beetle,"Manifold floor crawlers",new Vector3(-31,2.25f,0),new Vector3(-31,2.4f,0),new Vector2(8,5),2,1.3f);
            CreateRailEncounter(root.transform,crow,"Manifold lookout pair",new Vector3(-28,17.8f,0),new Vector3(-28,17.4f,0),new Vector2(9,6),2,1.45f);
            CreateSiltLantern(root.transform,lantern,coin,"East equalization lantern",new Vector3(6,-.5f,0),new Vector3(6,-.5f,0),new Vector2(9,7));
            CreateRailEncounter(root.transform,flyer,"East receiving scout",new Vector3(6,13,0),new Vector3(6,12.4f,0),new Vector2(10,6),1,1.7f);
            CreateRailEncounter(root.transform,thrower,"Cage skirt guard",new Vector3(31,6.25f,0),new Vector3(31,6.4f,0),new Vector2(8,5),1,1.3f);
            CreateRailEncounter(root.transform,warrior,"East gantry patrol",new Vector3(31,26.25f,0),new Vector3(31,26.4f,0),new Vector2(8,5),1,1.3f);
            CreateRailEncounter(root.transform,flyer,"High balancing scouts",new Vector3(0,45.0f,0),new Vector3(0,43.8f,0),new Vector2(10,7),2,1.65f);
            ArchiveCache(root.transform,coin,"West sunken reserve","equalization-west-low",new Vector3(-52,-2.26f,0),35);
            ArchiveCache(root.transform,coin,"Old balance reserve","equalization-manifold",new Vector3(-18.3f,17.74f,0),30);
            ArchiveCache(root.transform,coin,"East sunken reserve","equalization-east-low",new Vector3(6,-2.26f,0),35);
            ArchiveCache(root.transform,coin,"High balancing reserve","equalization-high",new Vector3(2,44.74f,0),55);
            ArchiveCache(root.transform,coin,"Rail return reserve","equalization-return",new Vector3(39,32.74f,0),45);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        // Scoped upper shelf extension: old Decanting geometry at x<42 never changes.
        scene=EditorSceneManager.OpenScene(P(decanting),OpenSceneMode.Single);root=scene.GetRootGameObjects().Single(x=>x.name=="Syrupworks - Decanting Gallery");
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(x=>x.sceneToLoad==EqualizationRoom))
        {
            g=Ground(scene);var f=g.GetTile(new Vector3Int(40,26,0));var w=g.GetTile(new Vector3Int(42,28,0));Undo.RegisterCompleteObjectUndo(g,"Extend Decanting loft");
            for(int y=27;y<=39;y++)g.SetTile(new Vector3Int(42,y,0),null);
            RailLedge(g,f,42,56,26);RailLedge(g,f,42,56,39);for(int y=27;y<=39;y++)g.SetTile(new Vector3Int(56,y,0),w);
            RefreshSyrupCollision(g);Fit(Bounds(scene),new Vector2(-87,-9),new Vector2(43,-9),new Vector2(43,26),new Vector2(57,26),new Vector2(57,40),new Vector2(-87,40));
            CreateArchiveVista(root.transform,vista,new Vector3(49.5f,31.5f,0),15,24,false);
            AddFreightDoor(root.transform,door,new Vector3(53.3f,29.55f,0),new Vector3(49.6f,28.8f,0),EqualizationRoom,decanting+"to"+EqualizationRoom,EqualizationRoom+"to"+decanting,false);SetRegionDoorRequirement(root,EqualizationRoom,EqualizationEntry);
            CreateLabel(root.transform,"Equalization branch sign",new Vector3(53.3f,34,0),"<color=#D4E7DE>EQUALIZATION HALL</color>\n<size=76%>Refill the outer basin first.</size>",font,outline,2.8f,10);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        // Extend only the far Railhead wall, leaving the old pressure door, terrain and route unchanged.
        scene=EditorSceneManager.OpenScene(P(railhead),OpenSceneMode.Single);root=scene.GetRootGameObjects().Single(x=>x.name=="Syrupworks - North Railhead");
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(x=>x.sceneToLoad==EqualizationRoom))
        {
            g=Ground(scene);var f=g.GetTile(new Vector3Int(14,0,0));var w=g.GetTile(new Vector3Int(16,3,0));Undo.RegisterCompleteObjectUndo(g,"Extend Railhead pedestrian alcove");
            for(int y=1;y<=18;y++)g.SetTile(new Vector3Int(16,y,0),null);
            RailLedge(g,f,16,30,0);RailLedge(g,f,16,30,18);for(int y=1;y<=18;y++)g.SetTile(new Vector3Int(30,y,0),w);
            RefreshSyrupCollision(g);Fit(Bounds(scene),new Vector2(-87,-5),new Vector2(31,-5),new Vector2(31,19),new Vector2(-87,19));
            CreateArchiveVista(root.transform,vista,new Vector3(23.5f,7,0),15,26,false);
            AddFreightDoor(root.transform,door,new Vector3(26.6f,3.55f,0),new Vector3(23.4f,2.8f,0),EqualizationRoom,railhead+"to"+EqualizationRoom,EqualizationRoom+"to"+railhead,false);SetRegionDoorRequirement(root,EqualizationRoom,SyrupEqualizationChamber.PassageItem);
            CreateLabel(root.transform,"Equalization short return sign",new Vector3(26.5f,7.0f,0),"<color=#D4E7DE>EQUALIZATION RETURN</color>\n<size=76%>Open from the balanced tanks.</size>",font,outline,2.8f,11);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int idx=build.FindIndex(x=>x.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx]=new EditorBuildSettingsScene(path,true);EditorBuildSettings.scenes=build.ToArray();
        EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        Debug.Log("EQUALIZATION HALL AUTHORED: two conserved physical reservoirs, dry catwalk, separate lift, layered encounters, earned railhead return.");
    }
}
#endif
