#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Stage=SourdoughKeeper.KeeperStage;

public static class YeastStarterVaultSmokeTest
{
    const string Room="YeastStarterVault",Hollows="YeastSporeHollows",Garrison="CastleGarrisonBattlements";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;static string test;
    static T[] All<T>() where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static SourdoughKeeper Boss()=>All<SourdoughKeeper>().SingleOrDefault();
    [MenuItem("Tools/Scene Map/Smoke Test Starter Vault Combat")]
    static void Combat()=>Begin(Hollows,"COMBAT",Fight());
    [MenuItem("Tools/Scene Map/Smoke Test Starter Vault High Loop")]
    static void Loop()=>Begin(Room,"HIGH LOOP",High());
    static void Begin(string room,string name,IEnumerable<double> routine)
    {
        if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=room){Debug.LogWarning("Start "+room+" directly with no active slot.");return;}
        test=name;run=routine.GetEnumerator();next=EditorApplication.timeSinceStartup+.5;deadline=next+230;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolation or timed out.");
            if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}
            Debug.Log("STARTER VAULT "+test+" SMOKE TEST PASSED");
        }
        catch(Exception e){Debug.LogError("STARTER VAULT "+test+" SMOKE TEST FAILED: "+e+" hero="+Hero()?.transform.position);}
        Stop();EditorApplication.ExitPlaymode();
    }
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("StarterQaKeyboard");pad=InputSystem.AddDevice<Gamepad>("StarterQaController");}
    static IEnumerable<double> Fight()
    {
        Devices();Isolate();Place(-15.7f,25.74f);yield return .4;foreach(var w in Press())yield return w;yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded,"Actual high Hollows entrance arrives safely");var boss=Boss();
        Check(All<EncounterActivationZone>().Length==9&&boss!=null&&boss.Stage==Stage.Awaiting,"Nine ordinary encounter zones plus dormant major guardian");
        Isolate();BestiaryProgress.Reset();
        Place(29.5f,12.74f);yield return .4;foreach(var w in Press())yield return w;yield return .4;Check(SceneManager.GetActiveScene().name==Room&&!PlayerData.HasInventoryItem(SourdoughKeeper.PassageItem),"Actual cellar door denies entry before victory");
        var doubleReward=All<DoubleJumpPickup>().Single();Check(!Hero().CanDoubleJump&&doubleReward.RequiredInventoryItem==SourdoughKeeper.PassageItem,"Later Double Jump chest exists behind a real Keeper prerequisite.");
        Place(-6.5f,2.74f);yield return .7;
        Check(!Hero().CanDoubleJump&&!PlayerData.HasInventoryItem(PlayerData.DoubleJumpPickupItemName),"Actual early contact with the locked reward cannot grant Double Jump.");
        Place(-79.2f,2.74f);yield return .4;
        foreach(var t in new[]{(-78f,2.74f,false),(-74.4f,4.74f,true),(-72.2f,4.74f,false),(-67.5f,6.74f,true),(-63.2f,6.74f,false),(-58.5f,8.74f,true),(-55.3f,8.74f,false),(-51f,10.74f,true),(-47.3f,10.74f,false),(-45.4f,2.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("yeast-vault-crock-cache")&&boss.Stage==Stage.Awaiting,"Upper approach treasure and safe pre-arena rest");
        foreach(var w in Move(-41.4f,2.74f,false))yield return w;
        Check(boss.Stage!=Stage.Awaiting&&boss.arenaGates.All(x=>x.activeInHierarchy),"Actual floor entry closes both shutters");
        Place(-34.5f,2.74f);yield return .1;
        foreach(var w in Until(()=>boss.Stage==Stage.Spread,5,"First visible ground pulse launched"))yield return w;
        int hp=PlayerData.HP;Keys(Key.Space);yield return .62;Keys();yield return .52;
        Check(PlayerData.HP==hp&&boss.PulsesLaunched==1,"Actual timed jump clears the first moving crest");
        foreach(var w in Until(()=>boss.Stage==Stage.Recover,5,"Core exposed after first crest leaves arena"))yield return w;
        Place(-34.5f,2.74f);yield return .3;foreach(var w in Until(()=>boss.Stage==Stage.Coil,7,"Second cycle visibly coils"))yield return w;
        foreach(var w in Until(()=>PlayerData.HP<hp,5,"Actual moving crest hits stationary player"))yield return w;
        Check(PlayerData.HP==hp-1,"One moving pulse costs exactly one heart");
        yield return 1.25;if(PlayerData.HP>1)PlayerData.RemoveEnvironmentalHP(PlayerData.HP-1);Check(PlayerData.HP==1,"Isolated death-retry fixture prepared at one heart");
        Place(-34.5f,2.74f);yield return .25;
        foreach(var w in Until(()=>boss.Stage==Stage.Awaiting,14,"Actual next pulse causes death and resets arena"))yield return w;yield return 3.4;
        boss=Boss();Isolate();Check(boss!=null&&boss.Stage==Stage.Awaiting&&boss.hp==boss.InitialHealth&&boss.arenaGates.All(x=>!x.activeInHierarchy)&&PlayerData.HP==PlayerData.MaxHP&&Hero().transform.position.x<-44,"Actual death returns to pre-arena checkpoint with full guardian reset");
        Check(!PlayerData.HasInventoryItem(SourdoughKeeper.PassageItem)&&BestiaryProgress.Defeated(BestiaryCatalog.SourdoughKeeperId)==0,"Failed attempt grants no reward or defeat");
        Place(-30.45f,2.74f);Keys(Key.D);InputSystem.Update();yield return .08;Keys();InputSystem.Update();foreach(var w in Face(boss.transform.position.x))yield return w;foreach(var w in Attack())yield return w;
        Check(boss.hp==boss.InitialHealth,"Actual sword input during armored coil does not damage keeper");
        bool secondPhase=false;
        for(int i=0;i<8;i++)
        {
            if(boss.hp==4&&!secondPhase)
            {
                secondPhase=true;Check(boss.IsEnraged,"Half health unlocks double-pulse phase");
                foreach(var w in Until(()=>boss.Stage==Stage.Coil,9,"Enraged warning for two moving crests"))yield return w;
                Place(-34.5f,2.74f);yield return .15;hp=PlayerData.HP;
                foreach(var w in Until(()=>boss.Stage==Stage.Spread,4,"Enraged first crest launched"))yield return w;
                Keys(Key.Space);InputSystem.Update();foreach(var w in GameDelay(.60f))yield return w;Keys();InputSystem.Update();foreach(var w in GameDelay(.30f))yield return w;
                foreach(var w in Until(()=>boss.PulsesLaunched==2,2,"Enraged second crest launched"))yield return w;
                foreach(var w in Until(()=>Hero().isGrounded,1,"Actual first jump settles before second jump"))yield return w;Keys(Key.Space);InputSystem.Update();foreach(var w in GameDelay(.60f))yield return w;Keys();InputSystem.Update();foreach(var w in GameDelay(.54f))yield return w;
                Check(PlayerData.HP==hp,"Actual timed jumps clear both moving crests");
            }
            if(boss.Stage==Stage.Recover&&boss.StageRemaining<1.15f)foreach(var w in Until(()=>boss.Stage!=Stage.Recover,3,"Wait out nearly closed core"))yield return w;
            foreach(var w in Until(()=>boss.Stage==Stage.Recover,12,"Strike during genuine exposed core"))yield return w;
            int old=boss.hp;Place(-30.45f,2.74f);Keys(Key.D);InputSystem.Update();yield return .08;Keys();InputSystem.Update();foreach(var w in Face(boss.transform.position.x))yield return w;foreach(var w in Attack())yield return w;
            if(i<7)Check(boss!=null&&boss.hp==old-1,"Actual sword strike "+(i+1)+" lowers real boss health");
            else Check(boss==null||boss.hp==0,"Actual eighth sword strike defeats boss");
        }
        yield return .4;Check(secondPhase&&PlayerData.HasInventoryItem(SourdoughKeeper.PassageItem)&&BestiaryProgress.Defeated(BestiaryCatalog.SourdoughKeeperId)==1,"Actual victory grants permanent passage and exactly one Bestiary boss count");
        Check(BestiaryPortraits.Get(BestiaryCatalog.SourdoughKeeperId)!=null,"Original keeper portrait in field guide");
        Keys(Key.P);yield return .3;Keys();yield return .12;Keys(Key.B);yield return .35;Keys();var ui=UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
        Check(Time.timeScale==0&&ui.Q<Label>("BestiarySelectedName")?.text=="Sourdough Keeper"&&ui.Q<Label>("BestiaryDefeatedCount")?.text=="DEFEATED  1"&&!string.IsNullOrEmpty(ui.Q<Label>("BestiaryLore")?.text),"Actual pause menu shows keeper name, lore and unique count");
        yield return .12;Keys(Key.Escape);yield return .3;Keys();yield return .12;Keys(Key.P);yield return .3;Keys();
        Check(Time.timeScale>0,"Actual pause closes after field guide");PlayerData.RestoreFullHP();Place(-30,2.74f);yield return .3;
        foreach(var t in new[]{(-6.5f,2.74f,false),(-2.7f,4.74f,true),(.6f,4.74f,false),(5.7f,6.74f,true),(8.7f,6.74f,false),(14f,8.74f,true),(16.6f,8.74f,false),(23f,10.74f,true),(24.7f,10.74f,false),(28.5f,12.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("yeast-vault-passage-cache"),"Actual east platform route collects cellar treasure");
        Check(Hero().CanDoubleJump&&PlayerData.GetInventoryItemCount(PlayerData.DoubleJumpPickupItemName)==1,"Actual walk after Keeper victory collects the original permanent Double Jump exactly once.");
        foreach(var w in Move(29.5f,12.74f,false))yield return w;foreach(var w in Press())yield return w;yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Garrison&&Hero().isGrounded,"Actual earned cellar shortcut reaches Ruined Battlements");Isolate();Place(4.4f,14.74f);yield return .4;foreach(var w in Press())yield return w;yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded&&Boss()!=null&&Boss().Stage==Stage.Defeated&&!Boss().gameObject.activeInHierarchy,"Actual reciprocal passage returns; keeper stays defeated");
        Isolate();Place(-83.84f,2.74f);yield return .4;foreach(var w in Press())yield return w;yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Hollows&&Hero().isGrounded&&Hero().transform.position.y>24,"Actual reciprocal original entry returns safely to high Hollows");
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);
        Check(PlayerData.HasInventoryItem(SourdoughKeeper.PassageItem)&&PlayerData.GetInventoryItemCount(PlayerData.DoubleJumpPickupItemName)==1&&PlayerData.HasCompletedGauntlet(new[]{SourdoughKeeper.CompletionKey})&&BestiaryProgress.Defeated(BestiaryCatalog.SourdoughKeeperId)==1,"Boss victory, unique Double Jump, tally and shortcut survive JSON");
    }
    static IEnumerable<double> High()
    {
        Devices();Isolate();Boss().gameObject.SetActive(false);Place(23.5f,10.74f);yield return .6;
        var mover=All<MovingPlatform2D>().Single(m=>m.name=="Ancient crock hoist");
        foreach(var w in Until(()=>Mathf.Abs(mover.CurrentPosition.y-10.5f)<.4f,24,"Crock hoist reaches lower landing"))yield return w;
        foreach(var w in Board(mover))yield return w;
        float startY=Hero().transform.position.y;foreach(var w in Edge(mover,-1.25f))yield return w;
        foreach(var w in Until(()=>mover.CurrentPosition.y>=24,25,"Crock hoist reaches high landing"))yield return w;
        Check(Hero().isGrounded&&Hero().transform.position.y>startY+8,"Real jump boards and ride raises player");
        foreach(var t in new[]{(13.5f,26.74f,true),(11.3f,26.74f,false),(6.5f,28.74f,true),(3.4f,28.74f,false),(-1.4f,30.74f,true),(-4.6f,30.74f,false),(-10f,32.74f,true),(-12.6f,32.74f,false),(-17f,30.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("yeast-vault-high-cache"),"Actual high culture shelf treasure");
        foreach(var t in new[]{(-20.6f,30.74f,false),(-26f,28.74f,true),(-28.6f,28.74f,false),(-34f,26.74f,true),(-36.6f,26.74f,false),(-42f,24.74f,true),(-44.6f,24.74f,false),(-50f,22.74f,true),(-52.6f,22.74f,false),(-58f,20.74f,true),(-60.6f,20.74f,false),(-66f,16.74f,true),(-68.6f,16.74f,false),(-74f,12.74f,true),(-75.5f,12.74f,false),(-79f,2.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(Hero().isGrounded,"Continuous high loop circles back to the beginning");
    }
    static IEnumerable<double> Board(MovingPlatform2D mover)
    {
        double end=EditorApplication.timeSinceStartup+4;while(Mathf.Abs(Hero().transform.position.x-mover.CurrentPosition.x)>.28f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Boarding timed out");Keys(Hero().transform.position.x<mover.CurrentPosition.x?Key.D:Key.A,Key.Space);yield return .035;}
        Keys();yield return .85;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-mover.CurrentPosition.y-2.24f)<.9f,"Actual jump boards "+mover.name);
    }
    static IEnumerable<double> Edge(MovingPlatform2D mover,float offset)
    {
        double end=EditorApplication.timeSinceStartup+4;while(Mathf.Abs(Hero().transform.position.x-(mover.CurrentPosition.x+offset))>.27f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Mover edge timeout");Keys(Hero().transform.position.x<mover.CurrentPosition.x+offset?Key.D:Key.A);yield return .035;}Keys();yield return .12;Check(Hero().isGrounded,"Actual walk to hoist edge");
    }
    static IEnumerable<double> Move(float x,float y,bool jump)
    {
        double end=EditorApplication.timeSinceStartup+8;var start=Hero().transform.position;bool started=false;
        while(Mathf.Abs(Hero().transform.position.x-x)>.28f||(jump&&!started)){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Movement timeout toward "+x+","+y);if(Mathf.Abs(Hero().transform.position.x-x)<.28f){Keys(Key.Space);started=true;yield return .18;break;}var dir=Hero().transform.position.x<x?Key.D:Key.A;Keys(jump?new[]{dir,Key.Space}:new[]{dir});InputSystem.Update();started=true;yield return .02;}
        Keys();InputSystem.Update();yield return Mathf.Abs(y-start.y)>8?2.7:1.05;double landing=EditorApplication.timeSinceStartup+2;while(!Hero().isGrounded&&EditorApplication.timeSinceStartup<landing)yield return .025;var p=Hero().transform.position;if(Hero().isGrounded&&Mathf.Abs(p.y-y)<.5f&&Mathf.Abs(p.x-x)>=1&&Mathf.Abs(p.x-x)<2.1f){double settle=EditorApplication.timeSinceStartup+2;while(Mathf.Abs(Hero().transform.position.x-x)>.28f){if(EditorApplication.timeSinceStartup>settle)throw new InvalidOperationException("Actual same-platform corrective motion timeout");Keys(Hero().transform.position.x<x?Key.D:Key.A);InputSystem.Update();yield return .02;}Keys();InputSystem.Update();yield return .15;p=Hero().transform.position;}Check(Mathf.Abs(p.x-x)<1&&Mathf.Abs(p.y-y)<.9f&&Hero().isGrounded,"Actual movement landed "+p+" expected "+x+","+y);
    }
    static IEnumerable<double> Press(){Keys(Key.E);yield return .22;Keys();yield return .15;}
    static IEnumerable<double> Attack(){var a=InputSystem.actions.FindAction("Attack");a.Disable();a.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();foreach(var w in AttackState(true))yield return w;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();foreach(var w in AttackState(false))yield return w;}
    static IEnumerable<double> GameDelay(float seconds){float until=Time.time+seconds;while(Time.time<until)yield return .015;}
    static IEnumerable<double> Until(Func<bool> condition,double timeout,string title){double end=EditorApplication.timeSinceStartup+timeout;while(!condition()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(title+" timed out");yield return .04;}Check(true,title);}
    static void Isolate(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>().Where(e=>!(e is SourdoughKeeper)))e.gameObject.SetActive(false);}
    static void Place(float x,float y){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static readonly System.Reflection.FieldInfo AttackFlag=typeof(JonCharacterController).GetField("isAttacking",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
    static bool ActualAttackActive()=>Hero()!=null&&(bool)AttackFlag.GetValue(Hero());
    static IEnumerable<double> AttackState(bool active){double end=EditorApplication.timeSinceStartup+3;while(ActualAttackActive()!=active){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual sword state did not become "+active);yield return .016;}}
    static IEnumerable<double> Face(float target)
    {float dir=Mathf.Sign(target-Hero().transform.position.x);if(Mathf.Abs(target-Hero().transform.position.x)<.05f||Mathf.Sign(Hero().transform.localScale.x)==dir)yield break;Keys(dir>0?Key.D:Key.A);InputSystem.Update();double end=EditorApplication.timeSinceStartup+.6;while(Mathf.Sign(Hero().transform.localScale.x)!=dir){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual input failed to face target");yield return .016;}Keys();InputSystem.Update();yield return .08;}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool yes,string msg){if(!yes)throw new InvalidOperationException(msg);Debug.Log("Vault QA: "+msg);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif
