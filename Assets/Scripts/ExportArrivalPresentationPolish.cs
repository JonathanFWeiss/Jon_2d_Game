#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static partial class CastleOpeningAuthoring
{
    [MenuItem("Tools/Adventure QA/Polish Export Arrival Composition")]
    static void PolishExportArrivalComposition()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var rooms=new[]{("ExportYard","Export Gate - Yard Decision",-67.5f,2.95f),("ExportEndingSchool","Export Gate - School and Gate",-69f,3.05f),("ExportEndingWatch","Export Gate - Next Watch",-69f,3.05f)};
        var prior=SceneManager.GetActiveScene().path;
        // The source 1024x1536 Mother sprite has 69 transparent pixels below
        // the lowest visible foot (alpha >= 96). At 3.9 world units tall that
        // is .175 units of padding; center y2.775 places visible feet at y1.
        const float groundedY=2.775f;
        foreach(var r in rooms)
        {
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/"+r.Item1+".unity",OpenSceneMode.Single);
            var root=scene.GetRootGameObjects().Single(x=>x.name==r.Item2).transform;
            var mother=root.Find("Mother");var label=root.Find("Mother name");
            if(mother==null||label==null||mother.GetComponent<SpriteRenderer>()==null||mother.GetComponent<PersistentConversation>()==null||mother.GetComponentsInChildren<Collider2D>(true).Length!=0||Mathf.Abs(mother.position.x-r.Item3)>.05f||Mathf.Abs(mother.position.y-r.Item4)>.05f)throw new InvalidOperationException("Unexpected Mother presentation in "+r.Item1);
            if(r.Item1=="ExportYard")
            {
                var arrival=root.Find("Yard arrival");if(arrival==null||Vector2.Distance(arrival.position,new Vector2(-80,8.2f))>.05f)throw new InvalidOperationException("Unexpected Yard title position.");
            }
        }
        foreach(var r in rooms)
        {
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/"+r.Item1+".unity",OpenSceneMode.Single);
            var root=scene.GetRootGameObjects().Single(x=>x.name==r.Item2).transform;
            var mother=root.Find("Mother");var label=root.Find("Mother name");var delta=groundedY-mother.position.y;
            Undo.RecordObject(mother,"Ground Mother's visible feet");mother.position+=Vector3.up*delta;
            var labelRect=label as RectTransform;if(labelRect==null)throw new InvalidOperationException("Mother name is not a world text rect.");
            Undo.RecordObject(labelRect,"Keep Mother label above character");labelRect.anchoredPosition+=Vector2.up*delta;EditorUtility.SetDirty(labelRect);
            if(r.Item1=="ExportYard")
            {
                var arrival=root.Find("Yard arrival") as RectTransform;if(arrival==null)throw new InvalidOperationException("Yard arrival is not a world text rect.");
                Undo.RecordObject(arrival,"Keep title legible below the HUD on return");arrival.anchoredPosition=new Vector2(-76f,7.15f);EditorUtility.SetDirty(arrival);
            }
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("Cannot save Exit presentation scene "+r.Item1);
        }
        if(!string.IsNullOrEmpty(prior)&&SceneManager.GetActiveScene().path!=prior)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);
        Debug.Log("EXPORT ARRIVAL COMPOSITION POLISHED: Mother feet placed on actual floor in Yard and two endings; Yard title moved below HUD. No physical geometry or dialogue flags changed.");
    }
}
#endif
