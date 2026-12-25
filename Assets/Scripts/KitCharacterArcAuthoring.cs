#if UNITY_EDITOR
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static partial class CastleOpeningAuthoring
{
    [MenuItem("Tools/Archive/Author Kit and Brindle Character Arc")]
    static void AuthorKitCharacterArc()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var kit=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/ExportYardActors.png").OfType<Sprite>().SingleOrDefault(s=>s.name=="KitSoldier");var captain=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/LateStoryCharacters.png").OfType<Sprite>().SingleOrDefault(s=>s.name=="CaptainBrindle");var vista=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightDepotBackdrop.png");var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");if(kit==null||captain==null||vista==null||font==null||outline==null||ConversationCatalog.Get(KitCharacterArc.WaitTrack)==null||ConversationCatalog.Get(KitCharacterArc.CorrectionTrack)==null){Debug.LogError("Kit character arc prerequisites missing");return;}
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/DropfieldLiftWorks.unity",OpenSceneMode.Single);var roots=scene.GetRootGameObjects();var root=roots.Single(g=>g.name=="Dropfields - Lift Works");
        if(root.GetComponentInChildren<KitCharacterArc>(true)==null)
        {
            var ground=roots.Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var bounds=roots.Single(g=>g.name=="CameraBounds").GetComponent<PolygonCollider2D>();var floor=ground.GetTile(new Vector3Int(-64,0,0));var wall=ground.GetTile(new Vector3Int(-87,3,0));var tile=ground.GetSprite(new Vector3Int(-64,0,0));if(floor==null||wall==null||tile==null){Debug.LogError("Lift Works west wall sample missing");return;}Undo.RegisterCompleteObjectUndo(ground,"Make sheltered alcove at the foot of Lift Works");for(int y=1;y<=7;y++)ground.SetTile(new Vector3Int(-87,y,0),null);RailLedge(ground,floor,-100,-87,0);RailLedge(ground,floor,-100,-87,8);for(int y=1;y<=8;y++)ground.SetTile(new Vector3Int(-100,y,0),wall);RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"Fit quiet loading alcove camera");bounds.pathCount=1;bounds.SetPath(0,new[]{(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-100,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,32,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-100,32,0))});
            var alcove=NewObject("Quiet loading alcove",root.transform,Vector3.zero);CreateDropfieldVista(alcove.transform,vista,new Vector3(-93.5f,13.5f,0),14,38,false);CreateWarmLight(alcove.transform,new Vector3(-96,5.2f,0),"Kit loading lamp");
            var a=Undo.AddComponent<KitCharacterArc>(alcove);a.actors=NewObject("Kit actor cluster",alcove.transform,Vector3.zero);CreateKitArcActor(a.actors.transform,kit,"Kit with pack",new Vector3(-96f,2.65f,0),3.1f,false);
            a.dialogue=NewObject("Kit pack conversation",alcove.transform,new Vector3(-95.6f,2.74f,0));ConfigureKitArcConversation(a.dialogue,KitCharacterArc.WaitTrack,4.25f,false);
            a.mark=NewObject("Kit scuffed standing square",alcove.transform,new Vector3(-92.2f,1.06f,0));a.waitingSquare=NewObject("Real standing center",a.mark.transform,new Vector3(-92.2f,2.74f,0)).transform;var line=CreateWindspanFrame(a.mark.transform,tile,Vector3.zero,new Vector2(2.35f,.12f));line.color=new Color(.78f,.67f,.39f);var cap=CreateWindspanFrame(a.mark.transform,tile,new Vector3(0,.16f,0),new Vector2(1.8f,.08f));cap.color=new Color(.67f,.53f,.28f);a.progressBar=cap;
            a.status=CreateLabel(alcove.transform,"Kit quiet moment status",new Vector3(-94.3f,5.8f,0),"KIT",font,outline,3.0f,13).GetComponent<TextMeshPro>();a.actors.SetActive(false);a.dialogue.SetActive(false);a.mark.SetActive(false);a.status.gameObject.SetActive(false);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        scene=EditorSceneManager.OpenScene("Assets/Scenes/HarvestSortingGallery.unity",OpenSceneMode.Single);roots=scene.GetRootGameObjects();root=roots.Single(g=>g.name=="Harvestworks - Sorting Gallery");
        if(root.GetComponentInChildren<KitCharacterArc>(true)==null)
        {
            var ground=roots.Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var floor=ground.GetTile(new Vector3Int(-64,0,0));if(floor==null)return;Undo.RegisterCompleteObjectUndo(ground,"Build the optional upper gallery stair and landing");RailLedge(ground,floor,6,9,30);RailLedge(ground,floor,11,18,32);RailLedge(ground,floor,10,17,26);RefreshSyrupCollision(ground);
            var sceneObject=NewObject("Overheard correction to the record",root.transform,Vector3.zero);var a=Undo.AddComponent<KitCharacterArc>(sceneObject);a.correction=true;a.actors=NewObject("Kit and Brindle below the gallery stair",sceneObject.transform,Vector3.zero);CreateKitArcActor(a.actors.transform,captain,"Brindle with amended report",new Vector3(11.8f,29.05f,0),4.2f,false);CreateKitArcActor(a.actors.transform,kit,"Kit receiving his report",new Vector3(16.0f,28.65f,0),3.1f,true);a.dialogue=NewObject("Overheard Kit and Brindle conversation",sceneObject.transform,new Vector3(14.2f,34.74f,0));ConfigureKitArcConversation(a.dialogue,KitCharacterArc.CorrectionTrack,2.8f,true);a.status=CreateLabel(sceneObject.transform,"Overheard correction cue",new Vector3(14.2f,37.0f,0),"VOICES BELOW",font,outline,3.0f,10).GetComponent<TextMeshPro>();a.actors.SetActive(false);a.dialogue.SetActive(false);a.status.gameObject.SetActive(false);CreateWarmLight(sceneObject.transform,new Vector3(14.2f,30f,0),"Gallery stair reading lamp");EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        scene=EditorSceneManager.OpenScene("Assets/Scenes/ExportHighChain.unity",OpenSceneMode.Single);var bank=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<ExportRescueBank>(true)).Single();Undo.RecordObject(bank,"Kit's earned Brindle callback");bank.finalBrindleSprite=captain;EditorUtility.SetDirty(bank);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("KIT CHARACTER ARC AUTHORED: optional real waiting, above-gallery overhearing, final rescue callback.");
    }
    static void ConfigureKitArcConversation(GameObject o,string id,float radius,bool auto){var c=Undo.AddComponent<PersistentConversation>(o);var s=new SerializedObject(c);s.FindProperty("conversationId").stringValue=id;s.FindProperty("interactionRadius").floatValue=radius;s.FindProperty("autoStartWhenNear").boolValue=auto;s.ApplyModifiedProperties();}
    static void CreateKitArcActor(Transform parent,Sprite art,string name,Vector3 pos,float height,bool flip){var o=NewObject(name,parent,pos);var r=Undo.AddComponent<SpriteRenderer>(o);r.sprite=art;r.flipX=flip;r.sortingLayerName="Ground Structure";r.sortingOrder=2;o.transform.localScale=Vector3.one*(height/art.bounds.size.y);}
}
#endif
