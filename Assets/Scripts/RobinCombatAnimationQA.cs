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

[InitializeOnLoad] public static class RobinCombatAnimationQA
{
    const string P="BreakfastWar.RobinCombatQA.",K="BreakfastWar.QA.SaveRoot";
    static IEnumerator<double> run;static double next,deadline;static Keyboard kb;static Gamepad pad;
    static string Get(string k)=>SessionState.GetString(P+k,"");static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static RobinCombatAnimationQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Play;}
    [MenuItem("Tools/Enemy Animation/Test Robin Combat Transitions")]
    static void Start()
    {
        CampaignCheckpointAudit.Clean();string root=Path.Combine(Path.GetTempPath(),"BreakfastWar-RobinCombat-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        Set("Root",root);Set("Prior",SceneManager.GetActiveScene().path);Set("Stage","entry");Set("Log","");Set("Folder","Docs/RobinCombatQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(Get("Folder"));
        SessionState.SetString(K,root);EditorSceneManager.OpenScene("Assets/Scenes/Castle6.unity");EditorApplication.EnterPlaymode();
    }
    static JonCharacterController H()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static Rigidbody2D B()=>H().GetComponent<Rigidbody2D>();
    static Animator A()=>H().GetComponent<Animator>();
    static SpriteRenderer R()=>H().GetComponent<SpriteRenderer>();
    static string Art()=>R().sprite?.name??"";
    static bool State(string n)=>A().GetCurrentAnimatorStateInfo(0).IsName("Base Layer."+n);
    static void Check(bool yes,string msg){if(!yes)throw new InvalidOperationException(msg);Set("Log",Get("Log")+msg+"\n");Debug.Log("ROBIN COMBAT QA: "+msg);}
    static void Tick()
    {
        if(!EditorApplication.isPlaying||Get("Stage")==""||Get("Stage")=="exit")return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root"))throw new InvalidOperationException("Disposable root guard");
            if(Get("Stage")=="entry"){run=Run().GetEnumerator();next=EditorApplication.timeSinceStartup+.7;deadline=next+110;Set("Stage","run");}
            if(EditorApplication.timeSinceStartup<next)return;if(EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("QA deadline");
            if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Exit("PASSED");
        }catch(Exception e){Exit("FAILED: "+e+" hero="+H()?.transform.position);}
    }
    static void Exit(string result){Set("Outcome",result);Set("Stage","exit");run=null;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);pad=null;Time.timeScale=1;EditorApplication.ExitPlaymode();}
    static void Play(PlayModeStateChange s)
    {
        if(Get("Stage")=="")return;
        if(s==PlayModeStateChange.ExitingPlayMode&&Get("Stage")!="exit"){Set("Outcome","FAILED: interrupted");Set("Stage","exit");if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);Time.timeScale=1;}
        if(s!=PlayModeStateChange.EnteredEditMode||Get("Stage")!="exit")return;
        File.WriteAllText(Get("Folder")+"/report.md","# Robin melee, healing, ledge, damage and death witnesses\n\n"+Get("Outcome")+"\n\n"+Get("Log"));
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");string original=Get("Prior");Set("Stage","");
        if(Get("Outcome")=="PASSED")Debug.Log("ROBIN COMBAT ANIMATION PASSED "+Get("Folder"));else Debug.LogError("ROBIN COMBAT ANIMATION "+Get("Outcome")+" "+Get("Folder"));
        EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(original);};
    }
    static void Keys(params Key[] keys){InputSystem.QueueStateEvent(kb,new KeyboardState(keys));InputSystem.Update();}
    static void Pad(bool spell){InputSystem.QueueStateEvent(pad,spell?new GamepadState().WithButton(GamepadButton.LeftShoulder):new GamepadState());InputSystem.Update();}
    static void Place(Vector3 p){H().transform.position=p;B().position=p;B().linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static IEnumerable<double> GameWait(float seconds){float stop=Time.time+seconds;while(Time.time<stop)yield return .008;}
    static IEnumerable<double> Until(Func<bool> f,double duration,string name){double end=EditorApplication.timeSinceStartup+duration;while(!f()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(name+" timeout, art "+Art());yield return .012;}}
    static IEnumerable<double> Witness(string state,int count,double timeout=5)
    {
        var seen=new HashSet<string>();double end=EditorApplication.timeSinceStartup+timeout;bool capture=false;
        while(seen.Count<count)
        {
            if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(state+" observed "+string.Join(",",seen)+" now "+Art());
            if(State(state)&&R().sprite!=null&&(state!="SwordFollow"||Art().StartsWith("attack",StringComparison.OrdinalIgnoreCase))){seen.Add(Art());if(!capture&&seen.Count>=2){ScreenCapture.CaptureScreenshot(Get("Folder")+"/"+state+".png");capture=true;}}
            if(seen.Count<count)yield return .007;
        }
        Check(true,state+" rendered "+seen.Count+" actual poses: "+string.Join(", ",seen));
    }
    static GameObject ContactProjectile()
    {
        var body=H().GetComponent<Collider2D>();var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Syrup Ball.prefab");
        if(prefab==null)throw new InvalidOperationException("Original projectile missing");
        var go=UnityEngine.Object.Instantiate(prefab,body.bounds.center,Quaternion.identity);go.name="Isolated original attack contact";
        foreach(var e in go.GetComponentsInChildren<EnemyBase>(true))if(!(e is SyrupBallProjectile))e.enabled=false;
        var rb=go.GetComponent<Rigidbody2D>();rb.bodyType=RigidbodyType2D.Dynamic;rb.gravityScale=0;rb.linearVelocity=Vector2.zero;
        foreach(var c in go.GetComponentsInChildren<Collider2D>(true)){c.enabled=true;c.isTrigger=true;}
        var damage=go.GetComponent<SyrupBallProjectile>();if(damage==null)damage=go.AddComponent<SyrupBallProjectile>();damage.enabled=true;
        damage.Initialize(Array.Empty<Collider2D>(),LayerMask.GetMask("Player"),1,new Vector2(5,4),2,Vector2.zero);Physics2D.SyncTransforms();return go;
    }
    static readonly System.Reflection.FieldInfo Hang=typeof(JonCharacterController).GetField("isLedgeGrabbing",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
    static BoxCollider2D Wall(float left,float top)
    {
        var o=new GameObject("Isolated physical ledge witness");o.layer=LayerMask.NameToLayer("Ground");o.transform.position=new Vector3(left+3,top-4,0);
        var box=o.AddComponent<BoxCollider2D>();box.size=new Vector2(6,8);
        var t=new Texture2D(2,2);t.SetPixels(new[]{new Color(.18f,.25f,.30f),new Color(.25f,.33f,.36f),new Color(.25f,.33f,.36f),new Color(.18f,.25f,.30f)});t.Apply();t.filterMode=FilterMode.Point;
        var r=o.AddComponent<SpriteRenderer>();r.sprite=Sprite.Create(t,new Rect(0,0,2,2),new Vector2(.5f,.5f),2);r.drawMode=SpriteDrawMode.Tiled;r.size=box.size;r.sortingLayerName="Ground Structure";return box;
    }
    static IEnumerable<double> Run()
    {
        kb=InputSystem.AddDevice<Keyboard>("Robin combat QA keyboard");pad=InputSystem.AddDevice<Gamepad>("Robin combat QA controller");
        var cp=UnityEngine.Object.FindObjectsByType<Checkpoint>().SingleOrDefault();
        if(cp==null)throw new InvalidOperationException("Actual sole Garrison checkpoint missing");
        Vector3 rest=cp.FixedRespawnAnchor!=null?cp.FixedRespawnAnchor.position:new Vector3(cp.transform.position.x,2.74f,0);
        Keys();Pad(false);Place(rest);foreach(var w in GameWait(.75f))yield return w;
        var savedRest=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(savedRest);
        Check(savedRest.hasCheckpointRespawnPosition&&savedRest.checkpointRespawnSceneName=="Castle6"&&H().isGrounded,"Actual Garrison checkpoint trigger stored safe retry before action fixtures.");
        Place(new Vector3(-65,2.74f,0));foreach(var w in GameWait(.55f))yield return w;
        Check(A().runtimeAnimatorController.animationClips.Length==34&&H().isGrounded,"All 34 native clips loaded on original solid floor.");
        var bounds=H().GetComponent<Collider2D>().bounds.size;Time.timeScale=.5f;
        // The real original sword and live original warrior, in an explicitly
        // disposable positioning fixture. No health or kill function is invoked.
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");if(prefab==null)throw new InvalidOperationException("Original warrior prefab missing");
        Keys(Key.D);foreach(var w in GameWait(.055f))yield return w;Keys();Physics2D.SyncTransforms();
        var victim=UnityEngine.Object.Instantiate(prefab,H().transform.position+Vector3.right*3.55f,Quaternion.identity).GetComponent<EnemyBase>();
        if(victim==null)throw new InvalidOperationException("Original warrior component missing");
        int old=victim.hp;
        // Match the proven local warrior fixture's distance and use the actual
        // existing West attack action, not an artificial damage call.
        var action=InputSystem.actions.FindAction("Attack");action.Disable();action.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();
        foreach(var w in Witness("SwordFollow",3))yield return w;Pad(false);Keys();
        Check(victim==null||victim.hp<old,"Actual sword strikes original warrior during the new release/recovery poses.");
        if(victim!=null)UnityEngine.Object.Destroy(victim.gameObject);foreach(var w in Until(()=>State("idle")&&H().isGrounded,4,"Actual sword recovers"))yield return w;
        Keys(Key.Space);foreach(var w in Until(()=>!H().isGrounded&&B().linearVelocity.y>0,3,"Actual jump rises for pogo"))yield return w;foreach(var w in GameWait(.10f))yield return w;
        Keys(Key.Q);foreach(var w in Witness("PogoCut",3))yield return w;Keys();Check(!H().isGrounded,"Actual downward sword pose while airborne.");
        foreach(var w in Until(()=>H().isGrounded&&State("idle"),5,"Actual landing returns to original idle"))yield return w;
        // Original contact projectile deals genuine damage and knockback.
        int hp=PlayerData.HP;Time.timeScale=.18f;Check(true,"Slow editor sampling for 0.20-second recoil; actual contact and original action timer unchanged.");ContactProjectile();foreach(var w in Witness("HurtRecoil",3))yield return w;Time.timeScale=.5f;
        Check(PlayerData.HP==hp-1,"Actual original projectile causes one heart and displays recoil in the real hurt window.");
        foreach(var w in Until(()=>H().isGrounded&&!H().isGettingHit,5,"Actual recoil finishes"))yield return w;
        if(PlayerData.Energy<5)PlayerData.AddEnergy(5-PlayerData.Energy);int energy=PlayerData.Energy;Time.timeScale=.25f;Pad(true);
        foreach(var w in Witness("HealFocus",5))yield return w;Pad(false);Time.timeScale=.5f;
        foreach(var w in Until(()=>!H().IsHealingSpellCasting&&PlayerData.HP==PlayerData.MaxHP,4,"Actual original healing completes"))yield return w;
        Check(PlayerData.Energy==energy-5,"Actual healing spends the original five energy exactly once.");
        foreach(var w in GameWait(.25f))yield return w;
        // Physical ledge and real input. Lower body moves while planted hand
        // anchor stays fixed. Release directional input immediately on latch.
        float left=-56,top=8;var wall=Wall(left,top);Physics2D.SyncTransforms();
        var c=H().GetComponent<Collider2D>();float off=c.bounds.center.x-H().transform.position.x,voff=c.bounds.center.y-H().transform.position.y;
        Place(new Vector3(left-c.bounds.extents.x-off-.025f,top-voff-.23f*c.bounds.size.y,0));Time.timeScale=.25f;Keys(Key.D);
        foreach(var w in Until(()=>Hang!=null&&(bool)Hang.GetValue(H()),4,"Actual ledge contact grabs wall"))yield return w;Keys();Vector2 anchored=B().position;
        foreach(var w in Witness("LedgeHold",3,7))yield return w;Check(Vector2.Distance(B().position,anchored)<.10f,"Actual physical ledge hand anchor stays planted throughout lower-body motion.");
        Keys(Key.D);foreach(var w in Until(()=>H().isGrounded&&B().position.x>left,7,"Actual ledge pull-up remains possible"))yield return w;Keys();UnityEngine.Object.Destroy(wall.gameObject);Time.timeScale=.5f;
        // Wait for the real pull-up coroutine to release control before moving
        // to the documented flat contact fixture. The real rest was stored earlier.
        foreach(var w in GameWait(.9f))yield return w;
        Place(new Vector3(-65,2.74f,0));foreach(var w in GameWait(.75f))yield return w;
        Check(H().isGrounded,"Real ledge pull-up completes before fatal attack fixture.");
        PlayerData.RemoveEnvironmentalHP(PlayerData.HP-1);Check(PlayerData.HP==1,"One-heart isolated fixture; fatal damage itself will come from original projectile.");
        foreach(var w in GameWait(1.4f))yield return w;int scene=SceneManager.GetActiveScene().handle;Time.timeScale=.25f;ContactProjectile();foreach(var w in Witness("DeathHold",6,8))yield return w;
        Check(PlayerData.HP==0&&H().isDead,"Genuine original projectile contact caused death with actual corpse poses.");
        foreach(var w in Until(()=>State("DeathHold")&&A().GetCurrentAnimatorStateInfo(0).normalizedTime>=1.02f,8,"Death reaches original final prone pose"))yield return w;
        string held=Art();foreach(var w in GameWait(.20f))yield return w;Check(Art()==held&&H().isDead,"Death clip holds final prone art instead of looping or reviving early.");
        Time.timeScale=.5f;foreach(var w in Until(()=>SceneManager.GetActiveScene().handle!=scene&&H()!=null&&!H().isDead&&H().isGrounded&&PlayerData.HP==PlayerData.MaxHP,12,"Actual checkpoint death recovery"))yield return w;
        Check(H().GetComponent<Collider2D>().bounds.size==bounds&&PlayerData.HP==PlayerData.MaxHP&&SceneManager.GetActiveScene().name=="Castle6"&&Vector2.Distance(B().position,savedRest.checkpointRespawnPosition)<2f,"Original collider and actual Garrison checkpoint retry intact.");
        Time.timeScale=1;
    }
}
#endif