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

public static class PeacefulRemainingHubSmokeTest
{
    const string Result="PEACEFUL REMAINING HUB SMOKE TEST";
    sealed class Route
    {
        public string track,actor;public float west,east;public int decks;public (float x,float y,bool jump)[] up,down,reverse,westDown;
        public Route(string track,string actor,float west,float east,int decks,(float,float,bool)[] up,(float,float,bool)[] down,(float,float,bool)[] reverse,(float,float,bool)[] westDown){this.track=track;this.actor=actor;this.west=west;this.east=east;this.decks=decks;this.up=up;this.down=down;this.reverse=reverse;this.westDown=westDown;}
    }
    static readonly Dictionary<string,Route> Routes=new Dictionary<string,Route>{
        ["DropfieldDispatchLanding"]=new Route("sedge-airmail-stitcher","Sedge, airmail bag stitcher",-69.1f,-57.1f,3,new[]{(-66.9f,4.74f,true),(-64.1f,7.24f,true)},new[]{(-58.9f,4.74f,false),(-57.1f,2.74f,false)},new[]{(-58.9f,4.74f,true),(-62f,7.24f,true)},new[]{(-66.9f,4.74f,false),(-69.1f,2.74f,false)}),
        ["DropfieldWatchPost"]=new Route("hollis-lookout","Hollis, retired lookout",-57.2f,-45.85f,5,new[]{(-55.25f,4.74f,true),(-53.72f,6.54f,true),(-52.35f,8.44f,true)},new[]{(-48.95f,6.34f,false),(-47.55f,4.44f,false),(-45.85f,2.74f,false)},new[]{(-47.55f,4.44f,true),(-48.95f,6.34f,true),(-50.55f,8.44f,true)},new[]{(-53.72f,6.54f,false),(-55.25f,4.74f,false),(-57.2f,2.74f,false)}),
        ["HarvestInspectionOffice"]=new Route("nib-inspection-clerk","Nib, inspection clerk",-63.1f,-53.05f,3,new[]{(-61.25f,4.74f,true),(-59.05f,7.14f,true)},new[]{(-54.95f,4.74f,false),(-53.05f,2.74f,false)},new[]{(-54.95f,4.74f,true),(-56.9f,7.14f,true)},new[]{(-61.25f,4.74f,false),(-63.1f,2.74f,false)}),
        ["HarvestServiceOutlet"]=new Route("rollin-maintenance-porter","Rollin, maintenance porter",-43.0f,-32.6f,3,new[]{(-40.8f,4.74f,true),(-38.2f,7.34f,true)},new[]{(-34.4f,4.74f,false),(-32.6f,2.74f,false)},new[]{(-34.4f,4.74f,true),(-36.0f,7.34f,true)},new[]{(-40.8f,4.74f,false),(-43.0f,2.74f,false)}),
        ["HarvestFreightJunction"]=new Route("tally-cargo-clerk","Tally, cargo tally clerk",-69.1f,-52f,5,new[]{(-67f,4.74f,true),(-64.65f,6.54f,true),(-61.1f,8.64f,true)},new[]{(-55.85f,6.44f,false),(-53.85f,4.74f,false),(-52f,2.74f,false)},new[]{(-53.85f,4.74f,true),(-55.85f,6.44f,true),(-58.9f,8.64f,true)},new[]{(-64.65f,6.54f,false),(-67f,4.74f,false),(-69.1f,2.74f,false)}),
        ["ArchiveErasedAnnex"]=new Route("mneme-forgotten-shelves","Mneme, keeper of forgotten shelves",-70.1f,-60.7f,3,new[]{(-68.2f,4.74f,true),(-66.1f,7.14f,true)},new[]{(-62.2f,4.74f,false),(-60.7f,2.74f,false)},new[]{(-62.2f,4.74f,true),(-63.9f,7.14f,true)},new[]{(-68.2f,4.74f,false),(-70.1f,2.74f,false)}),
        ["ArchiveQuillCourt"]=new Route("parch-student-reader","Parch, student reader",-51.1f,-33f,5,new[]{(-48.5f,4.74f,true),(-45.9f,6.64f,true),(-43.1f,8.54f,true)},new[]{(-37.9f,6.64f,false),(-35.4f,4.74f,false),(-33f,2.74f,false)},new[]{(-35.4f,4.74f,true),(-37.9f,6.64f,true),(-40.9f,8.54f,true)},new[]{(-45.9f,6.64f,false),(-48.5f,4.74f,false),(-51.1f,2.74f,false)}),
        ["ExportYard"]=new Route("vera-relief-volunteer","Vera, relief volunteer",-5.2f,6f,3,new[]{(-3f,4.74f,true),(-.4f,7.24f,true)},new[]{(3.95f,4.74f,false),(6f,2.74f,false)},new[]{(3.95f,4.74f,true),(1.8f,7.24f,true)},new[]{(-3f,4.74f,false),(-5.2f,2.74f,false)})
    };
    static Keyboard kb;static IEnumerator<double> steps;static double next,deadline;static string scene;static Route route;
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static PersistentConversation Actor()=>GameObject.Find(route.actor)?.GetComponent<PersistentConversation>();
    static void Keys(params Key[] keys){InputSystem.QueueStateEvent(kb,new KeyboardState(keys));InputSystem.Update();}
    static void Check(bool b,string s){if(!b)throw new InvalidOperationException(s);Debug.Log(Result+": "+scene+" "+s);}
    [MenuItem("Tools/Opening Chapter/Smoke Test Eight Remaining Peaceful Hubs")]
    static void Begin(){scene=SceneManager.GetActiveScene().name;if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||steps!=null||!Routes.TryGetValue(scene,out route)||string.IsNullOrEmpty(SessionState.GetString("BreakfastWar.QA.SaveRoot","")))return;steps=Run().GetEnumerator();next=EditorApplication.timeSinceStartup+1.4;deadline=next+160;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    static void Tick(){if(EditorApplication.timeSinceStartup<next)return;try{if(EditorApplication.timeSinceStartup>deadline||PlayerSaveSystem.HasActiveSlot)throw new InvalidOperationException("Timeout or isolation lost");if(steps.MoveNext()){next=EditorApplication.timeSinceStartup+steps.Current;return;}Debug.Log(Result+" PASSED: "+scene);Stop();EditorApplication.ExitPlaymode();}catch(Exception e){Debug.LogError(Result+" FAILED: "+scene+" "+e);Stop();EditorApplication.ExitPlaymode();}}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;steps?.Dispose();steps=null;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;}
    static IEnumerable<double> Jump(float x,float y)
    {
        var origin=Hero().transform.position;Check(Hero().isGrounded,"Real jump from "+origin);double end=EditorApplication.timeSinceStartup+4;bool started=false;float peak=origin.y;
        while(EditorApplication.timeSinceStartup<end){var p=Hero().transform.position;peak=Mathf.Max(peak,p.y);if(started&&Hero().isGrounded&&Mathf.Abs(p.x-x)<.65f&&Mathf.Abs(p.y-y)<.85f)break;var dir=p.x<x?Key.D:Key.A;if(Mathf.Abs(p.x-x)>.2f)Keys(dir,Key.Space);else Keys(Key.Space);started=true;yield return .035;if(peak>=y+.1f&&Mathf.Abs(Hero().transform.position.x-x)<.22f){Keys();yield return .20;break;}}
        Keys();end=EditorApplication.timeSinceStartup+3;double stable=-1;
        while(EditorApplication.timeSinceStartup<end){var h=Hero();bool grounded=h.isGrounded&&Mathf.Abs(h.GetComponent<Rigidbody2D>().linearVelocity.y)<.15f;if(grounded){if(stable<0)stable=EditorApplication.timeSinceStartup;if(EditorApplication.timeSinceStartup-stable>.13)break;}else stable=-1;yield return .035;}var landed=Hero().transform.position;
        Check(stable>=0&&EditorApplication.timeSinceStartup-stable>.12&&Hero().isGrounded&&!Hero().isDead&&Mathf.Abs(landed.x-x)<.9f&&Mathf.Abs(landed.y-y)<.85f,"Actual single jump lands and settles at "+landed+" expected "+x+","+y+" peak="+peak);yield return .16;
    }
    static IEnumerable<double> Walk(float x,float y,bool stayOnFloor=false)
    {
        var start=Hero().transform.position;float maxY=start.y;double end=EditorApplication.timeSinceStartup+18;
        while(Mathf.Abs(Hero().transform.position.x-x)>.23f&&EditorApplication.timeSinceStartup<end){Keys(Hero().transform.position.x<x?Key.D:Key.A);yield return .035;maxY=Mathf.Max(maxY,Hero().transform.position.y);}
        Keys();yield return .5;var q=Hero().transform.position;Check(Hero().isGrounded&&!Hero().isDead&&Mathf.Abs(q.x-x)<.9f&&Mathf.Abs(q.y-y)<.9f&&(!stayOnFloor||maxY<3.4f),"Actual walk/drop from "+start+" to "+q+(stayOnFloor?" without climbing (highest y "+maxY+")":""));
    }
    static IEnumerable<double> RouteSteps((float x,float y,bool jump)[] data){foreach(var step in data)foreach(var d in step.jump?Jump(step.x,step.y):Walk(step.x,step.y))yield return d;}
    static IEnumerable<double> E(){InputSystem.QueueStateEvent(kb,new KeyboardState(Key.E));yield return .18;InputSystem.QueueStateEvent(kb,new KeyboardState());yield return .22;}
    static IEnumerable<double> Run()
    {
        var track=ConversationCatalog.Get(route.track);Check(track!=null&&track.beats.Length==2&&Actor()!=null&&Actor().GetComponent<SpriteRenderer>().sprite!=null,"Two revisitable authored beats and original resident art");
        var root=GameObject.Find("Peaceful resident area");var boxes=root.GetComponentsInChildren<BoxCollider2D>();Check(boxes.Length==route.decks&&boxes.All(c=>!c.isTrigger&&c.GetComponent<PlatformEffector2D>()!=null),"Actual optional one-way shelves, no new ground-level solid obstacle");
        Check(UnityEngine.Object.FindObjectsByType<EnemyBase>(FindObjectsSortMode.None).Length==0,"No active foes");kb=InputSystem.AddDevice<Keyboard>("Peaceful hub actual input");var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(route.west,2.74f,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();yield return 1;
        Check(h.isGrounded&&!h.CanDash&&!h.CanDoubleJump&&PlayerData.HP==3,"Base toolkit and healthy local concourse fixture");
        foreach(var d in Walk(route.east,2.74f,true))yield return d;foreach(var d in Walk(route.west,2.74f,true))yield return d;
        Check(Actor().ActiveBeatId==null,"Both original horizontal concourse directions remain direct and dialogue does not auto-start");
        foreach(var d in RouteSteps(route.up))yield return d;
        Check(Actor().ActiveBeatId==null,"Actual upper route reaches resident without forced interaction");string folder=Path.Combine("Docs","HubCaptures");Directory.CreateDirectory(folder);ScreenCapture.CaptureScreenshot(Path.Combine(folder,scene+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png"));yield return .25;
        foreach(var d in E())yield return d;Check(Actor().ActiveBeatId==track.beats[0].id&&Actor().ActiveLineId=="01","Actual E opens first optional line");
        for(int i=0;i<track.beats[0].lines.Length;i++){foreach(var d in E())yield return d;}Check(ConversationProgress.IsComplete(track,track.beats[0])&&Actor().CompletedThisVisit,"First optional sequence completes through real input");
        foreach(var d in RouteSteps(route.down))yield return d;foreach(var d in RouteSteps(route.reverse))yield return d;foreach(var d in RouteSteps(route.westDown))yield return d;
        Check(PlayerData.HP==3&&Hero().isGrounded,"Both real optional climbing directions and drops, no damage");
        SceneManager.LoadScene(scene);yield return 1.5;Check(!Actor().CompletedThisVisit&&ConversationProgress.IsComplete(track,track.beats[0]),"Actual scene revisit retains first beat");
        // The second conversation is tested after another actual local climb. Starting
        // at the real lower-bank fixture avoids unrelated existing NPC cutscenes.
        h=Hero();rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(route.west,2.74f,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();yield return .6;
        foreach(var d in RouteSteps(route.up))yield return d;foreach(var d in E())yield return d;Check(Actor().ActiveBeatId==track.beats[1].id,"Later visit opens distinct second beat");for(int i=0;i<track.beats[1].lines.Length;i++){foreach(var d in E())yield return d;}
        Check(ConversationProgress.IsComplete(track,track.beats[1])&&ConversationProgress.NextAvailable(track)==null,"Both conversations uniquely complete");PlayerData.ApplySaveData(JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData())));Check(ConversationProgress.IsComplete(track,track.beats[0])&&ConversationProgress.IsComplete(track,track.beats[1]),"Real save JSON preserves both optional beats");
    }
}
#endif
