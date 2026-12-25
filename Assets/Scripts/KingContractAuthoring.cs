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
    [MenuItem("Tools/Adventure QA/Author Opening Employer Conversation")]
    static void AuthorKingContract()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string artPath="Assets/Art/KingOfDonutsContract.png",track="king-contract";
        var imp=AssetImporter.GetAtPath(artPath) as TextureImporter;
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(imp==null||font==null||outline==null||ConversationCatalog.Get(track)==null){Debug.LogError("Opening employer artwork or exact dialogue missing.");return;}
        imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.spritePixelsPerUnit=100;imp.maxTextureSize=2048;imp.filterMode=FilterMode.Point;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.mipmapEnabled=false;imp.alphaIsTransparency=true;imp.SaveAndReimport();
        var s=EditorSceneManager.OpenScene("Assets/Scenes/Castle6.unity",OpenSceneMode.Single);
        var roots=s.GetRootGameObjects();var hub=roots.Single(x=>x.name=="Donut Garrison - Safe Haven");
        var ground=roots.Single(x=>x.name=="Ground").GetComponentInChildren<Tilemap>();
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(artPath);
        if(sprite==null){Debug.LogError("The original King sprite was not imported.");return;}
        const float x=-39.3f;
        Vector3 center=new Vector3(x,2.74f,0);
        if(hub.transform.Find("King of Donuts employer")!=null){Debug.Log("Opening employer already authored.");return;}
        if(!ground.HasTile(ground.WorldToCell(new Vector3(x,.25f,0)))||ground.HasTile(ground.WorldToCell(new Vector3(x,2.3f,0)))||
           roots.SelectMany(g=>g.GetComponentsInChildren<RoomTransition>(true)).Any(r=>r.gameObject.activeInHierarchy&&Vector2.Distance(center,r.transform.position)<5.6f)||
           roots.SelectMany(g=>g.GetComponentsInChildren<PersistentConversation>(true)).Any(r=>r.gameObject.activeInHierarchy&&Vector2.Distance(center,r.transform.position)<5.8f))
        {Debug.LogError("Employer location competes with existing geometry or interaction; choose grounded clearance.");return;}
        var npc=NewObject("King of Donuts employer",hub.transform,center);
        var art=NewObject("Original King of Donuts sprite",npc.transform,center);
        var sr=Undo.AddComponent<SpriteRenderer>(art);sr.sprite=sprite;sr.sortingLayerName="Ground Structure";sr.sortingOrder=3;
        float scale=3.7f/sprite.bounds.size.y;art.transform.localScale=Vector3.one*scale;
        var dialogue=Undo.AddComponent<PersistentConversation>(npc);
        var setup=new SerializedObject(dialogue);setup.FindProperty("conversationId").stringValue=track;setup.FindProperty("interactionRadius").floatValue=2.7f;setup.ApplyModifiedProperties();
        CreateLabel(hub.transform,"Employer name and invitation",new Vector3(x,5.1f,0),"<color=#F3C77A>KING OF DONUTS</color>\n<size=76%>Ask about the letter • E / north</size>",font,outline,3.6f,10);
        CreateWarmLight(hub.transform,new Vector3(x,4.5f,0),"Employer lantern");
        var welcome=hub.transform.Find("Garrison welcome")?.GetComponent<TextMeshPro>();
        if(welcome==null)throw new System.InvalidOperationException("Missing Garrison welcome label.");
        Undo.RecordObject(welcome,"Point new arrivals toward Pip and the King");
        welcome.text="<color=#F3C77A><b>DONUT GARRISON</b></color>\n<size=80%>Pip and the King are east.</size>";
        EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))return;
        // Give the opening destination a character and a purpose without altering
        // the existing movement lesson, arrival position, doors or combat.
        s=EditorSceneManager.OpenScene("Assets/Scenes/CastleStart.unity",OpenSceneMode.Single);
        var opening=s.GetRootGameObjects().Single(g=>g.name=="Opening Chapter - Arrival");
        var label=opening.transform.Find("Arrival sign")?.GetComponent<TextMeshPro>();
        if(label==null)throw new System.InvalidOperationException("Opening objective label missing.");
        Undo.RecordObject(label,"Clarify Robin's original opening objective");
        label.text="<color=#F3C77A><b>THE OUTER APPROACH</b></color>\n<size=80%>Find Pip in the Donut Garrison.\nMove: A / D or left stick</size>";
        EditorSceneManager.MarkSceneDirty(s);if(EditorSceneManager.SaveScene(s))Debug.Log("OPENING EMPLOYER AUTHORED: original King, full Draft 3 scene 02, explicit sign-off and persistent journal clue.");
    }
}
#endif
