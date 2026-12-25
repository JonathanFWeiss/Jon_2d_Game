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
    [MenuItem("Tools/Adventure QA/Polish Equalization Swim Lanes")]
    static void PolishEqualizationSwimLanes()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/SyrupworksEqualizationHall.unity",OpenSceneMode.Single);
        var g=scene.GetRootGameObjects().Single(x=>x.name=="Ground").GetComponentsInChildren<Tilemap>(true).Single(x=>x.GetComponent<TilemapCollider2D>()!=null);
        var f=g.GetTile(new Vector3Int(-64,-5,0));if(f==null)throw new InvalidOperationException("Equalization solid source tile missing.");
        Undo.RegisterCompleteObjectUndo(g,"Clear submerged upper pinch points and add physical rim exits");
        foreach(var l in new[]{(-61,-58),(-47,-44),(-3,1),(11,14)})for(int x=l.Item1;x<=l.Item2;x++)g.SetTile(new Vector3Int(x,12,0),null);
        for(int x=21;x<=23;x++)g.SetTile(new Vector3Int(x,14,0),null);
        RailLedge(g,f,-38,-36,13);RailLedge(g,f,20,23,13);
        RefreshSyrupCollision(g);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        Debug.Log("EQUALIZATION SWIM LANES POLISHED: four observed high-water pinch shelves cleared; two physical low-rim exits provide room to jump.");
    }
    [MenuItem("Tools/Adventure QA/Polish Equalization West Bank and Arrival Props")]
    static void PolishEqualizationWestBank()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/SyrupworksEqualizationHall.unity",OpenSceneMode.Single);
        var root=scene.GetRootGameObjects().Single(x=>x.name=="Syrupworks - Equalization Hall");
        var g=scene.GetRootGameObjects().Single(x=>x.name=="Ground").GetComponentsInChildren<Tilemap>(true).Single(x=>x.GetComponent<TilemapCollider2D>()!=null);
        if(!root.GetComponentsInChildren<MovingPlatform2D>(true).Any(x=>x.name=="Equalization west inspection hoist"))
        {
            var floor=g.GetTile(new Vector3Int(-64,-5,0));var tile=g.GetSprite(new Vector3Int(-64,-5,0));
            if(floor==null||tile==null||!g.HasTile(new Vector3Int(-73,2,0))||!g.HasTile(new Vector3Int(-71,13,0)))throw new InvalidOperationException("Unexpected west bank source before the scoped hoist correction.");
            Undo.RegisterCompleteObjectUndo(g,"Clear blocked west-bank stair and hoist shaft");
            g.SetTile(new Vector3Int(-73,2,0),null);g.SetTile(new Vector3Int(-71,13,0),null);
            foreach(var l in new[]{(-71,-68,4),(-77,-73,6),(-71,-68,8),(-77,-73,10)})for(int x=l.Item1;x<=l.Item2;x++)g.SetTile(new Vector3Int(x,l.Item3,0),null);
            foreach(var l in new[]{(-84,-80,7),(-82,-78,10),(-79,-75,12)})RailLedge(g,floor,l.Item1,l.Item2,l.Item3);
            RefreshSyrupCollision(g);
            NewLiftWorksMover(root.transform,tile,g.gameObject.layer,"Equalization west inspection hoist",new Vector2(-71.6f,2.5f),new Vector2(-71.6f,13.5f),2.3f);
            var hoist=root.GetComponentsInChildren<MovingPlatform2D>().Single(x=>x.name=="Equalization west inspection hoist");hoist.GetComponent<BoxCollider2D>().size=new Vector2(2.4f,1);hoist.GetComponent<SpriteRenderer>().size=new Vector2(2.4f,1);
            CreateLabel(root.transform,"West inspection hoist sign",new Vector3(-71.9f,9.0f,0),"<color=#F6D68E>INSPECTION HOIST</color>\n<size=76%>Ride to the west tank rim.</size>",font,outline,2.9f,11);
        }
        void Move(Transform t,Vector3 p){Undo.RecordObject(t,"Separate actual Equalization prop");t.position=p;PrefabUtility.RecordPrefabInstancePropertyModifications(t);}
        foreach(var r in new[]{("West tank rest",-49.6f,-2.65f),("Manifold rest",-23.2f,17.35f),("East tank rest",8.6f,-2.65f),("Rail return rest",32.5f,30.35f)})
            Move(root.GetComponentsInChildren<Checkpoint>(true).Single(x=>x.name==r.Item1).transform,new Vector3(r.Item2,r.Item3,0));
        Move(root.transform.Find("Old balance reserve"),new Vector3(-18.3f,17.74f,0));
        EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        // Only existing ORIGINAL backdrop presentation, not prior physical ground or connectors.
        void ResizeVista(string room,string rootName,Vector3 center,float w,float h,bool fill)
        {
            var s=EditorSceneManager.OpenScene("Assets/Scenes/"+room+".unity",OpenSceneMode.Single);var r=s.GetRootGameObjects().Single(x=>x.name==rootName);
            var sr=r.GetComponentsInChildren<SpriteRenderer>(true).Single(x=>x.sprite!=null&&x.sprite.name=="SyrupEqualizationBackdrop");
            Undo.RecordObject(sr.transform,"Extend original connector vista below camera edge");sr.transform.position=center;sr.transform.localScale=new Vector3(w/sr.sprite.bounds.size.x,h/sr.sprite.bounds.size.y,1);
            if(fill&&r.transform.Find("Equalization alcove dark foundation")==null)
            {
                var body=AssetDatabase.LoadAssetAtPath<Tile>("Assets/Art/SyrupworksTerrain/SteelBody.asset");if(body==null||body.sprite==null)throw new InvalidOperationException("Original Syrupworks foundation tile missing.");
                var source=s.GetRootGameObjects().Single(x=>x.name=="Ground").GetComponentsInChildren<Tilemap>(true).Single(x=>x.GetComponent<TilemapCollider2D>()!=null).GetComponent<TilemapRenderer>();
                var o=NewObject("Equalization alcove dark foundation",r.transform,new Vector3(23.5f,-2.5f,0));var visual=Undo.AddComponent<SpriteRenderer>(o);visual.sprite=body.sprite;visual.drawMode=SpriteDrawMode.Tiled;visual.size=new Vector2(15,5);visual.sharedMaterial=source.sharedMaterial;visual.sortingLayerID=source.sortingLayerID;visual.sortingOrder=source.sortingOrder-1;visual.color=new Color(.38f,.40f,.43f);
            }
            EditorSceneManager.MarkSceneDirty(s);EditorSceneManager.SaveScene(s);
        }
        ResizeVista("SyrupworksDecantingGallery","Syrupworks - Decanting Gallery",new Vector3(49.5f,31.5f,0),15,24,false);
        ResizeVista("SyrupworksRailhead","Syrupworks - North Railhead",new Vector3(23.5f,7,0),15,26,true);
        EditorSceneManager.OpenScene("Assets/Scenes/SyrupworksEqualizationHall.unity",OpenSceneMode.Single);
        Debug.Log("EQUALIZATION WEST BANK POLISHED: clear actual inspection hoist replaces obstructed staircase; separated controls, checkpoints and cache; original connector vistas extended visually.");
    }
}
#endif
