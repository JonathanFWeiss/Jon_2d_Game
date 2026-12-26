#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

/// <summary>Separate local mechanic probes, following a real collected Wall
/// Jump. No fixture ability grants, existing geometry and actual input only.
/// Initial approach placements are explicitly isolated and not continuous run.</summary>
public static class OpeningWallJumpReserveWitness
{
    const string Result="OPENING WALL JUMP RESERVE WITNESS SMOKE TEST";
    static Keyboard kb;static IEnumerator<double> run;static double next,deadline;
    [MenuItem("Tools/Adventure QA/Smoke Test Opening Wall Jump Reserve Witness")]
    static void Begin()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||run!=null||SceneManager.GetActiveScene().name!="CastleStart"||string.IsNullOrEmpty(SessionState.GetString("BreakfastWar.QA.SaveRoot",""))){Debug.LogWarning("Use isolated opening reward witness.");return;}
        run=Trial().GetEnumerator();next=EditorApplication.timeSinceStartup+1;deadline=next+70;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline||run==null)throw new InvalidOperationException("Fixture guard/deadline.");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log(Result+" PASSED: actual original pickup, physical wall jump impulse, visible optional reserve and persistent cache identity.");Stop();EditorApplication.ExitPlaymode();}
        catch(Exception e){Debug.LogError(Result+" FAILED: "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static void Keys(params Key[] keys){InputSystem.QueueStateEvent(kb,new KeyboardState(keys));InputSystem.Update();}
    static void Check(bool yes,string label){if(!yes)throw new InvalidOperationException(label);Debug.Log(Result+": "+label);}
    static void Place(Vector2 p){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=p;rb.position=p;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static IEnumerable<double> Trial()
    {
        kb=InputSystem.AddDevice<Keyboard>("Actual opening wall jump witness keyboard");yield return .5;
        Check(!Hero().CanWallJump&&!Hero().CanDoubleJump,"Fresh isolated unupgraded player.");
        Place(new Vector2(-47.1f,6.74f));yield return .45;string folder=Path.GetFullPath(Path.Combine("Docs","OpeningMovementQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")));Directory.CreateDirectory(folder);ScreenCapture.CaptureScreenshot(Path.Combine(folder,"WallJumpShelf.png"));yield return .25;double end=EditorApplication.timeSinceStartup+8;
        while(!Hero().CanWallJump){if(EditorApplication.timeSinceStartup>end||Hero().isDead)throw new InvalidOperationException("Actual Wall Jump chest approach timeout at "+Hero().transform.position);Keys(Key.D);yield return .035;}
        Keys();yield return .08;Check(PlayerData.GetInventoryItemCount(PlayerData.WallJumpPickupItemName)==1&&!Hero().CanDoubleJump,"Actual walk into original relocated visible Wall Jump chest; no Double Jump grant.");
        // Original tall eastern wall at x=81, above the door on the existing upper ledge; no low overhang.
        Place(new Vector2(78.5f,9.74f));yield return .6;var h=Hero();var rb=h.GetComponent<Rigidbody2D>();
        Check(h.isGrounded&&h.CanWallJump,"Real upper floor beside tall eastern wall; ability still earned.");
        Keys(Key.D);yield return .52;Keys(Key.D,Key.Space);yield return .16;Keys(Key.D);yield return .06;
        var can=typeof(JonCharacterController).GetMethod("HasWallJumpAvailable",BindingFlags.Instance|BindingFlags.NonPublic);if(can==null)throw new MissingMethodException("Wall jump availability witness");
        end=EditorApplication.timeSinceStartup+1.7;
        while(h.isGrounded||!(bool)can.Invoke(h,null)){if(EditorApplication.timeSinceStartup>end||h.isDead)throw new InvalidOperationException("No actual airborne wall contact at "+h.transform.position+", velocity="+rb.linearVelocity);Keys(Key.D);yield return .025;}
        Check(!h.isGrounded&&!h.CanDoubleJump,"Actual airborne wall-contact window before new jump input.");
        Keys(Key.D,Key.Space);yield return .065;Vector2 v=rb.linearVelocity;Debug.Log(Result+": post-jump p="+h.transform.position+", velocity="+v);
        Check(!h.isGrounded&&v.x<-3&&v.y>4,"Actual wall-jump impulse reverses horizontal direction and rises: "+v);Keys();yield return .8;
        // Separate local approach to the now-proven visible Double Jump shelf. Earn the real pickup by contact, then jump to the mastery reserve.
        Place(new Vector2(-32.8f,9.74f));yield return .6;end=EditorApplication.timeSinceStartup+6;
        while(!Hero().CanDoubleJump){if(EditorApplication.timeSinceStartup>end||Hero().isDead)throw new InvalidOperationException("Actual original Double Jump contact timeout");Keys(Key.D);yield return .03;}
        Keys();yield return .15;Check(Hero().isGrounded&&PlayerData.GetInventoryItemCount(PlayerData.DoubleJumpPickupItemName)==1,"Actual local shelf contact earns original Double Jump; no fixture grant.");
        ScreenCapture.CaptureScreenshot(Path.Combine(folder,"UpperReserveApproach.png"));yield return .25;int coins=PlayerData.Coins;
        Keys(Key.D,Key.Space);yield return .24;Keys(Key.D);yield return .10;Keys(Key.D,Key.Space);yield return .075;
        end=EditorApplication.timeSinceStartup+5;
        while(Mathf.Abs(Hero().transform.position.x+27.25f)>.25f){if(EditorApplication.timeSinceStartup>end||Hero().isDead)throw new InvalidOperationException("Actual reserve double-jump approach timeout at "+Hero().transform.position);Keys(Hero().transform.position.x<-27.25f?Key.D:Key.A,Key.Space);yield return .035;}
        Keys();end=EditorApplication.timeSinceStartup+4;while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<end)yield return .045;
        yield return .35;var view=Camera.main.WorldToViewportPoint(Hero().transform.position);
        Check(Hero().isGrounded&&view.x>.08f&&view.x<.92f&&view.y>.08f&&view.y<.92f,"Real Double Jump reserve landing is inside actual camera "+view);
        ScreenCapture.CaptureScreenshot(Path.Combine(folder,"UpperReserve.png"));yield return .25;Debug.Log(Result+": actual movement images at "+folder);
        Check(PlayerData.HasCollectedCoinPickup("castlestart-former-dash-cache-01")&&PlayerData.Coins==coins+8,"Actual original converted reserve pays exactly eight once on the tested Double Jump landing.");
        var data=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(data);
        Check(PlayerData.HasCollectedCoinPickup("castlestart-former-dash-cache-01")&&PlayerData.GetInventoryItemCount(PlayerData.WallJumpPickupItemName)==1,"Original cache ID and unique ability survive saved-data roundtrip.");
    }
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;run=null;}
}
#endif
