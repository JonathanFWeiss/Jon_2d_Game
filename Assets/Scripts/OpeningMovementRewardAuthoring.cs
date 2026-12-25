#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Return two existing, live-camera-invisible legacy movement rewards
/// to real visible terrain, retaining the same components and persistent IDs.
/// No terrain, door, inventory, save, enemy or reference-prefab changes.</summary>
public static class OpeningMovementRewardAuthoring
{
    [MenuItem("Tools/Adventure QA/Restore Visible Opening Movement Rewards")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        string prior=SceneManager.GetActiveScene().path;var scene=EditorSceneManager.OpenScene("Assets/Scenes/CastleStart.unity",OpenSceneMode.Single);
        string backup=Path.Combine("Backups","OpeningMovementRewards-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);File.Copy(scene.path,Path.Combine(backup,"CastleStart.unity"),false);
        try
        {
            var conf=All<CinemachineConfiner2D>(scene).Single();var bounds=conf.BoundingShape2D.bounds;
            var wall=All<WallJumpPickup>(scene).Single();var dbl=All<DoubleJumpPickup>(scene).Single();var coins=All<CoinPickup>(scene).Single(c=>c.PersistentPickupId=="castlestart-former-dash-cache-01");
            if(wall.transform.position.x<bounds.max.x||dbl.transform.position.x<bounds.max.x||coins.transform.position.x<bounds.max.x||coins.coinValue!=8||scene.GetRootGameObjects().Any(g=>g.name=="Opening movement instruction signs"))throw new InvalidOperationException("Expected all three original offscreen rewards and exact converted cache.");
            var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
            if(font==null||outline==null)throw new InvalidOperationException("Original instruction font unavailable.");
            Vector3 a=new Vector3(-44.75f,5.7f,0),b=new Vector3(-32f,8.7f,0),c=new Vector3(65,16.7f,0);
            Physics2D.SyncTransforms();Ground(a,5);Ground(b,8);Ground(c,16);
            if(!bounds.Contains(a)||!bounds.Contains(b)||!bounds.Contains(c))throw new InvalidOperationException("Reward position outside original live camera confiner AABB.");
            var before=new[]{EditorJsonUtility.ToJson(wall),EditorJsonUtility.ToJson(dbl),EditorJsonUtility.ToJson(coins)};
            Undo.IncrementCurrentGroup();Undo.SetCurrentGroupName("Restore original visible movement rewards");
            Move(wall,a);Move(dbl,b);Move(coins,c);
            if(before[0]!=EditorJsonUtility.ToJson(wall)||before[1]!=EditorJsonUtility.ToJson(dbl)||before[2]!=EditorJsonUtility.ToJson(coins))throw new InvalidOperationException("Original reward behavior changed.");
            var signs=new GameObject("Opening movement instruction signs");Undo.RegisterCreatedObjectUndo(signs,"Add original movement instruction signs");
            Label(signs.transform,"Wall jump teaching sign",new Vector3(-46.0f,9.05f,0),"<color=#F3C77A><b>WALL JUMP</b></color>\n<size=80%>Jump again against a wall.</size>",font,outline);
            Label(signs.transform,"Double jump teaching sign",new Vector3(-32.3f,11.55f,0),"<color=#F3C77A><b>DOUBLE JUMP</b></color>\n<size=80%>Jump again in the air.</size>",font,outline);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot save original reward positions.");
            Debug.Log("VISIBLE OPENING MOVEMENT REWARDS AUTHORED: exact original Wall Jump "+a+", Double Jump "+b+", eight-coin converted reserve "+c+" on real camera-visible ground. Source IDs and behavior retained. Backup "+backup);
        }
        catch(Exception e){Debug.LogError("VISIBLE OPENING MOVEMENT REWARDS FAILED: "+e+"; backup="+backup);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty&&SceneManager.GetActiveScene().path!=prior)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    static T[] All<T>(Scene s) where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static void Ground(Vector3 p,float y){var hit=Physics2D.Raycast(new Vector2(p.x,y+1.2f),Vector2.down,2,LayerMask.GetMask("Ground"));if(hit.collider==null||Mathf.Abs(hit.point.y-y)>.12f)throw new InvalidOperationException("No genuine ledge at "+p+"; hit "+hit.point);}
    static void Move(Component item,Vector3 p){Undo.RecordObject(item.transform,"Move original persistent reward only");item.transform.position=p;PrefabUtility.RecordPrefabInstancePropertyModifications(item.transform);}
    static void Label(Transform root,string name,Vector3 p,string message,TMP_FontAsset font,Material outline)
    {var obj=new GameObject(name);Undo.RegisterCreatedObjectUndo(obj,"New ability hint");obj.transform.SetParent(root,false);obj.transform.position=p;var text=obj.AddComponent<TextMeshPro>();text.font=font;text.fontSharedMaterial=outline;text.fontSize=2.9f;text.alignment=TextAlignmentOptions.Center;text.rectTransform.sizeDelta=new Vector2(9,2);text.text=message;text.GetComponent<MeshRenderer>().sortingLayerName="Foreground";text.GetComponent<MeshRenderer>().sortingOrder=14;}
}
#endif
