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
    const string QuietAcreRoom="GarrisonQuietAcre",QuietAcreReturn="QuietAcreReturnPermit";
    [MenuItem("Tools/Adventure QA/Polish Quiet Acre Safe Trench Rests")]
    static void PolishQuietAcreSafeTrenchRests()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/"+QuietAcreRoom+".unity",OpenSceneMode.Single);
        var roots=scene.GetRootGameObjects();var root=roots.Single(r=>r.name=="Garrison - Quiet Acre");
        var ground=roots.Single(r=>r.name=="Ground").GetComponentInChildren<Tilemap>();
        var specs=new[]{("First trench rest",-52.5f,-58.5f),("Second trench rest",-8f,-15.4f)};
        var checkpoints=specs.Select(s=>root.GetComponentsInChildren<Checkpoint>(true).Single(c=>c.name==s.Item1)).ToArray();
        // Preflight both known source anchors and the real standing banks before editing either.
        for(int i=0;i<specs.Length;i++)
        {
            var cp=checkpoints[i];var s=specs[i];var p=cp.transform.position;
            if(!cp.RestoresHealth||cp.FixedRespawnAnchor==null||!cp.FixedRespawnAnchor.IsChildOf(cp.transform)||Mathf.Abs(p.x-s.Item2)>.05f||Mathf.Abs(p.y+.65f)>.05f)throw new InvalidOperationException("Quiet Acre trench rest changed: "+s.Item1);
            var cell=ground.WorldToCell(new Vector3(s.Item3,.25f,0));
            if(!ground.HasTile(cell)||Enumerable.Range(1,3).Any(y=>ground.HasTile(cell+new Vector3Int(0,y,0))))throw new InvalidOperationException("Unsafe trench rest bank: "+s.Item1+" "+cell);
        }
        for(int i=0;i<specs.Length;i++)
        {
            var cp=checkpoints[i];var s=specs[i];Undo.RecordObject(cp.transform,"Move rest out of beetle patrol");
            cp.transform.position=new Vector3(s.Item3,2.35f,0);PrefabUtility.RecordPrefabInstancePropertyModifications(cp.transform);
            if(Vector2.Distance(cp.FixedRespawnAnchor.position,new Vector2(s.Item3,2.74f))>.06f)throw new InvalidOperationException("Moved checkpoint has incorrect safe standing anchor.");
        }
        EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("Quiet Acre rest scene could not be saved.");
        Debug.Log("QUIET ACRE SAFE TRENCH RESTS POLISHED: relocated the original two full-healing checkpoints and their anchors to the west banks, outside the beetle patrols; no enemy, reward, terrain or route changes.");
    }
    [MenuItem("Tools/Adventure QA/Author Quiet Acre")]
    static void AuthorQuietAcre()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string battlements="CastleGarrisonBattlements",crossroads="Castle2",artPath="Assets/Art/QuietAcreBackdrop.png";
        string P(string n)=>"Assets/Scenes/"+n+".unity";
        var imp=AssetImporter.GetAtPath(artPath) as TextureImporter;
        if(imp==null)return;
        imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.spritePixelsPerUnit=100;imp.maxTextureSize=2048;imp.filterMode=FilterMode.Point;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.mipmapEnabled=false;imp.SaveAndReimport();
        var vista=AssetDatabase.LoadAssetAtPath<Sprite>(artPath);
        var pip=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/PipArcher.png");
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
        if(vista==null||pip==null||winch==null||beacon==null||door==null||rest==null||coin==null||warrior==null||thrower==null||crow==null||beetle==null||font==null||outline==null||ConversationCatalog.Get("pip-quiet-acre")==null)
        {Debug.LogError("Quiet Acre missing original art, dialogue or room assets");return;}
        void Fit(PolygonCollider2D b,params Vector2[] points){Undo.RecordObject(b,"Quiet Acre camera confiner");b.pathCount=1;b.SetPath(0,points.Select(p=>(Vector2)b.transform.InverseTransformPoint(p)).ToArray());}
        // Inspect both legacy connector sites before creating or saving any changed room.
        var scene=EditorSceneManager.OpenScene(P(crossroads),OpenSceneMode.Single);
        var roots=scene.GetRootGameObjects();var g=roots.Single(x=>x.name=="Ground").GetComponentInChildren<Tilemap>();
        const float crossDoor=-81.2f;
        if(!roots.Any(r=>r.name=="Quiet Acre Crossroads return"))
        {
            if(Enumerable.Range(-83,5).Any(x=>!g.HasTile(new Vector3Int(x,0,0))||Enumerable.Range(1,4).Any(y=>g.HasTile(new Vector3Int(x,y,0))))||
               roots.SelectMany(x=>x.GetComponentsInChildren<RoomTransition>(true)).Any(x=>Vector2.Distance(x.transform.position,new Vector2(crossDoor,3.55f))<6))
            {Debug.LogError("Quiet Acre Crossroads connector has unexpected clearance or competing route");return;}
        }
        scene=EditorSceneManager.OpenScene(P(battlements),OpenSceneMode.Single);roots=scene.GetRootGameObjects();g=roots.Single(x=>x.name=="Ground").GetComponentInChildren<Tilemap>();
        var root=roots.Single(x=>x.name=="Garrison Battlements");var bounds=roots.Single(x=>x.name=="CameraBounds").GetComponent<PolygonCollider2D>();
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(x=>x.sceneToLoad==QuietAcreRoom))
        {
            if(g.GetTile(new Vector3Int(30,0,0))==null||g.GetTile(new Vector3Int(34,3,0))==null||
               Enumerable.Range(35,14).Any(x=>g.HasTile(new Vector3Int(x,0,0))))
            {Debug.LogError("Battlements far extension changed since plan");return;}
        }
        // Author the destination first. Its enabled build entry is appended only after reciprocal connectors save.
        string path=P(QuietAcreRoom);
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset(P("Castle8"),path))return;
        scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);roots=scene.GetRootGameObjects();
        if(!roots.Any(x=>x.name=="Garrison - Quiet Acre"))
        {
            g=roots.Single(x=>x.name=="Ground").GetComponentInChildren<Tilemap>();bounds=roots.Single(x=>x.name=="CameraBounds").GetComponent<PolygonCollider2D>();
            var f=g.GetTile(new Vector3Int(-64,0,0));var w=g.GetTile(new Vector3Int(-87,3,0));var tile=g.GetSprite(new Vector3Int(-64,0,0));
            if(f==null||w==null||tile==null)throw new InvalidOperationException("Quiet Acre template terrain missing");
            Undo.DestroyObjectImmediate(roots.Single(x=>x.name=="Sky Archive"));RebuildFlatChapterTerrain(g,bounds,f,w,42);root=NewObject("Garrison - Quiet Acre",null,Vector3.zero);
            foreach(var o in roots.Where(x=>x!=null&&(x.name=="WaterHazard"||x.name=="Swimmable Water"||x.name=="Revolving Platform"||x.name=="SpikeTile")))o.SetActive(false);
            // Silence applies to the scene's music channel, never player/combat SFX.
            foreach(var a in roots.Where(x=>x!=null&&x.name=="Main Camera").SelectMany(x=>x.GetComponents<AudioSource>())){a.clip=null;a.playOnAwake=false;}
            for(int x=-87;x<=42;x++)g.SetTile(new Vector3Int(x,12,0),null);
            RailLedge(g,f,-87,42,43);for(int y=12;y<=43;y++){g.SetTile(new Vector3Int(-87,y,0),w);g.SetTile(new Vector3Int(42,y,0),w);}
            // Three real, recoverable earthworks. No damaging pit or mandatory upgrade.
            foreach(var pit in new[]{(-57,-48),(-14,-3),(19,27)})
            {
                for(int x=pit.Item1;x<=pit.Item2;x++)g.SetTile(new Vector3Int(x,0,0),null);
                RailLedge(g,f,pit.Item1,pit.Item2,-3);
                RailLedge(g,f,pit.Item1,pit.Item1+2,-1);RailLedge(g,f,pit.Item2-2,pit.Item2,-1);
                for(int y=-3;y<=0;y++){g.SetTile(new Vector3Int(pit.Item1-1,y,0),w);g.SetTile(new Vector3Int(pit.Item2+1,y,0),w);}
            }
            // Main palisade, accessible by base jump. Keep the quiet arrival floor open for Pip.
            foreach(var l in new[]{(-70,-66,3),(-64,-60,5),(-58,-53,7),(-50,-45,9),(-42,-36,11),(-33,-27,13),(-24,-18,11),(-15,-10,8),(-7,-1,10),(2,8,12),(11,17,14),(20,22,16),(26,30,16),(33,36,14),(38,41,12)})RailLedge(g,f,l.Item1,l.Item2,l.Item3);
            // A completely different elevated circuit and descending lookout.
            foreach(var l in new[]{(-44,-41,14),(-39,-35,17),(-32,-28,19),(-25,-21,21),(-18,-14,23),(-11,-7,25),(-4,0,27),(3,7,29),(10,14,31),(17,21,33),(25,29,35),(33,36,32),(38,41,28),(37,40,24),(33,36,20),(-27,-25,16)})RailLedge(g,f,l.Item1,l.Item2,l.Item3);
            // Cover and alternate intermediate landings, without sealing the catch floor.
            foreach(var l in new[]{(-46,-42,4),(-39,-34,5),(-30,-25,5),(-22,-18,4),(-10,-6,4),(0,4,4),(8,12,5),(15,18,7),(29,33,4),(36,40,5),(-62,-58,12),(-55,-51,14),(-48,-45,13)})RailLedge(g,f,l.Item1,l.Item2,l.Item3);
            // Keep the right-hand pit step clear of the lift's real deck.
            g.SetTile(new Vector3Int(25,-1,0),null);
            RefreshSyrupCollision(g);Fit(bounds,new Vector2(-87,-5),new Vector2(43,-5),new Vector2(43,44),new Vector2(-87,44));
            CreateDropfieldVista(root.transform,vista,new Vector3(-22,20,0),130,50,false);
            var panorama=root.transform.Find("Original dropfield vista").GetComponent<SpriteRenderer>();panorama.color=new Color(.66f,.70f,.66f);
            AddFreightDoor(root.transform,door,new Vector3(-83.8f,3.55f,0),new Vector3(-79.2f,2.8f,0),battlements,QuietAcreRoom+"to"+battlements,battlements+"to"+QuietAcreRoom,false);
            AddFreightDoor(root.transform,door,new Vector3(39.4f,3.55f,0),new Vector3(36.1f,2.8f,0),crossroads,QuietAcreRoom+"to"+crossroads,crossroads+"to"+QuietAcreRoom,false);
            SetRegionDoorRequirement(root,crossroads,QuietAcreReturn);
            CreateAirmailControl(root.transform,winch,"Acre pedestrian gate release",new Vector3(33.7f,2.35f,0),QuietAcreReturn,"","","CROSSROADS GATE","E / north: unbolt the old pedestrian gate.","Crossroads shortcut open both ways.","",font,outline);
            // Dedicated recovery hoist in the open east trench; no upper shelf intersects its path.
            NewLiftWorksMover(root.transform,tile,g.gameObject.layer,"Old earthworks haulage lift",new Vector2(24.4f,-1.5f),new Vector2(24.4f,14.5f),2.5f);
            var mover=root.GetComponentsInChildren<MovingPlatform2D>().Single(x=>x.name=="Old earthworks haulage lift");
            mover.GetComponent<BoxCollider2D>().size=new Vector2(2.4f,1);mover.GetComponent<SpriteRenderer>().size=new Vector2(2.4f,1);
            var npc=NewObject("Pip at the Quiet Acre",root.transform,new Vector3(-73.8f,2.2f,0));
            var art=NewObject("Pip original battlefield sprite",npc.transform,npc.transform.position);
            var sr=Undo.AddComponent<SpriteRenderer>(art);sr.sprite=pip;sr.sortingLayerName="Ground Structure";sr.sortingOrder=3;art.transform.localScale=Vector3.one*(2.4f/pip.bounds.size.y);
            var pc=Undo.AddComponent<PersistentConversation>(npc);var so=new SerializedObject(pc);so.FindProperty("conversationId").stringValue="pip-quiet-acre";so.FindProperty("interactionRadius").floatValue=3.1f;so.ApplyModifiedProperties();
            CreateLabel(root.transform,"Pip name",new Vector3(-73.8f,4.5f,0),"<color=#F3C77A>PIP</color>",font,outline,3.6f,8);
            CreateLabel(root.transform,"Quiet Acre arrival",new Vector3(-79,7.2f,0),"<color=#F3C77A><b>THE QUIET ACRE</b></color>\n<size=76%>Pip is waiting beyond the empty field.</size>",font,outline,3.6f,14);
            CreateLabel(root.transform,"Palisade sign",new Vector3(-67,7,0),"<color=#D4E7DE>OLD PALISADE</color>\n<size=76%>Upper patrol route or the lower earthworks.</size>",font,outline,3.1f,11);
            CreateLabel(root.transform,"Haulage lift sign",new Vector3(24.4f,6.4f,0),"<color=#F3C77A>HAULAGE LIFT</color>\n<size=76%>Ride from the trench to the palisade.</size>",font,outline,3f,10);
            foreach(var r in new[]{(-79f,2.35f,"Arrival rest"),(-58.5f,2.35f,"First trench rest"),(-37f,13.35f,"Palisade rest"),(-15.4f,2.35f,"Second trench rest"),(18f,2.35f,"East trench approach"),(27.5f,18.35f,"Upper lift rest"),(12f,33.35f,"High lookout rest"),(36.2f,2.35f,"Crossroads rest")})
                AddHarvestBeacon(root.transform,rest,new Vector3(r.Item1,r.Item2,0),r.Item3,true,beacon,font,outline);
            // Preserve a genuinely quiet western entry, then layered encounter bands.
            CreateRailEncounter(root.transform,warrior,"Palisade skirmisher",new Vector3(-62,7.25f,0),new Vector3(-62,7.4f,0),new Vector2(7,5),1,1.2f);
            CreateRailEncounter(root.transform,beetle,"West dugout crawlers",new Vector3(-52,-.75f,0),new Vector3(-52,-.6f,0),new Vector2(7,5),2,1.4f);
            CreateRailEncounter(root.transform,thrower,"Sentry over the earthworks",new Vector3(-47,11.25f,0),new Vector3(-47,11.4f,0),new Vector2(8,5),1,1.2f);
            CreateRailEncounter(root.transform,warrior,"Low earthworks patrol",new Vector3(-38,2.25f,0),new Vector3(-38,2.4f,0),new Vector2(7,5),1,1.2f);
            CreateRailEncounter(root.transform,crow,"Western lookout scavengers",new Vector3(-32,21.5f,0),new Vector3(-32,20.4f,0),new Vector2(9,6),2,1.4f);
            CreateRailEncounter(root.transform,thrower,"Palisade watch",new Vector3(-20,13.25f,0),new Vector3(-20,13.4f,0),new Vector2(7,5),1,1.2f);
            CreateRailEncounter(root.transform,beetle,"Second dugout crawlers",new Vector3(-8,-.75f,0),new Vector3(-8,-.6f,0),new Vector2(7,5),2,1.3f);
            CreateRailEncounter(root.transform,warrior,"Lower east patrol",new Vector3(9,2.25f,0),new Vector3(9,2.4f,0),new Vector2(8,5),1,1.2f);
            CreateRailEncounter(root.transform,thrower,"Haulage watch",new Vector3(15,16.25f,0),new Vector3(15,16.4f,0),new Vector2(7,5),1,1.2f);
            CreateRailEncounter(root.transform,crow,"High lookout scavenger",new Vector3(8,31.5f,0),new Vector3(8,30.4f,0),new Vector2(8,6),1,1.2f);
            CreateRailEncounter(root.transform,warrior,"Far lookout guard",new Vector3(30,18.25f,0),new Vector3(30,18.4f,0),new Vector2(7,5),1,1.2f);
            ArchiveCache(root.transform,coin,"West dugout reserve","quiet-acre-west",new Vector3(-51,-.26f,0),15);
            ArchiveCache(root.transform,coin,"Palisade reserve","quiet-acre-palisade",new Vector3(-29,15.74f,0),25);
            ArchiveCache(root.transform,coin,"Far trench reserve","quiet-acre-east",new Vector3(22.1f,-.26f,0),20);
            ArchiveCache(root.transform,coin,"High lookout reserve","quiet-acre-lookout",new Vector3(27,37.74f,0),40);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        // Extend the already-authored Garrison end only, leaving original exits intact.
        scene=EditorSceneManager.OpenScene(P(battlements),OpenSceneMode.Single);roots=scene.GetRootGameObjects();root=roots.Single(x=>x.name=="Garrison Battlements");
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(x=>x.sceneToLoad==QuietAcreRoom))
        {
            g=roots.Single(x=>x.name=="Ground").GetComponentInChildren<Tilemap>();bounds=roots.Single(x=>x.name=="CameraBounds").GetComponent<PolygonCollider2D>();
            var f=g.GetTile(new Vector3Int(30,0,0));var w=g.GetTile(new Vector3Int(34,3,0));Undo.RegisterCompleteObjectUndo(g,"Extend the battlement path beyond the Ashen return");
            for(int y=1;y<=12;y++)g.SetTile(new Vector3Int(34,y,0),null);
            RailLedge(g,f,34,48,0);RailLedge(g,f,34,48,12);for(int y=1;y<=12;y++)g.SetTile(new Vector3Int(48,y,0),w);
            RefreshSyrupCollision(g);Fit(bounds,new Vector2(-87,-5),new Vector2(49,-5),new Vector2(49,23),new Vector2(-87,23));
            CreateDropfieldVista(root.transform,vista,new Vector3(41,9,0),15,25,false);
            AddFreightDoor(root.transform,door,new Vector3(44.4f,3.55f,0),new Vector3(40.8f,2.8f,0),QuietAcreRoom,battlements+"to"+QuietAcreRoom,QuietAcreRoom+"to"+battlements,false);
            CreateLabel(root.transform,"Quiet Acre branch sign",new Vector3(44,7.8f,0),"<color=#F3C77A>THE QUIET ACRE</color>\n<size=76%>Pip has gone ahead to the old field.</size>",font,outline,3.0f,11);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        scene=EditorSceneManager.OpenScene(P(crossroads),OpenSceneMode.Single);
        if(!scene.GetRootGameObjects().Any(r=>r.name=="Quiet Acre Crossroads return"))
        {
            root=NewObject("Quiet Acre Crossroads return",null,Vector3.zero);
            AddFreightDoor(root.transform,door,new Vector3(crossDoor,3.55f,0),new Vector3(-78.6f,2.8f,0),QuietAcreRoom,crossroads+"to"+QuietAcreRoom,QuietAcreRoom+"to"+crossroads,false);
            SetRegionDoorRequirement(root,QuietAcreRoom,QuietAcreReturn);
            CreateLabel(root.transform,"Quiet Acre return sign",new Vector3(crossDoor,6.8f,0),"<color=#F3C77A>QUIET ACRE</color>",font,outline,3.0f,8);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int idx=build.FindIndex(x=>x.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx].enabled=true;EditorBuildSettings.scenes=build.ToArray();
        EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        Debug.Log("QUIET ACRE AUTHORED: peaceful opening, original Pip dialogue, large regional play space, physical lift and earned Crossroads loop.");
    }
}
#endif
