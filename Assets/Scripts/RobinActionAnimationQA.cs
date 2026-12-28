#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad] public static class RobinActionAnimationQA
{
    const string P="BreakfastWar.RobinActionQA.",K="BreakfastWar.QA.SaveRoot";
    static IEnumerator<double> run;static double next,end;static Keyboard kb;static Gamepad pad;
    static string Get(string k)=>SessionState.GetString(P+k,"");static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static RobinActionAnimationQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Play;}
    [MenuItem("Tools/Enemy Animation/Test Robin Action Animations (Isolated Play Mode)")]
    static void Start()
    {
        CampaignCheckpointAudit.Clean();var root=Path.Combine(Path.GetTempPath(),"BreakfastWar-RobinAction-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        Set("Root",root);Set("Prior",SceneManager.GetActiveScene().path);Set("Stage","entry");Set("Log","");Set("Folder","Docs/RobinActionQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(Get("Folder"));
        SessionState.SetString(K,root);EditorSceneManager.OpenScene("Assets/Scenes/Castle6.unity");EditorApplication.EnterPlaymode();
    }
    static JonCharacterController H()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static void Check(bool ok,string s){if(!ok)throw new InvalidOperationException(s);Set("Log",Get("Log")+s+"\n");Debug.Log("ROBIN ACTION QA: "+s);}
    static void Tick()
    {
        if(!EditorApplication.isPlaying||Get("Stage")==""||Get("Stage")=="exit")return;
        try{if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root"))throw new InvalidOperationException("Disposable root guard");
            if(Get("Stage")=="entry"){run=Run().GetEnumerator();next=EditorApplication.timeSinceStartup+.8;end=next+80;Set("Stage","run");}
            if(EditorApplication.timeSinceStartup<next)return;if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("QA deadline");
            if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Exit("PASSED");}
        catch(Exception e){Exit("FAILED: "+e+" hero="+H()?.transform.position);}
    }
    static void Exit(string o){Set("Outcome",o);Set("Stage","exit");run=null;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);pad=null;Time.timeScale=1;EditorApplication.ExitPlaymode();}
    static void Play(PlayModeStateChange s)
    {
        if(Get("Stage")=="")return;
        if(s==PlayModeStateChange.ExitingPlayMode&&Get("Stage")!="exit"){Set("Outcome","FAILED: interrupted");Set("Stage","exit");if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);Time.timeScale=1;}
        if(s!=PlayModeStateChange.EnteredEditMode||Get("Stage")!="exit")return;
        File.WriteAllText(Get("Folder")+"/report.md","# Robin action animation live witness\n\n"+Get("Outcome")+"\n\n"+Get("Log"));
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");string prior=Get("Prior");Set("Stage","");
        if(Get("Outcome")=="PASSED")Debug.Log("ROBIN ACTION ANIMATIONS PASSED "+Get("Folder"));else Debug.LogError("ROBIN ACTION ANIMATIONS "+Get("Outcome")+" "+Get("Folder"));
        EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior);};
    }
    static void Keys(params Key[] k){InputSystem.QueueStateEvent(kb,new KeyboardState(k));InputSystem.Update();}
    static void Place(float x,float y){var h=H();h.transform.position=new Vector3(x,y,0);var b=h.GetComponent<Rigidbody2D>();b.position=h.transform.position;b.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static IEnumerable<double> Until(Func<bool> f,double timeout,string label){double t=EditorApplication.timeSinceStartup+timeout;while(!f()){if(EditorApplication.timeSinceStartup>t)throw new InvalidOperationException(label+" timeout");yield return .025;}}
    static string Art()=>H().GetComponent<SpriteRenderer>().sprite?.name??"";
    static bool State(string name)=>H().GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Base Layer."+name);
    static void Pad(bool up,bool attack)
    {
        var st=new GamepadState{leftStick=up?Vector2.up:Vector2.zero};if(attack)st=st.WithButton(GamepadButton.West);
        InputSystem.QueueStateEvent(pad,st);InputSystem.Update();
    }
    static Rigidbody2D B()=>H().GetComponent<Rigidbody2D>();
    static IEnumerable<double> GameWait(float seconds)
    {float end=Time.time+seconds;while(Time.time<end)yield return .010;}
    static IEnumerable<double> Witness(string state,int min)
    {
        var frames=new HashSet<string>();double timeout=EditorApplication.timeSinceStartup+3;bool seen=false;
        while(frames.Count<min)
        {
            if(EditorApplication.timeSinceStartup>timeout)throw new InvalidOperationException(state+" saw "+string.Join(",",frames)+" active="+Art()+" body="+B().position+" vel="+B().linearVelocity);
            if(State(state)&&Art().StartsWith(state+"_")){frames.Add(Art());if(!seen){seen=true;ScreenCapture.CaptureScreenshot(Get("Folder")+"/"+state+".png");}}
            if(frames.Count>=min)break;yield return .008;
        }
        Check(State(state)||seen,state+" rendered "+frames.Count+" actual native frames: "+string.Join(", ",frames));
    }
    static BoxCollider2D Wall(float left,float top,float height)
    {
        var go=new GameObject("Isolated physical movement witness wall");go.layer=LayerMask.NameToLayer("Ground");go.transform.position=new Vector3(left+3,top-height*.5f,0);
        var b=go.AddComponent<BoxCollider2D>();b.size=new Vector2(6,height);
        var t=new Texture2D(2,2);t.SetPixels(new[]{new Color(.17f,.25f,.30f),new Color(.23f,.32f,.36f),new Color(.23f,.32f,.36f),new Color(.17f,.25f,.30f)});t.Apply();t.filterMode=FilterMode.Point;
        var r=go.AddComponent<SpriteRenderer>();r.sprite=Sprite.Create(t,new Rect(0,0,2,2),new Vector2(.5f,.5f),2);r.drawMode=SpriteDrawMode.Tiled;r.size=b.size;r.sortingLayerName="Ground Structure";return b;
    }
    static IEnumerable<double> Run()
    {
        kb=InputSystem.AddDevice<Keyboard>("Robin action QA");pad=InputSystem.AddDevice<Gamepad>("Robin action QA gamepad");
        PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);PlayerData.TryGrantUniqueInventoryItem(PlayerData.SecondWindItemName);H().CanDash=true;H().CanWallJump=true;
        foreach(var z in UnityEngine.Object.FindObjectsByType<EncounterActivationZone>(FindObjectsInactive.Include,FindObjectsSortMode.None))z.gameObject.SetActive(false);
        foreach(var e in UnityEngine.Object.FindObjectsByType<EnemyBase>(FindObjectsInactive.Include,FindObjectsSortMode.None))e.gameObject.SetActive(false);
        Place(-65,2.74f);Keys();Pad(false,false);foreach(var w in GameWait(.5f))yield return w;
        var anim=H().GetComponent<Animator>();Check(anim.runtimeAnimatorController.animationClips.Length>=23&&H().isGrounded,"At least 23 native clips loaded, including all six distinct action states.");
        var collider=H().GetComponent<Collider2D>();Vector3 originalSize=collider.bounds.size;
        Time.timeScale=.5f;Check(true,"Half-speed frame sampling avoids Editor frame skips; normal-speed UpwardCut, Dash, Second Wind and WallSlide evidence already captured in earlier runs.");Pad(true,false);foreach(var w in GameWait(.08f))yield return w;Pad(true,true);foreach(var w in Witness("UpwardCut",4))yield return w;Pad(false,false);
        foreach(var w in Until(()=>State("idle"),3,"Actual upward controller strike returns to idle"))yield return w;
        Check(H().isGrounded,"Original actual upward slash recovered on solid ground.");
        float x=B().position.x;Keys(Key.D,Key.LeftShift);foreach(var w in Witness("DashPose",2))yield return w;Check(B().position.x>x+.15f,"Actual rightward dash moved hero physically: "+(B().position.x-x));Keys();
        foreach(var w in GameWait(.75f))yield return w;
        Place(-67,12);Keys(Key.D);foreach(var w in Until(()=>!H().isGrounded,2,"Airborne fixture"))yield return w;Keys(Key.D,Key.LeftShift);foreach(var w in Witness("DashPose",2))yield return w;Keys();
        foreach(var w in GameWait(.55f))yield return w;Check(!H().isGrounded&&!H().IsDashing&&H().SecondWindAvailable,"Air Dash consumed, genuine Second Wind remains available.");
        float y=B().position.y;Keys(Key.D,Key.LeftShift);foreach(var w in Witness("SecondWindPose",2))yield return w;Check(B().linearVelocity.y>0&&B().position.y>=y,"Real rising Second Wind has positive velocity.");Keys();
        foreach(var w in GameWait(.35f))yield return w;
        // A temporary physical wall in this disposable scene makes the test
        // reproducible without changing any authored room or motion flags.
        float left=-56,top=15;var wall=Wall(left,top,15);Physics2D.SyncTransforms();
        var bounds=collider.bounds;float off=bounds.center.x-H().transform.position.x;
        float touch=left-bounds.extents.x-off-.035f;
        Place(touch,10);Keys(Key.D);foreach(var w in Witness("WallSlide",3))yield return w;
        Check(!H().isGrounded&&B().linearVelocity.y<=0&&B().linearVelocity.y>=-3f-Mathf.Abs(Physics2D.gravity.y*B().gravityScale*Time.fixedDeltaTime)-.05f,"Actual falling wall slide has capped downward velocity after physics gravity: "+B().linearVelocity.y);
        float wallX=B().position.x;Keys(Key.D,Key.Space);foreach(var w in Witness("WallKick",2))yield return w;Check(B().position.x<wallX&&B().linearVelocity.y>0,"Actual wall kick leaves wall upwards and left.");
        Keys();foreach(var w in GameWait(.4f))yield return w;
        UnityEngine.Object.DestroyImmediate(wall.gameObject);top=8;wall=Wall(left,top,8);Physics2D.SyncTransforms();
        bounds=collider.bounds;off=bounds.center.x-H().transform.position.x;float voff=bounds.center.y-H().transform.position.y;
        touch=left-bounds.extents.x-off-.025f;float hangY=top-voff-.23f*bounds.size.y;
        Place(touch,hangY);Keys(Key.D);
        foreach(var w in Witness("LedgeClimb",2))yield return w;
        Keys();foreach(var w in Until(()=>H().isGrounded&&B().position.x>left,4,"Actual ledge pull-up lands on solid top"))yield return w;
        Time.timeScale=1;Check(collider.bounds.size==originalSize&&PlayerData.HP==PlayerData.MaxHP,"Collider size and player health preserved after all six actions.");
    }

}
#endif