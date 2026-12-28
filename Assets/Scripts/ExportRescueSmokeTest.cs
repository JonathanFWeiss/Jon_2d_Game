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

public static class ExportRescueSmokeTest
{
    const string Kitchen="HarvestMotherKitchen",Catch="ExportCatchWorks",Reflection="ExportReflectionGallery",HighChain="ExportHighChain";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> test;static double next,deadline;static string testName;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static ExportRescueBank Bank()=>All<ExportRescueBank>().Single();
    static RoomTransition Door(string scene)=>All<RoomTransition>().Single(r=>r.sceneToLoad==scene);
    static bool Flag(string id)=>PlayerData.HasTriggeredDiscoverableVisibility(id);
    static Label Line()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>()?.rootVisualElement.Q<Label>("ConversationLine");
    [MenuItem("Tools/Archive/Smoke Test Export Red Handle")]
    static void Handle()=>Begin(Kitchen,"RED HANDLE",RunHandle());
    [MenuItem("Tools/Archive/Smoke Test Export Bank Victory")]
    static void Victory()=>Begin(Catch,"BANK VICTORY",RunBank(false));
    [MenuItem("Tools/Archive/Smoke Test Export Bank Retry")]
    static void Retry()=>Begin(Catch,"BANK RETRY",RunBank(true));
    [MenuItem("Tools/Archive/Smoke Test Export Reflection Bank")]
    static void Reflections()=>Begin(Catch,"REFLECTION BANK",RunReflections());
    [MenuItem("Tools/Archive/Smoke Test Export Exit Beacons")]
    static void ExitBeacons()=>Begin(Catch,"EXIT BEACONS",RunExitBeacons());
    [MenuItem("Tools/Archive/Smoke Test Export High Chain")]
    static void HighChainBrake()=>Begin(Reflection,"HIGH CHAIN BRAKE",RunHighChain(false));
    [MenuItem("Tools/Archive/Smoke Test Export High Chain Bell")]
    static void HighChainBell()=>Begin(Reflection,"HIGH CHAIN BELL",RunHighChain(true));
    [MenuItem("Tools/Archive/Smoke Test Export High Chain Kit Ninth")]
    static void HighChainNinth()=>Begin(Reflection,"HIGH CHAIN KIT NINTH",RunHighChain(true,2));
    [MenuItem("Tools/Archive/Smoke Test Export High Chain Kit Waited")]
    static void HighChainWaited()=>Begin(Reflection,"HIGH CHAIN KIT WAITED",RunHighChain(false,1));
    static void Begin(string scene,string name,IEnumerable<double> routine)
    {
        if(test!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=scene){Debug.LogWarning("Start "+scene+" directly with no active save slot.");return;}
        testName=name;test=routine.GetEnumerator();next=EditorApplication.timeSinceStartup+1.2;deadline=next+240;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick(){if(EditorApplication.timeSinceStartup<next)return;try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolated test or timeout");if(test.MoveNext()){next=EditorApplication.timeSinceStartup+test.Current;return;}Debug.Log("EXPORT "+testName+" SMOKE TEST PASSED");}catch(Exception e){Debug.LogError("EXPORT "+testName+" SMOKE TEST FAILED: "+e+" hero="+Hero()?.transform.position);}Stop();EditorApplication.ExitPlaymode();}
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("ExportQaKeyboard");pad=InputSystem.AddDevice<Gamepad>("ExportQaController");}
    static IEnumerable<double> RunHandle()
    {
        Devices();Place(-51.8f,2.74f);yield return .4;foreach(var w in Interact())yield return w;Check(SceneManager.GetActiveScene().name==Kitchen&&Door(Catch).GetComponent<RoomDoorVisual>().RenderedLocked,"Yard door denies actual E before diversion");
        Place(-57,2.74f);yield return .4;foreach(var w in Interact())yield return w;var track=ConversationCatalog.Get("kitchen-red-handle");Check(ConversationProgress.NextAvailable(track)==null,"Handle unavailable before reunion");
        PlayerData.MarkDiscoverableVisibilityTriggered(KitchenVisitState.ReunionFlag);yield return .2;foreach(var w in Interact())yield return w;
        var npc=All<PersistentConversation>().Single(p=>p.name=="Red handle");var beat=track.beats[0];int count=0;
        while(npc.ActiveBeatId!=null)
        {
            var l=beat.lines.Single(p=>p.id==npc.ActiveLineId);Check(Line()?.text==l.text,"Exact red handle line "+l.id);count++;
            if(l.id=="11")
            {
                Check(!Flag("kitchen-handle-pulled")&&!PlayerData.HasInventoryItem(ExportRescueBank.DiversionItem),"Commit line waiting for explicit input");
                Place(-64,2.74f);yield return .4;Check(npc.ActiveBeatId==null&&!Flag("kitchen-handle-pulled"),"Walking away does not pull handle");
                Place(-57,2.74f);yield return .4;foreach(var w in Interact())yield return w;Check(npc.ActiveLineId=="11","Actual E resumes uncommitted line");
            }
            foreach(var w in Interact())yield return w;
            if(l.id=="11")Check(Flag("kitchen-handle-pulled")&&!PlayerData.HasInventoryItem(ExportRescueBank.DiversionItem)&&ConversationProgress.NextAvailable(ConversationCatalog.Get("kitchen-egg"))==null,"Explicit pull commits once and closes optional pre-commit questions; finish exchange to open door");
        }
        Check(count==13&&Flag("kitchen-diversion-committed")&&PlayerData.HasInventoryItem(ExportRescueBank.DiversionItem),"Full exact exchange releases yard diversion");
        Place(-51.8f,2.74f);yield return .4;foreach(var w in Interact())yield return w;yield return 2.4;Check(SceneManager.GetActiveScene().name==Catch&&Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x+79.2f)<2,"Real door opens into safe Catch Works");
        Place(-83.84f,2.74f);yield return .4;foreach(var w in Interact())yield return w;yield return 2.4;Check(SceneManager.GetActiveScene().name==Kitchen&&Hero().isGrounded,"Reciprocal kitchen return safe");
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(Flag("kitchen-handle-pulled")&&PlayerData.HasInventoryItem(ExportRescueBank.DiversionItem),"Diversion commit persists via JSON");
    }
    static IEnumerable<double> RunBank(bool retry)
    {
        Devices();Check(All<EncounterActivationZone>().Length==7,"Seven independently authored approach/exit enemies");
        if(!retry)
        {
            Place(-74,4.74f);yield return .45;var guard=All<EnemyBase>().Single(e=>e.name=="Export entry patrol");Check(guard.gameObject.activeInHierarchy,"Patrol activates in approach");
            Place(guard.transform.position.x-3.55f,4.74f);Keys(Key.D);yield return .09;Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();yield return .24;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .45;Check(guard==null,"Real sword defeats entry patrol");
        }
        foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);PlayerData.RestoreFullHP();
        if(!retry)
        {
            Debug.Log("Export geometry-only approach: enemies isolated after genuine combat.");Place(-79.2f,2.74f);yield return .4;
            foreach(var t in new[]{(-78f,2.74f,false),(-74.4f,4.74f,true),(-72.2f,4.74f,false),(-67.5f,6.74f,true),(-63.2f,6.74f,false),(-58.5f,8.74f,true),(-53.3f,8.74f,false),(-47f,10.74f,true),(-44.3f,10.74f,false),(-38f,12.74f,true),(-35.2f,12.74f,false),(-30f,12.74f,true),(-22f,12.74f,false)})foreach(double w in Move(t.Item1,t.Item2,t.Item3,true))yield return w;
        }
        else {Place(-35.2f,12.74f);yield return .5;Place(-22,12.74f);yield return .4;}
        Check(Bank().State==ExportRescueBank.Phase.Idle&&Hero().isGrounded,"Safe approach reaches central bank station");
        foreach(double w in Interact())yield return w;Check(Bank().State==ExportRescueBank.Phase.Idle,"No Millhand or diversion: bank refuses");PlayerData.TryGrantUniqueInventoryItem(ExportRescueBank.DiversionItem);
        foreach(double w in Interact())yield return w;Check(Bank().State==ExportRescueBank.Phase.Idle,"Diversion alone cannot start bank");PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);
        foreach(double w in Interact())yield return w;Check(Bank().State==ExportRescueBank.Phase.Warning&&Bank().TargetLane==1,"Actual E begins first centre-lane warning");
        foreach(double w in Until(()=>Bank().CaughtInBank==1,7,"First centre catch"))yield return w;Check(Bank().Misses==0,"First visible soldier actually caught by aligned sack");
        int hp=PlayerData.HP;foreach(double w in Until(()=>Bank().Misses==1,7,"Deliberate wrong-lane miss"))yield return w;
        Check(Bank().CaughtInBank==1&&Bank().TargetLane==0&&PlayerData.HP==hp-1,"Miss costs one heart; soldier returns to same queue entry");
        if(retry)
        {
            foreach(double w in Until(()=>PlayerData.HP==0||Bank().State==ExportRescueBank.Phase.Idle,17,"Real misses cause retry"))yield return w;
            foreach(double w in Until(()=>PlayerData.HP==PlayerData.MaxHP&&Hero()!=null&&Hero().isGrounded,12,"Checkpoint respawn"))yield return w;
            Check(Bank().State==ExportRescueBank.Phase.Idle&&Bank().CaughtInBank==0&&!Bank().IsSecured,"Real death and checkpoint retry reset only unfinished bank");yield break;
        }
        for(int i=1;i<14;i++)
        {
            foreach(double w in Until(()=>Bank().State==ExportRescueBank.Phase.Warning,5,"Warned next lane"))yield return w;
            int lane=Bank().TargetLane;float x=Bank().stations[lane].position.x;
            foreach(double w in Move(x,12.74f,false,false))yield return w;
            foreach(double w in Interact())yield return w;Check(Bank().SelectedLane==lane,"Actual chain input selects warned lane "+lane);
            foreach(double w in Until(()=>Bank().CaughtInBank>=i+1,7,"Real catch "+(i+1)))yield return w;
        }
        Check(Bank().IsSecured&&ExportRescueBank.SecuredTotal==14&&Bank().Misses==1&&PlayerData.HP==PlayerData.MaxHP,"All 14 genuine catches, one recycled miss, checkpoint recovery and secured flag");
        foreach(var t in new[]{(-12.5f,12.74f,false),(-7f,14.74f,true),(-4.3f,14.74f,false),(2f,16.74f,true),(4.7f,16.74f,false),(10.5f,18.74f,true),(13.7f,18.74f,false),(19.5f,20.74f,true),(21.4f,20.74f,false),(22.7f,20.74f,false),(28.6f,22.74f,true)})foreach(double w in Move(t.Item1,t.Item2,t.Item3,true))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("export-catch-balcony-cache"),"Actual exit shelf traversal earns balcony reward");
        // Return via actual doors after positioning at the distant entry; no production slot loaded.
        Place(-83.84f,2.74f);yield return .4;foreach(var w in Interact())yield return w;yield return 2.4;Check(SceneManager.GetActiveScene().name==Kitchen,"Return door from secured bank");
        Place(-51.8f,2.74f);yield return .4;foreach(var w in Interact())yield return w;yield return 2.4;Check(SceneManager.GetActiveScene().name==Catch&&Bank().State==ExportRescueBank.Phase.Complete&&Bank().CaughtInBank==14,"Revisit keeps rescued bank completed without respawning soldiers");
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(ExportRescueBank.SecuredTotal==14,"Secured count survives JSON");
    }
    static IEnumerable<double> RunExitBeacons()
    {
        Devices();foreach(var spec in new[]{(Catch,"Bank exit recovery",20.74f),(Reflection,"Second bank exit recovery",18.74f)})
        {
            Check(SceneManager.GetActiveScene().name==spec.Item1,"Actual current room "+spec.Item1);foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);
            var cp=All<Checkpoint>().Single(CampaignCheckpointAudit.Enabled);var anchor=cp.FixedRespawnAnchor.position;
            Check(cp.RestoresHealth&&anchor.x<-70&&!All<Checkpoint>().Any(c=>c.name==spec.Item2&&CampaignCheckpointAudit.Enabled(c)),"Only the approved entry rest remains; exit recovery is retired.");
            Place(anchor.x,anchor.y);yield return .8;var data=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(data);
            Check(data.hasCheckpointRespawnPosition&&data.checkpointRespawnSceneName==spec.Item1&&Vector2.Distance(data.checkpointRespawnPosition,anchor)<.2f,"Actual entry rest records fixed anchor.");
            Place(23f,spec.Item3);yield return 1.2;PlayerData.RemoveHP(1);Check(PlayerData.HP==PlayerData.MaxHP-1,"Injured hero on exit shelf");foreach(var w in Move(18.2f,spec.Item3,false,true))yield return w;
            GameMaster.WriteCheckpointSaveData(data);Check(PlayerData.HP==PlayerData.MaxHP-1&&data.checkpointRespawnSceneName==spec.Item1&&Vector2.Distance(data.checkpointRespawnPosition,anchor)<.2f,"Crossing retired exit recovery neither heals nor updates checkpoint.");
            yield return 1.15;int handle=SceneManager.GetActiveScene().handle;PlayerData.RemoveHP(PlayerData.MaxHP);foreach(var w in Until(()=>SceneManager.GetActiveScene().handle!=handle&&PlayerData.HP==PlayerData.MaxHP&&Hero()!=null&&Hero().isGrounded,12,"Actual respawn at sole entry rest"))yield return w;Check(Vector2.Distance(Hero().transform.position,anchor)<1,"Actual full retry returns to entry, not exit shelf.");
            if(spec.Item1==Catch){PlayerData.TryGrantUniqueInventoryItem(ExportRescueBank.BankOneItem);Place(29,22.74f);yield return .4;foreach(var w in Interact())yield return w;yield return 2.4;}
        }
    }
    static IEnumerable<double> RunReflections()
    {
        Devices();foreach(var zone in All<EncounterActivationZone>())zone.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);Place(29,22.74f);yield return .4;foreach(var w in Interact())yield return w;
        Check(SceneManager.GetActiveScene().name==Catch&&Door(Reflection).GetComponent<RoomDoorVisual>().RenderedLocked,"Bank II door denies actual E until Bank I secured");PlayerData.TryGrantUniqueInventoryItem(ExportRescueBank.BankOneItem);PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);yield return .2;foreach(var w in Interact())yield return w;yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Reflection&&Hero().isGrounded,"Actual earned Bank I route leads into safe Reflection Gallery");var panels=All<ExportReflectionPanel>().OrderBy(p=>p.panelId).ToArray();Check(panels.Length==6&&panels.Count(p=>p.isRealExit)==1&&All<EncounterActivationZone>().Length==7,"Six unique panels, one real exit and seven encounter zones");var real=panels.Single(p=>p.isRealExit);Check(real.realGate.activeSelf&&!Bank().HasPrerequisites,"Physical optical barrier initially locked");
        Place(-74,4.74f);yield return .45;var guard=All<EnemyBase>().Single(e=>e.name=="Mirror entry patrol");Check(guard.gameObject.activeInHierarchy,"Mirror entry patrol activates");Place(guard.transform.position.x-3.55f,4.74f);Keys(Key.D);yield return .09;Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();yield return .24;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .45;Check(guard==null,"Real sword defeats mirror patrol");
        foreach(var zone in All<EncounterActivationZone>())zone.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);PlayerData.RestoreFullHP();Place(-42.8f,12.74f);yield return .4;int hp=PlayerData.HP;foreach(var w in Until(()=>PlayerData.HP<hp,8,"Actual timed optical shutter hits"))yield return w;Check(PlayerData.HP==hp-1,"Optical shutter costs exactly one heart");foreach(var press in All<TimedStampPress>())press.enabled=false;PlayerData.RestoreFullHP();
        Debug.Log("Reflection geometry only: isolated enemies and shutter after real combat and hazard.");Place(-19.4f,16.74f);yield return .3;Keys(Key.D);yield return .65;Keys();yield return .15;Check(Hero().transform.position.x<-18f&&real.realGate.activeSelf,"Actual movement cannot cross unrevealed optical barrier");Place(-79.2f,2.74f);yield return .4;
        foreach(var t in new[]{(-78f,2.74f,false),(-74.4f,4.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3,true))yield return w;
        foreach(var w in Interact())yield return w;Check(!panels[0].Read,"First actual inspection denied without Lens");PlayerData.TryGrantUniqueInventoryItem(MarginLensPickup.ItemName);yield return .15;foreach(var w in Interact())yield return w;Check(panels[0].Read&&!real.RealExitRevealed&&real.realGate.activeSelf,"False image one does not release actual barrier");
        foreach(var t in new[]{(-72.2f,4.74f,false),(-66f,6.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3,true))yield return w;foreach(var w in Interact())yield return w;Check(panels[1].Read&&!real.RealExitRevealed,"Second reflection is false");
        foreach(var t in new[]{(-63.2f,6.74f,false),(-58f,8.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3,true))yield return w;foreach(var w in Interact())yield return w;Check(panels[2].Read&&!real.RealExitRevealed,"Third reflection is false");
        foreach(var t in new[]{(-55.3f,8.74f,false),(-49f,10.74f,true),(-46.3f,10.74f,false),(-40f,12.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3,true))yield return w;foreach(var w in Interact())yield return w;Check(panels[3].Read&&!real.RealExitRevealed,"Fourth reflection is false");
        foreach(var t in new[]{(-37.3f,12.74f,false),(-30.5f,14.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3,true))yield return w;foreach(var w in Interact())yield return w;Check(real.Read&&real.RealExitRevealed&&!real.realGate.activeSelf&&Bank().HasPrerequisites,"Actual Lens inspection of real exit aligns Bank II and opens physical barrier");
        foreach(var t in new[]{(-28.3f,14.74f,false),(-22f,16.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3,true))yield return w;foreach(var w in Interact())yield return w;Check(panels.All(p=>p.Read)&&real.RealExitRevealed,"All six actual inspections; fifth alone is true");
        foreach(var t in new[]{(-19.4f,16.74f,false),(-11.5f,14.74f,false),(-5.5f,16.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3,true))yield return w;
        foreach(var w in Interact())yield return w;Check(Bank().State==ExportRescueBank.Phase.Warning,"Actual E begins second bank on high centre station");foreach(var w in Until(()=>Bank().CaughtInBank==1,8,"Real first catch at elevated centre"))yield return w;
        for(int i=1;i<13;i++)
        {
            foreach(var w in Until(()=>Bank().State==ExportRescueBank.Phase.Warning,6,"Warned reflected exit lane"))yield return w;int lane=Bank().TargetLane;var dest=Bank().stations[lane].position;
            foreach(var w in Move(dest.x,dest.y,lane==1,true))yield return w;foreach(var w in Interact())yield return w;Check(Bank().SelectedLane==lane,"Actual chain selects reflected exit lane "+lane);
            foreach(var w in Until(()=>Bank().CaughtInBank>=i+1,8,"Real second bank catch "+(i+1)))yield return w;
        }
        Check(Bank().IsSecured&&Bank().CaughtInBank==13&&Bank().Misses==0&&ExportRescueBank.SecuredTotal==27,"All thirteen additional actual catches across elevated stations; total 27 safe");
        foreach(var t in new[]{(.5f,14.74f,false),(4.7f,14.74f,false),(11f,16.74f,true),(13.7f,16.74f,false),(19.5f,18.74f,true),(21.4f,18.74f,false),(22.7f,18.74f,false),(28.6f,20.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3,true))yield return w;Check(PlayerData.HasCollectedCoinPickup("export-reflection-balcony-cache"),"Real elevated exit shelves collect reflection balcony reward");
        Place(-83.84f,2.74f);yield return .4;foreach(var w in Interact())yield return w;yield return 2.4;Check(SceneManager.GetActiveScene().name==Catch&&Hero().isGrounded&&Hero().transform.position.y>21,"Reciprocal Bank I upper exit safe");Place(29,22.74f);yield return .4;foreach(var w in Interact())yield return w;yield return 2.4;Check(SceneManager.GetActiveScene().name==Reflection&&Bank().IsSecured&&All<ExportReflectionPanel>().All(p=>p.Read)&&!All<ExportReflectionPanel>().Single(p=>p.isRealExit).realGate.activeSelf,"Revisit keeps all mirror findings, barrier open and Bank II secured");
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(ExportRescueBank.SecuredTotal==27&&PlayerData.HasInventoryItem(ExportReflectionPanel.RealExitItem),"27 rescues and real exit survive JSON");
    }
    static IEnumerable<double> RunHighChain(bool bell,int kitVariant=0)
    {
        Devices();if(kitVariant>0)PlayerData.MarkDiscoverableVisibilityTriggered(KitCharacterArc.WaitedFlag);if(kitVariant==2)PlayerData.MarkDiscoverableVisibilityTriggered(KitCharacterArc.NinthFlag);foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);
        Place(29,20.74f);yield return .5;foreach(var w in Interact())yield return w;Check(SceneManager.GetActiveScene().name==Reflection&&Door(HighChain).GetComponent<RoomDoorVisual>().RenderedLocked,"Actual Bank III gate denies E before Bank II");
        PlayerData.TryGrantUniqueInventoryItem(ExportRescueBank.BankOneItem);PlayerData.TryGrantUniqueInventoryItem(ExportRescueBank.BankTwoItem);if(bell)PlayerData.TryGrantUniqueInventoryItem(HarvestMachineControl.LivingBellItem);yield return .25;foreach(var w in Interact())yield return w;yield return 2.4;
        Check(SceneManager.GetActiveScene().name==HighChain&&Hero().isGrounded&&ExportRescueBank.SecuredTotal==27,"Real Bank III arrival with prior 27 rescues");
        var control=All<ExportHighChainControl>().Single();var brake=All<ExportBrakeTarget>().Single();Check(!control.IsSecured&&!control.IsParked&&!control.HasPrerequisites&&All<EncounterActivationZone>().Length==7,"Seven authored enemy zones and initially moving belt");
        if(!bell){Place(-74,4.74f);yield return .45;var guard=All<EnemyBase>().Single(e=>e.name=="High chain entry patrol");Check(guard.gameObject.activeInHierarchy,"High chain patrol activates");Place(guard.transform.position.x-3.55f,4.74f);Keys(Key.D);yield return .09;Keys();foreach(var w in Attack())yield return w;Check(guard==null,"Real sword defeats high chain patrol");}
        foreach(var zone in All<EncounterActivationZone>())zone.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);PlayerData.RestoreFullHP();
        if(bell)
        {
            Place(1.2f,30.74f);yield return .4;foreach(var w in Interact())yield return w;Check(!control.IsSecured&&control.lenActor.activeSelf&&!brake.strikeCollider.enabled,"Bell actor visible but prior Second Wind still required");
            PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);PlayerData.TryGrantUniqueInventoryItem(PlayerData.SecondWindItemName);Hero().CanDash=true;yield return .25;foreach(var w in Interact())yield return w;
            Check(control.IsSecured&&All<ConveyorBelt>().All(b=>b.IsParked)&&Flag(ExportHighChainControl.LenFlag)&&!brake.IsBroken,"Actual E with Bell asks Len to stop belt, without striking brake");
        }
        else
        {
            PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);PlayerData.TryGrantUniqueInventoryItem(PlayerData.SecondWindItemName);Hero().CanDash=true;Place(-79.2f,2.74f);yield return .4;
            foreach(var t in new[]{(-78f,2.74f,false),(-74.4f,4.74f,true),(-72.2f,4.74f,false),(-67.5f,6.74f,true),(-63.2f,6.74f,false),(-58.5f,8.74f,true),(-55.5f,8.74f,false),(-49f,10.74f,true),(-46.3f,10.74f,false),(-38.1f,10.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3,true))yield return w;
            var mover=All<MovingPlatform2D>().Single(m=>m.name=="High chain service lift");foreach(var w in Until(()=>Mathf.Abs(mover.CurrentPosition.y-8.5f)<.4f,24,"Lift reaches boarding endpoint"))yield return w;
            double end=EditorApplication.timeSinceStartup+4;while(Mathf.Abs(Hero().transform.position.x-mover.CurrentPosition.x)>.28f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Lift jump timed out");Keys(Key.A,Key.Space);yield return .035;}Keys();yield return .85;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-mover.CurrentPosition.y-2.24f)<.9f,"Real jump boards service lift");float boardY=Hero().transform.position.y;
            while(Mathf.Abs(Hero().transform.position.x-(mover.CurrentPosition.x+1.55f))>.27f){Keys(Key.D);yield return .035;}Keys();yield return .12;foreach(var w in Until(()=>mover.CurrentPosition.y>=21,24,"Actual service lift reaches top"))yield return w;Check(Hero().isGrounded&&Hero().transform.position.y>boardY+8,"Real passenger lift carries hero upward");
            foreach(var t in new[]{(-34.2f,23.74f,true),(-28.8f,23.74f,false),(-23.8f,25.74f,true),(-19.7f,25.74f,false),(-14.5f,27.74f,true),(-10.5f,27.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3,true))yield return w;
            Check(PlayerData.HasCollectedCoinPickup("export-chain-upper-cache")&&Hero().SecondWindAvailable,"High route reward and available rising burst");Keys(Key.D,Key.Space);yield return .18;Keys(Key.D,Key.LeftShift);yield return .08;Check(Hero().IsDashing&&!Hero().IsSecondWindBurst,"Actual ordinary dash before high gap");Keys(Key.D);yield return .19;Keys(Key.D,Key.LeftShift);yield return .09;Check(Hero().IsSecondWindBurst,"Actual rising Second Wind across gap");Keys(Key.D);foreach(var w in Until(()=>Hero().transform.position.x>=1.2f,4,"Reach high receiver"))yield return w;Keys();yield return 1.3;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-30.74f)<.9f,"Real high landing");
            foreach(var w in Interact())yield return w;Check(!control.IsSecured&&!control.IsParked&&brake.strikeCollider.enabled&&!control.lenActor.activeSelf,"No Bell: E denied until brake struck");Keys(Key.D);yield return .06;Keys();foreach(var w in Attack())yield return w;
            Check(brake.IsBroken&&brake.hp==0&&!brake.strikeCollider.enabled&&All<ConveyorBelt>().All(b=>b.IsParked),"Actual sword strikes physical brake, parks belt once");foreach(var w in Interact())yield return w;Check(control.IsSecured&&!Flag(ExportHighChainControl.LenFlag),"Actual high chain authorizes no-Bell branch");
            foreach(var t in new[]{(4.7f,30.74f,false),(10f,30.74f,true),(16f,30.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3,true))yield return w;
            foreach(var w in Interact())yield return w;Check(Bank().State==ExportRescueBank.Phase.Warning,"Actual high station starts third bank");foreach(var w in Until(()=>Bank().CaughtInBank==1,8,"First real high-chain catch"))yield return w;
            for(int i=1;i<12;i++){foreach(var w in Until(()=>Bank().State==ExportRescueBank.Phase.Warning,6,"Third bank warns next lane"))yield return w;int lane=Bank().TargetLane;var target=Bank().stations[lane].position;foreach(var w in Move(target.x,target.y,false,false))yield return w;foreach(var w in Interact())yield return w;Check(Bank().SelectedLane==lane,"Actual third-bank lane selected "+lane);foreach(var w in Until(()=>Bank().CaughtInBank>=i+1,8,"Real third bank catch "+(i+1)))yield return w;}
            foreach(var w in Until(()=>Bank().State==ExportRescueBank.Phase.WaitingKit,5,"Kit waits at 39 of 40"))yield return w;int waitHp=PlayerData.HP;foreach(var w in Interact())yield return w;yield return 6;Check(Bank().CaughtInBank==12&&Bank().State==ExportRescueBank.Phase.WaitingKit&&PlayerData.HP==waitHp&&Bank().Misses==0&&!Bank().IsSecured,"Kit waits indefinitely; wrong chain and six seconds cost no health, no premature rescue");
            Check(Bank().FinalKitCompanionVisible==(kitVariant==2)&&Bank().FinalKitStandingMarkVisible==(kitVariant==1),"Final Kit actual optional branch prop matches earned history");if(kitVariant==2)Check(Bank().worldStatus.text.Contains("That end, please. Where I can see you."),"Ninth presents exact Kit callback");else if(kitVariant==1)Check(Bank().worldStatus.text.Contains("scuffed square"),"Waited-only presents actual marked chain callback");
            int kitLane=Bank().TargetLane;var kit=Bank().stations[kitLane].position;foreach(var w in Move(kit.x,kit.y,false,false))yield return w;foreach(var w in Interact())yield return w;yield return .65;Check(Bank().State==ExportRescueBank.Phase.WaitingKit&&Bank().SelectedLane==kitLane,"Actual aligned sling waits for separate permission");foreach(var w in Interact())yield return w;Check(Bank().State==ExportRescueBank.Phase.Falling,"Player invites Kit after positioning sling");foreach(var w in Until(()=>Bank().CaughtInBank==13,8,"Kit physically caught; Forty."))yield return w;
            Check(Bank().IsSecured&&Bank().Misses==0&&ExportRescueBank.SecuredTotal==40,"All forty soldiers rescued through three actual banks; third bank no misses");foreach(var t in new[]{(22f,30.74f,false),(23.5f,30.74f,false),(28.7f,32.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3,true))yield return w;Check(PlayerData.HasCollectedCoinPickup("export-chain-balcony-cache"),"Actual high exit reward collected");
            Check(!Bank().FinalKitCompanionVisible&&!Bank().FinalKitStandingMarkVisible,"Optional callback props close when genuine rescue is complete");
        }
        Place(-83.84f,2.74f);yield return .4;foreach(var w in Interact())yield return w;yield return 2.4;Check(SceneManager.GetActiveScene().name==Reflection&&Hero().isGrounded,"Real reciprocal Bank II upper return safe");Place(29,20.74f);yield return .4;foreach(var w in Interact())yield return w;yield return 2.4;Check(SceneManager.GetActiveScene().name==HighChain&&All<ExportHighChainControl>().Single().IsSecured&&All<ConveyorBelt>().All(b=>b.IsParked),"Actual revisit keeps chain and belt secured");
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(PlayerData.HasInventoryItem(ExportHighChainControl.ChainItem)&&Flag(ExportHighChainControl.LenFlag)==bell&&PlayerData.HasInventoryItem(ExportHighChainControl.BrakeItem)!=bell&&ExportRescueBank.SecuredTotal==(bell?27:40),"Branch and rescue count survive isolated JSON roundtrip");
    }
    static IEnumerable<double> Attack(){var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();yield return .24;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .45;}
    static IEnumerable<double> Move(float x,float y,bool jump,bool slow)
    {
        double end=EditorApplication.timeSinceStartup+7;while(Mathf.Abs(Hero().transform.position.x-x)>(slow?.28f:.45f))
        {if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Movement timeout toward "+x+","+y);var dir=Hero().transform.position.x<x?Key.D:Key.A;if(jump)Keys(dir,Key.Space);else Keys(dir);yield return .035;}
        Keys();yield return slow?1.05:.13;var p=Hero().transform.position;Check(Mathf.Abs(p.x-x)<(slow?1.0f:1.4f)&&Mathf.Abs(p.y-y)<.9f&&Hero().isGrounded,"Actual movement landed "+p+" expected "+x+","+y);
    }
    static IEnumerable<double> Interact(){Keys(Key.E);yield return .22;Keys();yield return .15;}
    static IEnumerable<double> Until(Func<bool> yes,double seconds,string message){double end=EditorApplication.timeSinceStartup+seconds;while(!yes()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(message+" timed out");yield return .045;}Check(true,message);}
    static void Place(float x,float y){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] k)=>InputSystem.QueueStateEvent(kb,new KeyboardState(k));
    static void Check(bool ok,string text){if(!ok)throw new InvalidOperationException(text);Debug.Log("Export QA: "+text);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;test=null;}
}
#endif
