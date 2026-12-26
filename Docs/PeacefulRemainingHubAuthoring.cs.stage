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

/// <summary>Eight individually planned additions after the actual 13-room
/// survey. One-way shelves preserve walking below them on the original floor.</summary>
public static class PeacefulRemainingHubAuthoring
{
    const string Root="Peaceful resident area";
    sealed class Plan
    {
        public string scene,name,role,track,sprite,title,palette,body,edge;
        public float npcX,npcY,width;
        public (float left,float right,float top)[] decks;
        public Plan(string scene,string name,string role,string track,string sprite,string title,string palette,string body,string edge,float x,float y,float width,params (float,float,float)[] decks){this.scene=scene;this.name=name;this.role=role;this.track=track;this.sprite=sprite;this.title=title;this.palette=palette;this.body=body;this.edge=edge;npcX=x;npcY=y;this.width=width;this.decks=decks;}
    }
    static readonly Plan[] Plans={
        new Plan("DropfieldDispatchLanding","Sedge","AIRMAIL BAG STITCHER","sedge-airmail-stitcher","SedgeStitcher","STITCHING YARD","DropfieldsTerrain","StormPlate","FrostTop",-63.0f,5.5f,10f,(-68f,-65.9f,3f),(-65.7f,-60.8f,5.5f),(-59.65f,-58.25f,3f)),
        new Plan("DropfieldWatchPost","Hollis","RETIRED LOOKOUT","hollis-lookout","HollisLookout","OBSERVATION WALK","DropfieldsTerrain","StormPlate","FrostTop",-51.5f,6.7f,9f,(-56f,-54.5f,3f),(-54.4f,-53.05f,4.8f),(-53f,-49.9f,6.7f),(-49.7f,-48.2f,4.6f),(-48.1f,-47f,2.7f)),
        new Plan("HarvestInspectionOffice","Nib","INSPECTION CLERK","nib-inspection-clerk","NibClerk","PAPERWORK MEZZANINE","HarvestworksTerrain","IronBody","MintTop",-58.0f,5.4f,10f,(-62f,-60.5f,3f),(-60.2f,-56f,5.4f),(-55.7f,-54.2f,3f)),
        new Plan("HarvestServiceOutlet","Rollin","MAINTENANCE PORTER","rollin-maintenance-porter","RollinPorter","PIPE MAINTENANCE LOFT","HarvestworksTerrain","IronBody","MintTop",-37.1f,5.6f,10f,(-41.8f,-39.8f,3f),(-39.6f,-35.1f,5.6f),(-35f,-33.8f,3f)),
        new Plan("HarvestFreightJunction","Tally","CARGO TALLY CLERK","tally-cargo-clerk","TallyClerk","CARGO RECORDS GALLERY","HarvestworksTerrain","IronBody","MintTop",-60.0f,6.9f,11f,(-68f,-66f,3f),(-65.8f,-63.5f,4.8f),(-63.3f,-57.2f,6.9f),(-57f,-54.7f,4.7f),(-54.5f,-53.2f,3f)),
        new Plan("ArchiveErasedAnnex","Mneme","KEEPER OF FORGOTTEN SHELVES","mneme-forgotten-shelves","MnemeKeeper","FORGOTTEN READING LOFT","WaffleArchiveTerrain","IndigoBinding","ParchmentTop",-65.0f,5.4f,12f,(-69f,-67.4f,3f),(-67.2f,-62.8f,5.4f),(-62.6f,-61.6f,3f)),
        new Plan("ArchiveQuillCourt","Parch","STUDENT READER","parch-student-reader","ParchReader","STUDY BALCONY","WaffleArchiveTerrain","IndigoBinding","ParchmentTop",-42.0f,6.8f,10f,(-50f,-47f,3f),(-46.8f,-45f,4.9f),(-44.8f,-39.2f,6.8f),(-39f,-36.8f,4.9f),(-36.6f,-34.2f,3f)),
        new Plan("ExportYard","Vera","RELIEF VOLUNTEER","vera-relief-volunteer","VeraVolunteer","RELIEF BALCONY","ExportGateTerrain","PortalBasalt","GoldTop",.7f,5.5f,10f,(-4f,-2f,3f),(-1.8f,3f,5.5f),(3.2f,4.7f,3f))
    };
    [MenuItem("Tools/Opening Chapter/Author Eight Remaining Peaceful Hubs")]
    static void AuthorAll()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty)return;
        var sprites=new[]{"Assets/Art/HubResidentsBatch2.png","Assets/Art/HubResidentsBatch3.png"}.SelectMany(AssetDatabase.LoadAllAssetsAtPath).OfType<Sprite>().ToArray();if(sprites.Length!=8){Debug.LogError("Import original eight named resident sprites first.");return;}
        string previous=SceneManager.GetActiveScene().path,backup=Path.Combine("Backups","PeacefulResidentAreasRemaining-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);
        int count=0;try{foreach(var p in Plans){var scenePath="Assets/Scenes/"+p.scene+".unity";File.Copy(scenePath,Path.Combine(backup,p.scene+".unity"),false);var scene=EditorSceneManager.OpenScene(scenePath,OpenSceneMode.Single);Author(scene,p,sprites.Single(x=>x.name==p.sprite));count++;}Debug.Log("EIGHT PEACEFUL RESIDENT AREAS AUTHORED: "+count+" rooms. "+backup);}
        catch(Exception e){Debug.LogError("EIGHT PEACEFUL RESIDENT AREAS FAILED: "+e+"; saved rooms="+count+"; backup "+backup);}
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
        if(p.scene=="HarvestFreightJunction")MoveLabel(All<TextMeshPro>().SingleOrDefault(x=>x.name=="Scratched freight register sign"),new Vector2(-67.8f,10.4f));
        if(p.scene=="ArchiveQuillCourt"){var board=All<FieldDispatchBoard>().SingleOrDefault();if(board!=null){var soBoard=new SerializedObject(board);var labelBoard=soBoard.FindProperty("statusLabel")?.objectReferenceValue as TMP_Text;if(labelBoard!=null){var r=labelBoard.rectTransform;r.anchoredPosition=new Vector2(r.anchoredPosition.x,2.55f);EditorUtility.SetDirty(r);}}}
        Physics2D.SyncTransforms();
        if(original.Any(a=>EditorJsonUtility.ToJson(a.Key)!=a.Value)||EditorJsonUtility.ToJson(ground)!=terrain||All<RoomTransition>().Count(x=>x.gameObject.activeInHierarchy)!=doors)throw new InvalidOperationException(p.scene+" old marker/terrain data changed.");
        if(root.GetComponentsInChildren<BoxCollider2D>().Length!=p.decks.Length||root.GetComponentsInChildren<PlatformEffector2D>().Length!=p.decks.Length)throw new InvalidOperationException("Unexpected non-deck geometry in "+p.scene);
        EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot save "+p.scene);Debug.Log($"PEACEFUL HUB AUTHOR PASS: {p.scene} {p.decks.Length} optional one-way shelves, {p.name}, original {doors} doors, all previous story markers and physical tile data retained.");
    }
    static void Props(Transform root,Plan p,Sprite body,Sprite edge,Material mat)
    {
        Color wood=new Color(.55f,.43f,.29f),brass=new Color(.82f,.62f,.28f),cloth=new Color(.70f,.57f,.40f),blue=new Color(.36f,.62f,.78f);float y=p.npcY,x=p.npcX;
        void S(string n,float dx,float dy,float w,float h,Color c,bool trim=false,int order=1)=>SpriteAt(root,n,new Vector2(x+dx,y+dy),trim?edge:body,new Vector2(w,h),mat,c,order,false);
        void Desk(float dx,float w){S("Workbench",dx,.62f,w,.17f,wood);S("Left leg",dx-w*.36f,.30f,.15f,.60f,wood);S("Right leg",dx+w*.36f,.30f,.15f,.60f,wood);}
        void Bench(float dx){S("Bench seat",dx,.34f,1.25f,.19f,wood);S("Bench leg",dx-.41f,.13f,.15f,.26f,wood);S("Bench leg",dx+.41f,.13f,.15f,.26f,wood);}
        switch(p.scene){
            case "DropfieldDispatchLanding": Desk(-1.55f,1.4f);S("Mailbag rack",1.45f,.85f,.12f,1.6f,wood);S("Rack crosspiece",1.45f,1.5f,1.0f,.12f,brass,true);S("Blue mailbag",1.20f,1.03f,.53f,.69f,blue);S("Folded mailbag",-1.55f,.8f,.65f,.30f,cloth);break;
            case "DropfieldWatchPost": S("Lookout tripod",1.40f,.58f,.18f,1.15f,wood);S("Telescope tube",1.40f,1.26f,1.2f,.26f,brass,true);S("Telescope lens",1.96f,1.26f,.17f,.38f,blue,true);Bench(-1.38f);break;
            case "HarvestInspectionOffice": Desk(-1.35f,1.35f);for(int i=0;i<4;i++)S("Unfiled inspection slips",-1.38f,.77f+i*.09f,.66f,.07f,cloth,true);S("Wobbly seat",1.25f,.35f,.55f,.13f,wood);S("Short chair leg",1.08f,.13f,.12f,.24f,wood);S("Chair back",1.45f,.64f,.12f,.68f,wood);break;
            case "HarvestServiceOutlet": S("Clean pipe upright",-1.6f,.68f,.24f,1.35f,brass);S("Clean pipe header",-1.18f,1.33f,1.0f,.18f,brass,true);S("Pressure gauge",-1.16f,1.53f,.38f,.38f,cloth,true);Bench(1.45f);break;
            case "HarvestFreightJunction": Desk(-1.8f,1.5f);S("Tally frame",-1.8f,1.12f,1.1f,.70f,wood);for(int i=0;i<4;i++){S("Abacus wire",-1.8f,.87f+i*.16f,1f,.045f,brass,true);S("Abacus beads",-2.02f+i*.12f,.87f+i*.16f,.30f,.10f,cloth,true);}S("Ledger crate",1.8f,.33f,.75f,.66f,wood);S("Thin ledger",1.8f,.74f,.72f,.15f,cloth,true);break;
            case "ArchiveErasedAnnex": S("Forgotten bookshelf",-1.45f,.20f,1.15f,.11f,wood);S("Forgotten bookshelf",-1.45f,.95f,1.15f,.11f,wood);for(int i=0;i<4;i++)S("Untitled spine",-1.86f+i*.23f,.56f,.17f,.58f,i%2==0?cloth:blue,true);S("Lantern stem",1.45f,.45f,.13f,.90f,wood);S("Lantern",1.45f,1.0f,.34f,.40f,brass,true);break;
            case "ArchiveQuillCourt": Desk(-1.55f,1.3f);for(int i=0;i<3;i++)S("Annotated book",-1.55f,.78f+i*.12f,.70f-i*.08f,.10f,i==1?blue:cloth,true);Bench(1.65f);break;
            case "ExportYard": Bench(-1.55f);Bench(1.60f);for(int i=0;i<3;i++)S("Folded relief blanket",1.60f,.50f+i*.16f,.76f-i*.05f,.14f,i%2==0?cloth:blue,true);break;
        }
    }
    static void MoveLabel(TextMeshPro label,Vector2 location){if(label==null)return;var r=label.rectTransform;Vector3 local=r.parent!=null?r.parent.InverseTransformPoint((Vector3)location):(Vector3)location;r.anchoredPosition+=new Vector2(local.x-r.localPosition.x,local.y-r.localPosition.y);EditorUtility.SetDirty(r);}
    static GameObject New(Transform parent,string name,Vector2 p){var o=new GameObject(name);o.transform.SetParent(parent,false);o.transform.position=p;return o;}
    static void SpriteAt(Transform parent,string name,Vector2 p,Sprite sprite,Vector2 size,Material mat,Color tint,int order,bool tiled){var o=New(parent,name,p);var sr=o.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sharedMaterial=mat;sr.color=tint;sr.sortingLayerName="Ground Structure";sr.sortingOrder=order;if(tiled){sr.drawMode=SpriteDrawMode.Tiled;sr.size=size;}else o.transform.localScale=new Vector3(size.x/sprite.bounds.size.x,size.y/sprite.bounds.size.y,1);}
    static void Label(Transform parent,string name,Vector2 p,string text,TextMeshPro sample,float width,float size){var o=New(parent,name,p);var t=o.AddComponent<TextMeshPro>();t.font=sample.font;t.fontSharedMaterial=sample.fontSharedMaterial;t.text=text;t.fontSize=size;t.alignment=TextAlignmentOptions.Center;t.rectTransform.sizeDelta=new Vector2(width,1f);t.color=new Color32(230,229,223,255);var r=o.GetComponent<MeshRenderer>();r.sortingLayerName="Foreground";r.sortingOrder=2;}
}
#endif
