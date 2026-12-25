#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

/// <summary>Conservative original opening-room presentation, using the
/// verified shape-mask technique from Castle6. Physics and original tiles
/// are retained exactly. No camera, route, checkpoint or enemy changes.</summary>
public static class LegacyOpeningArtAuthoring
{
    const string Art = "Assets/Art/SiegeLegacyBackdrop.png";
    const string Atlas = "Assets/Art/SiegeTerrainAtlas.png";
    const string Overlay = "Original shape-preserving Siege visuals";
    const string Vista = "Original Siege Castle arched panorama";
    static readonly string[] Rooms = { "CastleStart", "Castle2", "Castle3" };
    static bool Clean => !EditorApplication.isPlayingOrWillChangePlaymode &&
        !EditorApplication.isCompiling && Enumerable.Range(0, SceneManager.sceneCount).All(i => !SceneManager.GetSceneAt(i).isDirty);
    static string PathFor(string n) => "Assets/Scenes/" + n + ".unity";
    static string MaterialFor(string n) => "Assets/Art/SiegeTerrain/Legacy" + n + "Shape.mat";

    [MenuItem("Tools/Adventure QA/Author Original Legacy Opening Castle Art")]
    static void Author()
    {
        if (!Clean) return;
        var shader = Shader.Find("BreakfastWar/Legacy Terrain Masked");
        var atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(Atlas);
        var importer = AssetImporter.GetAtPath(Art) as TextureImporter;
        if (shader == null || !shader.isSupported || ShaderUtil.ShaderHasError(shader) || atlas == null || importer == null)
        { Debug.LogError("Original Siege shader/atlas/panorama unavailable."); return; }
        importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100; importer.filterMode = FilterMode.Point; importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp; importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Art);
        if (sprite == null || sprite.bounds.size.y <= 0) { Debug.LogError("No original Siege panorama sprite."); return; }
        string previous = SceneManager.GetActiveScene().path;
        string backup = Path.Combine("Backups", "LegacyOpeningArt-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(backup);
        foreach (string n in Rooms) File.Copy(PathFor(n), Path.Combine(backup, n + ".unity"), false);
        int total = 0;
        try
        {
            foreach (string n in Rooms)
            {
                var scene = EditorSceneManager.OpenScene(PathFor(n), OpenSceneMode.Single);
                total += AuthorRoom(scene, shader, atlas, sprite);
                // Some Unity prefab overrides mark the opened scene dirty
                // after the first SaveScene; only this intended scene may save.
                if (scene.isDirty && !EditorSceneManager.SaveScene(scene)) throw new IOException("Cannot finalize " + n);
            }
            AssetDatabase.SaveAssets();
            Debug.Log("LEGACY OPENING ART PASSED: " + Rooms.Length + " rooms, " + total +
                " exact source silhouettes; original dark-backed panorama. Backup " + backup);
        }
        catch(Exception e) { Debug.LogError("LEGACY OPENING ART FAILED: " + e + "; source backup " + backup); }
        finally
        {
            if(!string.IsNullOrEmpty(previous) && SceneManager.GetActiveScene().path!=previous && !SceneManager.GetActiveScene().isDirty)
                EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);
        }
    }
    internal static Tilemap Ground(Scene s) => s.GetRootGameObjects().Single(g => g.name == "Ground")
        .GetComponentsInChildren<Tilemap>(true).Single(t => t.GetComponent<TilemapCollider2D>() != null);
    static int AuthorRoom(Scene scene, Shader shader, Texture2D atlas, Sprite sprite)
    {
        var source = Ground(scene); var sr = source.GetComponent<TilemapRenderer>(); var col = source.GetComponent<TilemapCollider2D>();
        var cave = scene.GetRootGameObjects().Single(g => g.name == "CaveBackground");
        var oldRenderers = cave.GetComponentsInChildren<SpriteRenderer>(true);
        var bounds = scene.GetRootGameObjects().Single(g => g.name == "CameraBounds").GetComponent<PolygonCollider2D>().bounds;
        if (oldRenderers.Length == 0 || cave.GetComponentsInChildren<Collider2D>(true).Length != 0 ||
            bounds.size.x < 30 || bounds.size.x > 400 || bounds.size.y < 10 || bounds.size.y > 90 ||
            source.transform.parent.Find(Overlay) != null || scene.GetRootGameObjects().Any(g => g.name == Vista))
            throw new InvalidOperationException("Unexpected legacy source or confiner in " + scene.name);
        Vector3 o = source.CellToWorld(Vector3Int.zero), dx = source.CellToWorld(Vector3Int.right) - o, dy = source.CellToWorld(Vector3Int.up) - o;
        if (source.layoutGrid == null || source.layoutGrid.cellLayout != GridLayout.CellLayout.Rectangle ||
            Mathf.Abs(dx.y) > .001f || Mathf.Abs(dy.x) > .001f || dx.x <= 0 || dy.y <= 0 || source.orientation != Tilemap.Orientation.XY)
            throw new InvalidOperationException("Unsupported grid in " + scene.name);
        var cells = new List<Vector3Int>();
        foreach (var cell in source.cellBounds.allPositionsWithin)
        {
            if (!source.HasTile(cell)) continue;
            if (source.GetTile(cell) is Tile tile && tile.gameObject != null) throw new InvalidOperationException("Source tile contains a GameObject at " + cell);
            if (source.GetInstantiatedObject(cell) != null) throw new InvalidOperationException("Source tile has an instantiated object at " + cell);
            cells.Add(cell);
        }
        if (cells.Count < 100) throw new InvalidOperationException("Unexpected sparse source.");
        string oldTilemap = EditorJsonUtility.ToJson(source), oldPhysics = EditorJsonUtility.ToJson(col);
        Undo.IncrementCurrentGroup(); int undo = Undo.GetCurrentGroup(); Undo.SetCurrentGroupName("Original legacy art " + scene.name);
        bool saved = false;
        try
        {
            string matPath = MaterialFor(scene.name);
            if (AssetDatabase.LoadAssetAtPath<Material>(matPath) != null) throw new InvalidOperationException("Material already exists: " + matPath);
            var mat = new Material(shader); AssetDatabase.CreateAsset(mat, matPath);
            mat.SetTexture("_SurfaceTex", atlas); mat.SetColor("_EdgeTint", new Color(.64f,.73f,.82f));
            mat.SetVector("_GridOrigin", new Vector4(o.x,o.y,0,0)); mat.SetVector("_GridStep",new Vector4(dx.x,dy.y,0,0));
            EditorUtility.SetDirty(mat);
            var go = new GameObject(Overlay); Undo.RegisterCreatedObjectUndo(go,"Add exact legacy shape visuals");
            go.transform.SetParent(source.transform.parent,false); go.transform.localPosition=source.transform.localPosition;
            go.transform.localRotation=source.transform.localRotation; go.transform.localScale=source.transform.localScale;
            go.transform.SetSiblingIndex(source.transform.GetSiblingIndex()+1); go.layer=LayerMask.NameToLayer("Default");
            var over=Undo.AddComponent<Tilemap>(go); var renderer=Undo.AddComponent<TilemapRenderer>(go);
            over.tileAnchor=source.tileAnchor; over.orientation=source.orientation; over.orientationMatrix=source.orientationMatrix; over.color=source.color;
            over.SetTiles(cells.ToArray(),cells.Select(c=>source.GetTile(c)).ToArray());
            foreach(var cell in cells){over.SetTileFlags(cell,TileFlags.None);over.SetTransformMatrix(cell,source.GetTransformMatrix(cell));over.SetColor(cell,source.GetColor(cell));}
            over.RefreshAllTiles();over.CompressBounds();
            renderer.sharedMaterial=mat;renderer.sortingLayerID=sr.sortingLayerID;renderer.sortingOrder=sr.sortingOrder;renderer.mode=sr.mode;
            Verify(source,over,mat);
            if(EditorJsonUtility.ToJson(source)!=oldTilemap||EditorJsonUtility.ToJson(col)!=oldPhysics)throw new InvalidOperationException("Source physics or tilemap changed.");
            Undo.RecordObject(sr,"Hide obsolete source renderer only");sr.enabled=false;

            var root=new GameObject(Vista);Undo.RegisterCreatedObjectUndo(root,"Add original wide arched panorama");
            // Align the painted horizon just behind the original west floor;
            // cover every camera bound, including the lowest visible corners.
            float horizon=2f, height=Mathf.Max(35f,(bounds.max.y-horizon+3f)/.659f,(horizon-bounds.min.y+3f)/.341f);
            float width=height*sprite.bounds.size.x/sprite.bounds.size.y;
            int count=Mathf.CeilToInt((bounds.size.x+6f)/width);
            float left=bounds.min.x-3f, y=horizon+height*.159f;
            for(int i=0;i<count;i++)
            {
                var panel=new GameObject("Arched wall "+(i+1));Undo.RegisterCreatedObjectUndo(panel,"Add original panorama panel");
                panel.transform.SetParent(root.transform,false);
                panel.transform.position=new Vector3(left+(i+.5f)*width,y,0);
                panel.transform.localScale=new Vector3(width/sprite.bounds.size.x,height/sprite.bounds.size.y,1);
                var r=Undo.AddComponent<SpriteRenderer>(panel);r.sprite=sprite;r.flipX=i%2==1;
                r.sortingLayerName="Background";r.sortingOrder=8;r.color=new Color(.68f,.74f,.82f);
            }
            foreach(var r in oldRenderers){Undo.RecordObject(r,"Hide cave renderers only");r.enabled=false;PrefabUtility.RecordPrefabInstancePropertyModifications(r);}
            VerifyVista(root,bounds,sprite);
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot save "+scene.name);
            saved=true;Undo.CollapseUndoOperations(undo);
            Debug.Log("LEGACY OPENING ROOM ART PASSED: "+scene.name+" "+cells.Count+" exact cells; camera bounds "+bounds+", "+count+" original background panels.");
            return cells.Count;
        }
        catch { if(!saved)Undo.RevertAllDownToGroup(undo);throw; }
    }
    internal static void Verify(Tilemap source,Tilemap over,Material expected)
    {
        if(over==null||over.GetComponentsInChildren<Collider2D>(true).Length!=0||over.GetComponentsInChildren<Rigidbody2D>(true).Length!=0||
           over.GetComponent<TilemapRenderer>()?.sharedMaterial!=expected||over.transform.localPosition!=source.transform.localPosition||
           over.transform.localRotation!=source.transform.localRotation||over.transform.localScale!=source.transform.localScale||
           over.tileAnchor!=source.tileAnchor||over.orientation!=source.orientation||over.orientationMatrix!=source.orientationMatrix||over.color!=source.color)
            throw new InvalidOperationException("Legacy overlay transform/material/physics mismatch.");
        int a=0,b=0;
        foreach(var cell in source.cellBounds.allPositionsWithin)
        {
            if(!source.HasTile(cell))continue;a++;
            if(source.GetTile(cell)!=over.GetTile(cell)||source.GetSprite(cell)!=over.GetSprite(cell)||
               source.GetTransformMatrix(cell)!=over.GetTransformMatrix(cell)||source.GetColor(cell)!=over.GetColor(cell))
                throw new InvalidOperationException("Legacy shape mismatch at "+cell);
        }
        foreach(var cell in over.cellBounds.allPositionsWithin)if(over.HasTile(cell))b++;
        if(a!=b)throw new InvalidOperationException("Legacy shape count mismatch.");
    }
    internal static void VerifyVista(GameObject root,Bounds confiner,Sprite sprite)
    {
        if(root==null||root.GetComponentsInChildren<Collider2D>(true).Length!=0)throw new InvalidOperationException("Invalid original panorama root.");
        var renderers=root.GetComponentsInChildren<SpriteRenderer>(true).OrderBy(r=>r.bounds.min.x).ToArray();
        if(renderers.Length<1||renderers.Any(r=>!r.enabled||r.sprite!=sprite||r.bounds.min.y>confiner.min.y-.5f||r.bounds.max.y<confiner.max.y+.5f))
            throw new InvalidOperationException("Original art is not vertically covering camera bounds.");
        if(renderers[0].bounds.min.x>confiner.min.x-.5f||renderers[renderers.Length-1].bounds.max.x<confiner.max.x+.5f)
            throw new InvalidOperationException("Original art is not horizontally covering camera bounds.");
        for(int i=1;i<renderers.Length;i++)if(Mathf.Abs(renderers[i-1].bounds.max.x-renderers[i].bounds.min.x)>.05f)throw new InvalidOperationException("Backdrop seam.");
    }
    [MenuItem("Tools/Adventure QA/Validate Legacy Opening Castle Art")]
    static void ValidateMenu()=>ValidateSaved();
    public static bool ValidateSaved()
    {
        if(!Clean)return false;
        var previous=SceneManager.GetActiveScene();var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Art);
        try
        {
            foreach(string n in Rooms)
            {
                var scene=SceneManager.GetSceneByPath(PathFor(n));bool added=!scene.IsValid()||!scene.isLoaded;
                try
                {
                    if(added)scene=EditorSceneManager.OpenScene(PathFor(n),OpenSceneMode.Additive);
                    var source=Ground(scene);var over=source.transform.parent.Find(Overlay)?.GetComponent<Tilemap>();
                    var mat=AssetDatabase.LoadAssetAtPath<Material>(MaterialFor(n));
                    if(mat==null||mat.shader==null||!mat.shader.isSupported||ShaderUtil.ShaderHasError(mat.shader)||
                       source.GetComponent<TilemapRenderer>().enabled||over==null||!over.GetComponent<TilemapRenderer>().enabled)
                        throw new InvalidOperationException("Source overlay missing in "+n);
                    Verify(source,over,mat);
                    VerifyVista(scene.GetRootGameObjects().Single(r=>r.name==Vista),scene.GetRootGameObjects().Single(r=>r.name=="CameraBounds").GetComponent<PolygonCollider2D>().bounds,sprite);
                    if(scene.GetRootGameObjects().Single(r=>r.name=="CaveBackground").GetComponentsInChildren<SpriteRenderer>(true).Any(r=>r.enabled))throw new InvalidOperationException("Old cave visuals still enabled.");
                }
                finally {if(added&&scene.IsValid()&&scene.isLoaded)EditorSceneManager.CloseScene(scene,true);}
            }
            Debug.Log("LEGACY OPENING CASTLE ART VALIDATION PASSED: 3 saved rooms.");return true;
        }
        catch(Exception e){Debug.LogError("LEGACY OPENING CASTLE ART VALIDATION FAILED: "+e);return false;}
        finally{if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}
    }
}
#endif
