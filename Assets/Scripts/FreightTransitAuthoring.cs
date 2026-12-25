#if UNITY_EDITOR
using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static partial class CastleOpeningAuthoring
{
    [MenuItem("Tools/Travel/Author Freight Registers")]
    static void AuthorFreightRegisters()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string artPath="Assets/Art/FreightTransitRegister.png";
        var importer=AssetImporter.GetAtPath(artPath) as TextureImporter;if(importer==null){Debug.LogError("Original freight register art missing");return;}
        importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Multiple;importer.spritePixelsPerUnit=100;importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.SaveAndReimport();
        importer=AssetImporter.GetAtPath(artPath) as TextureImporter;var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();var old=provider.GetSpriteRects().FirstOrDefault(s=>s.name=="FreightRegister");var slice=new SpriteRect{name="FreightRegister",rect=new Rect(260,0,670,1312),alignment=SpriteAlignment.Center,pivot=new Vector2(.5f,.5f),spriteID=old!=null?old.spriteID:GUID.Generate()};provider.SetSpriteRects(new[]{slice});provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(new[]{new SpriteNameFileIdPair(slice.name,slice.spriteID)});provider.Apply();importer.SaveAndReimport();
        var sprite=AssetDatabase.LoadAllAssetsAtPath(artPath).OfType<Sprite>().SingleOrDefault(s=>s.name=="FreightRegister");var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(sprite==null||font==null||outline==null){Debug.LogError("Freight register sprite or font missing");return;}
        foreach(var stop in FreightTransitStation.Stops)
        {
            string path="Assets/Scenes/"+stop.Scene+".unity";if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null){Debug.LogError("Missing register refuge: "+path);return;}
        }
        int authored=0;
        foreach(var stop in FreightTransitStation.Stops)
        {
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/"+stop.Scene+".unity",OpenSceneMode.Single);
            var roots=scene.GetRootGameObjects();var existing=roots.SelectMany(r=>r.GetComponentsInChildren<FreightTransitStation>(true)).ToArray();if(existing.Length>0&& (existing.Length!=1||existing[0].sceneId!=stop.Scene)){Debug.LogError("Duplicate/incorrect register: "+stop.Scene);return;}
            var ground=roots.SingleOrDefault(r=>r.name=="Ground")?.GetComponentInChildren<Tilemap>();var checkpoints=roots.SelectMany(r=>r.GetComponentsInChildren<Checkpoint>(true)).Where(c=>c.gameObject.activeInHierarchy&&c.RestoresHealth).ToArray();
            var position=new Vector3(stop.X,2.74f,0);if(ground==null||!ground.HasTile(ground.WorldToCell(new Vector3(stop.X,.25f,0)))||ground.HasTile(ground.WorldToCell(new Vector3(stop.X,2.3f,0)))||!checkpoints.Any(c=>Vector2.Distance(c.transform.position,position)<8))
            {Debug.LogError("Invalid safe register floor or refuge checkpoint in "+stop.Scene+" at "+position);return;}
            if(roots.SelectMany(r=>r.GetComponentsInChildren<RoomTransition>(true)).Any(d=>d.gameObject.activeInHierarchy&&Vector2.Distance(d.transform.position,position)<3.25f)){Debug.LogError("Register too close to doorway: "+stop.Scene);return;}
            if(existing.Length==1){if(Vector2.Distance(existing[0].transform.position,position)>.05f){Undo.RecordObject(existing[0].transform,"Adjust freight register clearance");existing[0].transform.position=position;EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;}continue;}
            var obj=NewObject("Neutral freight register",null,position);var station=Undo.AddComponent<FreightTransitStation>(obj);station.sceneId=stop.Scene;station.interactionRadius=2.5f;var entry=Undo.AddComponent<RoomEntryPoint>(obj);entry.entryId=stop.Entry;
            var art=NewObject("Original bronze freight register",obj.transform,new Vector3(stop.X,2.80f,0));var sr=Undo.AddComponent<SpriteRenderer>(art);sr.sprite=sprite;sr.sortingLayerName="Ground Structure";sr.sortingOrder=1;art.transform.localScale=Vector3.one*(3.6f/sprite.bounds.size.y);
            CreateLabel(obj.transform,"Freight register sign",new Vector3(stop.X,5.15f,0),"<color=#CFF4E3><b>FREIGHT REGISTER</b></color>\n<size=76%>T / R3: route ledger</size>",font,outline,2.8f,7f);
            CreateWarmLight(obj.transform,new Vector3(stop.X,4.15f,0),"Register lamp");EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;authored++;
        }
        Debug.Log("FREIGHT REGISTERS AUTHORED: "+authored+" new posts, "+FreightTransitStation.Stops.Count+" catalogued safe refuges. Physical registration only; no room graph links added.");
    }

    [MenuItem("Tools/Travel/Validate Freight Register Layout")]
    static void ValidateFreightRegisters()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var prior=SceneManager.GetActiveScene();var graph=SceneMapDataLoader.Load();var problems=new System.Collections.Generic.List<string>();
        foreach(var stop in FreightTransitStation.Stops)
        {
            if(graph==null||!graph.GetReachableSceneNames().Contains(stop.Scene)||!EditorBuildSettings.scenes.Any(s=>s.enabled&&s.path.EndsWith("/"+stop.Scene+".unity",StringComparison.Ordinal))){problems.Add(stop.Scene+": unavailable normal route");continue;}
            string path="Assets/Scenes/"+stop.Scene+".unity";var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.IsValid()||!scene.isLoaded;if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            try{
                var roots=scene.GetRootGameObjects();var posts=roots.SelectMany(r=>r.GetComponentsInChildren<FreightTransitStation>(true)).Where(r=>r.gameObject.activeInHierarchy).ToArray();var entries=roots.SelectMany(r=>r.GetComponentsInChildren<RoomEntryPoint>(true)).Where(e=>e.entryId==stop.Entry).ToArray();
                if(posts.Length!=1||entries.Length!=1||posts[0].sceneId!=stop.Scene||entries[0].gameObject!=posts[0].gameObject)problems.Add(stop.Scene+": missing unique physical arrival");
                else if(Vector2.Distance(posts[0].transform.position,new Vector2(stop.X,2.74f))>.1f)problems.Add(stop.Scene+": unexpected station position");
                if(roots.SelectMany(r=>r.GetComponentsInChildren<EnemyBase>(true)).Any(e=>e.gameObject.activeInHierarchy)||roots.SelectMany(r=>r.GetComponentsInChildren<EncounterActivationZone>(true)).Any(e=>e.gameObject.activeInHierarchy))problems.Add(stop.Scene+": active encounter in refuge");
            }finally{if(opened)EditorSceneManager.CloseScene(scene,true);}
        }
        if(prior.IsValid()&&prior.isLoaded)SceneManager.SetActiveScene(prior);
        if(problems.Count>0)Debug.LogError("FREIGHT REGISTER LAYOUT FAILED: "+string.Join("; ",problems));else Debug.Log("FREIGHT REGISTER LAYOUT PASSED: "+FreightTransitStation.Stops.Count+" safe, reachable, unique physical posts and arrival IDs.");
    }
}
#endif
