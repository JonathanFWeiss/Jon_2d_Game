#if UNITY_EDITOR
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static partial class CastleOpeningAuthoring
{
    [MenuItem("Tools/Adventure QA/Author Harvest Rail Switchyard")]
    static void AuthorRailSwitchyard()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string room="HarvestRailSwitchyard",outlet="HarvestServiceOutlet",junction="HarvestFreightJunction",artPath="Assets/Art/HarvestRailSwitchyardBackdrop.png";
        string P(string n)=>"Assets/Scenes/"+n+".unity";
        T Load<T>(string p)where T:UnityEngine.Object=>AssetDatabase.LoadAssetAtPath<T>(p);
        var imp=AssetImporter.GetAtPath(artPath) as TextureImporter;if(imp==null){Debug.LogError("Rail Switchyard backdrop missing.");return;}
        imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.spritePixelsPerUnit=100;imp.maxTextureSize=2048;imp.filterMode=FilterMode.Point;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.mipmapEnabled=false;imp.SaveAndReimport();
        void Bounds(PolygonCollider2D b,params Vector2[] points){Undo.RecordObject(b,"Fit switchyard camera");b.pathCount=1;b.SetPath(0,points.Select(p=>(Vector2)b.transform.InverseTransformPoint(p)).ToArray());}
        foreach(string n in new[]{outlet,junction})
        {
            var s=EditorSceneManager.OpenScene(P(n),OpenSceneMode.Single);var rr=s.GetRootGameObjects();var root=rr.Single(g=>g.name==(n==outlet?"Harvestworks - Service Outlet":"Harvestworks - Freight Junction"));
            if(root.GetComponentsInChildren<RoomTransition>(true).Any(t=>t.sceneToLoad==room))continue;
            var vista=Load<Sprite>(artPath);var portal=Load<GameObject>("Assets/Prefabs/RoomTransition.prefab");var font=Load<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=Load<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
            var g=rr.Single(x=>x.name=="Ground").GetComponentInChildren<Tilemap>();var b=rr.Single(x=>x.name=="CameraBounds").GetComponent<PolygonCollider2D>();
            int oldWall=n==outlet?-40:-33,newWall=oldWall+14;var floor=g.GetTile(new Vector3Int(-64,0,0));var wall=g.GetTile(new Vector3Int(oldWall,3,0));var tile=g.GetSprite(new Vector3Int(-64,0,0));
            if(vista==null||portal==null||font==null||outline==null||floor==null||wall==null||tile==null){Debug.LogError("Switchyard annex prerequisites missing "+n);return;}
            Undo.RegisterCompleteObjectUndo(g,"Extend quiet switchyard annex");for(int y=1;y<=12;y++)g.SetTile(new Vector3Int(oldWall,y,0),null);RailLedge(g,floor,oldWall,newWall,0);RailLedge(g,floor,oldWall,newWall,12);for(int y=1;y<=12;y++)g.SetTile(new Vector3Int(newWall,y,0),wall);RefreshSyrupCollision(g);
            Bounds(b,new Vector2(-87,-3),new Vector2(newWall+1,-3),new Vector2(newWall+1,13),new Vector2(-87,13));
            var ext=NewObject("Switchyard annex",root.transform,Vector3.zero);CreateDropfieldVista(ext.transform,vista,new Vector3(oldWall+7,5.8f,0),15,18,false);ext.GetComponentInChildren<SpriteRenderer>().color=new Color(.61f,.72f,.72f);
            float dx=newWall-3.6f;AddFreightDoor(root.transform,portal,new Vector3(dx,3.55f,0),new Vector3(dx-3.3f,2.8f,0),room,n+"to"+room,room+"to"+n,false);SetRegionDoorRequirement(root,room,n==outlet?HarvestMachineControl.CutoffItem:RailSwitchyardSignal.ReturnItem);
            CreateLabel(ext.transform,"Switchyard passage sign",new Vector3(dx,7.7f,0),n==outlet?"<color=#F6D68E>RAIL SWITCHYARD</color>\n<size=76%>Master cutoff required.</size>":"<color=#F6D68E>SWITCHYARD RETURN</color>\n<size=76%>Release the pedestrian arch from inside.</size>",font,outline,3.0f,11);
            EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))return;
        }
        string path=P(room);if(Load<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset(P("Castle8"),path))return;var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();
        if(!roots.Any(g=>g.name=="Harvestworks - Rail Switchyard"))
        {
            var vista=Load<Sprite>(artPath);var winch=Load<Sprite>("Assets/Art/FreightControlWinch.png");var beacon=Load<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");var portal=Load<GameObject>("Assets/Prefabs/RoomTransition.prefab");var rest=Load<GameObject>("Assets/Prefabs/Checkpoint.prefab");var coin=Load<GameObject>("Assets/Prefabs/Coin-Floating.prefab");var warrior=Load<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");var thrower=Load<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");var crow=Load<GameObject>("Assets/Prefabs/Enemies/Crow.prefab");var beetle=Load<GameObject>("Assets/Prefabs/Enemies/Beetle 1.prefab");var flyer=Load<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");var ticker=Load<Sprite>("Assets/Art/GarrisonBelfryTicker.png");var font=Load<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=Load<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
            var g=roots.Single(x=>x.name=="Ground").GetComponentInChildren<Tilemap>();var b=roots.Single(x=>x.name=="CameraBounds").GetComponent<PolygonCollider2D>();var f=g.GetTile(new Vector3Int(-64,0,0));var w=g.GetTile(new Vector3Int(-87,3,0));var tile=g.GetSprite(new Vector3Int(-64,0,0));
            if(vista==null||winch==null||beacon==null||portal==null||rest==null||coin==null||warrior==null||thrower==null||crow==null||beetle==null||flyer==null||ticker==null||font==null||outline==null||f==null||w==null||tile==null){Debug.LogError("Switchyard room prerequisites missing.");return;}
            Undo.DestroyObjectImmediate(roots.Single(x=>x.name=="Sky Archive"));RebuildFlatChapterTerrain(g,b,f,w,42);var root=NewObject("Harvestworks - Rail Switchyard",null,Vector3.zero);foreach(var o in roots.Where(x=>x!=null&&(x.name=="WaterHazard"||x.name=="Swimmable Water"||x.name=="Revolving Platform"||x.name=="SpikeTile")))o.SetActive(false);
            for(int x=-87;x<=42;x++)g.SetTile(new Vector3Int(x,12,0),null);RailLedge(g,f,-87,42,48);for(int y=12;y<=48;y++){g.SetTile(new Vector3Int(-87,y,0),w);g.SetTile(new Vector3Int(42,y,0),w);}
            // Approach: shared depot. Central path x=-52.5..-17.5 is clear of static ledges at all rail heights.
            foreach(var l in new[]{(-76,-73,2),(-70,-64,4),(-61,-58,6),(-57,-54,8),(-16,-11,8),(-9,-6,6),(-3,0,4),(3,7,2),(-16,-11,28),(-8,-3,30),(0,5,32),(8,12,34),(16,20,36),(24,28,38),(32,34,38),(38,41,38)})RailLedge(g,f,l.Item1,l.Item2,l.Item3);
            // Ground-level combat approach and alternate foot route to both sides.
            foreach(var l in new[]{(-44,-39,4),(-35,-31,4),(-28,-24,4),(12,16,4),(20,24,6),(27,31,8),(19,23,12),(9,13,14),(0,4,16),(-8,-4,18),(-14,-10,20),(4,8,22),(14,18,24),(24,29,26)})RailLedge(g,f,l.Item1,l.Item2,l.Item3); // leave genuine continuous catch-floor headroom under the scattered shelves, and never enter the fork rail's y>=8.5 corridor
            // Western zigzag lookout, then independent overhead gallery across the full room.
            foreach(var l in new[]{(-86,-85,2),(-83,-81,5),(-86,-83,8),(-79,-75,11),(-73,-69,13),(-66,-62,15),(-60,-57,17),(-66,-62,20),(-72,-68,23),(-79,-75,26),(-72,-68,29),(-65,-61,31),(-58,-54,33),(-51,-46,35),(-42,-36,37),(-32,-26,39),(-22,-16,41),(-12,-6,43),(-2,4,43),(8,14,41),(18,24,43),(28,31,43)})RailLedge(g,f,l.Item1,l.Item2,l.Item3);
            RefreshSyrupCollision(g);Bounds(b,new Vector2(-87,-3),new Vector2(43,-3),new Vector2(43,49),new Vector2(-87,49));CreateDropfieldVista(root.transform,vista,new Vector3(-22,22,0),130,52,false);
            AddFreightDoor(root.transform,portal,new Vector3(-83.5f,3.55f,0),new Vector3(-79.2f,2.8f,0),outlet,room+"to"+outlet,outlet+"to"+room,false);AddFreightDoor(root.transform,portal,new Vector3(40.3f,41.55f,0),new Vector3(38.6f,40.8f,0),junction,room+"to"+junction,junction+"to"+room,false);SetRegionDoorRequirement(root,junction,RailSwitchyardSignal.ReturnItem);
            Vector2 depot=new Vector2(-50,8.5f),lowMiddle=new Vector2(-35,8.5f),lowDock=new Vector2(-20,8.5f),highMiddle=new Vector2(-35,18.5f),highDock=new Vector2(-20,28.5f);
            NewLiftWorksMover(root.transform,tile,g.gameObject.layer,"Shared depot fork carriage",depot,lowMiddle,3.2f);var m=root.GetComponentsInChildren<MovingPlatform2D>().Single(x=>x.name=="Shared depot fork carriage");m.waypoint3=NewObject("Low rail unloading dock",root.transform,lowDock).transform;m.waypoint4=NewObject("High rail intermediate",root.transform,highMiddle).transform;m.waypoint5=NewObject("High rail receiving dock",root.transform,highDock).transform;m.forkRouteItem=RailSwitchyardSignal.RouteItem;EditorUtility.SetDirty(m);
            NewLiftWorksMover(root.transform,tile,g.gameObject.layer,"East switchyard recovery cage",new Vector2(36.4f,1.5f),new Vector2(36.4f,36.5f),3.3f);var lift=root.GetComponentsInChildren<MovingPlatform2D>().Single(x=>x.name=="East switchyard recovery cage");lift.GetComponent<BoxCollider2D>().size=new Vector2(2.4f,1);lift.GetComponent<SpriteRenderer>().size=new Vector2(2.4f,1);
            var signal=Undo.AddComponent<RailSwitchyardSignal>(root);signal.carriage=m;signal.label=CreateLabel(root.transform,"Actual fork rail status",new Vector3(-55,13,0),"LOW RAIL ACTIVE",font,outline,3.1f,10).GetComponent<TextMeshPro>();signal.lowRail=new[]{SwitchyardRail(root.transform,tile,depot,lowMiddle),SwitchyardRail(root.transform,tile,lowMiddle,lowDock)};signal.highRail=new[]{SwitchyardRail(root.transform,tile,depot,highMiddle),SwitchyardRail(root.transform,tile,highMiddle,highDock)};
            CreateAirmailControl(root.transform,winch,"Rail switch house",new Vector3(-12.8f,10.4f,0),RailSwitchyardSignal.RouteItem,MillhandPullSwitch.AbilityItemName,HarvestMachineControl.CutoffItem,"ROUTE SWITCH","E / north: queue the upper rail.","Upper receiver queued at the depot.","Millhand and master cutoff required.",font,outline);
            CreateAirmailControl(root.transform,winch,"Switchyard separate return",new Vector3(38.7f,40.4f,0),RailSwitchyardSignal.ReturnItem,RailSwitchyardSignal.RouteItem,MillhandPullSwitch.AbilityItemName,"JUNCTION RETURN","E / north: open pedestrian arch.","Freight Junction return released.","Queue the upper rail first.",font,outline);root.transform.Find("Rail switch house status").position=new Vector3(-12,15.2f,0);root.transform.Find("Switchyard separate return status").position=new Vector3(37.5f,44.6f,0);
            foreach(var r in new[]{(-79f,2.35f,"Arrival rest"),(-55.5f,10.35f,"Shared depot rest"),(-15.1f,10.35f,"Switch house rest"),(-35f,2.35f,"Catch aisle rest"),(23f,2.35f,"East floor rest"),(38.5f,2.35f,"Recovery cage rest"),(-13f,30.35f,"High receiver rest"),(-70f,25.35f,"West inspection rest"),(-18f,43.35f,"Upper gallery rest"),(33f,40.35f,"Return rest")}){AddHarvestBeacon(root.transform,rest,new Vector3(r.Item1,r.Item2,0),r.Item3,true,beacon,font,outline);CreateWarmLight(root.transform,new Vector3(r.Item1,r.Item2+2,0),"Switchyard rest lamp");}
            CreateLabel(root.transform,"Switchyard arrival",new Vector3(-77.6f,8.1f,0),"<color=#F6D68E><b>RAIL SWITCHYARD</b></color>\n<size=76%>Every crate has its assigned destination.</size>",font,outline,3.6f,14);CreateLabel(root.transform,"Shared depot instruction",new Vector3(-56,16,0),"<color=#D4E7DE>SHARED DEPOT</color>\n<size=76%>Ride the carriage; the route changes only here.</size>",font,outline,2.9f,11);CreateLabel(root.transform,"Catch aisle sign",new Vector3(29,6.6f,0),"<color=#D4E7DE>RECOVERY CAGE</color>\n<size=76%>The lower aisle reconnects to the summit.</size>",font,outline,2.9f,11);
            CreateRailEncounter(root.transform,beetle,"West floor crawlers",new Vector3(-68,2.25f,0),new Vector3(-68,2.4f,0),new Vector2(8,5),2,1.4f);CreateRailEncounter(root.transform,warrior,"Depot guard",new Vector3(-55.5f,10.25f,0),new Vector3(-55.5f,10.4f,0),new Vector2(7,5),1,1.2f);CreateRailEncounter(root.transform,beetle,"Catch aisle patrol",new Vector3(-36,2.25f,0),new Vector3(-36,2.4f,0),new Vector2(8,5),2,1.4f);CreateRailEncounter(root.transform,thrower,"Switch house sentry",new Vector3(-12.8f,10.25f,0),new Vector3(-12.8f,10.4f,0),new Vector2(7,5),1,1.2f);CreateRailEncounter(root.transform,warrior,"East lower guard",new Vector3(10,2.25f,0),new Vector3(10,2.4f,0),new Vector2(8,5),1,1.2f);CreateRailEncounter(root.transform,crow,"Rail scavengers",new Vector3(-29,5.5f,0),new Vector3(-29,2.4f,0),new Vector2(8,6),2,1.4f);CreateBelfryTicker(root.transform,ticker,coin,"Switchyard recovery Ticker",new Vector3(33,2.25f,0),new Vector3(33,2.6f,0),new Vector2(9,5));CreateRailEncounter(root.transform,warrior,"High receiver guard",new Vector3(-13,30.25f,0),new Vector3(-13,30.4f,0),new Vector2(7,5),1,1.2f);CreateRailEncounter(root.transform,flyer,"Upper receiver scout",new Vector3(1,35.25f,0),new Vector3(1,34.4f,0),new Vector2(8,6),1,1.2f);CreateRailEncounter(root.transform,thrower,"West inspection sentry",new Vector3(-64,22.25f,0),new Vector3(-64,22.4f,0),new Vector2(7,5),1,1.2f);CreateRailEncounter(root.transform,crow,"High rail scavenger",new Vector3(-18,45f,0),new Vector3(-18,43.4f,0),new Vector2(8,6),1,1.2f);CreateRailEncounter(root.transform,warrior,"Upper east guard",new Vector3(25,40.25f,0),new Vector3(25,40.4f,0),new Vector2(7,5),1,1.2f);
            ArchiveCache(root.transform,coin,"Loading dock reserve","switchyard-low-dock",new Vector3(-12.8f,10.74f,0),40);ArchiveCache(root.transform,coin,"Catch aisle reserve","switchyard-catch",new Vector3(-35,2.74f,0),30);ArchiveCache(root.transform,coin,"High receiver reserve","switchyard-high-dock",new Vector3(-13,30.74f,0),55);ArchiveCache(root.transform,coin,"West inspection reserve","switchyard-west",new Vector3(-77,28.74f,0),45);ArchiveCache(root.transform,coin,"Highest gallery reserve","switchyard-highest",new Vector3(1,45.74f,0),65);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int i=build.FindIndex(x=>x.path==path);if(i<0)build.Add(new EditorBuildSettingsScene(path,true));else build[i].enabled=true;EditorBuildSettings.scenes=build.ToArray();Debug.Log("RAIL SWITCHYARD AUTHORED: depot-committed fork carriage, recovery cage, 12 zones, five reserves, separate return.");
    }
    static SpriteRenderer SwitchyardRail(Transform parent,Sprite tile,Vector2 a,Vector2 b)
    {
        // Decorative recessed rail, never used as collision.
        var delta=b-a;var o=NewObject("Recessed rail guide",parent,(Vector3)((a+b)*.5f+Vector2.down*.48f));var r=Undo.AddComponent<SpriteRenderer>(o);r.sprite=tile;r.sortingLayerName="Background";r.sortingOrder=12;r.drawMode=SpriteDrawMode.Tiled;r.size=new Vector2(delta.magnitude,.16f);o.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg);return r;
    }
    [MenuItem("Tools/Adventure QA/Polish Switchyard Arrival Clearance")]
    static void PolishSwitchyardArrival()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var s=EditorSceneManager.OpenScene("Assets/Scenes/HarvestRailSwitchyard.unity",OpenSceneMode.Single);
        var gt=s.GetRootGameObjects().Single(x=>x.name=="Ground").GetComponentInChildren<Tilemap>();
        var floor=gt.GetTile(new Vector3Int(-79,0,0));if(floor==null)return;
        Undo.RegisterCompleteObjectUndo(gt,"Clear actual depot approach jump below lookout staircase");
        for(int x=-81;x<=-78;x++)gt.SetTile(new Vector3Int(x,5,0),null);
        gt.SetTile(new Vector3Int(-84,2,0),null);
        RailLedge(gt,floor,-83,-81,5);RefreshSyrupCollision(gt);
        var root=s.GetRootGameObjects().Single(x=>x.name=="Harvestworks - Rail Switchyard");
        void MoveProp(string name,float x,float y)
        {
            var t=root.transform.Find(name);if(t==null)throw new System.InvalidOperationException("Missing switchyard prop: "+name);
            Undo.RecordObject(t,"Separate switchyard rest and controls");t.position=new Vector3(x,y,0);PrefabUtility.RecordPrefabInstancePropertyModifications(t);
        }
        MoveProp("Switch house rest",-15.1f,10.35f);
        MoveProp("Return rest",33f,40.35f);
        MoveProp("Rail switch house status",-12,15.2f);
        MoveProp("Switchyard separate return status",37.5f,44.6f);
        EditorSceneManager.MarkSceneDirty(s);
        if(EditorSceneManager.SaveScene(s))Debug.Log("SWITCHYARD ARRIVAL POLISHED: remove overhead clip above the actual grounded entry; retain separate west lookout step.");
    }
}
#endif
