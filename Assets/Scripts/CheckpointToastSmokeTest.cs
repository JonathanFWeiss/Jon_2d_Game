#if UNITY_EDITOR
using System;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public static class CheckpointToastSmokeTest
{
    static Keyboard kb;static IEnumerator run;static double next,deadline;
    [MenuItem("Tools/Adventure QA/Smoke Test Compact Checkpoint Toast")]
    static void Start()
    {
        if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!="GarrisonQuietAcre"){Debug.LogWarning("Use isolated Quiet Acre Play Mode.");return;}
        run=Test();next=EditorApplication.timeSinceStartup+.45;deadline=next+25;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost no-slot fixture or timeout");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+(double)run.Current;return;}Debug.Log("CHECKPOINT TOAST SMOKE TEST PASSED: actual rest trigger, compact lower-right toast, distinct role and timed dismissal.");}
        catch(Exception ex){Debug.LogError("CHECKPOINT TOAST SMOKE TEST FAILED: "+ex);}
        Stop();EditorApplication.ExitPlaymode();
    }
    static IEnumerator Test()
    {
        kb=InputSystem.AddDevice<Keyboard>("Checkpoint toast QA");
        var h=UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();var rb=h.GetComponent<Rigidbody2D>();
        // Fixture starts just beside the western arrival beacon, then moves genuinely into it.
        h.transform.position=new Vector3(-82.4f,2.74f,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();
        yield return 1.8;
        var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var root=doc.rootVisualElement;
        Check(root.Q<Label>("CheckpointMessage")==null,"No earlier toast remains before the actual approach.");
        InputSystem.QueueStateEvent(kb,new KeyboardState(Key.D));yield return .36;InputSystem.QueueStateEvent(kb,new KeyboardState());yield return .12;
        var toast=root.Q<Label>("CheckpointMessage");
        Check(toast!=null&&toast.text=="Rest checkpoint","Actual movement activated the existing rest beacon.");
        yield return .08;
        var bounds=toast.worldBound;var parent=root.worldBound;
        Check(bounds.width>10&&bounds.width<parent.width*.5f&&bounds.xMin>parent.center.x&&bounds.yMin>parent.center.y&&bounds.xMax<=parent.xMax+1&&bounds.yMax<=parent.yMax+1,"Toast is compact, visible at lower right and not over the center room title or top-left HUD.");
        yield return 1.8;
        Check(root.Q<Label>("CheckpointMessage")==null,"Actual timed notification dismissed.");
    }
    static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Debug.Log("Checkpoint toast QA: "+message);}
    static void OnPlay(PlayModeStateChange state){if(state==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;run=null;}
}
#endif
