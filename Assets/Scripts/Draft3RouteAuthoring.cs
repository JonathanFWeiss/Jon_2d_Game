#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Draft3RouteAuthoring
{
    [MenuItem("Tools/Adventure QA/Author Draft 3 Early Story Route")]
    public static void Author()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Start in clean Edit Mode.");
        var before=SceneManager.GetActiveScene();
        var old=SceneManager.GetSceneByName("Castle3");
        bool openedOld=!old.isLoaded;
        if(openedOld)old=EditorSceneManager.OpenScene("Assets/Scenes/Castle3.unity",OpenSceneMode.Additive);
        var roof=SceneManager.GetSceneByName("GarrisonEastMillRoof");
        bool openedRoof=!roof.isLoaded;
        if(openedRoof)roof=EditorSceneManager.OpenScene("Assets/Scenes/GarrisonEastMillRoof.unity",OpenSceneMode.Additive);
        try
        {
            if(roof.GetRootGameObjects().Any(x=>x.name=="Draft 3 East Mill story"))throw new InvalidOperationException("Draft 3 Miller already authored; refusing duplicate.");
            var source=old.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<PersistentConversation>(true))
                .Single(t=>t.gameObject.name=="Miller after the First Stack").gameObject;
            var parent=new GameObject("Draft 3 East Mill story");SceneManager.MoveGameObjectToScene(parent,roof);
            var copy=UnityEngine.Object.Instantiate(source);SceneManager.MoveGameObjectToScene(copy,roof);
            copy.transform.SetParent(parent.transform,false);
            copy.transform.position=new Vector3(-25.5f,2.35f,0);
            copy.name=Draft3StoryRoute.RoofMillerRoot;
            var talk=copy.GetComponent<PersistentConversation>();var serialized=new SerializedObject(talk);
            serialized.FindProperty("conversationId").stringValue=Draft3StoryRoute.MillerTrack;
            serialized.FindProperty("interactionRadius").floatValue=3.2f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            copy.SetActive(false);
            var presence=parent.AddComponent<Draft3MillerPresence>();presence.actor=copy;
            EditorSceneManager.MarkSceneDirty(roof);
            if(!EditorSceneManager.SaveScene(roof))throw new InvalidOperationException("Failed to save authored roof.");
            Debug.Log("DRAFT 3 EARLY ROUTE: Bess original art and source dialogue staged inside cleared roof arena. No terrain, combat or checkpoint changes.");
        }
        finally
        {
            if(before.IsValid()&&before.isLoaded)SceneManager.SetActiveScene(before);
            if(openedRoof&&!roof.isDirty)EditorSceneManager.CloseScene(roof,true);
            if(openedOld&&!old.isDirty)EditorSceneManager.CloseScene(old,true);
        }
    }
}
#endif
