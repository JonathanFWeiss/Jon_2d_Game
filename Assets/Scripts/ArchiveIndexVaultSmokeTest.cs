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
using Phase=ArchiveBlotMoth.MothPhase;

public static class ArchiveIndexVaultSmokeTest
{
    const string Room="ArchiveIndexVault",Foot="ArchiveFootnotes",Office="HarvestInspectionOffice";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;static string test;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static ArchiveIndexMarker Mark(string item)=>All<ArchiveIndexMarker>().Single(x=>x.item==item);
    [MenuItem("Tools/Scene Map/Smoke Test Index Vault Combat and Shelves")]
    static void Main()=>Begin(Foot,"COMBAT SHELVES",CombatShelves());
    [MenuItem("Tools/Scene Map/Smoke Test Index Vault High and Low")]
    static void Optional()=>Begin(Room,"HIGH LOW",HighLow());
    static void Begin(string room,string name,IEnumerable<double> routine)
    {
        if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=room){Debug.LogWarning("Start "+room+" directly without an active save slot.");return;}
        test=name;run=routine.GetEnumerator();next=EditorApplication.timeSinceStartup+.5;deadline=next+230;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick(){if(EditorApplication.timeSinceStartup<next)return;try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolated fixture or timed out");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("INDEX VAULT "+test+" SMOKE TEST PASSED");}catch(Exception e){Debug.LogError("INDEX VAULT "+test+" SMOKE TEST FAILED: "+e+" hero="+Hero()?.transform.position);}Stop();EditorApplication.ExitPlaymode();}
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("IndexQaKeyboard");pad=InputSystem.AddDevice<Gamepad>("IndexQaSword");}
    static IEnumerable<double> CombatShelves()
    {
        Devices();Isolate();Place(15,27.74f);yield return .4;foreach(var w in Press())yield return w;yield return .4;Check(SceneManager.GetActiveScene().name==Foot,"Actual high Footnotes entrance refuses entry without Lens");
        PlayerData.TryGrantUniqueInventoryItem(MarginLensPickup.ItemName);yield return .2;foreach(var w in Press())yield return w;yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded,"Actual Lens-gated branch arrives safely");Check(All<EncounterActivationZone>().Length==10&&All<ArchiveBlotMoth>().Length==4,"Ten local encounter zones including four original moths");
        var moth=All<ArchiveBlotMoth>().Single(x=>x.name=="Entry Blot Moth");Check(moth.gameObject.activeInHierarchy&&moth.hp>0&&PlayerData.HP==PlayerData.MaxHP,"Entry moth prewarms before physical approach without damaging arrival");
        // Observe the actual arrival with all other foes enabled before local combat isolation.
        var arrived=Hero().transform.position;Keys();
        for(int i=0;i<14;i++){yield return .25;Check(PlayerData.HP==PlayerData.MaxHP&&Hero().isGrounded&&Vector3.Distance(arrived,Hero().transform.position)<2.5f,"Enemy-on index arrival stays unharmed and grounded, hp="+PlayerData.HP+"/"+PlayerData.MaxHP+" phase="+moth.Phase+" drift="+Vector3.Distance(arrived,Hero().transform.position));}
        foreach(var zone in All<EncounterActivationZone>())if(!zone.name.Contains("Entry Blot Moth"))zone.gameObject.SetActive(false);
        foreach(var enemy in All<EnemyBase>())if(enemy!=moth)enemy.gameObject.SetActive(false);
        BestiaryProgress.Reset();Place(-72.1f,4.74f);yield return .25;foreach(var w in Until(()=>moth.Phase==Phase.Mark,4,"Moth marks a visible locked vertical column"))yield return w;
        float lockX=moth.LockedX;int hp=PlayerData.HP;Keys(Key.A);yield return .48;Keys();foreach(var w in Until(()=>moth.Phase==Phase.Drop,3,"Actual falling blot begins"))yield return w;
        foreach(var w in Until(()=>moth.Phase==Phase.Recover,4,"Actual first blot reaches ground and stops"))yield return w;
        Check(PlayerData.HP==hp&&Mathf.Abs(moth.LockedX-lockX)<.01f&&Hero().transform.position.x<lockX-1.2f,"Actual lateral movement dodges locked falling blot");
        Place(-72.1f,4.74f);yield return .4;foreach(var w in Until(()=>moth.Phase==Phase.Mark,5,"Second moth warning locks stationary traveler"))yield return w;
        foreach(var w in Until(()=>PlayerData.HP<hp,5,"Actual falling blot makes contact"))yield return w;Check(PlayerData.HP==hp-1,"A real blot costs one heart");
        foreach(var w in Until(()=>moth.Phase==Phase.Recover,2,"Moth recovers after blot impact"))yield return w;PlayerData.RestoreFullHP();yield return .55;
        Place(-71.8f,4.74f);Keys(Key.A);yield return .13;Keys();yield return .05;foreach(var w in Attack())yield return w;
        Check(moth!=null&&moth.hp==1&&BestiaryProgress.Defeated(BestiaryCatalog.BlotMothId)==0,"Actual first moth sword strike lowers HP but not tally");
        Place(-71.8f,4.74f);Keys(Key.A);yield return .13;Keys();yield return .05;foreach(var w in Attack())yield return w;
        Check(moth==null&&BestiaryProgress.Defeated(BestiaryCatalog.BlotMothId)==1,"Actual second sword strike increments moth tally");
        Check(BestiaryPortraits.Get(BestiaryCatalog.BlotMothId)!=null,"Original Blot Moth portrait exists");
        Keys(Key.P);yield return .3;Keys();yield return .12;Keys(Key.B);yield return .35;Keys();var ui=UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
        Check(Time.timeScale==0&&ui.Q("BestiaryOverlay")!=null&&ui.Q("bestiarystep-"+BestiaryCatalog.BlotMothId)!=null,"Paused guide contains the discovered target row; initial selection="+ui.Q<Label>("BestiarySelectedName")?.text);
        // Other visible species can be legitimately discovered during prewarmed arrival or retry. Browse the actual menu rather than requiring the target to be its initial row.
        for(int i=0;i<BestiaryCatalog.Species.Count&&ui.Q<Label>("BestiarySelectedName")?.text!="Blot Moth";i++){Keys(Key.DownArrow);yield return .22;Keys();yield return .15;}
        Check(Time.timeScale==0&&ui.Q<Label>("BestiarySelectedName")?.text=="Blot Moth"&&ui.Q<Label>("BestiaryDefeatedCount")?.text=="DEFEATED  1"&&!string.IsNullOrEmpty(ui.Q<Label>("BestiaryLore")?.text),"Actual paused Bestiary displays moth lore and count");
        yield return .12;Keys(Key.Escape);yield return .3;Keys();yield return .12;Keys(Key.P);yield return .3;Keys();Check(Time.timeScale>0,"Pause closes after field guide");
        Isolate();var first=Mark(ArchiveIndexMarker.FirstItem);var middle=Mark(ArchiveIndexMarker.SecondItem);var last=Mark(ArchiveIndexMarker.ThirdItem);
        Check(All<ArchiveIndexMarker>().Length==3&&All<ArchiveIndexMarker>().All(x=>!x.Read&&x.revealedShelves.Length==2&&x.revealedShelves.All(s=>!s.activeInHierarchy)),"All six real shelves start folded");
        Check(Physics2D.OverlapPoint(new Vector2(-48.5f,8.5f),LayerMask.GetMask("Ground"))==null,"Ghost first shelf has no physical ground collider");
        Place(-27.4f,14.74f);yield return .4;foreach(var w in Press())yield return w;Check(!middle.Read,"Actual E at second index refuses incorrect order");
        Place(-79.2f,2.74f);yield return .4;
        foreach(var t in new[]{(-78f,2.74f,false),(-74.4f,4.74f,true),(-72.2f,4.74f,false),(-67.5f,6.74f,true),(-63.2f,6.74f,false),(-58.7f,8.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        foreach(var w in Press())yield return w;Check(first.Read&&first.revealedShelves.All(x=>x.activeInHierarchy)&&Physics2D.OverlapPoint(new Vector2(-48.5f,8.5f),LayerMask.GetMask("Ground"))!=null,"Actual Lens inspection unfolds two physically solid west shelves");
        foreach(var t in new[]{(-55.3f,8.74f,false),(-49f,10.74f,true),(-45.4f,10.74f,false),(-38f,12.74f,true),(-34.4f,12.74f,false),(-28.5f,14.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(!middle.Read&&Physics2D.OverlapPoint(new Vector2(-17.5f,14.5f),LayerMask.GetMask("Ground"))==null,"Middle ghost is not standable beforehand");foreach(var w in Press())yield return w;
        Check(middle.Read&&middle.revealedShelves.All(x=>x.activeInHierarchy),"Actual second index unfolds next pair after first");
        foreach(var t in new[]{(-24.3f,14.74f,false),(-18f,16.74f,true),(-14.4f,16.74f,false),(-8f,18.74f,true),(-4.4f,18.74f,false),(2.4f,20.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(!last.Read&&Physics2D.OverlapPoint(new Vector2(12.5f,20.5f),LayerMask.GetMask("Ground"))==null,"Third ghost also starts non-solid");foreach(var w in Press())yield return w;Check(last.Read&&last.revealedShelves.All(x=>x.activeInHierarchy),"Actual third Lens reading unfolds final pair");
        foreach(var t in new[]{(5.6f,20.74f,false),(11.7f,22.74f,true),(15.6f,22.74f,false),(22f,24.74f,true),(25.6f,24.74f,false),(27.4f,26.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        var ctl=All<HarvestMachineControl>().Single();foreach(var w in Press())yield return w;Check(!ctl.IsAuthorized,"Actual passage still refuses before earned Windspan return");
        PlayerData.TryGrantUniqueInventoryItem(WindspanReturnControl.PermitItemName);yield return .2;foreach(var w in Press())yield return w;Check(ctl.IsAuthorized&&PlayerData.HasInventoryItem(ArchiveIndexMarker.PassageItem),"Actual control opens passage only after all three indexes and previous chapter");
        foreach(var w in Move(28.5f,26.74f,false))yield return w;Check(PlayerData.HasCollectedCoinPickup("archive-index-exit-cache"),"Actual unfolded route earns corridor cache");
        foreach(var w in Move(29.7f,26.74f,false))yield return w;foreach(var w in Press())yield return w;yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Office&&Hero().isGrounded&&Hero().transform.position.x>-61,"Actual earned corridor reaches extended Inspection Office");
        Place(-53.5f,2.74f);yield return .4;foreach(var w in Press())yield return w;yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded&&All<ArchiveIndexMarker>().All(x=>x.Read&&x.revealedShelves.All(s=>s.activeInHierarchy)),"Actual reciprocal corridor and all six solid shelves persist on revisit");
        Isolate();Place(-83.84f,2.74f);yield return .4;foreach(var w in Press())yield return w;yield return 2.4;Check(SceneManager.GetActiveScene().name==Foot&&Hero().isGrounded&&Hero().transform.position.y>26,"Actual original branch returns safely to high Footnotes");
        var data=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(data);
        Check(new[]{ArchiveIndexMarker.FirstItem,ArchiveIndexMarker.SecondItem,ArchiveIndexMarker.ThirdItem,ArchiveIndexMarker.PassageItem}.All(PlayerData.HasInventoryItem)&&BestiaryProgress.Defeated(BestiaryCatalog.BlotMothId)==1,"All index and corridor flags plus real moth count survive JSON");
    }
    static IEnumerable<double> HighLow()
    {
        Devices();Isolate();PlayerData.TryGrantUniqueInventoryItem(MarginLensPickup.ItemName);PlayerData.TryGrantUniqueInventoryItem(ArchiveIndexMarker.FirstItem);Place(-29.9f,14.74f);yield return .5;
        var roller=All<MovingPlatform2D>().Single(x=>x.name=="Index roller");
        foreach(var w in Until(()=>Mathf.Abs(roller.CurrentPosition.y-12.5f)<.4f,24,"Roller reaches lower landing"))yield return w;foreach(var w in Board(roller))yield return w;float startY=Hero().transform.position.y;foreach(var w in Edge(roller,-1.55f))yield return w;
        foreach(var w in Until(()=>roller.CurrentPosition.y>=26,24,"Roller reaches archive high shelf"))yield return w;Check(Hero().isGrounded&&Hero().transform.position.y>startY+8,"Actual roller carries player to upper shelves");
        foreach(var t in new[]{(-40.2f,28.74f,true),(-42.6f,28.74f,false),(-48.5f,30.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("archive-index-high-cache"),"Actual high cartographer's reserve collected");
        foreach(var t in new[]{(-50.6f,30.74f,false),(-56f,26.74f,true),(-58.6f,26.74f,false),(-64f,22.74f,true),(-66.6f,22.74f,false),(-72f,18.74f,true),(-74.5f,18.74f,false),(-78f,2.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(Hero().isGrounded,"Continuous high shelves loop to safe arrival");
        Place(-41.5f,1.74f);yield return .5;Check(PlayerData.HasCollectedCoinPickup("archive-index-lower-cache"),"Actual low stacks cache collected");
        foreach(var t in new[]{(-43.4f,1.74f,false),(-50.6f,.74f,true),(-52.6f,.74f,false),(-55.3f,2.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(Hero().isGrounded&&Hero().transform.position.x<-54,"Actual lower recovery route exits basin to west bank");
    }
    static IEnumerable<double> Board(MovingPlatform2D mover){double end=EditorApplication.timeSinceStartup+4;while(Mathf.Abs(Hero().transform.position.x-mover.CurrentPosition.x)>.28f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Roller boarding timeout");Keys(Hero().transform.position.x<mover.CurrentPosition.x?Key.D:Key.A,Key.Space);yield return .035;}Keys();yield return .85;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-mover.CurrentPosition.y-2.24f)<.9f,"Actual jump boards "+mover.name);}
    static IEnumerable<double> Edge(MovingPlatform2D mover,float offset){double end=EditorApplication.timeSinceStartup+4;while(Mathf.Abs(Hero().transform.position.x-(mover.CurrentPosition.x+offset))>.27f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Mover edge timeout");Keys(Hero().transform.position.x<mover.CurrentPosition.x+offset?Key.D:Key.A);yield return .035;}Keys();yield return .12;Check(Hero().isGrounded,"Actual movement to roller edge");}
    static IEnumerable<double> Move(float x,float y,bool jump){double end=EditorApplication.timeSinceStartup+8;var start=Hero().transform.position;bool started=false;while(Mathf.Abs(Hero().transform.position.x-x)>.28f||(jump&&!started)){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Movement timeout toward "+x+","+y);if(Mathf.Abs(Hero().transform.position.x-x)<.28f){Keys(Key.Space);started=true;yield return .18;break;}var dir=Hero().transform.position.x<x?Key.D:Key.A;Keys(jump?new[]{dir,Key.Space}:new[]{dir});started=true;yield return .035;}Keys();yield return Mathf.Abs(y-start.y)>9?2.5:1.05;var p=Hero().transform.position;Check(Mathf.Abs(p.x-x)<1&&Mathf.Abs(p.y-y)<.9f&&Hero().isGrounded,"Actual movement landed "+p+" expected "+x+","+y);}
    static IEnumerable<double> Press(){Keys(Key.E);yield return .22;Keys();yield return .15;}
    static IEnumerable<double> Attack(){var a=InputSystem.actions.FindAction("Attack");a.Disable();a.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();yield return .24;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .55;}
    static IEnumerable<double> Until(Func<bool> condition,double timeout,string title){double end=EditorApplication.timeSinceStartup+timeout;while(!condition()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(title+" timed out");yield return .04;}Check(true,title);}
    static void Isolate(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    static void Place(float x,float y){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool yes,string msg){if(!yes)throw new InvalidOperationException(msg);Debug.Log("Index QA: "+msg);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif
