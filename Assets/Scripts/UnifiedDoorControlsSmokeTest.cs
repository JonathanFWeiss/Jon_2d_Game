#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

/// <summary>Actual keyboard and gamepad interaction at the two legacy primary
/// Crossroads doors. Neither entry is a direct scene-load fixture.</summary>
public static class UnifiedDoorControlsSmokeTest
{
    const string Result="UNIFIED DOOR CONTROLS SMOKE TEST";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;
    [MenuItem("Tools/Opening Chapter/Smoke Test Unified Door Controls")]
    public static void Begin()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||run!=null||
           SceneManager.GetActiveScene().name!="CastleStart"||
           string.IsNullOrEmpty(SessionState.GetString("BreakfastWar.QA.SaveRoot","")))return;
        run=Trial().GetEnumerator();next=EditorApplication.timeSinceStartup+.5;deadline=next+45;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline||run==null)throw new InvalidOperationException("Lost isolation or timed out.");
            if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}
            Debug.Log(Result+" PASSED: walking/Up does not enter, real E and north-face-button inputs enter reciprocal doors, correct prompts and safe arrival.");
            Debug.Log("CROSSROADS PRIMARY ARRIVAL SMOKE TEST PASSED: unified actual E and Y doorway transitions, gated return separation and safe arrival.");Stop();EditorApplication.ExitPlaymode();
        }
        catch(Exception e){Debug.LogError(Result+" FAILED: "+e);Debug.LogError("CROSSROADS PRIMARY ARRIVAL SMOKE TEST FAILED: "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static RoomTransition Door(string destination)=>UnityEngine.Object.FindObjectsByType<RoomTransition>().Single(d=>d.sceneToLoad==destination);
    static Collider2D Body()=>Hero().GetComponentsInChildren<Collider2D>().First(c=>c.enabled&&!c.isTrigger);
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Debug.Log(Result+": "+message);}
    static bool Inside(RoomTransition source)=>source.GetComponent<Collider2D>().bounds.Intersects(Body().bounds);
    static IEnumerable<double> Approach(RoomTransition source,Key direction)
    {
        double end=EditorApplication.timeSinceStartup+8;
        while(!Inside(source))
        {
            if(Hero().isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual walk-up timed out: "+Hero().transform.position);
            Keys(direction);yield return .035;
        }
        Keys();yield return .15;
        Check(!source.IsTransitioning&&Inside(source),"Actual body at visible door, movement alone does not enter.");
    }
    static IEnumerable<double> Arrive(string scene)
    {
        double end=EditorApplication.timeSinceStartup+7;
        while(SceneManager.GetActiveScene().name!=scene||Hero()==null||!Hero().isGrounded)
        {if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual doorway arrival timed out: "+scene);yield return .04;}
        yield return .35;
    }
    static IEnumerable<double> Trial()
    {
        kb=InputSystem.AddDevice<Keyboard>("Unified door keyboard");pad=InputSystem.AddDevice<Gamepad>("Unified door gamepad");
        var source=Door("Castle2");
        Check(source.targetEntryId=="CastleStartToCastle2"&&source.RequiresInteraction,"Legacy outward door uses shared Interact binding.");
        var area=source.GetComponent<Collider2D>().bounds;var hero=Hero();var solid=Body();
        float x=area.min.x-solid.bounds.extents.x-.55f;
        var support=Physics2D.Raycast(new Vector2(x,area.center.y+.1f),Vector2.down,5.5f,LayerMask.GetMask("Ground"));
        Check(support.collider!=null&&Mathf.Abs(support.point.y-4f)<.2f,"Original solid approach preserved.");
        var rb=hero.GetComponent<Rigidbody2D>();float feet=hero.transform.position.y-solid.bounds.min.y;
        hero.transform.position=new Vector3(x,support.point.y+feet+.08f,0);rb.position=hero.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();
        yield return .65;
        foreach(var w in Approach(source,Key.D))yield return w;
        Keys(Key.UpArrow);yield return .2;Keys();yield return .2;
        Check(SceneManager.GetActiveScene().name=="CastleStart"&&!source.IsTransitioning,"Up alone does not accidentally enter a manual doorway.");
        var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var prompt=doc.rootVisualElement.Q<Label>("DoorInstruction");
        Check(prompt!=null&&prompt.text.Contains("E / Y (north)"),"Live manual door prompt matches both bindings.");
        Keys(Key.E);yield return .22;Keys();
        foreach(var w in Arrive("Castle2"))yield return w;
        Check(Mathf.Abs(Hero().transform.position.x+85.2f)<.6f&&Hero().isGrounded,"Real keyboard E enters correct grounded Crossroads destination.");
        var destinationDoc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();
        var label=destinationDoc.rootVisualElement.Q<Label>("DoorDestination");
        Check(label!=null&&label.text=="Outer Approach","Live Crossroads prompt points to actual Outer Approach.");
        Check(Hero().transform.position.x<Door("GarrisonQuietAcre").transform.position.x-2f&&!PlayerData.HasInventoryItem("QuietAcreReturnPermit"),"Distinct Quiet Acre return remains locked.");
        source=Door("CastleStart");
        Check(source.RequiresInteraction&&!source.IsTransitioning,"Reciprocal door also manual, no arrival bounce.");
        foreach(var w in Approach(source,Key.A))yield return w;
        int returningHp=PlayerData.HP;
        InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.North));yield return .22;
        InputSystem.QueueStateEvent(pad,new GamepadState());
        foreach(var w in Arrive("CastleStart"))yield return w;
        yield return .8;
        Check(Hero().isGrounded&&!Hero().isDead&&PlayerData.HP==returningHp&&!Door("Castle2").IsTransitioning,"Real controller north/Y returns safely, no automatic bounce or immediate damage: "+Hero().transform.position+" HP "+PlayerData.HP+" expected "+returningHp);
    }
    static void OnPlay(PlayModeStateChange state){if(state==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif