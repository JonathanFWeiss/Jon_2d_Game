#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Observational local fixtures: verify camera coverage of the old
/// eastern movement pickups. Does not claim there is a normal route there,
/// does not change real saves, and does not change any production setting.</summary>
public static class LegacyMovementCameraWitness
{
    const string Result="LEGACY MOVEMENT CAMERA WITNESS SMOKE TEST";
    static IEnumerator<double> run;static double next,deadline;
    [MenuItem("Tools/Adventure QA/Smoke Test Legacy Movement Camera Witness")]
    static void Start()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||run!=null||SceneManager.GetActiveScene().name!="CastleStart"||
            string.IsNullOrEmpty(SessionState.GetString("BreakfastWar.QA.SaveRoot",""))){Debug.LogWarning("Use isolated movement camera witness suite.");return;}
        run=Trial().GetEnumerator();next=EditorApplication.timeSinceStartup+1.1;deadline=next+45;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline||run==null)throw new InvalidOperationException("Fixture guard or deadline.");
            if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}
            Debug.Log(Result+" PASSED: actual local camera probes demonstrate primary camera omission; ordinary route accessibility is a separate question.");Stop();EditorApplication.ExitPlaymode();
        }
        catch(Exception e){Debug.LogError(Result+" FAILED: "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static T InScene<T>() where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).Single();
    static void Check(bool pass,string label){if(!pass)throw new InvalidOperationException(label);Debug.Log(Result+": "+label);}
    static void Place(Vector2 p){var hero=Hero();var body=hero.GetComponent<Rigidbody2D>();hero.transform.position=p;body.position=p;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static IEnumerable<double> Trial()
    {
        var hero=Hero();var conf=InScene<CinemachineConfiner2D>();var bounds=conf.BoundingShape2D.bounds;
        var wall=InScene<WallJumpPickup>();var dbl=InScene<DoubleJumpPickup>();
        var door=UnityEngine.Object.FindObjectsByType<RoomTransition>(FindObjectsSortMode.None).Single(d=>d.sceneToLoad=="Castle2");
        Check(!door.RequiresInteraction&&door.transform.position.x<bounds.max.x&&wall.transform.position.x>bounds.max.x&&dbl.transform.position.x>bounds.max.x,
            "Actual current automatic door at "+door.transform.position+", primary confiner max X="+bounds.max.x+", wall="+wall.transform.position+", double="+dbl.transform.position);
        // Positions above real source terrain next to the two legacy chests.
        // The probe doesn't move or grant any rewards; the player is placed only
        // to observe whether the live camera can follow to those original x positions.
        Vector2 first=new Vector2(98.9f,9.74f),second=new Vector2(118.2f,7.74f);
        foreach(var p in new[]{first,second})
        {
            Place(p);yield return 1.4;
            var h=Hero();var vp=Camera.main.WorldToViewportPoint(h.transform.position);
            Check(!h.isDead&&Mathf.Abs(h.transform.position.x-p.x)<3f&&h.transform.position.x>bounds.max.x+10&&vp.x>1.15f,
                "Original physical eastern terrain position "+h.transform.position+" is outside actual live camera, viewport="+vp+", camera="+Camera.main.transform.position);
        }
    }
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;run=null;}
}
#endif
