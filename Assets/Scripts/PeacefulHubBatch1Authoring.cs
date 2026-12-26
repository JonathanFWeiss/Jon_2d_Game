#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using TMPro;

/// <summary>Four individually planned additions after the actual 13-room
/// survey. One-way shelves preserve walking below them on the original floor.</summary>
public static class PeacefulHubBatch1Authoring
{
    const string Sprites="Assets/Art/HubResidentsBatch1.png", Root="Peaceful resident area";
    sealed class Plan
    {
        public string scene,name,role,track,sprite,title,palette,body,edge;
        public float npcX,npcY,width;
        public (float left,float right,float top)[] decks;
        public Plan(string scene,string name,string role,string track,string sprite,string title,string palette,string body,string edge,float x,float y,float width,params (float,float,float)[] decks){this.scene=scene;this.name=name;this.role=role;this.track=track;this.sprite=sprite;this.title=title;this.palette=palette;this.body=body;this.edge=edge;npcX=x;npcY=y;this.width=width;this.decks=decks;}
    }
    static readonly Plan[] Plans={
        new Plan("Castle6","Darna","UNIFORM MENDER","darna-uniform-mender","DarnaMender","REPAIR LOFT","GarrisonTerrain","EarthStone","MossTop",-21.5f,6.8f,9f,(-29.4f,-27f,3f),(-26.75f,-24.2f,4.8f),(-23.9f,-19.5f,6.8f),(-17.9f,-16.9f,4.6f),(-16.85f,-15.6f,2.6f)),
        new Plan("CastleMillAnnex","Fenn","APPRENTICE MILLWRIGHT","fenn-millwright","FennMillwright","MILL WORKBENCH","GarrisonTerrain","EarthStone","MossTop",-56.5f,5f,10f,(-65.5f,-63f,3.1f),(-51.8f,-48.0f,5f),(-47.9f,-46.85f,3f)),
        new Plan("SyrupworksServiceTunnel","Rill","VALVE ATTENDANT","rill-valve-attendant","RillValveAttendant","INSPECTION CATWALK","SyrupworksTerrain","SteelBody","CopperTop",-58.1f,6.9f,9f,(-64f,-62.3f,3f),(-62.1f,-60.4f,4.9f),(-60.2f,-55.3f,6.9f),(-55.1f,-52.8f,4.8f),(-52.7f,-51.15f,2.8f)),
        new Plan("YeastRestOven","Oma","OVEN KEEPER","oma-oven-keeper","OmaOvenKeeper","WARM REST LOFT","YeastWarrensTerrain","YeaststoneBody","CrustTop",-41.6f,5.5f,8f,(-46.7f,-44.2f,3f),(-44f,-39.2f,5.5f),(-39f,-37.6f,3f))
    };
    [MenuItem("Tools/Opening Chapter/Author Four Peaceful Resident Areas")]
    static void AuthorAll()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty)return;
        var sprites=AssetDatabase.LoadAllAssetsAtPath(Sprites).OfType<Sprite>().ToArray();if(sprites.Length!=4){Debug.LogError("Import original four named resident sprites first.");return;}
        string previous=SceneManager.GetActiveScene().path,backup=Path.Combine("Backups","PeacefulResidentAreas1-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);
        int count=0;try{foreach(var p in Plans){var scenePath="Assets/Scenes/"+p.scene+".unity";File.Copy(scenePath,Path.Combine(backup,p.scene+".unity"),false);var scene=EditorSceneManager.OpenScene(scenePath,OpenSceneMode.Single);Author(scene,p,sprites.Single(x=>x.name==p.sprite));count++;}Debug.Log("FOUR PEACEFUL RESIDENT AREAS AUTHORED: "+count+" rooms. "+backup);}
        catch(Exception e){Debug.LogError("FOUR PEACEFUL RESIDENT AREAS FAILED: "+e+"; saved rooms="+count+"; backup "+backup);}
        finally{if(!string.IsNullOrEmpty(previous)&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(previous,OpenSceneMode.Single);}
    }
    static void Author(Scene scene,Plan p,Sprite npcArt)
    {
        T[] All<T>()where T:Component=>scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
        if(scene.GetRootGameObjects().Any(x=>x.name==Root))throw new InvalidOperationException(p.scene+" already has new resident area.");
        int doors=All<RoomTransition>().Count(x=>x.gameObject.activeInHierarchy);if(doors<3||All<EnemyBase>().Any(x=>x.gameObject.activeInHierarchy)||All<EnemyGauntletRoom>().Any(x=>x.gameObject.activeInHierarchy))throw new InvalidOperationException(p.scene+" no longer a peaceful hub.");
        var original=All<RoomTransition>().Cast<Component>().Concat(All<RoomEntryPoint>()).Concat(All<Checkpoint>()).Concat(All<PersistentConversation>()).Concat(All<NearbyDialogue>()).Concat(All<FieldDispatchBoard>()).ToDictionary(c=>c,c=>EditorJsonUtility.ToJson(c));
        var ground=All<Tilemap>().First(t=>t.GetComponent<TilemapCollider2D>()!=null);string terrain=EditorJsonUtility.ToJson(ground);var enclosure=All<RoomBoundaryEnclosure>().Single();
        var sourceBody=AssetDatabase.LoadAssetAtPath<Tile>($"Assets/Art/{p.palette}/{p.body}.asset")?.sprite;var sourceEdge=AssetDatabase.LoadAssetAtPath<Tile>($"Assets/Art/{p.palette}/{p.edge}.asset")?.sprite;
        if(sourceBody==null||sourceEdge==null||npcArt==null)throw new InvalidOperationException("Missing original sprite "+p.scene);
        Material mat=ground.GetComponent<TilemapRenderer>().sharedMaterial;var root=new GameObject(Root);SceneManager.MoveGameObjectToScene(root,scene);
        var oldAnchors=original.Keys.Where(x=>x is RoomEntryPoint||x is Checkpoint||x is RoomTransition).Select(x=>(Vector2)x.transform.position).ToArray();
        foreach(var d in p.decks)
        {
            float x=(d.left+d.right)/2,width=d.right-d.left,y=d.top;var center=new Vector2(x,y-.22f);
            if(!enclosure.ContainsPlayablePosition(new Vector2(x,y+2.6f),.2f)||width<.8f||oldAnchors.Any(a=>a.x>d.left-.38f&&a.x<d.right+.38f&&Mathf.Abs(a.y-y)<1.1f))throw new InvalidOperationException(p.scene+" proposed platform overlaps existing route marker or boundary: "+d);
            var deck=New(root.transform,$"Hub deck | {x:F2}",center);deck.layer=LayerMask.NameToLayer("Ground");
            var collider=deck.AddComponent<BoxCollider2D>();collider.size=new Vector2(width,.44f);collider.usedByEffector=true;
            var effector=deck.AddComponent<PlatformEffector2D>();effector.useOneWay=true;effector.useOneWayGrouping=true;effector.surfaceArc=90;effector.useSideFriction=false;effector.useSideBounce=false;
            SpriteAt(deck.transform,"Regional shelf body",new Vector2(x,y-.29f),sourceBody,new Vector2(width,.28f),mat,Color.white,0,true);
            SpriteAt(deck.transform,"Regional walking edge",new Vector2(x,y-.11f),sourceEdge,new Vector2(width,.22f),mat,Color.white,1,true);
            SpriteAt(root.transform,"Visual wall brace",new Vector2(x,(y+1f)/2f),sourceBody,new Vector2(.25f,Mathf.Max(.4f,y-1.02f)),mat,new Color(.5f,.55f,.57f),-3,true);
        }
        var npc=New(root.transform,p.name+", "+p.role.ToLowerInvariant(),new Vector2(p.npcX,p.npcY+1.03f));var sr=npc.AddComponent<SpriteRenderer>();sr.sprite=npcArt;sr.sortingLayerName="NPCs";sr.sortingOrder=3;npc.transform.localScale=Vector3.one*(2.12f/npcArt.bounds.size.y);
        var conv=npc.AddComponent<PersistentConversation>();var so=new SerializedObject(conv);so.FindProperty("conversationId").stringValue=p.track;so.FindProperty("interactionRadius").floatValue=2.0f;so.FindProperty("autoStartWhenNear").boolValue=false;so.ApplyModifiedPropertiesWithoutUndo();
        var label=All<TextMeshPro>().FirstOrDefault(x=>x.font!=null);if(label!=null){Label(root.transform,"Resident title",new Vector2(p.npcX,p.npcY+3.6f),p.title,label,p.width,3.2f);Label(root.transform,"Resident name",new Vector2(p.npcX,p.npcY+2.65f),p.name.ToUpperInvariant()+" · "+p.role,label,p.width,2.5f);}
        Props(root.transform,p,sourceBody,sourceEdge,mat);
        // Only reposition existing flavor labels whose actual prior placement
        // overlapped the optional new upper architecture. No wording changes.
        if(p.scene=="Castle6")MoveLabel(All<TextMeshPro>().SingleOrDefault(x=>x.name=="Garrison end"),new Vector2(-27.0f,8.65f));
        if(p.scene=="SyrupworksServiceTunnel")MoveLabel(All<TextMeshPro>().SingleOrDefault(x=>x.name=="Emergency consignment notice"),new Vector2(-68.0f,10.65f));
        Physics2D.SyncTransforms();
        if(original.Any(a=>EditorJsonUtility.ToJson(a.Key)!=a.Value)||EditorJsonUtility.ToJson(ground)!=terrain||All<RoomTransition>().Count(x=>x.gameObject.activeInHierarchy)!=doors)throw new InvalidOperationException(p.scene+" old marker/terrain data changed.");
        if(root.GetComponentsInChildren<BoxCollider2D>().Length!=p.decks.Length||root.GetComponentsInChildren<PlatformEffector2D>().Length!=p.decks.Length)throw new InvalidOperationException("Unexpected non-deck geometry in "+p.scene);
        EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot save "+p.scene);Debug.Log($"PEACEFUL HUB AUTHOR PASS: {p.scene} {p.decks.Length} optional one-way shelves, {p.name}, original {doors} doors, all previous story markers and physical tile data retained.");
    }
    static void Props(Transform root,Plan p,Sprite body,Sprite edge,Material mat)
    {
        Color wood=new Color(.55f,.43f,.29f),brass=new Color(.82f,.62f,.28f),cloth=new Color(.70f,.57f,.40f);float y=p.npcY,x=p.npcX;
        if(p.scene=="Castle6"){
            SpriteAt(root,"Mending worktable",new Vector2(x-1.6f,y+.63f),body,new Vector2(1.2f,.18f),mat,wood,1,false);foreach(float d in new[]{-2.02f,-1.18f})SpriteAt(root,"Table leg",new Vector2(x+d,y+.30f),body,new Vector2(.13f,.60f),mat,wood,0,false);
            for(int i=0;i<3;i++)SpriteAt(root,"Thread spool",new Vector2(x-1.95f+i*.33f,y+.81f),edge,new Vector2(.23f,.31f),mat,i%2==0?cloth:brass,2,false);
        }else if(p.scene=="CastleMillAnnex"){
            SpriteAt(root,"Measuring workbench",new Vector2(x-2.1f,y+.64f),body,new Vector2(2f,.16f),mat,wood,1,false);foreach(float d in new[]{-2.9f,-1.3f})SpriteAt(root,"Workbench brace",new Vector2(x+d,y+.3f),body,new Vector2(.17f,.62f),mat,wood,0,false);
            SpriteAt(root,"Straightedge",new Vector2(x-2.1f,y+.81f),edge,new Vector2(1.5f,.13f),mat,brass,2,false);for(int i=0;i<3;i++)SpriteAt(root,"Tool block",new Vector2(x+1.7f+i*.48f,y+.18f+i*.09f),body,new Vector2(.42f,.35f+i*.18f),mat,wood,1,false);
        }else if(p.scene=="SyrupworksServiceTunnel"){
            SpriteAt(root,"Valve rack crossbar",new Vector2(x-1.7f,y+1.25f),edge,new Vector2(1.55f,.20f),mat,brass,1,false);foreach(float d in new[]{-2.2f,-1.15f}){SpriteAt(root,"Copper tube",new Vector2(x+d,y+.65f),body,new Vector2(.20f,1.1f),mat,brass,0,false);SpriteAt(root,"Valve coupling",new Vector2(x+d,y+1.37f),edge,new Vector2(.38f,.38f),mat,brass,2,false);}
        }else{
            SpriteAt(root,"Warm bench",new Vector2(x+1.4f,y+.3f),body,new Vector2(1.4f,.24f),mat,wood,0,false);foreach(float d in new[]{.93f,1.87f})SpriteAt(root,"Bench legs",new Vector2(x+d,y+.125f),body,new Vector2(.15f,.25f),mat,wood,0,false);
            for(int i=0;i<3;i++)SpriteAt(root,"Folded linen",new Vector2(x-1.5f,y+.12f+i*.16f),edge,new Vector2(.75f-i*.06f,.14f),mat,cloth,1,false);
        }
    }
    [MenuItem("Tools/Opening Chapter/Polish Four Hub Shelf Side Clearance")]
    static void PolishOneWay()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.GetActiveScene().isDirty)return;
        string prior=SceneManager.GetActiveScene().path,backup=Path.Combine("Backups","HubShelfTopOnly-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);int n=0;
        foreach(var p in Plans){string path="Assets/Scenes/"+p.scene+".unity";File.Copy(path,Path.Combine(backup,p.scene+".unity"),false);var s=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var root=s.GetRootGameObjects().Single(g=>g.name==Root);foreach(var e in root.GetComponentsInChildren<PlatformEffector2D>()){e.surfaceArc=90;e.useSideBounce=false;e.useSideFriction=false;n++;}EditorSceneManager.MarkSceneDirty(s);EditorSceneManager.SaveScene(s);}
        Debug.Log($"HUB SHELF TOP-ONLY CLEARANCE APPLIED: {n} new effectors; top collision retained, side passage narrowed to top-facing normals. Original terrain and markers unchanged. {backup}");if(!string.IsNullOrEmpty(prior))EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);
    }
    static void MoveLabel(TextMeshPro label,Vector2 location){if(label==null)return;var r=label.rectTransform;Vector3 local=r.parent!=null?r.parent.InverseTransformPoint((Vector3)location):(Vector3)location;r.anchoredPosition+=new Vector2(local.x-r.localPosition.x,local.y-r.localPosition.y);EditorUtility.SetDirty(r);}
    static GameObject New(Transform parent,string name,Vector2 p){var o=new GameObject(name);o.transform.SetParent(parent,false);o.transform.position=p;return o;}
    static void SpriteAt(Transform parent,string name,Vector2 p,Sprite sprite,Vector2 size,Material mat,Color tint,int order,bool tiled){var o=New(parent,name,p);var sr=o.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sharedMaterial=mat;sr.color=tint;sr.sortingLayerName="Ground Structure";sr.sortingOrder=order;if(tiled){sr.drawMode=SpriteDrawMode.Tiled;sr.size=size;}else o.transform.localScale=new Vector3(size.x/sprite.bounds.size.x,size.y/sprite.bounds.size.y,1);}
    static void Label(Transform parent,string name,Vector2 p,string text,TextMeshPro sample,float width,float size){var o=New(parent,name,p);var t=o.AddComponent<TextMeshPro>();t.font=sample.font;t.fontSharedMaterial=sample.fontSharedMaterial;t.text=text;t.fontSize=size;t.alignment=TextAlignmentOptions.Center;t.rectTransform.sizeDelta=new Vector2(width,1f);t.color=new Color32(230,229,223,255);var r=o.GetComponent<MeshRenderer>();r.sortingLayerName="Foreground";r.sortingOrder=2;}
}
#endif
