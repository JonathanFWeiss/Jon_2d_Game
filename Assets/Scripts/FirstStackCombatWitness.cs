#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

/// <summary>Isolated real-sword benchmark for the legacy first major duel.
/// Only the start position is a fixture, on a real approach floor. All combat,
/// bosses, doors, health, physics and the real reward are unchanged. The test
/// reads boss state for repeatability, not as a substitute for human telegraphs.</summary>
public static class FirstStackCombatWitness
{
    const string Result="FIRST STACK REAL SWORD WITNESS SMOKE TEST";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;
    [MenuItem("Tools/Adventure QA/Smoke Test First Stack Real Sword Witness")]
    static void Begin()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||run!=null||
            SceneManager.GetActiveScene().name!="Castle3"||string.IsNullOrEmpty(SessionState.GetString("BreakfastWar.QA.SaveRoot",""))){Debug.LogWarning("Use the isolated First Stack sword witness suite.");return;}
        run=Trial().GetEnumerator();next=EditorApplication.timeSinceStartup+.8;deadline=next+200;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline||run==null)throw new InvalidOperationException("Fixture guard or overall deadline.");
            if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}
            Debug.Log(Result+" PASSED: real sword attacks yielded victory, Dash and one Bestiary count, no fixture upgrades or synthetic damage.");Stop();EditorApplication.ExitPlaymode();
        }
        catch(Exception e){Debug.LogError(Result+" FAILED: "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static void Assert(bool yes,string label){if(!yes)throw new InvalidOperationException(label);Debug.Log(Result+": "+label);}
    static void Keys(params Key[] keys){InputSystem.QueueStateEvent(kb,new KeyboardState(keys));InputSystem.Update();}
    static void Pad(bool pressed){InputSystem.QueueStateEvent(pad,pressed?new GamepadState().WithButton(GamepadButton.West):new GamepadState());InputSystem.Update();}
    static IEnumerable<double> Trial()
    {
        kb=InputSystem.AddDevice<Keyboard>("Isolated First Stack real sword keyboard");pad=InputSystem.AddDevice<Gamepad>("Isolated First Stack real sword pad");
        yield return .8;
        var hero=Hero();Assert(hero!=null&&hero.isGrounded&&!hero.CanDash&&!hero.CanDoubleJump&&!hero.CanWallJump&&PlayerData.HP==3,"Fresh base kit and three hearts before real local fight.");
        // Existing floor runs from -61 to -18 at y=1. Approach position is outside
        // the gauntlet; the player then walks into the trigger normally.
        var body=hero.GetComponent<Rigidbody2D>();var start=new Vector2(-60.1f,2.74f);hero.transform.position=start;body.position=start;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();
        yield return .75;Assert(hero.isGrounded&&!hero.isDead&&UnityEngine.Object.FindAnyObjectByType<BossBase>()==null,"Real floor before dormant First Stack arena.");
        double end=EditorApplication.timeSinceStartup+10;
        BossBase boss;
        while((boss=UnityEngine.Object.FindAnyObjectByType<BossBase>())==null)
        {if(EditorApplication.timeSinceStartup>end||hero.isDead)throw new InvalidOperationException("Actual arena approach timeout at "+hero.transform.position);Keys(Key.D);yield return .05;}
        Keys();yield return .25;int initial=boss.hp,remaining=initial,heroHP=PlayerData.HP,strikes=0,phase=-1;
        Assert(initial==10&&boss.GetComponent<FirstStackCaptainRules>()!=null&&heroHP==3&&!PlayerData.HasInventoryItem(PlayerData.DashPickupItemName),"Arena spawned a live boss; observed starting HP="+initial+", hero="+heroHP);
        var checkpoint=UnityEngine.Object.FindAnyObjectByType<GameMaster>();Assert(checkpoint.TryGetCurrentRespawnPosition(out var anchor)&&Vector2.Distance(anchor,new Vector2(-57.4f,2.74f))<.07f,"Actual approach activated the new fixed rest before arena.");
        double fightStart=EditorApplication.timeSinceStartup,attackReady=0,jumpUntil=0;Key jumpDirection=Key.D;bool swordHeld=false;double releaseAt=0;
        while(boss!=null&&boss.hp>0)
        {
            double t=EditorApplication.timeSinceStartup;
            hero=Hero();if(hero==null||hero.isDead||SceneManager.GetActiveScene().name!="Castle3"||PlayerData.HP<=0)
                throw new InvalidOperationException("Actual defeat: accepted "+strikes+"/"+initial+" sword damage, boss remaining="+remaining+", elapsed="+(t-fightStart).ToString("F1")+"s. No health restoration or damage fixture.");
            if(t-fightStart>150)throw new InvalidOperationException("Observed timeout: accepted "+strikes+"/"+initial+" sword damage; hero HP="+PlayerData.HP+", boss="+boss.CurrentState+", location="+hero.transform.position);
            if(boss.hp<remaining){strikes+=remaining-boss.hp;remaining=boss.hp;Debug.Log(Result+": accepted sword damage "+strikes+"/"+initial+", health="+PlayerData.HP+", phase="+boss.CurrentPhaseIndex);}
            if(PlayerData.HP!=heroHP){heroHP=PlayerData.HP;Debug.Log(Result+": actual hero HP="+heroHP+", boss remaining="+remaining+", state="+boss.CurrentState);}
            if(phase!=boss.CurrentPhaseIndex){phase=boss.CurrentPhaseIndex;Debug.Log(Result+": observed phase "+phase+"; boss HP="+boss.hp);}
            if(swordHeld&&t>=releaseAt){Pad(false);swordHeld=false;}
            Vector2 h=hero.transform.position,p=boss.transform.position;float dx=p.x-h.x,dist=Mathf.Abs(dx),dy=Mathf.Abs(p.y-h.y);Key toward=dx>0?Key.D:Key.A,away=dx>0?Key.A:Key.D;
            bool charge=boss.CurrentState==BossBase.BossBehaviorState.GroundCharge;
            bool leap=boss.CurrentState==BossBase.BossBehaviorState.JumpAttack;
            if(t<jumpUntil){Keys(jumpDirection,Key.Space);yield return .045;continue;}
            if(charge&&dist<7.2f&&dist>1.3f&&hero.isGrounded){jumpDirection=toward;jumpUntil=t+.75;Keys(toward,Key.Space);yield return .045;continue;}
            if(leap&&dist<4f&&dy>1.2f){Keys(away);yield return .045;continue;}
            bool opening=boss.CurrentState==BossBase.BossBehaviorState.Recovery;bool swing=boss.CurrentState==BossBase.BossBehaviorState.Attack;
            if(swing&&dist<4.65f){Keys(away);yield return .045;continue;}
            if(opening&&dy<2f&&dist<4.1f&&dist>1.5f&&t>=attackReady&&!swordHeld)
            {
                Keys(toward);yield return .04;Keys();var action=InputSystem.actions.FindAction("Attack");action.Disable();action.Enable();Pad(true);swordHeld=true;releaseAt=t+.17;attackReady=t+.61;
            }
            else if(dist<2.55f)Keys(away);
            else if(dist>3.65f&&dy<4f&&!swing&&!charge)Keys(toward);
            else Keys();
            yield return .055;
        }
        Keys();Pad(false);yield return 1;
        if(Hero()==null||Hero().isDead||PlayerData.HP<=0)throw new InvalidOperationException("Actual defeat after "+strikes+"/"+initial+" accepted sword damage; boss last HP="+remaining+", elapsed="+(EditorApplication.timeSinceStartup-fightStart).ToString("F1")+"s.");
        Assert(phase==1&&Hero()!=null&&!Hero().isDead&&PlayerData.HP>0&&PlayerData.HasCompletedGauntlet(new[]{"castle3-first-stack"})&&BestiaryProgress.Defeated(BestiaryCatalog.StackId)==1,"Actual victory and unique Bestiary entry; remaining health="+PlayerData.HP+", elapsed="+(EditorApplication.timeSinceStartup-fightStart).ToString("F1")+"s");
        var reward=UnityEngine.Object.FindAnyObjectByType<DashPickup>();Assert(reward!=null&&!Hero().CanDash,"Live victory revealed the actual permanent Dash pickup.");
        end=EditorApplication.timeSinceStartup+12;
        while(!Hero().CanDash){if(EditorApplication.timeSinceStartup>end||Hero().isDead)throw new InvalidOperationException("Actual Dash reward approach timeout");Keys(Hero().transform.position.x<reward.transform.position.x?Key.D:Key.A);yield return .04;}
        Keys();yield return .4;Assert(PlayerData.GetInventoryItemCount(PlayerData.DashPickupItemName)==1,"Real walk collects exactly one Dash reward.");
    }
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif
