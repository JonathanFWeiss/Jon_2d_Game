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
        try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline||run==null)throw new InvalidOperationException("Fixture guard/deadline.");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log(Result+" PASSED: actual original Wall Jump pickup and impulse, former shelf without early Double Jump, and unique Wall Jump persistence.");Stop();EditorApplication.ExitPlaymode();}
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
        // Local isolated contact fixture on the ACTUAL tall eastern wall.
        // Raycast the current solid face instead of walking off the narrow shelf
        // and accepting stale grace contact on the wrong side of a tile.
        Place(new Vector2(78.5f,9.74f));yield return .6;var h=Hero();var rb=h.GetComponent<Rigidbody2D>();
        Check(h.isGrounded&&h.CanWallJump,"Real upper floor beside tall eastern wall; ability still earned.");
        var wall=Physics2D.Raycast(new Vector2(78.5f,13.5f),Vector2.right,8f,LayerMask.GetMask("Ground"));
        Check(wall.collider!=null&&!wall.collider.isTrigger&&wall.normal.x<-.9f,"Measured original solid eastern wall left face at "+wall.point);
        var body=h.GetComponent<Collider2D>().bounds;float offsetX=body.center.x-h.transform.position.x,offsetY=body.center.y-h.transform.position.y;
        var can=typeof(JonCharacterController).GetMethod("HasWallJumpAvailable",BindingFlags.Instance|BindingFlags.NonPublic);
        var direction=typeof(JonCharacterController).GetMethod("GetWallDirectionForJump",BindingFlags.Instance|BindingFlags.NonPublic);
        var locked=typeof(JonCharacterController).GetField("wallJumpMovementLockUntil",BindingFlags.Instance|BindingFlags.NonPublic);
        if(can==null||direction==null||locked==null)throw new MissingMethodException("Wall jump contact witness");
        Time.timeScale=.5f;
        Place(new Vector2(wall.point.x-body.extents.x-offsetX-.035f,wall.point.y-offsetY));Keys(Key.D);
        end=EditorApplication.timeSinceStartup+4;
        while(h.isGrounded||!(bool)can.Invoke(h,null)||(int)direction.Invoke(h,null)!=1||rb.linearVelocity.y>=0)
        {if(EditorApplication.timeSinceStartup>end||h.isDead)throw new InvalidOperationException("No right-side falling contact at "+h.transform.position+", velocity="+rb.linearVelocity);yield return .012;}
        Check(!h.isGrounded&&!h.CanDoubleJump&&(int)direction.Invoke(h,null)==1,"Actual falling contact with original right wall before new jump input.");
        var before=rb.position;Keys(Key.D,Key.Space);end=EditorApplication.timeSinceStartup+2;
        while((float)locked.GetValue(h)<=Time.time){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual wall kick did not enter its existing movement lock.");yield return .006;}
        Vector2 v=rb.linearVelocity;Debug.Log(Result+": post-jump p="+h.transform.position+", velocity="+v);
        Check(!h.isGrounded&&v.x<-3&&v.y>4,"Actual wall-jump impulse reverses horizontal direction and rises: "+v);
        float settle=Time.time+.09f;while(Time.time<settle)yield return .007;
        Check(rb.position.x<before.x-.1f,"Actual physical wall kick moves Robin away from the real solid face.");
        Keys();Time.timeScale=1;yield return .8;
        // A fresh save must be able to visit the former shelf without
        // acquiring the ability that now belongs in the Yeast Warrens.
        Place(new Vector2(-32.8f,9.74f));yield return .6;
        Keys(Key.D);yield return .12;Keys();yield return .25;
        Check(Hero().isGrounded&&!Hero().CanDoubleJump&&!PlayerData.HasInventoryItem(PlayerData.DoubleJumpPickupItemName)&&
            UnityEngine.Object.FindAnyObjectByType<DoubleJumpPickup>()==null,"Former Double Jump shelf no longer grants the midgame upgrade.");
        var data=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(data);
        Check(PlayerData.GetInventoryItemCount(PlayerData.WallJumpPickupItemName)==1&&!PlayerData.HasInventoryItem(PlayerData.DoubleJumpPickupItemName),"Only genuinely earned Wall Jump survives saved-data roundtrip.");
    }
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;run=null;Time.timeScale=1;}
}
#endif
