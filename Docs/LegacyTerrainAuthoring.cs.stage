#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

/// <summary>Conservative visual-only pilot for the older curved/sloped source
/// tiles, unlike the flat regional overlays. Reuse the exact original sprite
/// silhouette and per-cell transform, but shade its body with original atlas
/// art. The saved source Tilemap and Collider remain unchanged.</summary>
public static class LegacyTerrainAuthoring
{
    const string Room="Assets/Scenes/Castle6.unity",Atlas="Assets/Art/GarrisonTerrainAtlas.png",MaterialPath="Assets/Art/GarrisonTerrain/LegacyGarrisonShapeMaterial.mat",Overlay="Original shape-preserving Garrison visuals";
    [MenuItem("Tools/Adventure QA/Pilot Legacy Garrison Shape Terrain")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var shader=Shader.Find("BreakfastWar/Legacy Terrain Masked");var atlas=AssetDatabase.LoadAssetAtPath<Texture2D>(Atlas);
        if(shader==null||!shader.isSupported||ShaderUtil.ShaderHasError(shader)||atlas==null){Debug.LogError("Legacy shape-mask material or original atlas unavailable or shader has errors.");return;}
        var previous=SceneManager.GetActiveScene().path;var scene=EditorSceneManager.OpenScene(Room,OpenSceneMode.Single);
        Undo.IncrementCurrentGroup();int undoGroup=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Legacy shape-preserving Garrison terrain");bool saved=false;
        try
        {
            var source=Ground(scene);var sr=source.GetComponent<TilemapRenderer>();var col=source.GetComponent<TilemapCollider2D>();
            ValidateGrid(source);
            string original=EditorJsonUtility.ToJson(source),physics=EditorJsonUtility.ToJson(col);
            var list=new System.Collections.Generic.List<Vector3Int>();
            foreach(var cell in source.cellBounds.allPositionsWithin)if(source.HasTile(cell))list.Add(cell);
            var cells=list.ToArray();
            if(cells.Length<100)throw new InvalidOperationException("Unexpectedly sparse Garrison source.");
            var backup=Path.Combine("Backups","LegacyGarrisonShape-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);File.Copy(Room,Path.Combine(backup,"Castle6.unity"),false);
            var mat=AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if(mat==null){mat=new Material(shader);AssetDatabase.CreateAsset(mat,MaterialPath);}else{Undo.RecordObject(mat,"Update original regional shape mask material");mat.shader=shader;}
            mat.SetTexture("_SurfaceTex",atlas);mat.SetColor("_EdgeTint",new Color(.78f,.80f,.63f));
            Vector3 origin=source.CellToWorld(Vector3Int.zero),dx=source.CellToWorld(Vector3Int.right)-origin,dy=source.CellToWorld(Vector3Int.up)-origin;
            mat.SetVector("_GridOrigin",new Vector4(origin.x,origin.y,0,0));mat.SetVector("_GridStep",new Vector4(dx.x,dy.y,0,0));
            EditorUtility.SetDirty(mat);
            var t=source.transform.parent.Find(Overlay);GameObject obj=t==null?new GameObject(Overlay):t.gameObject;
            if(t==null){Undo.RegisterCreatedObjectUndo(obj,"Add exact shape visual overlay");obj.transform.SetParent(source.transform.parent,false);Undo.AddComponent<Tilemap>(obj);Undo.AddComponent<TilemapRenderer>(obj);}
            obj.transform.localPosition=source.transform.localPosition;obj.transform.localRotation=source.transform.localRotation;obj.transform.localScale=source.transform.localScale;obj.transform.SetSiblingIndex(source.transform.GetSiblingIndex()+1);
            obj.layer=LayerMask.NameToLayer("Default");
            var over=obj.GetComponent<Tilemap>();var renderer=obj.GetComponent<TilemapRenderer>();
            Undo.RegisterCompleteObjectUndo(over,"Preserve all legacy sprite shapes and transforms exactly");
            over.ClearAllTiles();over.tileAnchor=source.tileAnchor;over.orientation=source.orientation;over.orientationMatrix=source.orientationMatrix;over.color=source.color;
            over.SetTiles(cells,cells.Select(cell=>source.GetTile(cell)).ToArray());
            foreach(var cell in cells){over.SetTileFlags(cell,TileFlags.None);over.SetTransformMatrix(cell,source.GetTransformMatrix(cell));over.SetColor(cell,source.GetColor(cell));}
            over.RefreshAllTiles();over.CompressBounds();
            renderer.sharedMaterial=mat;renderer.sortingLayerID=sr.sortingLayerID;renderer.sortingOrder=sr.sortingOrder;renderer.mode=sr.mode;renderer.enabled=true;
            Verify(source,over,mat);
            if(EditorJsonUtility.ToJson(source)!=original||EditorJsonUtility.ToJson(col)!=physics)throw new InvalidOperationException("Physical source was unexpectedly changed.");
            Undo.RecordObject(sr,"Hide the source preview only");sr.enabled=false;
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new IOException("Could not save Garrison shape pilot.");
            saved=true;Undo.CollapseUndoOperations(undoGroup);
            AssetDatabase.SaveAssets();
            Debug.Log("LEGACY GARRISON SHAPE PILOT PASSED: "+cells.Length+" exactly matching sprite silhouettes, colors and transforms; zero overlay colliders. Backup "+backup);
        }
        catch(Exception ex){if(!saved)Undo.RevertAllDownToGroup(undoGroup);Debug.LogError("LEGACY GARRISON SHAPE PILOT FAILED: "+ex);}
        finally{if(!string.IsNullOrEmpty(previous)&&SceneManager.GetActiveScene().path!=previous&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(previous,OpenSceneMode.Single);}
    }
    static Tilemap Ground(Scene scene)=>scene.GetRootGameObjects().Single(r=>r.name=="Ground").GetComponentsInChildren<Tilemap>(true).Single(t=>t.GetComponent<TilemapCollider2D>()!=null);
    static void ValidateGrid(Tilemap source)
    {
        Vector3 o=source.CellToWorld(Vector3Int.zero),x=source.CellToWorld(Vector3Int.right)-o,y=source.CellToWorld(Vector3Int.up)-o;
        if(source.layoutGrid==null||source.layoutGrid.cellLayout!=GridLayout.CellLayout.Rectangle||Mathf.Abs(x.y)>.001f||Mathf.Abs(y.x)>.001f||x.x<=0||y.y<=0||source.orientation!=Tilemap.Orientation.XY)throw new InvalidOperationException("Pilot only supports positively aligned rectangular XY grid.");
    }
    static void Verify(Tilemap source,Tilemap over,Material expected)
    {
        if(over==null||over.GetComponent<Collider2D>()!=null||over.GetComponent<Rigidbody2D>()!=null||over.GetComponent<TilemapRenderer>()?.sharedMaterial!=expected||over.transform.localPosition!=source.transform.localPosition||over.transform.localRotation!=source.transform.localRotation||over.transform.localScale!=source.transform.localScale||over.tileAnchor!=source.tileAnchor||over.orientation!=source.orientation||over.orientationMatrix!=source.orientationMatrix||over.color!=source.color)throw new InvalidOperationException("Unexpected overlay transform, collider or material.");
        int count=0,visible=0;
        foreach(var cell in source.cellBounds.allPositionsWithin)
        {
            if(!source.HasTile(cell))continue;count++;
            if(source.GetTile(cell)!=over.GetTile(cell)||source.GetSprite(cell)!=over.GetSprite(cell)||source.GetTransformMatrix(cell)!=over.GetTransformMatrix(cell)||source.GetColor(cell)!=over.GetColor(cell))throw new InvalidOperationException("Shape/transform/color mismatch at "+cell);
        }
        foreach(var cell in over.cellBounds.allPositionsWithin)if(over.HasTile(cell))visible++;
        if(count!=visible)throw new InvalidOperationException("Overlay includes extra cells.");
    }
    [MenuItem("Tools/Adventure QA/Validate Legacy Garrison Shape Terrain")]
    public static void ValidateMenu()=>ValidateSaved();
    public static bool ValidateSaved()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return false;
        var previous=SceneManager.GetActiveScene();var scene=SceneManager.GetSceneByPath(Room);bool added=!scene.IsValid()||!scene.isLoaded;
        try
        {
            if(added)scene=EditorSceneManager.OpenScene(Room,OpenSceneMode.Additive);
            var source=Ground(scene);var over=source.transform.parent.Find(Overlay)?.GetComponent<Tilemap>();var mat=AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if(mat==null||source.GetComponent<TilemapRenderer>().enabled||over==null||!over.GetComponent<TilemapRenderer>().enabled||mat.shader==null||!mat.shader.isSupported||ShaderUtil.ShaderHasError(mat.shader))throw new InvalidOperationException("Shape pilot not present or shader unsupported.");
            Verify(source,over,mat);Debug.Log("LEGACY GARRISON SHAPE VALIDATION PASSED.");return true;
        }
        catch(Exception ex){Debug.LogError("LEGACY GARRISON SHAPE VALIDATION FAILED: "+ex.Message);return false;}
        finally{if(added&&scene.IsValid()&&scene.isLoaded)EditorSceneManager.CloseScene(scene,true);if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}
    }
}
#endif
