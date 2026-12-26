#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Scope: add four physical perimeter colliders behind authored
/// gameplay/doorways. Preserve existing scenes, terrain, markers and gates.
/// Pilot before applying to the rest of the 70-room graph.</summary>
public static class RoomBoundaryAuthoring
{
    const string Root="Campaign outer boundary enclosure",Folder="Assets/Art/HazardTerrain";
    static readonly string[] Pilot={"CastleStart","Castle2","Castle3","Castle6"};
    [MenuItem("Tools/Opening Chapter/Author Starter Boundary Pilot")]
    static void AuthorPilot()=>Apply(true);
    [MenuItem("Tools/Opening Chapter/Author Remaining Campaign Boundaries")]
    static void AuthorAll()=>Apply(false);
    [MenuItem("Tools/Opening Chapter/Tighten Excess Legacy Right Voids")]
    static void TightenLegacyRightVoids()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty)return;
        string prior=SceneManager.GetActiveScene().path,backup=Path.Combine("Backups","LegacyRightVoid-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);
        foreach(var name in new[]{"Castle2","Castle3"})File.Copy("Assets/Scenes/"+name+".unity",Path.Combine(backup,name+".unity"),false);
        try
        {
            foreach(var name in new[]{"Castle2","Castle3"})
            {
                var s=EditorSceneManager.OpenScene("Assets/Scenes/"+name+".unity",OpenSceneMode.Single);Physics2D.SyncTransforms();
                var e=All<RoomBoundaryEnclosure>(s).Single();var map=RoomMapAtlas.Get(name);var camera=s.GetRootGameObjects().Single(o=>o.name=="CameraBounds").GetComponent<PolygonCollider2D>();
                float right=map.ledges.Max(l=>l.x2)+2.5f;
                foreach(var m in All<RoomEntryPoint>(s))right=Mathf.Max(right,m.transform.position.x+2f);
                foreach(var cp in All<Checkpoint>(s).Where(x=>x.FixedRespawnAnchor!=null))right=Mathf.Max(right,cp.FixedRespawnAnchor.position.x+2f);
                foreach(var d in All<RoomTransition>(s))right=Mathf.Max(right,d.GetComponent<Collider2D>()!=null?d.GetComponent<Collider2D>().bounds.max.x+1.5f:d.transform.position.x+2f);
                foreach(var enemy in All<EnemyBase>(s).Where(x=>BestiaryCatalog.Resolve(x)!=null))right=Mathf.Max(right,enemy.transform.position.x+3f);
                foreach(var m in All<MovingPlatform2D>(s).Where(x=>x.gameObject.activeInHierarchy))foreach(var p in new[]{m.transform,m.waypoint1,m.waypoint2,m.waypoint3,m.waypoint4,m.waypoint5})if(p!=null)right=Mathf.Max(right,p.position.x+3f);
                foreach(var c in All<CoinPickup>(s).Where(x=>x.gameObject.activeInHierarchy))right=Mathf.Max(right,c.transform.position.x+1.5f);
                if(e.right-right<30||right<e.left+15)throw new InvalidOperationException(name+" expected a large redundant right-side camera void, actual proposed edge="+right+" old="+e.right);
                float old=e.right;float wallThickness=e.eastWall.size.x,width=right-e.left,midX=(right+e.left)/2,midY=(e.bottom+e.top)/2;
                e.right=right;
                Resize(e.eastWall,new Vector2(right+wallThickness/2,midY),new Vector2(wallThickness,e.top-e.bottom+2*wallThickness));
                Resize(e.floor,new Vector2(midX,e.bottom-wallThickness/2),new Vector2(width+2*wallThickness,wallThickness));
                Resize(e.ceiling,new Vector2(midX,e.top+wallThickness/2),new Vector2(width+2*wallThickness,wallThickness));
                e.fallGuard.transform.position=new Vector3(midX,e.bottom+.75f,0);e.fallGuard.size=new Vector2(width+1.5f,1.5f);
                for(int k=0;k<camera.pathCount;k++)
                {
                    var pts=camera.GetPath(k);for(int i=0;i<pts.Length;i++){var p=camera.transform.TransformPoint(pts[i]);if(p.x>right){p.x=right;pts[i]=camera.transform.InverseTransformPoint(p);}}camera.SetPath(k,pts);
                }
                Physics2D.SyncTransforms();if(!Validate(e,All<RoomEntryPoint>(s).Select(x=>(Vector2)x.transform.position).ToList()))throw new InvalidOperationException(name+" trimmed enclosure failed physical verification.");
                EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))throw new IOException("Cannot save "+name);
                Debug.Log($"LEGACY RIGHT VOID TIGHTENED: {name} from {old:F2} to {right:F2}, existing gameplay markers/actors retained; original camera left and all other edges unchanged.");
            }
        }
        catch(Exception ex){Debug.LogError("LEGACY RIGHT VOID FAILED: "+ex+" backup "+backup);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    static void Resize(BoxCollider2D c,Vector2 p,Vector2 size)
    {
        c.transform.position=p;c.size=size;var sr=c.GetComponentInChildren<SpriteRenderer>();sr.transform.localScale=new Vector3(size.x/sr.sprite.bounds.size.x,size.y/sr.sprite.bounds.size.y,1);
    }
    static void Apply(bool pilot)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty)return;
        int ground=LayerMask.NameToLayer("Ground");var shader=Shader.Find("BreakfastWar/Legacy Surface Presentation");
        if(ground<0||shader==null||!shader.isSupported||ShaderUtil.ShaderHasError(shader)){Debug.LogError("Boundary material/ground layer unavailable.");return;}
        var names=SceneMapDataLoader.Load().GetReachableSceneNames();
        var paths=EditorBuildSettings.scenes.Where(x=>x.enabled&&names.Contains(Path.GetFileNameWithoutExtension(x.path))&&(pilot?Pilot.Contains(Path.GetFileNameWithoutExtension(x.path)):!Pilot.Contains(Path.GetFileNameWithoutExtension(x.path)))).Select(x=>x.path).ToArray();
        string prior=SceneManager.GetActiveScene().path,backup=Path.Combine("Backups","PhysicalBoundaries-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);
        foreach(var p in paths)File.Copy(p,Path.Combine(backup,Path.GetFileName(p)),false);
        var report=new List<string>{"# Authored physical boundary backstops","","Only new exterior colliders and matching terrain presentation; original source colliders, doors, checkpoints and tilemaps unchanged. Physical fall trigger below original intentional hazard/swim volumes. Existing camera polygon is not changed.","","| Scene | Left | Right | Bottom | Top | protected markers |","| --- | ---: | ---: | ---: | ---: | ---: |"};int count=0;
        try
        {
            foreach(var path in paths)
            {
                var s=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);Physics2D.SyncTransforms();
                if(All<RoomBoundaryEnclosure>(s).Length!=0)throw new InvalidOperationException(s.name+" already has enclosure; no overlapping authoring.");
                var map=RoomMapAtlas.Get(s.name);if(map==null)throw new InvalidOperationException(s.name+" camera footprint unavailable.");
                float left=map.cameraMinX+.15f,right=map.cameraMaxX-.15f,top=map.cameraMaxY-.15f,bottom=map.cameraMinY-4f;
                var markers=new List<Vector2>();
                markers.AddRange(All<RoomEntryPoint>(s).Select(x=>(Vector2)x.transform.position));
                markers.AddRange(All<Checkpoint>(s).Where(x=>x.FixedRespawnAnchor!=null).Select(x=>(Vector2)x.FixedRespawnAnchor.position));
                foreach(var d in All<RoomTransition>(s))
                {
                    var c=d.GetComponent<Collider2D>();var b=c!=null?c.bounds:new Bounds(d.transform.position,Vector3.zero);
                    if(b.size.x>.01f&&b.size.y>.01f){markers.Add(b.min);markers.Add(b.max);}else markers.Add(d.transform.position);
                }
                foreach(var mover in All<MovingPlatform2D>(s).Where(x=>x.gameObject.activeInHierarchy))
                {
                    markers.Add(mover.transform.position);foreach(var p in new[]{mover.waypoint1,mover.waypoint2,mover.waypoint3,mover.waypoint4,mover.waypoint5})if(p!=null)markers.Add(p.position);
                }
                foreach(var w in All<SwimmableWater>(s).Where(x=>x.gameObject.activeInHierarchy))
                {var c=w.GetComponent<Collider2D>();if(c!=null&&c.bounds.max.x>left&&c.bounds.min.x<right)bottom=Mathf.Min(bottom,c.bounds.min.y-1.5f);}
                foreach(var w in All<WaterHazard>(s).Where(x=>x.gameObject.activeInHierarchy))
                {var c=w.GetComponent<Collider2D>();if(c!=null&&c.bounds.max.x>left&&c.bounds.min.x<right)bottom=Mathf.Min(bottom,c.bounds.min.y-1.5f);}
                foreach(var p in markers){left=Mathf.Min(left,p.x-1.5f);right=Mathf.Max(right,p.x+1.5f);bottom=Mathf.Min(bottom,p.y-3f);top=Mathf.Max(top,p.y+2f);}
                if(right-left<8||top-bottom<6||right-left>map.cameraMaxX-map.cameraMinX+55||top-bottom>map.cameraMaxY-map.cameraMinY+55)throw new InvalidOperationException(s.name+" boundary envelope suspicious: "+left+"/"+right+"/"+bottom+"/"+top);
                var square=All<WaterHazard>(s).Select(x=>x.GetComponent<SpriteRenderer>()?.sprite).FirstOrDefault(x=>x!=null);
                if(square==null)throw new InvalidOperationException(s.name+" missing original square basis.");
                var material=MaterialFor(WorldRegionCatalog.RegionFor(s.name),shader);
                var root=new GameObject(Root);SceneManager.MoveGameObjectToScene(root,s);var enclosure=root.AddComponent<RoomBoundaryEnclosure>();enclosure.left=left;enclosure.right=right;enclosure.bottom=bottom;enclosure.top=top;
                float width=right-left,height=top-bottom,midX=(left+right)/2,midY=(bottom+top)/2,thickness=3f;
                enclosure.westWall=Slab(root,"West outer rock",new Vector2(left-thickness/2,midY),new Vector2(thickness,height+2*thickness),ground,square,material);
                enclosure.eastWall=Slab(root,"East outer rock",new Vector2(right+thickness/2,midY),new Vector2(thickness,height+2*thickness),ground,square,material);
                enclosure.floor=Slab(root,"Lower containment rock",new Vector2(midX,bottom-thickness/2),new Vector2(width+2*thickness,thickness),ground,square,material);
                enclosure.ceiling=Slab(root,"Roof containment rock",new Vector2(midX,top+thickness/2),new Vector2(width+2*thickness,thickness),ground,square,material);
                var falling=new GameObject("Unreachable fall recovery");falling.transform.SetParent(root.transform,false);falling.transform.position=new Vector3(midX,bottom+.75f,0);falling.layer=LayerMask.NameToLayer("TriggerZones");
                enclosure.fallGuard=falling.AddComponent<BoxCollider2D>();enclosure.fallGuard.isTrigger=true;enclosure.fallGuard.size=new Vector2(width+1.5f,1.5f);falling.AddComponent<RoomBoundaryFallGuard>();
                Physics2D.SyncTransforms();if(!Validate(enclosure,markers))throw new InvalidOperationException(s.name+" new boundary geometry did not close corners/retain markers.");
                EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))throw new IOException("Could not save "+path);
                report.Add($"| {s.name} | {left:F2} | {right:F2} | {bottom:F2} | {top:F2} | {markers.Count} | ");count++;
            }
            AssetDatabase.SaveAssets();string file=Path.Combine("Docs","QA-PhysicalBoundaries-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".md");File.WriteAllLines(file,report);
            Debug.Log($"PHYSICAL BOUNDARY AUTHORING PASSED: {count}/{paths.Length} rooms; four continuous physical exterior walls, original regional art, bottom fallback, marker clearance. {file}; backup {backup}");
        }
        catch(Exception e){Debug.LogError("PHYSICAL BOUNDARY AUTHORING FAILED: "+e+" backup "+backup);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    static BoxCollider2D Slab(GameObject root,string name,Vector2 p,Vector2 size,int ground,Sprite sprite,Material mat)
    {
        var o=new GameObject(name);o.layer=ground;o.transform.SetParent(root.transform,false);o.transform.position=p;
        var c=o.AddComponent<BoxCollider2D>();c.size=size;c.isTrigger=false;
        var art=new GameObject("Original regional rock face");art.transform.SetParent(o.transform,false);art.transform.localScale=new Vector3(size.x/sprite.bounds.size.x,size.y/sprite.bounds.size.y,1);
        var sr=art.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sharedMaterial=mat;sr.sortingLayerName="Ground Structure";sr.sortingOrder=-2;sr.color=new Color(.84f,.87f,.92f,1);
        return c;
    }
    static Material MaterialFor(string region,Shader shader)
    {
        string name=region switch{"Donut Garrison"=>"Garrison","Syrupworks"=>"Syrupworks","Yeast Warrens"=>"YeastWarrens","Pancake Dropfields"=>"Dropfields","Waffle Archive"=>"WaffleArchive","Harvestworks"=>"Harvestworks","Export Gate"=>"ExportGate",_=>"Siege"};
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/"+name+"TerrainAtlas.png");if(texture==null)throw new InvalidOperationException("Missing original regional terrain "+name);
        string path=Folder+"/Boundary-"+name+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(mat==null){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}mat.SetFloat("_Mode",1);mat.SetTexture("_SurfaceTex",texture);EditorUtility.SetDirty(mat);return mat;
    }
    static bool Validate(RoomBoundaryEnclosure e,List<Vector2> markers)
    {
        var a=e.westWall.bounds;var b=e.eastWall.bounds;var f=e.floor.bounds;var t=e.ceiling.bounds;
        var walls=new[]{e.westWall,e.eastWall,e.floor,e.ceiling};
        return walls.All(x=>x!=null&&x.enabled&&!x.isTrigger&&x.gameObject.layer==LayerMask.NameToLayer("Ground")&&x.attachedRigidbody==null)&&a.Intersects(f)&&a.Intersects(t)&&b.Intersects(f)&&b.Intersects(t)&&e.fallGuard!=null&&e.fallGuard.isTrigger&&markers.All(p=>e.ContainsPlayablePosition(p,1.25f));
    }
    static T[] All<T>(Scene s)where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
}
#endif
