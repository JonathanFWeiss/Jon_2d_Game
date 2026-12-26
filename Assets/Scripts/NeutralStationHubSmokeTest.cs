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

public static class NeutralStationHubSmokeTest
{
    const string Result="NEUTRAL STATION HUB SMOKE TEST";
    static Keyboard kb;static IEnumerator<double> steps;static double next,deadline;
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static PersistentConversation Tess()=>GameObject.Find("Tess, station ticket clerk")?.GetComponent<PersistentConversation>();
    static void Keys(params Key[] keys){InputSystem.QueueStateEvent(kb,new KeyboardState(keys));InputSystem.Update();}
    static void Check(bool b,string s){if(!b)throw new InvalidOperationException(s);Debug.Log(Result+": "+s);}
    [MenuItem("Tools/Opening Chapter/Smoke Test Neutral Station Hub")]
    static void Begin()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||steps!=null||SceneManager.GetActiveScene().name!="Castle12"||string.IsNullOrEmpty(SessionState.GetString("BreakfastWar.QA.SaveRoot","")))return;
        steps=Run().GetEnumerator();next=EditorApplication.timeSinceStartup+1.4;deadline=next+120;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try{if(EditorApplication.timeSinceStartup>deadline||PlayerSaveSystem.HasActiveSlot)throw new InvalidOperationException("Timeout or isolation lost");if(steps.MoveNext()){next=EditorApplication.timeSinceStartup+steps.Current;return;}Debug.Log(Result+" PASSED.");Stop();EditorApplication.ExitPlaymode();}
        catch(Exception e){Debug.LogError(Result+" FAILED: "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;steps?.Dispose();steps=null;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;}
    static IEnumerable<double> JumpTo(float x,float y)
    {
        var origin=Hero().transform.position;Check(Hero().isGrounded,"Real jump from grounded "+origin);double end=EditorApplication.timeSinceStartup+4;bool started=false;float peak=origin.y;
        while(EditorApplication.timeSinceStartup<end)
        {
            var p=Hero().transform.position;peak=Mathf.Max(peak,p.y);
            if(started&&Hero().isGrounded&&Mathf.Abs(p.x-x)<.65f&&Mathf.Abs(p.y-y)<.85f)break;
            var dir=p.x<x?Key.D:Key.A;
            if(Mathf.Abs(p.x-x)>.2f)Keys(dir,Key.Space);else Keys(Key.Space);
            started=true;yield return .035;
            if(peak>=y+.1f&&Mathf.Abs(Hero().transform.position.x-x)<.22f){Keys();yield return .20;break;}
        }
        Keys();end=EditorApplication.timeSinceStartup+3;while(!Hero().isGrounded&&EditorApplication.timeSinceStartup<end)yield return .035;
        var landed=Hero().transform.position;Check(Hero().isGrounded&&Mathf.Abs(landed.x-x)<.9f&&Mathf.Abs(landed.y-y)<.85f&&!Hero().isDead,"Real single jump lands on gallery at "+landed+" expected "+x+","+y+" peak="+peak);yield return .16;
    }
    static IEnumerable<double> WalkTo(float x,float y)
    {
        double end=EditorApplication.timeSinceStartup+15;var start=Hero().transform.position;
        while(Mathf.Abs(Hero().transform.position.x-x)>.23f&&EditorApplication.timeSinceStartup<end){Keys(Hero().transform.position.x<x?Key.D:Key.A);yield return .035;}
        Keys();yield return .50;var p=Hero().transform.position;
        Check(Hero().isGrounded&&Mathf.Abs(p.x-x)<.9f&&Mathf.Abs(p.y-y)<.9f&&!Hero().isDead,"Actual walk/drop from "+start+" to "+p);
    }
    // Queue the press for the actual next dynamic input update. Forcing an
    // extra editor InputSystem.Update can consume WasPressedThisFrame before
    // PersistentConversation.Update runs, even while a held movement works.
    static IEnumerable<double> Interact(){InputSystem.QueueStateEvent(kb,new KeyboardState(Key.E));yield return .18;InputSystem.QueueStateEvent(kb,new KeyboardState());yield return .22;}
    static IEnumerable<double> Run()
    {
        var track=ConversationCatalog.Get("tess-station-clerk");Check(track!=null&&track.beats.Length==2&&track.beats[0].lines.Length==6,"Two independent authored dialogue beats loaded");
        var npc=Tess();Check(npc!=null&&npc.GetComponent<SpriteRenderer>().sprite!=null,"Original clerk sprite exists on real NPC");
        var room=SceneManager.GetActiveScene();var decks=GameObject.Find("Neutral Station waiting gallery").GetComponentsInChildren<BoxCollider2D>();
        Check(decks.Length==5&&decks.All(c=>!c.isTrigger&&c.gameObject.layer==LayerMask.NameToLayer("Ground")),"Five actual solid gallery decks");
        Check(UnityEngine.Object.FindObjectsByType<EnemyBase>(FindObjectsSortMode.None).Length==0,"Peaceful station has no active enemies");
        kb=InputSystem.AddDevice<Keyboard>("Neutral Station Hub actual input");
        // Local starting bank fixture only; all climbing, dialogue, and descent use actual controls.
        var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(-47.2f,2.74f,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();yield return 1;
        Check(h.isGrounded&&!h.CanDoubleJump&&!h.CanDash&&PlayerData.HP==3,"Real grounded floor with base toolkit, no Double Jump or Dash");
        foreach(var d in JumpTo(-44.15f,4.34f))yield return d;
        foreach(var d in JumpTo(-41.7f,6.34f))yield return d;
        foreach(var d in JumpTo(-38.9f,8.54f))yield return d;
        Check(npc.ActiveBeatId==null,"Waiting clerk does not auto-start a conversation");
        string folder=Path.Combine("Docs","HubCaptures");Directory.CreateDirectory(folder);ScreenCapture.CaptureScreenshot(Path.Combine(folder,"NeutralStation-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png"));yield return .2;
        foreach(var d in Interact())yield return d;
        Check(npc.ActiveBeatId=="waiting-room"&&npc.ActiveLineId=="01","Actual E opens optional first line above the concourse");
        for(int i=0;i<6;i++){foreach(var d in Interact())yield return d;}
        Check(ConversationProgress.IsComplete(track,track.beats[0])&&npc.CompletedThisVisit&&npc.ActiveBeatId==null,"All six actual Interact advances complete the first dialogue");
        foreach(var d in Interact())yield return d;
        Check(npc.ActiveBeatId==null&&!ConversationProgress.IsComplete(track,track.beats[1]),"Second beat waits for a later visit");
        foreach(var d in WalkTo(-34.3f,6.34f))yield return d;
        foreach(var d in WalkTo(-32.40f,4.34f))yield return d;
        foreach(var d in WalkTo(-30.35f,2.74f))yield return d;
        Check(PlayerData.HP==3&&SceneManager.GetActiveScene()==room,"No damage, lost travel state or out-of-bounds during both-way descent");
        foreach(var d in JumpTo(-32.40f,4.34f))yield return d;
        foreach(var d in JumpTo(-34.3f,6.34f))yield return d;
        foreach(var d in JumpTo(-38.0f,8.54f))yield return d;
        foreach(var d in WalkTo(-41.7f,6.34f))yield return d;
        foreach(var d in WalkTo(-44.2f,4.34f))yield return d;
        foreach(var d in WalkTo(-46.9f,2.74f))yield return d;
        Check(PlayerData.HP==3,"Both starting-equipment stair routes and the lower concourse remain traversable");
        // Reload the room using the real scene lifecycle, retaining in-memory story progress.
        SceneManager.LoadScene("Castle12");yield return 1.5;
        npc=Tess();Check(npc!=null&&!npc.CompletedThisVisit&&ConversationProgress.IsComplete(track,track.beats[0]),"Actual room reload retains completed first beat and reopens visit state");
        foreach(var d in WalkTo(-47.2f,2.74f))yield return d;
        foreach(var d in JumpTo(-44.15f,4.34f))yield return d;
        foreach(var d in JumpTo(-41.7f,6.34f))yield return d;
        foreach(var d in JumpTo(-38.9f,8.54f))yield return d;
        foreach(var d in Interact())yield return d;
        Check(npc.ActiveBeatId=="clock-requisition","Actual return visit opens the second unique beat");
        for(int i=0;i<3;i++){foreach(var d in Interact())yield return d;}
        Check(ConversationProgress.IsComplete(track,track.beats[1])&&ConversationProgress.NextAvailable(track)==null,"All three return lines complete exactly once");
        var json=JsonUtility.ToJson(PlayerData.CreateSaveData());var reloaded=JsonUtility.FromJson<PlayerSaveData>(json);PlayerData.ApplySaveData(reloaded);
        Check(ConversationProgress.IsComplete(track,track.beats[0])&&ConversationProgress.IsComplete(track,track.beats[1]),"Actual save JSON round-trip preserves both unique optional dialogue beats");
    }
}
#endif
