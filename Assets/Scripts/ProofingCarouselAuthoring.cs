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
    const string CarouselReturnItem="YeastCarouselReturn";
    [MenuItem("Tools/Adventure QA/Author Yeast Proofing Carousel")]
    static void AuthorYeastCarousel()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string room="YeastProofingCarousel",nursery="YeastCultureNursery",vault="YeastStarterVault",vistaPath="Assets/Art/YeastProofingCarouselBackdrop.png";
        string P(string n)=>"Assets/Scenes/"+n+".unity";
        var imp=AssetImporter.GetAtPath(vistaPath) as TextureImporter;if(imp==null){Debug.LogError("Original carousel vista is missing.");return;}
        imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.spritePixelsPerUnit=100;imp.maxTextureSize=2048;imp.filterMode=FilterMode.Point;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.mipmapEnabled=false;imp.SaveAndReimport();
        var vista=AssetDatabase.LoadAssetAtPath<Sprite>(vistaPath);
        var mite=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/YeastBellowsMite.png").OfType<Sprite>().FirstOrDefault();
        var sail=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/YeastSailback.png");
        var winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");
        var beacon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
        var portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        var rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        var coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        var beetle=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Beetle 1.prefab");
        var crow=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Crow.prefab");
        var thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");
        var flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");
        var ticker=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/GarrisonBelfryTicker.png");
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(vista==null||mite==null||sail==null||winch==null||beacon==null||portal==null||rest==null||coin==null||beetle==null||crow==null||thrower==null||flyer==null||ticker==null||font==null||outline==null){Debug.LogError("Carousel assets missing.");return;}
        var s=EditorSceneManager.OpenScene(P(nursery),OpenSceneMode.Single);var root=s.GetRootGameObjects().Single(g=>g.name=="Yeast - Culture Nursery");
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(d=>d.sceneToLoad==room))
        {
            AddFreightDoor(root.transform,portal,new Vector3(43.5f,19.55f,0),new Vector3(41.5f,18.8f,0),room,nursery+"to"+room,room+"to"+nursery,false);
            SetRegionDoorRequirement(root,room,CultureNurseryProgress.PassageItem);
            CreateLabel(root.transform,"Proofing carousel lower door",new Vector3(43.5f,23.1f,0),"<color=#D4E7DE>PROOFING CAROUSEL</color>\n<size=76%>Root hatch must be open.</size>",font,outline,2.8f,10);
            EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))return;
        }
        s=EditorSceneManager.OpenScene(P(vault),OpenSceneMode.Single);root=s.GetRootGameObjects().Single(g=>g.name=="Yeast - Starter Vault");
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(d=>d.sceneToLoad==room))
        {
            AddFreightDoor(root.transform,portal,new Vector3(-26f,29.55f,0),new Vector3(-24.1f,28.8f,0),room,vault+"to"+room,room+"to"+vault,false);
            SetRegionDoorRequirement(root,room,CarouselReturnItem);
            CreateLabel(root.transform,"Carousel return mark",new Vector3(-26f,33.1f,0),"<color=#D4E7DE>CAROUSEL RETURN</color>\n<size=76%>Released from the old mill.</size>",font,outline,2.8f,10);
            EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))return;
        }
        string path=P(room);if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;
        s=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=s.GetRootGameObjects();
        if(!roots.Any(g=>g.name=="Yeast - Proofing Carousel"))
        {
            var g=roots.Single(x=>x.name=="Ground").GetComponentInChildren<Tilemap>();
            var b=roots.Single(x=>x.name=="CameraBounds").GetComponent<PolygonCollider2D>();
            var f=g.GetTile(new Vector3Int(-64,0,0));var wall=g.GetTile(new Vector3Int(-87,3,0));var tile=g.GetSprite(new Vector3Int(-64,0,0));
            Undo.DestroyObjectImmediate(roots.Single(x=>x.name=="Sky Archive"));
            RebuildFlatChapterTerrain(g,b,f,wall,47);root=NewObject("Yeast - Proofing Carousel",null,Vector3.zero);
            foreach(var o in roots.Where(x=>x!=null&&(x.name=="WaterHazard"||x.name=="Swimmable Water"||x.name=="Revolving Platform"||x.name=="SpikeTile")))o.SetActive(false);
            for(int x=-87;x<=47;x++)g.SetTile(new Vector3Int(x,12,0),null);
            RailLedge(g,f,-87,47,54);for(int y=12;y<=54;y++){g.SetTile(new Vector3Int(-87,y,0),wall);g.SetTile(new Vector3Int(47,y,0),wall);}
            // Low approach, two real receiver docks, east upper path.
            foreach(var l in new[]{(-76,-70,2),(-68,-62,4),(-59,-54,6),(-51,-46,8),(-21,-13,24),(15,21,38),(24,29,40),(31,32,42),(37,46,42)})RailLedge(g,f,l.Item1,l.Item2,l.Item3);
            // Catch-floor branches and secondary shelves, deliberately outside the moving volumes.
            foreach(var l in new[]{(-23,-19,4),(-17,-13,6),(-11,-7,8),(-5,-1,10),(2,6,12),(9,13,14),(15,19,16),(22,26,18),(27,30,20),(22,26,24),(26,30,28),(21,25,32),(26,30,36),(38,43,8),(39,45,13),(39,45,19),(39,45,25),(39,45,31),(39,45,36)})RailLedge(g,f,l.Item1,l.Item2,l.Item3);
            // Western lookout: clear the ground door pocket, then stay west of cradle A until above it.
            foreach(var l in new[]{(-86,-85,2),(-83,-81,5),(-86,-83,8),(-79,-75,11),(-73,-69,13),(-66,-62,15),(-60,-57,17),(-66,-62,20),(-72,-68,23),(-79,-75,26),(-72,-68,29),(-65,-61,31),(-58,-54,33),(-51,-46,35),(-42,-36,37),(-32,-26,39),(-22,-16,41),(-12,-6,44),(-2,4,46),(8,14,46),(18,24,48),(28,31,48)})RailLedge(g,f,l.Item1,l.Item2,l.Item3);
            RefreshSyrupCollision(g);Undo.RecordObject(b,"Fit carousel camera");b.pathCount=1;b.SetPath(0,new[]{new Vector2(-87,-3),new Vector2(48,-3),new Vector2(48,55),new Vector2(-87,55)}.Select(p=>(Vector2)b.transform.InverseTransformPoint(p)).ToArray());
            CreateYeastVista(root.transform,vista,new Vector3(-19.5f,26,0),135,58,false);root.transform.Find("Original proofing chamber vista").GetComponent<SpriteRenderer>().color=new Color(.46f,.43f,.49f);
            AddFreightDoor(root.transform,portal,new Vector3(-83.5f,3.55f,0),new Vector3(-79.2f,2.8f,0),nursery,room+"to"+nursery,nursery+"to"+room,false);
            AddFreightDoor(root.transform,portal,new Vector3(43.8f,45.55f,0),new Vector3(40.5f,44.8f,0),vault,room+"to"+vault,vault+"to"+room,false);
            SetRegionDoorRequirement(root,vault,CarouselReturnItem);
            CreateCarouselCarrier(root.transform,tile,g.gameObject.layer,"First culture carousel",new Vector2(-42,8.5f),new Vector2(-25,8.5f),new Vector2(-25,24.5f),new Vector2(-42,24.5f),2.65f);
            CreateCarouselCarrier(root.transform,tile,g.gameObject.layer,"Second culture carousel",new Vector2(-9.5f,24.5f),new Vector2(10,24.5f),new Vector2(10,38.5f),new Vector2(-9.5f,38.5f),2.95f);
            NewLiftWorksMover(root.transform,tile,g.gameObject.layer,"East culture recovery cage",new Vector2(35,1.5f),new Vector2(35,40.5f),3.25f);
            var lift=root.GetComponentsInChildren<MovingPlatform2D>().Single(x=>x.name=="East culture recovery cage");
            lift.GetComponent<BoxCollider2D>().size=new Vector2(2.4f,1);lift.GetComponent<SpriteRenderer>().size=new Vector2(2.4f,1);
            CreateAirmailControl(root.transform,winch,"Carousel summit latch",new Vector3(41,44.4f,0),CarouselReturnItem,CultureNurseryProgress.PassageItem,SourdoughKeeper.PassageItem,"STARTER VAULT RETURN","E / north: open the cellar passage.","Carousel return released.","Root hatch and Keeper victory required.",font,outline);
            root.transform.Find("Carousel summit latch status").position=new Vector3(40,49.2f,0);
            foreach(var r in new[]{(-79f,2.35f,"Arrival rest"),(-49f,10.35f,"First carousel rest"),(-18f,26.35f,"Central receiver rest"),(18f,40.35f,"Second receiver rest"),(-32f,2.35f,"Catch aisle rest"),(27f,2.35f,"East floor rest"),(31f,44.35f,"Recovery receiver rest"),(-77f,28.35f,"Western inspection rest"),(-18f,43.35f,"High gallery rest"),(38.6f,44.35f,"Far cellar rest")})
            {AddHarvestBeacon(root.transform,rest,new Vector3(r.Item1,r.Item2,0),r.Item3,true,beacon,font,outline);CreateWarmLight(root.transform,new Vector3(r.Item1,r.Item2+2,0),"Carousel rest lamp");}
            CreateLabel(root.transform,"Carousel title",new Vector3(-77.5f,8.1f,0),"<color=#F6D68E><b>PROOFING CAROUSEL</b></color>\n<size=76%>The old starters turn through their daily rounds.</size>",font,outline,3.6f,14);
            CreateLabel(root.transform,"First cradle instruction",new Vector3(-48,15.2f,0),"<color=#D4E7DE>FIRST CRADLE</color>\n<size=76%>Board low. Step off at the upper east corner.</size>",font,outline,2.9f,11);
            CreateLabel(root.transform,"Transfer instruction",new Vector3(-17,31.5f,0),"<color=#D4E7DE>TRANSFER STATION</color>\n<size=76%>Wait for the second cradle.</size>",font,outline,2.9f,11);
            CreateLabel(root.transform,"Lower recovery instruction",new Vector3(29,7.6f,0),"<color=#D4E7DE>RECOVERY CAGE</color>\n<size=76%>Ride up from the catch aisle.</size>",font,outline,2.9f,11);
            CreateBellowsMite(root.transform,mite,coin,"West floor colony mite",new Vector3(-67,3.85f,0),new Vector3(-67,4.7f,0),new Vector2(7,5),1.8f);
            CreateRailEncounter(root.transform,beetle,"Crust approach crawlers",new Vector3(-57,8.25f,0),new Vector3(-57,8.4f,0),new Vector2(8,6),2,1.3f);
            CreateSailback(root.transform,sail,coin,"First carousel Sailback",new Vector3(-48,13.5f,0),new Vector3(-49,10.4f,0),new Vector2(7,6));
            CreateRailEncounter(root.transform,beetle,"Catch aisle crawlers",new Vector3(-32,2.25f,0),new Vector3(-32,2.4f,0),new Vector2(8,5),2,1.3f);
            CreateBelfryTicker(root.transform,ticker,coin,"Carousel recovery Ticker",new Vector3(29,2.25f,0),new Vector3(29,2.6f,0),new Vector2(8,5));
            CreateBellowsMite(root.transform,mite,coin,"Central receiver mite",new Vector3(-18,27.85f,0),new Vector3(-18,28.7f,0),new Vector2(7,5),1.8f);
            CreateRailEncounter(root.transform,thrower,"Lower crust lookout",new Vector3(17,18.25f,0),new Vector3(17,18.4f,0),new Vector2(7,5),1,1.2f);
            CreateSailback(root.transform,sail,coin,"Second carousel Sailback",new Vector3(18,42.5f,0),new Vector3(18,40.4f,0),new Vector2(8,6));
            CreateBellowsMite(root.transform,mite,coin,"West gallery mite",new Vector3(-70,25.85f,0),new Vector3(-70,26.7f,0),new Vector2(7,5),1.8f);
            CreateRailEncounter(root.transform,crow,"High culture scavengers",new Vector3(-45,40f,0),new Vector3(-45,38f,0),new Vector2(8,6),2,1.4f);
            CreateRailEncounter(root.transform,flyer,"High gallery scout",new Vector3(-4,49.25f,0),new Vector3(-4,46.4f,0),new Vector2(8,6),1,1.2f);
            CreateRailEncounter(root.transform,thrower,"East return guard",new Vector3(25,42.25f,0),new Vector3(25,42.4f,0),new Vector2(7,5),1,1.2f);
            ArchiveCache(root.transform,coin,"Catch aisle reserve","carousel-catch",new Vector3(-32,2.74f,0),30);
            ArchiveCache(root.transform,coin,"Transfer station reserve","carousel-transfer",new Vector3(-17,26.74f,0),45);
            ArchiveCache(root.transform,coin,"Second receiver reserve","carousel-receiver",new Vector3(19,40.74f,0),55);
            ArchiveCache(root.transform,coin,"West lookout reserve","carousel-west",new Vector3(-77,28.74f,0),40);
            ArchiveCache(root.transform,coin,"Highest culture reserve","carousel-highest",new Vector3(1,48.74f,0),55);
            EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int i=build.FindIndex(x=>x.path==path);if(i<0)build.Add(new EditorBuildSettingsScene(path,true));else build[i]=new EditorBuildSettingsScene(path,true);EditorBuildSettings.scenes=build.ToArray();
        Debug.Log("PROOFING CAROUSEL AUTHORED: two independent four-point passenger loops, east recovery cage, 12 zones, five reserves.");
    }
    static void CreateCarouselCarrier(Transform root,Sprite tile,int layer,string name,Vector2 a,Vector2 b,Vector2 c,Vector2 d,float speed)
    {
        NewLiftWorksMover(root,tile,layer,name,a,b,speed);
        var m=root.GetComponentsInChildren<MovingPlatform2D>().Single(x=>x.name==name);
        m.waypoint3=NewObject(name+" upper east",root,c).transform;
        m.waypoint4=NewObject(name+" upper west",root,d).transform;
        m.GetComponent<BoxCollider2D>().size=new Vector2(3.6f,1);m.GetComponent<SpriteRenderer>().size=new Vector2(3.6f,1);
        EditorUtility.SetDirty(m);
        foreach(var pair in new[]{(a,b),(b,c),(c,d),(d,a)})SwitchyardRail(root,tile,pair.Item1,pair.Item2);
    }
}
#endif
