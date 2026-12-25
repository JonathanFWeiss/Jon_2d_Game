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
    const string EastMillRoof="GarrisonEastMillRoof",BrindleRoofReturn="BrindleRoofReturn";
    [MenuItem("Tools/Adventure QA/Polish East Mill Chalk Sword Target")]
    static void PolishEastMillChalkSword()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/GarrisonEastMillRoof.unity",OpenSceneMode.Single);
        var chalk=scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<BrindleChalkTile>(true)).Single();
        var box=chalk.GetComponent<BoxCollider2D>();
        if(box==null||!box.isTrigger)throw new InvalidOperationException("Chalk is not the original non-solid sword target.");
        var body=chalk.GetComponent<Rigidbody2D>();if(body==null)body=Undo.AddComponent<Rigidbody2D>(chalk.gameObject);
        Undo.RecordObject(body,"Route the actual sword hit through a kinematic chalk target");body.bodyType=RigidbodyType2D.Kinematic;body.gravityScale=0;
        Undo.RecordObject(box,"Extend the non-solid chalk interaction target to the sword's real swing");box.size=new Vector2(.85f,1.4f);box.offset=new Vector2(0,.45f);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        Debug.Log("EAST MILL CHALK SWORD POLISHED: real kinematic non-solid sword target reaches the horizontal attack without altering the floor or player.");
    }
    [MenuItem("Tools/Adventure QA/Author East Mill Roof")]
    static void AuthorEastMillRoof()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string annex="CastleMillAnnex",battlements="CastleGarrisonBattlements";
        string P(string n)=>"Assets/Scenes/"+n+".unity";
        Sprite Import(string path,bool transparent){var i=AssetImporter.GetAtPath(path) as TextureImporter;if(i==null)return null;i.textureType=TextureImporterType.Sprite;i.spriteImportMode=SpriteImportMode.Single;i.spritePixelsPerUnit=100;i.maxTextureSize=2048;i.filterMode=FilterMode.Point;i.textureCompression=TextureImporterCompression.Uncompressed;i.mipmapEnabled=false;i.alphaIsTransparency=transparent;i.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Sprite>(path);}
        var vista=Import("Assets/Art/EastMillRoofBackdrop.png",false);var watch=Import("Assets/Art/BrindleWatch.png",true);
        var brindle=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/LateStoryCharacters.png").OfType<Sprite>().SingleOrDefault(s=>s.name=="CaptainBrindle");
        var winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");var beacon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
        var door=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");var rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");var coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        var warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");var thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");var crow=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Crow.prefab");var beetle=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Beetle 1.prefab");var flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(vista==null||watch==null||brindle==null||winch==null||beacon==null||door==null||rest==null||coin==null||warrior==null||thrower==null||crow==null||beetle==null||flyer==null||font==null||outline==null||ConversationCatalog.Get("brindle-roof-duel")==null||ConversationCatalog.Get("brindle-roof-watch")==null)throw new InvalidOperationException("East Mill Roof source dependencies missing.");
        Tilemap Ground(Scene s)=>s.GetRootGameObjects().Single(x=>x.name=="Ground").GetComponentsInChildren<Tilemap>(true).Single(x=>x.GetComponent<TilemapCollider2D>()!=null);
        PolygonCollider2D Bounds(Scene s)=>s.GetRootGameObjects().Single(x=>x.name=="CameraBounds").GetComponent<PolygonCollider2D>();
        void Fit(PolygonCollider2D b,params Vector2[] pts){Undo.RecordObject(b,"Fit East Mill Roof camera");b.pathCount=1;b.SetPath(0,pts.Select(p=>(Vector2)b.transform.InverseTransformPoint(p)).ToArray());}
        void Talk(GameObject g,string id,float radius){var c=Undo.AddComponent<PersistentConversation>(g);var so=new SerializedObject(c);so.FindProperty("conversationId").stringValue=id;so.FindProperty("interactionRadius").floatValue=radius;so.ApplyModifiedProperties();}
        // Verify two distinct intended connectors prior to authoring any new root.
        var scene=EditorSceneManager.OpenScene(P(annex),OpenSceneMode.Single);var g=Ground(scene);
        var annexRoot=scene.GetRootGameObjects().Single(x=>x.name=="Mill Annex");
        if(!annexRoot.GetComponentsInChildren<RoomTransition>(true).Any(x=>x.sceneToLoad==EastMillRoof)&&(!g.HasTile(new Vector3Int(-40,3,0))||Enumerable.Range(-39,15).Any(x=>g.HasTile(new Vector3Int(x,0,0)))))throw new InvalidOperationException("Mill Annex extension source changed. Do not overwrite prior terrain.");
        scene=EditorSceneManager.OpenScene(P(battlements),OpenSceneMode.Single);g=Ground(scene);var battleRoot=scene.GetRootGameObjects().Single(x=>x.name=="Garrison Battlements");
        if(Enumerable.Range(35,6).Any(x=>!g.HasTile(new Vector3Int(x,0,0))||g.HasTile(new Vector3Int(x,1,0))||g.HasTile(new Vector3Int(x,2,0))))throw new InvalidOperationException("Battlements return shelf changed.");
        if(battleRoot.GetComponentsInChildren<RoomTransition>(true).Any(x=>x.sceneToLoad!=EastMillRoof&&Mathf.Abs(x.transform.position.x-37.4f)<5.5f&&x.transform.position.y<7))throw new InvalidOperationException("Roof return too close to another existing doorway.");
        string path=P(EastMillRoof);if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset(P("Castle8"),path))throw new InvalidOperationException("Could not create separate roof room.");
        scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();
        if(!roots.Any(x=>x.name=="Garrison - East Mill Roof"))
        {
            g=Ground(scene);var bounds=Bounds(scene);var f=g.GetTile(new Vector3Int(-64,0,0));var wall=g.GetTile(new Vector3Int(-87,3,0));var tile=g.GetSprite(new Vector3Int(-64,0,0));if(f==null||wall==null||tile==null)throw new InvalidOperationException("Roof template ground changed.");
            Undo.DestroyObjectImmediate(roots.Single(x=>x.name=="Sky Archive"));RebuildFlatChapterTerrain(g,bounds,f,wall,48);var root=NewObject("Garrison - East Mill Roof",null,Vector3.zero);
            foreach(var o in roots.Where(x=>x!=null&&(x.name=="WaterHazard"||x.name=="Swimmable Water"||x.name=="Revolving Platform"||x.name=="SpikeTile")))o.SetActive(false);
            // Existing scene camera music references are not extended to this original story encounter.
            foreach(var a in roots.Where(x=>x!=null&&x.name=="Main Camera").SelectMany(x=>x.GetComponents<AudioSource>())){a.clip=null;a.playOnAwake=false;}
            for(int x=-87;x<=48;x++)g.SetTile(new Vector3Int(x,12,0),null);
            RailLedge(g,f,-87,48,47);for(int y=12;y<=47;y++){g.SetTile(new Vector3Int(-87,y,0),wall);g.SetTile(new Vector3Int(48,y,0),wall);}
            foreach(var pit in new[]{(-71,-62),(16,24)}){for(int x=pit.Item1;x<=pit.Item2;x++)g.SetTile(new Vector3Int(x,0,0),null);RailLedge(g,f,pit.Item1,pit.Item2,-3);RailLedge(g,f,pit.Item1,pit.Item1+2,-1);RailLedge(g,f,pit.Item2-2,pit.Item2,-1);}
            // The actual chalk square remains open all the way to y=18, so
            // the committed vertical drop cannot clip hidden terrain. Upper
            // mill rafters provide an independent optional gallery route.
            foreach(var l in new[]{(-76,-73,3),(-68,-64,5),(-61,-58,7),(-62,-58,11),(-62,-58,15),(-61,-57,19),(-53,-49,19),(-46,-42,21),(-39,-35,23),(-32,-28,25),(-25,-21,27),(-18,-14,29),(-11,-7,31),(-4,0,33),(3,7,35),(10,14,37),(17,21,39),(24,28,37),(31,35,35),(38,42,33),(41,46,29),(37,41,25),(32,36,21),(29,33,17),(23,25,19),(28,32,19),(-6,-2,3),(0,4,5),(7,11,7),(12,15,9),(17,21,11),(21,24,14),(30,34,4),(36,40,6),(42,46,10),(37,41,14),(-81,-77,10),(-75,-71,13),(-69,-65,16),(-63,-59,23),(-56,-52,25),(-49,-45,27),(-42,-38,29),(-35,-31,31),(-28,-24,33),(-21,-17,35),(-14,-10,37)})RailLedge(g,f,l.Item1,l.Item2,l.Item3);
            // Keep the east recovery cage clear through its entire vertical shaft.
            foreach(int y in new[]{19,14})g.SetTile(new Vector3Int(25,y,0),null);g.SetTile(new Vector3Int(-57,19,0),null);
            RefreshSyrupCollision(g);Fit(bounds,new Vector2(-87,-5),new Vector2(49,-5),new Vector2(49,48),new Vector2(-87,48));
            CreateDropfieldVista(root.transform,vista,new Vector3(-19,21.5f,0),136,53,false);root.transform.Find("Original dropfield vista").GetComponent<SpriteRenderer>().color=new Color(.80f,.78f,.72f);
            AddFreightDoor(root.transform,door,new Vector3(-83.8f,3.55f,0),new Vector3(-79.2f,2.8f,0),annex,EastMillRoof+"to"+annex,annex+"to"+EastMillRoof,false);
            AddFreightDoor(root.transform,door,new Vector3(44f,3.55f,0),new Vector3(40.5f,2.8f,0),battlements,EastMillRoof+"to"+battlements,battlements+"to"+EastMillRoof,false);SetRegionDoorRequirement(root,battlements,BrindleRoofReturn);
            var release=CreateHarvestControl(root.transform,winch,font,outline,new Vector3(38,2.35f,0),"East Mill pedestrian return wheel","BATTLEMENTS ROOF GATE",BrindleRoofReturn,BrindleDropCaptain.DuelItem);release.requiredJournalClue="brindle-watch-timetable";release.secondaryRequiredItem=MillhandPullSwitch.AbilityItemName;release.lockedText="Finish Brindle's duel and watch exchange.";release.readyText="E / north: unbolt the old roof stairs.";release.doneText="Ruined Battlements return open both ways.";
            NewLiftWorksMover(root.transform,tile,g.gameObject.layer,"East Mill west flour hoist",new Vector2(-55,2.5f),new Vector2(-55,19.5f),2.5f);
            NewLiftWorksMover(root.transform,tile,g.gameObject.layer,"East Mill eastern recovery cage",new Vector2(26.5f,2.5f),new Vector2(26.5f,19.5f),2.6f);
            foreach(var m in root.GetComponentsInChildren<MovingPlatform2D>()){m.GetComponent<BoxCollider2D>().size=new Vector2(2.4f,1);m.GetComponent<SpriteRenderer>().size=new Vector2(2.4f,1);}
            foreach(var q in new[]{(-79f,2.35f,"Arrival rest"),(-72.5f,2.35f,"Flour trough recovery"),(-53f,2.35f,"West hoist rest"),(-49.5f,2.35f,"Brindle retry rest"),(-50f,21.35f,"Roof rafter rest"),(-23f,29.35f,"Upper mill rest"),(-5.5f,2.35f,"Far square rest"),(13f,2.35f,"East trough rest"),(34f,23.35f,"East gallery rest"),(40f,2.35f,"Return rest")})AddHarvestBeacon(root.transform,rest,new Vector3(q.Item1,q.Item2,0),q.Item3,true,beacon,font,outline);
            var captainObj=NewObject("Captain Brindle roof duel",root.transform,new Vector3(-42.5f,2.3f,0));captainObj.layer=LayerMask.NameToLayer("NPCs");var rb=Undo.AddComponent<Rigidbody2D>(captainObj);rb.bodyType=RigidbodyType2D.Kinematic;rb.gravityScale=0;var hit=Undo.AddComponent<BoxCollider2D>(captainObj);hit.isTrigger=true;hit.size=new Vector2(2.3f,2.6f);
            var actor=NewObject("Original Captain Brindle",captainObj.transform,captainObj.transform.position);var art=Undo.AddComponent<SpriteRenderer>(actor);art.sprite=brindle;art.sortingLayerName="NPCs";art.sortingOrder=2;actor.transform.localScale=Vector3.one*(3.15f/brindle.bounds.size.y);
            var captain=Undo.AddComponent<BrindleDropCaptain>(captainObj);captain.hp=8;captain.left=-47;captain.right=-8;captain.art=art;captain.contactDamage=0;
            captain.westGate=CreateArchiveGate(root.transform,tile,-47);captain.westGate.name="Brindle west roof barrier";captain.eastGate=CreateArchiveGate(root.transform,tile,-8);captain.eastGate.name="Brindle east roof barrier";
            var speak=NewObject("Brindle duel conversation",root.transform,captainObj.transform.position);Talk(speak,"brindle-roof-duel",3.2f);captain.conversationRoot=speak;
            var marker=NewObject("Actual committed chalk landing mark",root.transform,new Vector3(-42,1.07f,0));
            foreach(float rot in new[]{-25f,25f}){var chalkLine=NewObject("Original geometric chalk cross",marker.transform,marker.transform.position+Vector3.up*.48f);var mr=Undo.AddComponent<SpriteRenderer>(chalkLine);mr.sprite=tile;mr.sortingLayerName="Foreground";mr.sortingOrder=5;chalkLine.transform.localRotation=Quaternion.Euler(0,0,rot);chalkLine.transform.localScale=new Vector3(2.4f/tile.bounds.size.x,.13f/tile.bounds.size.y,1);}
            var span=NewObject("Fixed landing-width cue",marker.transform,marker.transform.position);var spanSprite=Undo.AddComponent<SpriteRenderer>(span);spanSprite.sprite=tile;spanSprite.sortingLayerName="Foreground";spanSprite.sortingOrder=4;span.transform.localScale=new Vector3(3.7f/tile.bounds.size.x,.09f/tile.bounds.size.y,1);marker.SetActive(false);captain.marker=marker;
            var chalk=NewObject("Loose chalk tile",root.transform,new Vector3(-42,1.22f,0));chalk.layer=LayerMask.NameToLayer("NPCs");var chalkBody=Undo.AddComponent<Rigidbody2D>(chalk);chalkBody.bodyType=RigidbodyType2D.Kinematic;chalkBody.gravityScale=0;var chalkBox=Undo.AddComponent<BoxCollider2D>(chalk);chalkBox.isTrigger=true;chalkBox.size=new Vector2(.85f,1.4f);chalkBox.offset=new Vector2(0,.45f);var chalkArtObj=NewObject("Chalk cue",chalk.transform,chalk.transform.position);var chalkArt=Undo.AddComponent<SpriteRenderer>(chalkArtObj);chalkArt.sprite=tile;chalkArt.sortingLayerName="NPCs";chalkArt.sortingOrder=5;chalkArtObj.transform.localScale=new Vector3(.75f/tile.bounds.size.x,.42f/tile.bounds.size.y,1);var chalkState=Undo.AddComponent<BrindleChalkTile>(chalk);chalkState.captain=captain;chalkState.art=chalkArt;captain.chalkTile=chalkState;
            captain.fightLabel=CreateLabel(root.transform,"Brindle duel instructions",new Vector3(-27.5f,8.5f,0),"CAPTAIN BRINDLE",font,outline,3.7f,14).GetComponent<TextMeshPro>();
            var watchProp=NewObject("Original open pocketwatch",root.transform,new Vector3(-40,1.55f,0));var watchSprite=Undo.AddComponent<SpriteRenderer>(watchProp);watchSprite.sprite=watch;watchSprite.sortingLayerName="Ground Structure";watchSprite.sortingOrder=6;watchProp.transform.localScale=Vector3.one*(1.25f/watch.bounds.size.y);
            var watchTalk=NewObject("Brindle watch conversation",root.transform,new Vector3(-40,2.74f,0));Talk(watchTalk,"brindle-roof-watch",2.6f);var watchState=Undo.AddComponent<BrindleRoofWatchState>(root);watchState.captain=captain;watchState.watchProp=watchProp;watchState.watchConversation=watchTalk;watchProp.SetActive(false);watchTalk.SetActive(false);
            CreateLabel(root.transform,"East Mill arrival title",new Vector3(-79,7.2f,0),"<color=#F3C77A><b>EAST MILL ROOF</b></color>\n<size=76%>The captain has claimed the upper landing.</size>",font,outline,3.6f,14);
            CreateLabel(root.transform,"Flour hoist sign",new Vector3(-58,7.2f,0),"<color=#F3C77A>FLOUR HOIST</color>\n<size=76%>Safe access to the high rafters.</size>",font,outline,3.0f,12);
            CreateLabel(root.transform,"Brindle entry sign",new Vector3(-49.5f,6.8f,0),"<color=#F3C77A>CHALK SQUARE</color>\n<size=76%>Talk to the captain, then clear his landing.</size>",font,outline,3.0f,12);
            CreateRailEncounter(root.transform,beetle,"West flour trough crawlers",new Vector3(-67,-.75f,0),new Vector3(-67,-.6f,0),new Vector2(7,5),2,1.3f);
            CreateRailEncounter(root.transform,warrior,"West roof patrol",new Vector3(-59,2.25f,0),new Vector3(-59,2.4f,0),new Vector2(8,5),1,1.3f);
            CreateRailEncounter(root.transform,thrower,"Rafter sentry",new Vector3(-60,17.25f,0),new Vector3(-60,17.4f,0),new Vector2(8,5),1,1.2f);
            CreateRailEncounter(root.transform,crow,"Western rafter flock",new Vector3(-43,24,0),new Vector3(-43,23.4f,0),new Vector2(10,6),2,1.5f);
            CreateRailEncounter(root.transform,flyer,"Upper mill scout",new Vector3(-11,34.5f,0),new Vector3(-11,33.4f,0),new Vector2(10,7),1,1.6f);
            CreateRailEncounter(root.transform,thrower,"Far rafters guard",new Vector3(12,39.25f,0),new Vector3(12,39.4f,0),new Vector2(8,5),1,1.3f);
            CreateRailEncounter(root.transform,warrior,"Eastern square inspector",new Vector3(1,2.25f,0),new Vector3(1,2.4f,0),new Vector2(8,5),1,1.3f);
            CreateRailEncounter(root.transform,beetle,"East flour trough crawlers",new Vector3(20,-.75f,0),new Vector3(20,-.6f,0),new Vector2(8,5),2,1.3f);
            CreateRailEncounter(root.transform,thrower,"East cage overwatch",new Vector3(32,19.25f,0),new Vector3(32,19.4f,0),new Vector2(8,5),1,1.3f);
            CreateRailEncounter(root.transform,crow,"Roof return scavenger",new Vector3(39,36.5f,0),new Vector3(39,35.4f,0),new Vector2(10,6),1,1.6f);
            CreateRailEncounter(root.transform,warrior,"Far stairs patrol",new Vector3(34,2.25f,0),new Vector3(34,2.4f,0),new Vector2(8,5),1,1.3f);
            ArchiveCache(root.transform,coin,"Western flour reserve","east-mill-west",new Vector3(-67,-.26f,0),25);ArchiveCache(root.transform,coin,"Upper rafter reserve","east-mill-upper",new Vector3(-23,29.74f,0),45);ArchiveCache(root.transform,coin,"East trough reserve","east-mill-east",new Vector3(20,-.26f,0),30);ArchiveCache(root.transform,coin,"Roof lookout reserve","east-mill-roof",new Vector3(19,41.74f,0),60);ArchiveCache(root.transform,coin,"Far stairs reserve","east-mill-return",new Vector3(41,2.74f,0),40);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        // Scoped Mill Annex east extension, no collision changes west of x=-40.
        scene=EditorSceneManager.OpenScene(P(annex),OpenSceneMode.Single);g=Ground(scene);annexRoot=scene.GetRootGameObjects().Single(x=>x.name=="Mill Annex");
        if(!annexRoot.GetComponentsInChildren<RoomTransition>(true).Any(x=>x.sceneToLoad==EastMillRoof))
        {
            var f=g.GetTile(new Vector3Int(-41,0,0));var wall=g.GetTile(new Vector3Int(-40,3,0));if(f==null||wall==null)throw new InvalidOperationException("Annex physical source changed.");
            Undo.RegisterCompleteObjectUndo(g,"Scoped Mill Annex rooftop exit extension");for(int y=1;y<=12;y++)g.SetTile(new Vector3Int(-40,y,0),null);RailLedge(g,f,-40,-25,0);RailLedge(g,f,-40,-25,12);for(int y=1;y<=12;y++)g.SetTile(new Vector3Int(-25,y,0),wall);RefreshSyrupCollision(g);Fit(Bounds(scene),new Vector2(-87,-3),new Vector2(-24,-3),new Vector2(-24,13),new Vector2(-87,13));
            CreateDropfieldVista(annexRoot.transform,vista,new Vector3(-32,6,0),16,18,false);AddFreightDoor(annexRoot.transform,door,new Vector3(-29.5f,3.55f,0),new Vector3(-33.2f,2.8f,0),EastMillRoof,annex+"to"+EastMillRoof,EastMillRoof+"to"+annex,false);SetRegionDoorRequirement(annexRoot,EastMillRoof,MillhandPullSwitch.AbilityItemName);
            CreateLabel(annexRoot.transform,"Mill roof doorway sign",new Vector3(-29.5f,6.8f,0),"<color=#F3C77A>EAST MILL ROOF</color>\n<size=76%>The old roof above the mill.</size>",font,outline,3.0f,10);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        scene=EditorSceneManager.OpenScene(P(battlements),OpenSceneMode.Single);battleRoot=scene.GetRootGameObjects().Single(x=>x.name=="Garrison Battlements");
        if(!battleRoot.GetComponentsInChildren<RoomTransition>(true).Any(x=>x.sceneToLoad==EastMillRoof))
        {
            AddFreightDoor(battleRoot.transform,door,new Vector3(37.4f,3.55f,0),new Vector3(34.6f,2.8f,0),EastMillRoof,battlements+"to"+EastMillRoof,EastMillRoof+"to"+battlements,false);SetRegionDoorRequirement(battleRoot,EastMillRoof,BrindleRoofReturn);
            CreateLabel(battleRoot.transform,"East Mill Roof return sign",new Vector3(37.4f,7.3f,0),"<color=#F3C77A>EAST MILL ROOF</color>\n<size=76%>Unbolt from the mill side.</size>",font,outline,2.6f,9);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int idx=build.FindIndex(x=>x.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx]=new EditorBuildSettingsScene(path,true);EditorBuildSettings.scenes=build.ToArray();EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        Debug.Log("EAST MILL ROOF AUTHORED: original Brindle duel, actual movable chalk, independent high rafters, lower recovery and separate watch return.");
    }
}
#endif
