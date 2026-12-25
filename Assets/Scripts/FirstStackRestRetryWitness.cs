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

/// <summary>One local approach fixture, then ordinary rest, arena, intentional
/// contact with live attacks, actual death and natural retry. No damage calls,
/// ability grants, enemy disabling, save slot writes or artificial respawn.</summary>
public static class FirstStackRestRetryWitness
{
    const string Result="FIRST STACK REST RETRY WITNESS SMOKE TEST";
    static Keyboard kb;static IEnumerator<double> run;static double next,deadline;
    [MenuItem("Tools/Adventure QA/Smoke Test First Stack Rest Retry Witness")]
    static void Start()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||run!=null||SceneManager.GetActiveScene().name!="Castle3"||
            string.IsNullOrEmpty(SessionState.GetString("BreakfastWar.QA.SaveRoot",""))){Debug.LogWarning("Use the isolated First Stack retry suite.");return;}
        run=Trial().GetEnumerator();next=EditorApplication.timeSinceStartup+1;deadline=next+130;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline||run==null)throw new InvalidOperationException("Guard or deadline.");
            if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}
            Debug.Log(Result+" PASSED: live rest, visual cue, real contact death, fixed anchor retry, fresh captain and still-locked Dash.");Stop();EditorApplication.ExitPlaymode();
        }
        catch(Exception e){Debug.LogError(Result+" FAILED: "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static BossBase Boss()=>UnityEngine.Object.FindAnyObjectByType<BossBase>();
    static void Keys(params Key[] keys){InputSystem.QueueStateEvent(kb,new KeyboardState(keys));InputSystem.Update();}
    static void Check(bool pass,string message){if(!pass)throw new InvalidOperationException(message);Debug.Log(Result+": "+message);}
    static IEnumerable<double> Capture(string path)
    {ScreenCapture.CaptureScreenshot(path);double end=EditorApplication.timeSinceStartup+4;while(!File.Exists(path)||new FileInfo(path).Length<4096){if(EditorApplication.timeSinceStartup>end)throw new IOException("Actual screenshot missing "+path);yield return .05;}}
    static IEnumerable<double> Trial()
    {
        kb=InputSystem.AddDevice<Keyboard>("Isolated First Stack retry walk");yield return .5;
        var hero=Hero();Check(hero.isGrounded&&PlayerData.HP==3&&!hero.CanDash,"Actual fresh base player.");
        var p=new Vector2(-60.1f,2.74f);var rb=hero.GetComponent<Rigidbody2D>();hero.transform.position=p;rb.position=p;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();yield return .6;
        double end=EditorApplication.timeSinceStartup+10;
        while(Hero().transform.position.x<-57.45f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Rest approach timeout");Keys(Key.D);yield return .035;}
        Keys();yield return .5;var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();
        Check(gm.TryGetCurrentRespawnPosition(out var anchor)&&Vector2.Distance(anchor,new Vector2(-57.4f,2.74f))<.08f&&Hero().isGrounded&&Boss()==null,"Actual walking set fixed rest outside dormant arena.");
        string folder=Path.GetFullPath(Path.Combine("Docs","FirstStackPacingQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")));Directory.CreateDirectory(folder);
        foreach(var w in Capture(Path.Combine(folder,"FirstStackRest.png")))yield return w;
        end=EditorApplication.timeSinceStartup+12;
        while(Boss()==null){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Arena approach timeout");Keys(Key.D);yield return .04;}
        Keys();yield return .1;var boss=Boss();var rules=boss.GetComponent<FirstStackCaptainRules>();Check(boss.hp==10&&rules!=null,"Actual introductory variant spawns at 10 HP.");
        bool photographed=false,safeObserved=false;int previousHP=PlayerData.HP;end=EditorApplication.timeSinceStartup+60;
        while(PlayerData.HP>0&&Hero()!=null&&!Hero().isDead&&Boss()!=null)
        {
            if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual contact trial timed out at HP="+PlayerData.HP+", boss="+boss.CurrentState);
            hero=Hero();boss=Boss();float dx=boss.transform.position.x-hero.transform.position.x;
            Keys(dx>0?Key.D:Key.A);
            if(boss.CurrentState==BossBase.BossBehaviorState.Recovery&&Mathf.Abs(dx)<2.3f&&!rules.ContactWindowLive)
            {
                Check(boss.contactDamage==0,"Real recovery is signalled and body contact is harmless.");safeObserved=true;
                if(!photographed){var cue=boss.GetComponentsInChildren<TMPro.TextMeshPro>(true).SingleOrDefault(t=>t.gameObject.name=="Captain readable attack cue");Check(cue!=null&&cue.enabled&&cue.text=="OPEN / STRIKE","Actual live recovery text is visible.");Keys();foreach(var w in Capture(Path.Combine(folder,"FirstStackOpen.png")))yield return w;photographed=true;}
            }
            if(previousHP!=PlayerData.HP){previousHP=PlayerData.HP;Debug.Log(Result+": real contact HP="+previousHP+", state="+boss.CurrentState);}
            yield return .045;
        }
        Keys();Check(safeObserved&&photographed&&PlayerData.HP<=0,"Actual attack contact consumed all three hearts; safe open cue observed.");
        end=EditorApplication.timeSinceStartup+15;
        while(Hero()==null||Hero().isDead||!Hero().isGrounded||PlayerData.HP!=PlayerData.MaxHP||SceneManager.GetActiveScene().name!="Castle3"||Boss()!=null){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual checkpoint respawn timeout.");yield return .07;}
        Check(Vector2.Distance(Hero().transform.position,new Vector2(-57.4f,2.74f))<.8f&&!PlayerData.HasCompletedGauntlet(new[]{"castle3-first-stack"})&&!Hero().CanDash,"Actual death respawned alive at the same local rest; no victory or Dash bypass.");
        end=EditorApplication.timeSinceStartup+12;
        while(Boss()==null){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Real retry entrance timeout");Keys(Key.D);yield return .04;}
        Keys();yield return .2;Check(Boss().hp==10&&PlayerData.HP==3&&BestiaryProgress.Defeated(BestiaryCatalog.StackId)==0&&!Hero().CanDash,"Actual retry spawns a full-health captain, fresh player and no false Bestiary defeat.");
        Debug.Log(Result+": actual captures at "+folder);
    }
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;run=null;}
}
#endif
