#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

/// <summary>Authored source-specific optional service-span and two real, mapped
/// doors. Preserves the original physical tilemap, old doorways and rest points.</summary>
public static class Draft3AgnesLaterAuthoring
{
    const string Castle="Assets/Scenes/CastleStart.unity",Export="Assets/Scenes/ExportCatchWorks.unity";
    const string RootName="Draft3 Agnes later service span";
    const string Permit=Draft3AgnesLaterVisit.ShortcutPermit;
    [MenuItem("Tools/Draft 3 Opening/Author Agnes Later Service Span")]
    public static void Author()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))
        {Debug.LogError("Save existing scenes and stop Play Mode before source authoring.");return;}
        var prior=SceneManager.GetActiveScene().path;
        string backup=Path.Combine("Backups","Draft3AgnesLaterAuthoring-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(backup);
        foreach(string file in new[]{Castle,Export,"Assets/Resources/SceneNetworkMap.json","Assets/Resources/RoomFootprints.json"})
            File.Copy(file,Path.Combine(backup,Path.GetFileName(file)),false);
        try{
            var castle=EditorSceneManager.OpenScene(Castle,OpenSceneMode.Single);
            if(Find(RootName)!=null)throw new InvalidOperationException("Already authored; inspect existing root rather than duplicating.");
            var original=Find("Agnes original bridge sprite");var near=Find("Agnes near bank");var far=Find("Agnes far bank");
            var originalLabel=Find("Drawbridge name");
            if(original==null||near==null||far==null||originalLabel==null)throw new InvalidOperationException("Original Agnes scene anchors missing.");
            var tilemap=LegacyOpeningArtAuthoring.Ground(castle);
            string terrainBefore=EditorJsonUtility.ToJson(tilemap);
            int restBefore=castle.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Checkpoint>(true)).Count();
            int doorBefore=castle.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<RoomTransition>(true)).Count();
            // Original west wall occupies x[-83,-82] above the floor. Preserve it; the optional elevated service shelf is on the accessible east bank.
            // Fail closed if the existing east bank samples are no longer solid.
            if(tilemap.GetTile(new Vector3Int(-80,0,0))==null||tilemap.GetTile(new Vector3Int(-78,0,0))==null)
                throw new InvalidOperationException("East-bank service-span survey changed.");
            var tile=AssetDatabase.LoadAssetAtPath<Tile>("Assets/Art/SiegeTerrain/SilverTop.asset")?.sprite;
            var source=Resources.Load<GameObject>("Draft3OpeningCinematic")?.GetComponent<Draft3OpeningCinematic>();
            var font=UnityEngine.Object.FindAnyObjectByType<TextMeshPro>();
            if(tile==null||source==null||source.pip==null||source.thrower==null||font==null)throw new InvalidOperationException("Original authored art or font missing.");
            var root=Make(null,RootName,Vector3.zero);
            var visit=root.AddComponent<Draft3AgnesLaterVisit>();
            var span=Make(root.transform,"Old service span",new Vector3(-79.10f,8.65f,0));
            var spanVisual=span.AddComponent<SpriteRenderer>();spanVisual.sprite=tile;spanVisual.drawMode=SpriteDrawMode.Tiled;spanVisual.size=new Vector2(3.5f,.35f);spanVisual.color=new Color(.84f,.72f,.45f);spanVisual.sortingLayerName="Ground Structure";spanVisual.sortingOrder=2;
            var deck=Make(span.transform,"Actual lowered service span collision",span.transform.position);
            deck.layer=LayerMask.NameToLayer("Ground");var collision=deck.AddComponent<BoxCollider2D>();collision.size=new Vector2(3.5f,.35f);
            deck.SetActive(false); // the original normal path stays physically untouched while span is raised
            var moat=Make(deck.transform,"Empty moat grounded approach",deck.transform.position+Vector3.up*1.45f);
            var sensor=moat.AddComponent<BoxCollider2D>();sensor.isTrigger=true;sensor.size=new Vector2(3.3f,2.35f);
            var arrivalCue=moat.AddComponent<Draft3AgnesMoatArrival>();var cueSo=new SerializedObject(arrivalCue);Ref(cueSo,"physicalSpan",collision);cueSo.ApplyModifiedPropertiesWithoutUndo();
            var weight=Make(root.transform,"Agnes service counterweight",new Vector3(-80.55f,2.35f,0));
            var mechanism=weight.AddComponent<SpriteRenderer>();mechanism.sprite=tile;mechanism.color=new Color(.80f,.61f,.31f);mechanism.sortingLayerName="Ground Structure";mechanism.sortingOrder=2;weight.transform.localScale=new Vector3(.65f,.7f,1);
            var label=Label(root.transform,"Agnes counterweight prompt",new Vector3(-81.0f,4.2f,0),"MILLHAND SERVICE SPAN",font,6.5f,2.5f);
            var pull=weight.AddComponent<MillhandPullSwitch>();var config=new SerializedObject(pull);
            Set(config,"persistentId","agnes-optional-service-span");Set(config,"controlName","MILLHAND SERVICE SPAN");
            Ref(config,"statusLabel",label);Ref(config,"movingLoad",span.transform);
            config.FindProperty("pulledLocalPosition").vector3Value=new Vector3(-79.10f,4.325f,0);
            config.FindProperty("pullSpeed").floatValue=2.5f;config.FindProperty("interactionRadius").floatValue=1.35f;
            var reveal=config.FindProperty("revealAfterPull");reveal.arraySize=1;reveal.GetArrayElementAtIndex(0).objectReferenceValue=deck;config.ApplyModifiedPropertiesWithoutUndo();
            // New optional room link is serialized active for graph baking and hidden/gated at runtime.
            var outbound=Door(root.transform,"Agnes old service span to Catch Works",new Vector3(-77.65f,6.70f,0),"ExportCatchWorks","AgnesSpanToCatchWorks");
            Entry(root.transform,"Catch Works to Agnes span arrival",new Vector3(-78.35f,6.24f,0),"CatchWorksToAgnesSpan");
            var status=Label(root.transform,"Old service span status",new Vector3(-77.65f,9.35f,0),"OLD SERVICE SPAN",font,7.5f,3.2f);
            var evening=Actor(root.transform,"Pip chalks the rectangle",new Vector3(-81.3f,2.2f,0),source.pip,Draft3AgnesLaterVisit.EveningTrack,2.2f,false);
            var hob=Actor(root.transform,"Hob on relief duty",new Vector3(-80.25f,5.65f,0),source.thrower,Draft3AgnesLaterVisit.HobTrack,1.9f,false);
            hob.AddComponent<Draft3AgnesTollbooth>();if(hob.transform.childCount>0)hob.transform.GetChild(0).localScale*=.68f;
            var returnTalk=Actor(root.transform,"Agnes returns from the pictures",new Vector3(-78.35f,2.65f,0),null,Draft3AgnesLaterVisit.ReturnTrack,1.6f,false);
            var front=Actor(root.transform,"Pip picks up theatre tickets",new Vector3(-81.3f,2.2f,0),source.pip,Draft3AgnesLaterVisit.FrontTrack,2.2f,false);
            var critic=Actor(root.transform,"Agnes crossing critic",new Vector3(-78.35f,2.65f,0),null,Draft3AgnesLaterVisit.CriticTrack,1.55f,true);
            var criticPip=Make(root.transform,"Pip on the wall for critic exchange",new Vector3(-81.45f,4.15f,0));
            var criticArt=criticPip.AddComponent<SpriteRenderer>();criticArt.sprite=source.pip;criticArt.sortingLayerName="Ground Structure";criticArt.sortingOrder=3;criticPip.transform.localScale=Vector3.one*(2.0f/source.pip.bounds.size.y);
            var hat=Make(original.transform,"Paper admiral hat",original.transform.position+new Vector3(.25f,1.05f,0));
            hat.AddComponent<Draft3AgnesPaperHat>();
            evening.AddComponent<Draft3AgnesLaterScenicStage>();front.AddComponent<Draft3AgnesLaterScenicStage>();
            var target=Make(root.transform,"Agnes departure destination",original.transform.position+new Vector3(0,13f,0));
            var so=new SerializedObject(visit);
            Ref(so,"originalBridgeBody",original);Ref(so,"originalBridgeLabel",originalLabel);Ref(so,"originalNearTalk",near);Ref(so,"originalFarTalk",far);
            Ref(so,"eveningActor",evening);Ref(so,"hobActor",hob);Ref(so,"returnedActor",returnTalk);Ref(so,"frontActor",front);Ref(so,"criticActor",critic);Ref(so,"criticPip",criticPip);Ref(so,"paperHat",hat);
            Ref(so,"serviceCounterweight",pull);Ref(so,"serviceSpan",span.transform);Ref(so,"spanCollider",collision);Ref(so,"shortcutStatus",status);Ref(so,"counterweightPrompt",label);Ref(so,"shortcutEntrance",outbound);Ref(so,"bridgeDepartureTarget",target.transform);so.ApplyModifiedPropertiesWithoutUndo();
            if(EditorJsonUtility.ToJson(tilemap)!=terrainBefore||castle.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Checkpoint>(true)).Count()!=restBefore||
                castle.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<RoomTransition>(true)).Count()!=doorBefore+1)throw new InvalidOperationException("Unexpected physical terrain, rest, or route count changes.");
            EditorSceneManager.MarkSceneDirty(castle);EditorSceneManager.SaveScene(castle);

            var export=EditorSceneManager.OpenScene(Export,OpenSceneMode.Single);
            if(Find("Agnes span return to Castle")!=null)throw new InvalidOperationException("Return door already authored.");
            var exportRoot=Make(null,"Draft3 Agnes service shortcut return",Vector3.zero);
            var back=Door(exportRoot.transform,"Agnes span return to Castle",new Vector3(-80.3f,3.55f,0),"CastleStart","CatchWorksToAgnesSpan");
            back.AddComponent<Draft3AgnesShortcutPresence>();
            Entry(exportRoot.transform,"Agnes span arrival to western Catch Works",new Vector3(-79.15f,2.74f,0),"AgnesSpanToCatchWorks");
            EditorSceneManager.MarkSceneDirty(export);EditorSceneManager.SaveScene(export);
            if(!string.IsNullOrEmpty(prior))EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);
            SceneNetworkMapBuilder.RebuildCastleSceneMap();SceneNetworkMapBuilder.ValidateRoomLinks();RoomMapAtlasBaker.Bake();
            Debug.Log("Authored strict Agnes two reciprocal scene links and actual Millhand movable service span; original physical tilemap untouched. Backup "+backup);
        }catch(Exception ex){Debug.LogError("Agnes authoring stopped; inspect/restore backup "+backup+": "+ex);}
    }
    static GameObject Find(string name)=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).FirstOrDefault(t=>t.name==name)?.gameObject;
    static GameObject Make(Transform parent,string name,Vector3 world){var g=new GameObject(name);if(parent!=null)g.transform.SetParent(parent,false);g.transform.position=world;return g;}
    static void Set(SerializedObject o,string name,string s){var p=o.FindProperty(name);if(p==null)throw new InvalidOperationException("Missing field "+name);p.stringValue=s;}
    static void Ref(SerializedObject o,string name,UnityEngine.Object value){var p=o.FindProperty(name);if(p==null||value==null)throw new InvalidOperationException("Missing reference "+name);p.objectReferenceValue=value;}
    static GameObject Actor(Transform host,string name,Vector3 p,Sprite sprite,string track,float radius,bool auto)
    {
        var g=Make(host,name,p);if(sprite!=null){var vis=Make(g.transform,"Original story actor",p);var r=vis.AddComponent<SpriteRenderer>();r.sprite=sprite;r.sortingLayerName="Ground Structure";r.sortingOrder=3;vis.transform.localScale=Vector3.one*(2.3f/sprite.bounds.size.y);}
        var talk=g.AddComponent<PersistentConversation>();var so=new SerializedObject(talk);Set(so,"conversationId",track);so.FindProperty("interactionRadius").floatValue=radius;
        so.FindProperty("autoStartWhenNear").boolValue=auto;so.ApplyModifiedPropertiesWithoutUndo();return g;
    }
    static TextMeshPro Label(Transform parent,string name,Vector3 p,string text,TextMeshPro sample,float width,float size){
        var g=Make(parent,name,p);var t=g.AddComponent<TextMeshPro>();t.font=sample.font;t.fontSharedMaterial=sample.fontSharedMaterial;t.text=text;t.fontSize=size;t.alignment=TextAlignmentOptions.Center;t.rectTransform.sizeDelta=new Vector2(width,2);var r=g.GetComponent<MeshRenderer>();r.sortingLayerName="Foreground";r.sortingOrder=2;return t;
    }
    static void Entry(Transform root,string name,Vector3 p,string id){var g=Make(root,name,p);g.AddComponent<RoomEntryPoint>().entryId=id;}
    static GameObject Door(Transform root,string name,Vector3 point,string dest,string target){
        var g=Make(root,name,point);var trigger=g.AddComponent<BoxCollider2D>();trigger.isTrigger=true;trigger.size=new Vector2(1.75f,4.4f);
        var r=g.AddComponent<SpriteRenderer>();r.sprite=Resources.Load<Sprite>("CastleDoorway");r.color=Color.white;r.sortingLayerName="Ground Structure";r.sortingOrder=1;
        var transition=g.AddComponent<RoomTransition>();transition.sceneToLoad=dest;transition.targetEntryId=target;
        var so=new SerializedObject(transition);so.FindProperty("requireInteraction").boolValue=true;Set(so,"requiredInventoryItem",Permit);so.ApplyModifiedPropertiesWithoutUndo();
        return g;
    }
}
#endif
