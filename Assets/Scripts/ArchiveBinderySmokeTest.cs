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
using Stage=ArchiveRedactor.RedactionStage;

public static class ArchiveBinderySmokeTest
{
    const string Room="ArchiveSealedBindery",Annex="ArchiveErasedAnnex",Court="ArchiveQuillCourt";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double deadline,next;static string test;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static ArchiveRedactor Boss()=>All<ArchiveRedactor>().SingleOrDefault();
    [MenuItem("Tools/Archive/Smoke Test Bindery Combat")]
    static void Combat()=>Begin(Annex,"COMBAT",Fight());
    [MenuItem("Tools/Archive/Smoke Test Bindery Routes")]
    static void Routes()=>Begin(Room,"ROUTES",Travel());
    static void Begin(string scene,string label,IEnumerable<double> sequence)
    {if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=scene){Debug.LogWarning("Start "+scene+" directly in Play Mode without an active slot.");return;}test=label;run=sequence.GetEnumerator();next=EditorApplication.timeSinceStartup+.65;deadline=next+370;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    static void Tick(){if(EditorApplication.timeSinceStartup<next)return;try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolation or timeout");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("SEALED BINDERY "+test+" SMOKE TEST PASSED");}catch(Exception ex){Debug.LogError("SEALED BINDERY "+test+" SMOKE TEST FAILED: "+ex+" hero="+Hero()?.transform.position+" boss="+Boss()?.Stage);}Stop();EditorApplication.ExitPlaymode();}
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("BinderyQAKeyboard");pad=InputSystem.AddDevice<Gamepad>("BinderyQAPad");}
    static void Abilities(){PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);PlayerData.TryGrantUniqueInventoryItem(MarginLensPickup.ItemName);PlayerData.TryGrantUniqueInventoryItem(MarginLensReveal.SeamItem);}
    static IEnumerable<double> Fight()
    {
        Devices();Place(-45.4f,2.74f);yield return .45;foreach(var w in Press())yield return w;Check(SceneManager.GetActiveScene().name==Annex,"Actual Sealed Bindery entrance requires Margin Lens");Abilities();foreach(var w in Press())yield return w;yield return 2.3;Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded,"Actual annex door safely arrives in Bindery");var boss=Boss();Check(boss!=null&&boss.Stage==Stage.Waiting&&All<EncounterActivationZone>().Length==11&&!boss.leftArenaGate.activeInHierarchy&&boss.rightArenaGate.activeInHierarchy,"Eleven ordinary encounter zones and dormant guardian; full-height far seal closed");Isolate();BestiaryProgress.Reset();
        Place(28.7f,34.74f);yield return .4;foreach(var w in Press())yield return w;Check(SceneManager.GetActiveScene().name==Room&&!PlayerData.HasInventoryItem(ArchiveRedactor.PassageItem),"Far exit physically gated before victory");Place(-79.2f,2.74f);yield return .55;
        foreach(var t in new[]{(-78f,2.74f,false),(-74.5f,4.74f,true),(-71.3f,4.74f,false),(-69.3f,2.74f,false),(-64.5f,1.74f,false),(-58f,-.26f,false),(-56.1f,-.26f,false),(-52.5f,1.74f,true),(-50f,1.74f,false),(-46.5f,2.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("bindery-trough-reserve"),"Actual recoverable trough path earns its reserve");var anchor=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(anchor);Check(anchor.hasCheckpointRespawnPosition&&Mathf.Abs(anchor.checkpointRespawnPosition.x+46.5f)<.35f,"Actual near-arena retry checkpoint established");
        foreach(var w in Move(-40.1f,2.74f,false))yield return w;Check(boss.Stage!=Stage.Waiting&&boss.leftArenaGate.activeInHierarchy&&boss.rightArenaGate.activeInHierarchy,"Actual arena entry closes both seals");Place(-25.5f,2.74f);yield return .15;
        int hp=PlayerData.HP;foreach(var w in Dodge(boss))yield return w;Check(PlayerData.HP==hp&&boss.LowSweeps==1&&boss.HighSweeps==0,"Actual timed jump avoids first moving floor ribbon");
        foreach(var w in Until(()=>boss.Stage==Stage.LowWarning,15,"Unrevealed copies expire naturally"))yield return w;foreach(var w in Until(()=>PlayerData.HP<hp,8,"Actual standing player meets low ink ribbon"))yield return w;Check(PlayerData.HP==hp-1&&boss.SweepDamaged,"Moving low ribbon takes exactly one heart");yield return 1.25;if(PlayerData.HP>1)PlayerData.RemoveEnvironmentalHP(PlayerData.HP-1);Check(PlayerData.HP==1,"Isolated one-heart retry fixture");
        foreach(var w in Until(()=>boss.Stage==Stage.Waiting,26,"A genuine later low ribbon kills hero and resets press"))yield return w;yield return 3.4;boss=Boss();Isolate();Check(boss!=null&&boss.Stage==Stage.Waiting&&boss.hp==boss.InitialHealth&&Hero().transform.position.x<-44&&PlayerData.HP==PlayerData.MaxHP&&!boss.leftArenaGate.activeInHierarchy&&boss.rightArenaGate.activeInHierarchy,"Respawn restores retry anchor and press resets without exposing return");Check(!PlayerData.HasInventoryItem(ArchiveRedactor.PassageItem)&&BestiaryProgress.Defeated(BestiaryCatalog.RedactorId)==0,"Death grants neither permit nor Bestiary defeat");
        foreach(var w in Move(-40.1f,2.74f,false))yield return w;Place(-25.5f,2.74f);yield return .1;
        var arm=Boss();bool half=false,high=false,wrong=false,guard=false;int hits=0;
        while(arm!=null&&arm.hp>0)
        {
            if(arm.Stage==Stage.Exposed){foreach(var w in Until(()=>arm.Stage!=Stage.Exposed,9,"Wait out real exposed window"))yield return w;}
            // Fixtures reposition only between combat cycles, while avoidance,
            // approach, Lens and sword input are always real.
            Place(-25.5f,2.74f);yield return .08;int before=PlayerData.HP;foreach(var w in Dodge(arm))yield return w;Check(PlayerData.HP==before,"Actual jump and grounded high-ribbon avoidance preserve hearts");
            if(arm.Enraged&&!high){Check(arm.LowSweeps==1&&arm.HighSweeps==1,"Half health adds a genuinely moving raised ribbon in opposite direction");high=true;}
            if(!wrong)
            {
                int decoy=(arm.TrueBinding+1)%arm.bindingPositions.Length;foreach(var w in Move(arm.bindingPositions[decoy],2.74f,false))yield return w;foreach(var w in Press())yield return w;Check(arm.Stage==Stage.Impressions,"Actual E at false paper copy cannot reveal press");int old=arm.hp;foreach(var w in Attack())yield return w;Check(arm.hp==old,"Actual false copy sword strike causes no harm");wrong=true;
            }
            float trueX=arm.bindingPositions[arm.TrueBinding];float strikeX=Hero().transform.position.x<trueX?trueX-3.05f:trueX+3.05f;foreach(var w in Move(strikeX,2.74f,false))yield return w;foreach(var w in Face(trueX))yield return w;
            if(!guard){int old=arm.hp;foreach(var w in Attack())yield return w;Check(arm.hp==old&&arm.Stage==Stage.Impressions,"Actual sword cannot harm unrevealed true binding");guard=true;}
            foreach(var w in Press())yield return w;Check(arm.Stage==Stage.Exposed,"Actual nearby Lens interaction exposes only the true impression");
            for(int i=0;i<2&&arm!=null&&arm.hp>0&&arm.Stage==Stage.Exposed&&arm.StageRemaining>1.1f;i++)
            {int old=arm.hp;foreach(var w in Attack())yield return w;hits++;Check(arm==null||arm.hp==old-1,"Actual revealed sword strike "+hits);if(arm!=null&&arm.Enraged&&!half){half=true;break;}}
        }
        yield return .45;Check(hits==8&&half&&high&&wrong&&guard&&PlayerData.HasInventoryItem(ArchiveRedactor.PassageItem)&&PlayerData.HasCompletedGauntlet(new[]{ArchiveRedactor.CompletionKey})&&BestiaryProgress.Defeated(BestiaryCatalog.RedactorId)==1,"Eight actual sword hits, both phases, unique Bestiary record and earned return permit");Check(BestiaryPortraits.Get(BestiaryCatalog.RedactorId)!=null,"Original Redactor portrait imported");
        Keys(Key.P);yield return .3;Keys();yield return .15;Keys(Key.B);yield return .4;Keys();yield return .12;
        var ui=UnityEngine.Object.FindAnyObjectByType<GameMaster>().uiDocument.rootVisualElement;
        Check(Time.timeScale==0&&ui.Q("BestiaryOverlay")!=null&&ui.Q("bestiarystep-"+BestiaryCatalog.RedactorId)!=null,"Pause Bestiary opens and actual guardian has a discovered row; initial selection="+ui.Q<Label>("BestiarySelectedName")?.text);
        // Prewarming intentionally permits nearby visible enemies to be discovered
        // on death/retry, so the guardian need not be the initial alphabetic row.
        // Browse actual keyboard input until its visible detail is selected.
        for(int i=0;i<BestiaryCatalog.Species.Count&&ui.Q<Label>("BestiarySelectedName")?.text!="The Redactor";i++){Keys(Key.DownArrow);yield return .22;Keys();yield return .15;}
        Check(Time.timeScale==0&&ui.Q<Label>("BestiarySelectedName")?.text=="The Redactor"&&ui.Q<Label>("BestiaryDefeatedCount")?.text=="DEFEATED  1","Actual Bestiary browsing displays original guardian and exactly one defeat");Keys(Key.Escape);yield return .25;Keys();yield return .15;Keys(Key.P);yield return .3;Keys();
        Place(28.7f,34.74f);yield return .4;foreach(var w in Press())yield return w;yield return 2.3;Check(SceneManager.GetActiveScene().name==Court&&Hero().isGrounded,"Actual earned passage reaches Reading Court");Place(-28.4f,2.74f);yield return .4;foreach(var w in Press())yield return w;yield return 2.3;Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded&&Hero().transform.position.y>33&&Boss()!=null&&Boss().Stage==Stage.Defeated&&!Boss().gameObject.activeInHierarchy,"Actual reciprocal return lands safely and guardian remains defeated");Isolate();Place(-83.84f,2.74f);yield return .4;foreach(var w in Press())yield return w;yield return 2.3;Check(SceneManager.GetActiveScene().name==Annex&&Hero().isGrounded,"Original reciprocal door reaches Erased Annex");var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(PlayerData.HasInventoryItem(ArchiveRedactor.PassageItem)&&PlayerData.HasCollectedCoinPickup("bindery-trough-reserve")&&BestiaryProgress.Defeated(BestiaryCatalog.RedactorId)==1,"Actual victory and trough reserve persist across JSON and visits");
    }
    static IEnumerable<double> Dodge(ArchiveRedactor b)
    {
        foreach(var w in Until(()=>b.Stage==Stage.LowSweep,4,"Committed low ink ribbon launched"))yield return w;
        foreach(var w in Until(()=>b.SweepDirection*(Hero().transform.position.x-b.SweepX)<4.4f,5,"Moving ink reaches jump timing"))yield return w;
        Keys(Key.Space);yield return .62;Keys();yield return .95;foreach(var w in Until(()=>b.Stage!=Stage.LowSweep,5,"Low ink completes its physical traversal"))yield return w;
        if(b.Stage==Stage.HighWarning||b.Stage==Stage.HighSweep){foreach(var w in Until(()=>b.Stage==Stage.HighSweep,3,"Raised ink ribbon launched"))yield return w;foreach(var w in Until(()=>b.Stage==Stage.Impressions,6,"Grounded player lets raised ribbon pass overhead"))yield return w;}
        Check(b.Stage==Stage.Impressions&&b.TrueBinding>=0&&b.TrueBinding<3,"Three impressions created; one true binding recorded");
    }
    static IEnumerable<double> Travel()
    {
        Devices();Abilities();Isolate();Place(-78,2.74f);yield return .5;var lift=All<MovingPlatform2D>().Single(m=>m.name=="Folio hoist");foreach(var w in Until(()=>Mathf.Abs(lift.CurrentPosition.y-2.5f)<.35f,25,"West hoist reaches low deck"))yield return w;foreach(var w in Board(lift))yield return w;foreach(var w in Until(()=>lift.CurrentPosition.y>=13.1f,25,"West hoist reaches high deck"))yield return w;Check(Hero().isGrounded&&Hero().transform.position.y>14.6f,"Real folio hoist lifts passenger");
        foreach(var t in new[]{(-74.5f,16.74f,true),(-70.8f,16.74f,false),(-64f,18.74f,true),(-61.5f,18.74f,false),(-55f,20.74f,true),(-52.5f,20.74f,false),(-47.5f,22.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;Check(PlayerData.HasCollectedCoinPickup("bindery-loft-reserve"),"Actual high folio loop earns reserve");
        // The combat route independently demonstrates this real permit; only the
        // geometry test seeds it to avoid repeating the entire boss encounter.
        PlayerData.TryGrantUniqueInventoryItem(ArchiveRedactor.PassageItem);SceneManager.LoadScene(Room);yield return 2.4;Isolate();Check(Boss()!=null&&Boss().Stage==Stage.Defeated,"Verified victory fixture opens physical seals for route trial");Place(-5.5f,2.74f);yield return .5;
        foreach(var t in new[]{(-2.5f,4.74f,true),(1.2f,4.74f,false),(3.2f,2.74f,false),(21f,2.74f,false),(3.2f,2.74f,false),(-1f,4.74f,true),(1.2f,4.74f,false),(6.5f,6.74f,true),(9.5f,6.74f,false),(15.5f,8.74f,true),(18.5f,8.74f,false),(24.5f,10.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;Check(PlayerData.HasCollectedCoinPickup("bindery-floor-reserve"),"Real far floor return earns repair reserve");
        lift=All<MovingPlatform2D>().Single(m=>m.name=="Binding cargo hoist");foreach(var w in Until(()=>Mathf.Abs(lift.CurrentPosition.y-8.5f)<.35f,25,"Cargo hoist reaches lower deck"))yield return w;foreach(var w in Board(lift))yield return w;foreach(var w in Until(()=>lift.CurrentPosition.y>=21.1f,25,"Cargo hoist reaches upper deck"))yield return w;Check(Hero().isGrounded&&Hero().transform.position.y>22.8f,"Actual cargo hoist reaches manuscript shelf");
        foreach(var t in new[]{(23.5f,22.74f,true),(18f,22.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;var ferry=All<MovingPlatform2D>().Single(m=>m.name=="Upper manuscript ferry");foreach(var w in Until(()=>Mathf.Abs(ferry.CurrentPosition.x-14f)<.35f,20,"Manuscript ferry arrives at eastern berth"))yield return w;foreach(var w in Board(ferry))yield return w;foreach(var w in Until(()=>ferry.CurrentPosition.x<4.65f,15,"Manuscript ferry reaches western berth"))yield return w;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x-ferry.CurrentPosition.x)<2.5f,"Actual horizontal ferry transports player west");Keys(Key.Space);yield return .18;
        foreach(var t in new[]{(0f,24.74f,true),(-1f,24.74f,false),(1.5f,24.74f,false),(6.5f,26.74f,true),(9.5f,26.74f,false),(15.5f,27.74f,true),(18.5f,27.74f,false),(23.5f,29.74f,true),(22.5f,29.74f,false),(18.3f,32.74f,true),(18.5f,32.74f,false),(24.5f,34.74f,true),(28.7f,34.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;Check(PlayerData.HasCollectedCoinPickup("bindery-original-reserve")&&PlayerData.HasCollectedCoinPickup("bindery-loft-reserve"),"Actual high switchback and original cache persist");foreach(var w in Press())yield return w;yield return 2.3;Check(SceneManager.GetActiveScene().name==Court&&Hero().isGrounded,"Continuous entire east route reaches true return door");
    }
    static IEnumerable<double> Board(MovingPlatform2D mover){double end=EditorApplication.timeSinceStartup+5;while(Mathf.Abs(Hero().transform.position.x-mover.CurrentPosition.x)>.28f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Board timeout: "+mover.name);Keys(Hero().transform.position.x<mover.CurrentPosition.x?Key.D:Key.A,Key.Space);yield return .035;}Keys();yield return .85;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-mover.CurrentPosition.y-2.24f)<.9f&&Mathf.Abs(Hero().transform.position.x-mover.CurrentPosition.x)<2.6f,"Actual jump boards "+mover.name);}
    static IEnumerable<double> Move(float x,float y,bool jump){double end=EditorApplication.timeSinceStartup+18;var start=Hero().transform.position;bool started=false;while(Mathf.Abs(Hero().transform.position.x-x)>.28f||(jump&&!started)){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual movement timeout "+x+","+y);if(Mathf.Abs(Hero().transform.position.x-x)<.28f){Keys(Key.Space);started=true;yield return .18;break;}var dir=Hero().transform.position.x<x?Key.D:Key.A;Keys(jump?new[]{dir,Key.Space}:new[]{dir});started=true;yield return .035;}Keys();InputSystem.Update();yield return Mathf.Abs(y-start.y)>8?2.7:1.05;double landing=EditorApplication.timeSinceStartup+2;while(!Hero().isGrounded&&EditorApplication.timeSinceStartup<landing)yield return .025;var p=Hero().transform.position;if(Hero().isGrounded&&Mathf.Abs(p.y-y)<.5f&&Mathf.Abs(p.x-x)>=1&&Mathf.Abs(p.x-x)<2.1f){double settle=EditorApplication.timeSinceStartup+2;while(Mathf.Abs(Hero().transform.position.x-x)>.28f){if(EditorApplication.timeSinceStartup>settle)throw new InvalidOperationException("Actual same-platform corrective motion timeout");Keys(Hero().transform.position.x<x?Key.D:Key.A);InputSystem.Update();yield return .02;}Keys();InputSystem.Update();yield return .15;p=Hero().transform.position;}Check(Mathf.Abs(p.x-x)<1&&Mathf.Abs(p.y-y)<.9f&&Hero().isGrounded,"Actual movement landed "+p+" expected "+x+","+y);}
    static IEnumerable<double> Press(){Keys(Key.E);yield return .22;Keys();yield return .18;}
    static IEnumerable<double> Attack(){var a=InputSystem.actions.FindAction("Attack");a.Disable();a.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();foreach(var w in AttackState(true))yield return w;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();foreach(var w in AttackState(false))yield return w;}
    static IEnumerable<double> Until(Func<bool> cond,double duration,string s){double end=EditorApplication.timeSinceStartup+duration;while(!cond()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(s+" timeout");yield return .04;}Check(true,s);}
    static void Isolate(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())if(!(e is ArchiveRedactor))e.gameObject.SetActive(false);}
    static void Place(float x,float y){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static readonly System.Reflection.FieldInfo AttackFlag=typeof(JonCharacterController).GetField("isAttacking",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
    static bool ActualAttackActive()=>Hero()!=null&&(bool)AttackFlag.GetValue(Hero());
    static IEnumerable<double> AttackState(bool active){double end=EditorApplication.timeSinceStartup+3;while(ActualAttackActive()!=active){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual sword state did not become "+active);yield return .016;}}
    static IEnumerable<double> Face(float target)
    {float dir=Mathf.Sign(target-Hero().transform.position.x);if(Mathf.Abs(target-Hero().transform.position.x)<.05f||Mathf.Sign(Hero().transform.localScale.x)==dir)yield break;Keys(dir>0?Key.D:Key.A);InputSystem.Update();double end=EditorApplication.timeSinceStartup+.6;while(Mathf.Sign(Hero().transform.localScale.x)!=dir){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual input failed to face target");yield return .016;}Keys();InputSystem.Update();yield return .08;}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool yes,string label){if(!yes)throw new InvalidOperationException(label);Debug.Log("Bindery QA: "+label);}
    static void OnPlay(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif
