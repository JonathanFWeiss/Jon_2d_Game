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
    [MenuItem("Tools/Adventure QA/Author Field Dispatch Boards")]
    static void AuthorFieldDispatchBoards()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string path="Assets/Art/FieldDispatchBoard.png";var im=AssetImporter.GetAtPath(path) as TextureImporter;if(im==null){Debug.LogError("Original dispatch-board art missing.");return;}
        im.textureType=TextureImporterType.Sprite;im.spriteImportMode=SpriteImportMode.Single;im.spritePixelsPerUnit=100;im.maxTextureSize=2048;im.filterMode=FilterMode.Point;im.textureCompression=TextureImporterCompression.Uncompressed;im.mipmapEnabled=false;im.alphaIsTransparency=true;im.SaveAndReimport();
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");if(sprite==null||font==null||outline==null)return;
        int authored=0;
        foreach(var d in FieldDispatches.All)
        {
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/"+d.Scene+".unity",OpenSceneMode.Single);var roots=scene.GetRootGameObjects();var old=roots.SelectMany(g=>g.GetComponentsInChildren<FieldDispatchBoard>(true)).ToArray();if(old.Length==1&&old[0].dispatchId==d.Id)continue;if(old.Length!=0){Debug.LogError("Conflicting dispatch board in "+d.Scene);return;}
            var ground=roots.Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var cb=roots.Single(g=>g.name=="CameraBounds").GetComponent<PolygonCollider2D>();
            var floor=ground.GetTile(new Vector3Int(-64,0,0));var tile=ground.GetSprite(new Vector3Int(-64,0,0));
            var parent=NewObject("Field Dispatch - "+d.Id,null,Vector3.zero);bool extension=d.Scene=="Castle12"||d.Scene=="ArchiveQuillCourt";
            if(extension)
            {
                // The small transit and reading refuges are busy; keep new E
                // interactions well away from all existing doors and characters.
                int wallX=d.Scene=="Castle12"?-42:-49,newWall=wallX+12;var wall=ground.GetTile(new Vector3Int(wallX,3,0));if(floor==null||wall==null||tile==null){Debug.LogError("Dispatch refuge extension lacks terrain "+d.Scene);return;}
                Undo.RegisterCompleteObjectUndo(ground,"Open a quiet dispatch alcove");for(int y=1;y<=12;y++)ground.SetTile(new Vector3Int(wallX,y,0),null);RailLedge(ground,floor,wallX,newWall,0);RailLedge(ground,floor,wallX,newWall,12);for(int y=1;y<=12;y++)ground.SetTile(new Vector3Int(newWall,y,0),wall);RefreshSyrupCollision(ground);Undo.RecordObject(cb,"Dispatch alcove confiner");cb.pathCount=1;cb.SetPath(0,new[]{(Vector2)cb.transform.InverseTransformPoint(new Vector3(-87,-3,0)),(Vector2)cb.transform.InverseTransformPoint(new Vector3(newWall+1,-3,0)),(Vector2)cb.transform.InverseTransformPoint(new Vector3(newWall+1,13,0)),(Vector2)cb.transform.InverseTransformPoint(new Vector3(-87,13,0))});
                var panorama=AssetDatabase.LoadAssetAtPath<Sprite>(d.Scene=="Castle12"?"Assets/Art/FreightDepotBackdrop.png":"Assets/Art/WaffleArchiveBackdrop.png");if(panorama!=null){CreateDropfieldVista(parent.transform,panorama,new Vector3(wallX+6,5.8f,0),13,18,false);parent.GetComponentInChildren<SpriteRenderer>().color=new Color(.48f,.58f,.60f);}var jamb=NewObject("Dispatch alcove frame",parent.transform,new Vector3(wallX-.1f,6.5f,0));var frame=Undo.AddComponent<SpriteRenderer>(jamb);frame.sprite=tile;frame.drawMode=SpriteDrawMode.Tiled;frame.size=new Vector2(.9f,13);frame.sortingLayerName="Background";frame.sortingOrder=10;frame.color=new Color(.4f,.43f,.43f);
            }
            Vector3 pos=new Vector3(d.BoardX,2.74f,0);if(!ground.HasTile(ground.WorldToCell(new Vector3(d.BoardX,.25f,0)))||ground.HasTile(ground.WorldToCell(new Vector3(d.BoardX,2.3f,0)))||roots.SelectMany(g=>g.GetComponentsInChildren<RoomTransition>(true)).Any(r=>r.gameObject.activeInHierarchy&&Vector2.Distance(pos,r.transform.position)<5.6f)||roots.SelectMany(g=>g.GetComponentsInChildren<PersistentConversation>(true)).Any(r=>r.gameObject.activeInHierarchy&&Vector2.Distance(pos,r.transform.position)<5.8f))
            {Debug.LogError("Dispatch board interaction not safely isolated: "+d.Scene+" at "+pos);return;}
            var obj=NewObject(d.Poster+" dispatch board",parent.transform,pos);var board=Undo.AddComponent<FieldDispatchBoard>(obj);board.dispatchId=d.Id;board.radius=2f;var art=NewObject("Original field dispatch board",obj.transform,new Vector3(d.BoardX,2.8f,0));var sr=Undo.AddComponent<SpriteRenderer>(art);sr.sprite=sprite;sr.sortingLayerName="Ground Structure";sr.sortingOrder=2;art.transform.localScale=Vector3.one*(3.0f/sprite.bounds.size.y);board.boardArt=sr;
            var label=CreateLabel(obj.transform,"Dispatch status",new Vector3(d.BoardX,7.0f,0),"<color=#F3D7A1><b>"+d.Title+"</b></color>\n<size=76%>"+d.Poster+" | E / north</size>",font,outline,3.15f,10).GetComponent<TextMeshPro>();label.rectTransform.sizeDelta=new Vector2(14.5f,5.4f);board.statusLabel=label;
            CreateWarmLight(obj.transform,new Vector3(d.BoardX,4.4f,0),"Dispatch lamp");EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;authored++;
        }
        Debug.Log("FIELD DISPATCH BOARDS AUTHORED: "+authored+" new original boards, four optional character requests, two quiet refuge alcoves.");
    }
    [MenuItem("Tools/Adventure QA/Validate Field Dispatch Boards")]
    static void ValidateFieldDispatchBoards()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;var prior=SceneManager.GetActiveScene();var graph=SceneMapDataLoader.Load();var errors=new System.Collections.Generic.List<string>();
        if(FieldDispatches.All.Select(d=>d.Id).Distinct().Count()!=FieldDispatches.All.Count||FieldDispatches.All.Any(d=>d.Reward<=0||d.Objectives.Count==0))errors.Add("Dispatch catalog duplicates or incomplete entries");
        foreach(var d in FieldDispatches.All)
        {
            string path="Assets/Scenes/"+d.Scene+".unity";var s=SceneManager.GetSceneByPath(path);bool opened=!s.IsValid()||!s.isLoaded;if(opened)s=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            try{var roots=s.GetRootGameObjects();var boards=roots.SelectMany(g=>g.GetComponentsInChildren<FieldDispatchBoard>(true)).Where(b=>b.gameObject.activeInHierarchy).ToArray();if(!graph.GetReachableSceneNames().Contains(d.Scene)||boards.Length!=1||boards[0].dispatchId!=d.Id||Vector2.Distance(boards[0].transform.position,new Vector2(d.BoardX,2.74f))>.1f||boards[0].boardArt==null||boards[0].statusLabel==null)errors.Add(d.Scene+": missing unique original board");
                if(roots.SelectMany(g=>g.GetComponentsInChildren<RoomTransition>(true)).Any(r=>r.gameObject.activeInHierarchy&&Vector2.Distance(r.transform.position,new Vector2(d.BoardX,2.74f))<5.6f)||roots.SelectMany(g=>g.GetComponentsInChildren<PersistentConversation>(true)).Any(r=>r.gameObject.activeInHierarchy&&Vector2.Distance(r.transform.position,new Vector2(d.BoardX,2.74f))<5.8f))errors.Add(d.Scene+": competing E interaction");
                if(roots.SelectMany(g=>g.GetComponentsInChildren<EnemyBase>(true)).Any(e=>e.gameObject.activeInHierarchy))errors.Add(d.Scene+": live enemy near refuge board");
            }finally{if(opened)EditorSceneManager.CloseScene(s,true);}
        }
        if(prior.IsValid()&&prior.isLoaded)SceneManager.SetActiveScene(prior);if(errors.Count>0)Debug.LogError("FIELD DISPATCH LAYOUT FAILED: "+string.Join("; ",errors));else Debug.Log("FIELD DISPATCH LAYOUT PASSED: four unique reachable safe boards, isolated interaction clearances and original art.");
    }
}
#endif
