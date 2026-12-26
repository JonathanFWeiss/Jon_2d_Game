#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

/// <summary>Isolated boundary collision and real maximum-toolkit approach.
/// Only the local initial bank and fault injection are synthetic; actual input,
/// physical wall checks, collision and recovery are live.</summary>
public static class RoomBoundarySmokeTest
{
    const string Result="ROOM BOUNDARY SMOKE TEST";
    static Keyboard kb;static IEnumerator<double> trial;static double next,deadline;
    [MenuItem("Tools/Opening Chapter/Smoke Test Physical Room Boundary")]
    static void Begin()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||trial!=null||string.IsNullOrEmpty(SessionState.GetString("BreakfastWar.QA.SaveRoot","")))return;
        trial=Test();next=EditorApplication.timeSinceStartup+1.15;deadline=next+65;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try
        {
            if(trial==null||PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolated boundary test or deadline.");
            if(trial.MoveNext()){next=EditorApplication.timeSinceStartup+trial.Current;return;}
            Debug.Log(Result+" PASSED: actual physical edges, live upgraded approach, and isolated out-of-envelope recovery.");Stop();EditorApplication.ExitPlaymode();
        }
        catch(Exception e){Debug.LogError(Result+" FAILED: "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static void Check(bool yes,string message){if(!yes)throw new InvalidOperationException(message);Debug.Log(Result+": "+message);}
    static void Place(Vector3 p){var h=Hero();h.transform.position=p;var body=h.GetComponent<Rigidbody2D>();body.position=p;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys){InputSystem.QueueStateEvent(kb,new KeyboardState(keys));InputSystem.Update();}
    static IEnumerator<double> Test()
    {
        string name=SceneManager.GetActiveScene().name;var e=UnityEngine.Object.FindAnyObjectByType<RoomBoundaryEnclosure>();var h=Hero();
        Check(e!=null&&h!=null&&e.westWall!=null&&e.eastWall!=null&&e.floor!=null&&e.ceiling!=null&&e.fallGuard!=null,"Actual saved room has four separate physical wall colliders and fall trigger.");
        int rays=0;var mask=LayerMask.GetMask("Ground");
        for(int i=0;i<12;i++)
        {
            float t=(i+.5f)/12;float x=Mathf.Lerp(e.left,e.right,t),y=Mathf.Lerp(e.bottom,e.top,t);
            foreach(var q in new[]{(p:new Vector2(e.left+.6f,y),dir:Vector2.left,c:e.westWall),(p:new Vector2(e.right-.6f,y),dir:Vector2.right,c:e.eastWall),(p:new Vector2(x,e.bottom+.6f),dir:Vector2.down,c:e.floor),(p:new Vector2(x,e.top-.6f),dir:Vector2.up,c:e.ceiling)})
            {Check(Physics2D.RaycastAll(q.p,q.dir,1.8f,mask).Any(hit=>hit.collider==q.c),"Live physics detects continuous authored edge "+q.c.name+" sample "+(i+1));rays++;}
        }
        Check(rays==48&&e.westWall.bounds.Intersects(e.floor.bounds)&&e.eastWall.bounds.Intersects(e.floor.bounds)&&e.westWall.bounds.Intersects(e.ceiling.bounds)&&e.eastWall.bounds.Intersects(e.ceiling.bounds),"All 48 actual edge rays and four corner overlaps pass.");
        foreach(var entry in UnityEngine.Object.FindObjectsByType<RoomEntryPoint>())Check(e.ContainsPlayablePosition(entry.transform.position,1f),"Actual entry remains inside physical boundary: "+entry.entryId);
        // The real save remains disabled. Grant maximum movement only within this test fixture.
        PlayerData.AddInventoryItem(PlayerData.WallJumpPickupItemName);PlayerData.AddInventoryItem(PlayerData.DoubleJumpPickupItemName);PlayerData.AddInventoryItem(PlayerData.DashPickupItemName);PlayerData.AddInventoryItem(PlayerData.SecondWindItemName);
        h.CanWallJump=true;h.CanDoubleJump=true;h.CanDash=true;
        Check(h.CanWallJump&&h.CanDoubleJump&&h.CanDash&&h.HasSecondWind,"Isolated test fixture has maximum movement toolkit, no persistent slot.");
        kb=InputSystem.AddDevice<Keyboard>("Real upgraded boundary approach");
        Vector3 bank=name=="CastleStart"?new Vector3(79.4f,5.74f,0):name=="Castle2"?new Vector3(54.0f,14.74f,0):name=="Castle3"?new Vector3(-20.2f,2.74f,0):name=="Castle6"?new Vector3(27.4f,2.74f,0):new Vector3(e.right-5,2.74f,0);
        Place(bank);yield return 1.1;Check(h.isGrounded&&PlayerData.HP>0,"Fixture placed on actual safe approach bank "+h.transform.position);
        bool dashed=false;float max=h.transform.position.x;int old=PlayerData.HP;int previousRecovery=h.EnvironmentalRecoveryCount;
        Keys(Key.D,Key.LeftShift);double end=EditorApplication.timeSinceStartup+1.3;
        while(EditorApplication.timeSinceStartup<end)
        {
            dashed|=h.IsDashing;max=Mathf.Max(max,h.transform.position.x);
            if(h.isDead||!e.ContainsPlayablePosition(h.transform.position,-.2f))throw new InvalidOperationException("Actual movement exited enclosure at "+h.transform.position);
            yield return .025;
        }
        Keys();yield return .35;
        Check(dashed&&SceneManager.GetActiveScene().name==name&&!h.isDead&&max<=e.right+.1f,"Actual maximum-kit Dash toward east edge stays inside, no unintended room transition; max x="+max+", edge="+e.right+", HP="+PlayerData.HP);
        // Restore an actual bank, then exercise an injected impossible exterior
        // position solely to test fallback, not as evidence of ordinary movement.
        Place(bank);yield return 1.15;Check(h.isGrounded&&!h.isDead&&PlayerData.HP>0,"Original safe bank remains physically grounded after edge challenge.");
        old=PlayerData.HP;previousRecovery=h.EnvironmentalRecoveryCount;
        if(old>=2)
        {
            Place(new Vector3(e.right+3.5f,bank.y,0));yield return .8;
            Check(h.EnvironmentalRecoveryCount==previousRecovery+1&&PlayerData.HP==old-1&&h.isGrounded&&e.ContainsPlayablePosition(h.transform.position)&&Vector2.Distance(h.transform.position,bank)<5,"Fault-injected impossible exterior coordinate loses one heart and returns to same safe grounded bank, no gate bypass.");
        }
        else throw new InvalidOperationException("Actual movement left too little health to validate surviving fallback.");
        string folder=Path.Combine("Docs","RoomBoundaryCaptures");Directory.CreateDirectory(folder);ScreenCapture.CaptureScreenshot(Path.Combine(folder,name+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png"));yield return .2;
    }
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;trial=null;}
}
#endif
