#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

/// <summary>Complete the four remaining shape-rich legacy rooms. Preserve
/// original scene colliders, every source cell and prior handcrafted regional
/// vista. One portrait panorama for Jellyworks, distinct archive art, and
/// existing original regional artwork for Signal Tower and Intake.</summary>
public static class LegacyRemainingArtAuthoring
{
    sealed class Plan
    {
        public readonly string Room,Art,Atlas,Folder;public readonly Color Tint,Edge;public readonly bool Single;
        public Plan(string room,string art,string atlas,string folder,Color tint,Color edge,bool single=false)
        {Room=room;Art="Assets/Art/"+art+".png";Atlas="Assets/Art/"+atlas+".png";Folder="Assets/Art/"+folder;Tint=tint;Edge=edge;Single=single;}
        public string ScenePath=>"Assets/Scenes/"+Room+".unity";
        public string MaterialPath=>Folder+"/Legacy"+Room+"Shape.mat";
    }
    static readonly Plan[] Rooms={
        new Plan("Castle4","SiegeLegacyBackdrop","SiegeTerrainAtlas","SiegeTerrain",new Color(.68f,.74f,.82f),new Color(.64f,.73f,.82f)),
        new Plan("Castle5","JellyworksOriginalBackdrop","SiegeTerrainAtlas","SiegeTerrain",new Color(.84f,.84f,.94f),new Color(.69f,.65f,.80f),true),
        new Plan("Castle7","SyrupworksBackdrop","SyrupworksTerrainAtlas","SyrupworksTerrain",new Color(.76f,.81f,.83f),new Color(.80f,.66f,.47f)),
        new Plan("Castle8","SkyArchiveOriginalBackdrop","SiegeTerrainAtlas","SiegeTerrain",new Color(.77f,.80f,.84f),new Color(.64f,.73f,.82f),true)
    };
    const string Overlay="Original shape-preserving remaining legacy visuals";
    const string Vista="Original regional legacy arrival panorama";
    static bool Clean=>!EditorApplication.isPlayingOrWillChangePlaymode&&!EditorApplication.isCompiling&&
        Enumerable.Range(0,SceneManager.sceneCount).All(i=>!SceneManager.GetSceneAt(i).isDirty);
    static Bounds Confiner(Scene scene)
    {
        var camera=scene.GetRootGameObjects().Single(r=>r.name=="CinemachineCamera").GetComponent<CinemachineConfiner2D>();
        if(camera==null||camera.BoundingShape2D==null)throw new InvalidOperationException("Missing actual camera confiner in "+scene.name);
        return camera.BoundingShape2D.bounds;
    }
    [MenuItem("Tools/Adventure QA/Author Remaining Original Legacy Castle Art")]
    static void Apply()
    {
        if(!Clean)return;
        var shader=Shader.Find("BreakfastWar/Legacy Terrain Masked");
        if(shader==null||!shader.isSupported||ShaderUtil.ShaderHasError(shader)){Debug.LogError("Original legacy shape shader unavailable.");return;}
        foreach(var p in Rooms)
        {
            var ti=AssetImporter.GetAtPath(p.Art) as TextureImporter;
            if(ti==null||AssetDatabase.LoadAssetAtPath<Texture2D>(p.Atlas)==null){Debug.LogError("Missing original art "+p.Art);return;}
            // Only the two fresh images are reimported; earlier original
            // regional art settings stay as previously authored.
            if(p.Room=="Castle5"||p.Room=="Castle8")
            {
                ti.textureType=TextureImporterType.Sprite;ti.spriteImportMode=SpriteImportMode.Single;ti.spritePixelsPerUnit=100;
                ti.filterMode=FilterMode.Point;ti.mipmapEnabled=false;ti.wrapMode=TextureWrapMode.Clamp;ti.textureCompression=TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
            }
        }
        string before=SceneManager.GetActiveScene().path;
        string backup=Path.Combine("Backups","RemainingLegacyArt-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);
        foreach(var p in Rooms)File.Copy(p.ScenePath,Path.Combine(backup,p.Room+".unity"),false);
        int count=0;
        try
        {
            foreach(var p in Rooms)
            {
                var scene=EditorSceneManager.OpenScene(p.ScenePath,OpenSceneMode.Single);
                count+=ApplyRoom(scene,p,shader);
                if(scene.isDirty&&!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot finalize "+p.Room);
            }
            AssetDatabase.SaveAssets();
            Debug.Log("REMAINING LEGACY ART PASSED: "+Rooms.Length+" rooms, "+count+" exact source silhouettes. Backup "+backup);
        }
        catch(Exception e){Debug.LogError("REMAINING LEGACY ART FAILED: "+e+"; backup "+backup);}
        finally{if(!string.IsNullOrEmpty(before)&&SceneManager.GetActiveScene().path!=before&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(before,OpenSceneMode.Single);}
    }
    static int ApplyRoom(Scene scene,Plan p,Shader shader)
    {
        var source=LegacyOpeningArtAuthoring.Ground(scene);var sr=source.GetComponent<TilemapRenderer>();var col=source.GetComponent<TilemapCollider2D>();
        var cave=scene.GetRootGameObjects().Single(r=>r.name=="CaveBackground");var oldRenderers=cave.GetComponentsInChildren<SpriteRenderer>(true);
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(p.Art);var atlas=AssetDatabase.LoadAssetAtPath<Texture2D>(p.Atlas);var bounds=Confiner(scene);
        if(sprite==null||atlas==null||oldRenderers.Length==0||cave.GetComponentsInChildren<Collider2D>(true).Length!=0||
           bounds.size.x<25||bounds.size.y<12||bounds.size.x>150||bounds.size.y>95||!sr.enabled||
           source.transform.parent.Find(Overlay)!=null||scene.GetRootGameObjects().Any(g=>g.name==Vista))
            throw new InvalidOperationException("Unexpected source or camera bounds: "+scene.name);
        Vector3 origin=source.CellToWorld(Vector3Int.zero),dx=source.CellToWorld(Vector3Int.right)-origin,dy=source.CellToWorld(Vector3Int.up)-origin;
        if(source.layoutGrid==null||source.layoutGrid.cellLayout!=GridLayout.CellLayout.Rectangle||
           Mathf.Abs(dx.y)>.001f||Mathf.Abs(dy.x)>.001f||dx.x<=0||dy.y<=0||source.orientation!=Tilemap.Orientation.XY)
            throw new InvalidOperationException("Unsupported legacy grid.");
        var cells=new List<Vector3Int>();
        foreach(var c in source.cellBounds.allPositionsWithin)
        {
            if(!source.HasTile(c))continue;
            if((source.GetTile(c) is Tile tile&&tile.gameObject!=null)||source.GetInstantiatedObject(c)!=null)throw new InvalidOperationException("Instanced source object at "+c);
            cells.Add(c);
        }
        if(cells.Count<100)throw new InvalidOperationException("Unexpected sparse source "+p.Room);
        string original=EditorJsonUtility.ToJson(source),physical=EditorJsonUtility.ToJson(col);
        // Existing vista objects two rooms away are original already; they
        // must not be disabled or moved. Snapshot direct serialization.
        var existing=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<SpriteRenderer>(true))
            .Where(r=>r.enabled&&r.sortingLayerName=="Background"&&r.sortingOrder>=5&&!r.transform.IsChildOf(cave.transform))
            .ToDictionary(r=>r,r=>EditorJsonUtility.ToJson(r));
        Undo.IncrementCurrentGroup();int undo=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Remaining original legacy art "+p.Room);bool saved=false;
        try
        {
            if(AssetDatabase.LoadAssetAtPath<Material>(p.MaterialPath)!=null)throw new InvalidOperationException("Material exists: "+p.MaterialPath);
            var mat=new Material(shader);AssetDatabase.CreateAsset(mat,p.MaterialPath);
            mat.SetTexture("_SurfaceTex",atlas);mat.SetColor("_EdgeTint",p.Edge);
            mat.SetVector("_GridOrigin",new Vector4(origin.x,origin.y,0,0));mat.SetVector("_GridStep",new Vector4(dx.x,dy.y,0,0));EditorUtility.SetDirty(mat);
            var obj=new GameObject(Overlay);Undo.RegisterCreatedObjectUndo(obj,"Add exact source silhouettes as original visuals");
            obj.transform.SetParent(source.transform.parent,false);obj.transform.localPosition=source.transform.localPosition;
            obj.transform.localRotation=source.transform.localRotation;obj.transform.localScale=source.transform.localScale;
            obj.transform.SetSiblingIndex(source.transform.GetSiblingIndex()+1);obj.layer=LayerMask.NameToLayer("Default");
            var t=Undo.AddComponent<Tilemap>(obj);var r=Undo.AddComponent<TilemapRenderer>(obj);
            t.tileAnchor=source.tileAnchor;t.orientation=source.orientation;t.orientationMatrix=source.orientationMatrix;t.color=source.color;
            t.SetTiles(cells.ToArray(),cells.Select(c=>source.GetTile(c)).ToArray());
            foreach(var c in cells){t.SetTileFlags(c,TileFlags.None);t.SetTransformMatrix(c,source.GetTransformMatrix(c));t.SetColor(c,source.GetColor(c));}
            t.RefreshAllTiles();t.CompressBounds();r.sharedMaterial=mat;r.sortingLayerID=sr.sortingLayerID;r.sortingOrder=sr.sortingOrder;r.mode=sr.mode;
            LegacyOpeningArtAuthoring.Verify(source,t,mat);
            if(EditorJsonUtility.ToJson(source)!=original||EditorJsonUtility.ToJson(col)!=physical)throw new InvalidOperationException("Original tilemap or collider changed.");
            Undo.RecordObject(sr,"Hide legacy surface renderer only");sr.enabled=false;

            var root=new GameObject(Vista);Undo.RegisterCreatedObjectUndo(root,"Add original regional legacy backdrop");
            float aspect=sprite.bounds.size.x/sprite.bounds.size.y;
            float height=Mathf.Max(28,bounds.size.y+6);float y=bounds.center.y;
            if(p.Room=="Castle4"||p.Room=="Castle8")
            {
                height=Mathf.Max(height,(bounds.max.y-2+3)/.659f,(2-bounds.min.y+3)/.341f);
                if(p.Single)height=Mathf.Max(height,(bounds.size.x+6)/aspect);
                y=2+height*.159f;
            }
            else if(p.Single)height=Mathf.Max(height,(bounds.size.x+6)/aspect);
            float width=height*aspect;int panels=p.Single?1:Mathf.CeilToInt((bounds.size.x+6)/width);
            float left=p.Single?bounds.center.x-width*.5f:bounds.min.x-3f;
            for(int i=0;i<panels;i++)
            {
                var panel=new GameObject("Original panorama panel "+(i+1));Undo.RegisterCreatedObjectUndo(panel,"Add contiguous original regional art");
                panel.transform.SetParent(root.transform,false);panel.transform.position=new Vector3(left+(i+.5f)*width,y,0);
                panel.transform.localScale=new Vector3(width/sprite.bounds.size.x,height/sprite.bounds.size.y,1);
                var sr2=Undo.AddComponent<SpriteRenderer>(panel);sr2.sprite=sprite;sr2.color=p.Tint;sr2.flipX=i%2==1;
                sr2.sortingLayerName="Background";sr2.sortingOrder=0; // preserve the existing upper/east authored vistas above it
            }
            foreach(var old in oldRenderers){Undo.RecordObject(old,"Hide cave renderer only");old.enabled=false;PrefabUtility.RecordPrefabInstancePropertyModifications(old);}
            LegacyOpeningArtAuthoring.VerifyVista(root,bounds,sprite);
            if(existing.Any(pair=>EditorJsonUtility.ToJson(pair.Key)!=pair.Value))throw new InvalidOperationException("An earlier original regional vista changed.");
            if(p.Room=="Castle5")
            {
                var label=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<TextMeshPro>(true)).Single(x=>x.name=="Jellyworks control sign");
                if(Vector2.Distance(label.rectTransform.anchoredPosition,new Vector2(-74,6.8f))>.02f)throw new InvalidOperationException("Unexpected Jellyworks control sign position.");
                Undo.RecordObject(label.rectTransform,"Clear title and pogo instructions above the Dash curtain");
                label.rectTransform.anchoredPosition=new Vector2(-74,8.35f);
            }
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot save "+p.Room);
            saved=true;Undo.CollapseUndoOperations(undo);
            Debug.Log("REMAINING LEGACY ROOM ART PASSED: "+p.Room+" "+cells.Count+" exact cells; "+panels+" panels; "+existing.Count+" prior vista renderers preserved.");
            return cells.Count;
        }
        catch{if(!saved)Undo.RevertAllDownToGroup(undo);throw;}
    }
    [MenuItem("Tools/Adventure QA/Validate Remaining Legacy Castle Art")]
    static void ValidateMenu()=>ValidateSaved();
    public static bool ValidateSaved()
    {
        if(!Clean)return false;var previous=SceneManager.GetActiveScene();
        try
        {
            foreach(var p in Rooms)
            {
                var scene=SceneManager.GetSceneByPath(p.ScenePath);bool added=!scene.IsValid()||!scene.isLoaded;
                try
                {
                    if(added)scene=EditorSceneManager.OpenScene(p.ScenePath,OpenSceneMode.Additive);
                    var source=LegacyOpeningArtAuthoring.Ground(scene);var over=source.transform.parent.Find(Overlay)?.GetComponent<Tilemap>();
                    var mat=AssetDatabase.LoadAssetAtPath<Material>(p.MaterialPath);var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(p.Art);
                    if(mat==null||mat.shader==null||!mat.shader.isSupported||ShaderUtil.ShaderHasError(mat.shader)||
                       source.GetComponent<TilemapRenderer>().enabled||over==null||!over.GetComponent<TilemapRenderer>().enabled)
                        throw new InvalidOperationException("Missing remaining legacy overlay "+p.Room);
                    LegacyOpeningArtAuthoring.Verify(source,over,mat);
                    LegacyOpeningArtAuthoring.VerifyVista(scene.GetRootGameObjects().Single(g=>g.name==Vista),Confiner(scene),sprite);
                }
                finally{if(added&&scene.IsValid()&&scene.isLoaded)EditorSceneManager.CloseScene(scene,true);}
            }
            Debug.Log("REMAINING LEGACY ART VALIDATION PASSED: four saved rooms.");return true;
        }
        catch(Exception e){Debug.LogError("REMAINING LEGACY ART VALIDATION FAILED: "+e);return false;}
        finally{if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}
    }
}
#endif
