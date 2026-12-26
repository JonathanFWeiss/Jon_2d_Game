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

public static class SyrupEqualizationSmokeTest
{
    const string Room="SyrupworksEqualizationHall",Decant="SyrupworksDecantingGallery",Rail="SyrupworksRailhead";
    const string Entry="SyrupDecanterBasinFilled",Transfer=SyrupEqualizationChamber.TransferItem,Stable=SyrupEqualizationChamber.StableItem,Permit=SyrupEqualizationChamber.PassageItem;
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;static string mode;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static SyrupEqualizationChamber Chamber()=>All<SyrupEqualizationChamber>().Single();
    [MenuItem("Tools/Adventure QA/Smoke Test Equalization Transfer and Return")]
    static void TransferTest()=>Begin(Decant,"TRANSFER RETURN",TransferAndReturn());
    [MenuItem("Tools/Adventure QA/Smoke Test Equalization Wet Routes")]
    static void WetTest()=>Begin(Room,"WET ROUTES",WetRoutes());
    [MenuItem("Tools/Adventure QA/Smoke Test Equalization Recovery and Combat")]
    static void RecoveryTest()=>Begin(Room,"RECOVERY COMBAT",RecoveryAndCombat());
    static void Begin(string room,string name,IEnumerable<double> routine)
    {
        if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=room){Debug.LogWarning("Open "+room+" directly with no active save.");return;}
        mode=name;run=routine.GetEnumerator();next=EditorApplication.timeSinceStartup+.5;deadline=next+480;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolation or timeout");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("EQUALIZATION "+mode+" SMOKE TEST PASSED");}
        catch(Exception ex){Debug.LogError("EQUALIZATION "+mode+" SMOKE TEST FAILED: "+ex+" hero="+Hero()?.transform.position);}
        Stop();EditorApplication.ExitPlaymode();
    }
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("Equalization QA keyboard");pad=InputSystem.AddDevice<Gamepad>("Equalization QA sword");}
    static void VerifyVolumes(SyrupEqualizationChamber c)
    {
        Physics2D.SyncTransforms();
        var west=c.westWater.GetComponent<BoxCollider2D>();var east=c.eastWater.GetComponent<BoxCollider2D>();
        Check(west.enabled&&east.enabled&&west.isTrigger&&east.isTrigger&&west.bounds.size.x>27.9f&&east.bounds.size.x>27.9f,"Both real equal-width swimming colliders remain enabled.");
        Check(Mathf.Abs(west.bounds.max.y-c.WestSurface)<.05f&&Mathf.Abs(east.bounds.max.y-c.EastSurface)<.05f&&Mathf.Abs(west.bounds.min.y+4)<.05f&&Mathf.Abs(east.bounds.min.y+4)<.05f,"Actual collider waterlines match both shared heights.");
        Check(Mathf.Abs(c.westRim.position.y-c.WestSurface)<.02f&&Mathf.Abs(c.eastRim.position.y-c.EastSurface)<.02f&&Mathf.Abs(west.bounds.size.y+east.bounds.size.y-24)<.05f&&Mathf.Abs(c.CrossSection-672)<.05f,"Actual surface cue and total 672-unit liquid cross-section conserved.");
    }
// Staged additions to SyrupEqualizationSmokeTest (inside existing class).
// Add isolated suite entries for each test; use existing no-real-slot wrapper.
    [MenuItem("Tools/Adventure QA/Smoke Test Equalization Initial Low East Recovery")]
    static void LowEastTest()=>Begin(Room,"LOW EAST RECOVERY",LowDeckRecovery(false));
    [MenuItem("Tools/Adventure QA/Smoke Test Equalization Drained West Recovery")]
    static void LowWestTest()=>Begin(Room,"LOW WEST RECOVERY",LowDeckRecovery(true));
    static IEnumerable<double> LowDeckRecovery(bool west)
    {
        Devices();Isolate();yield return .7;var c=Chamber();
        Check(!c.westLowDeck.gameObject.activeSelf&&c.eastLowDeck.gameObject.activeSelf,"Initial physical recovery decks match low eastern water.");
        if(west)
        {
            // Fixture restores the separately verified earned transfer, then
            // attempts the independent low-water escape without a teleport.
            PlayerData.TryGrantUniqueInventoryItem(Transfer);
            foreach(var w in Until(()=>c.AtEquilibrium,8,"Real west water drains and east fills."))yield return w;
            Check(c.westLowDeck.gameObject.activeSelf&&!c.eastLowDeck.gameObject.activeSelf,"Low service deck swaps to west at real final waterline.");
        }
        var deck=west?c.westLowDeck:c.eastLowDeck;float x=deck.CurrentPosition.x;
        Place(west?-52:6,-1.8f);yield return .45;
        Check(Hero().isSwimming,"Actual low tank still contains physical swimming liquid.");
        foreach(var w in Swim(new Vector2(west?-52:6,-2.25f)))yield return w;
        Check(PlayerData.HasCollectedCoinPickup(west?"equalization-west-low":"equalization-east-low"),"Low tank cache is not missable after/before transfer.");
        // Approach at the real low surface above the inward y=0 catch shelf.
        // Wait beside the shaft for its ascending low stop, then swim over it.
        foreach(var w in Swim(new Vector2(west?-52:6,3.4f)))yield return w;
        foreach(var w in Swim(new Vector2(west?-46.7f:-1.7f,3.4f)))yield return w;
        foreach(var w in Until(()=>deck.CurrentPosition.y<-3.05f&&deck.ActiveWaypointIndex==1,25,"Actual deck leaves its low endpoint ascending."))yield return w;
        foreach(var w in Swim(new Vector2(x,3.4f)))yield return w;
        Keys();
        foreach(var w in Until(()=>Hero().transform.position.y>5&&Mathf.Abs(Hero().transform.position.y-deck.CurrentPosition.y-2.24f)<.95f,22,"Physical rising deck catches and raises the actual swimmer."))yield return w;
        Keys(Key.P);yield return .25;Keys();yield return .15;var held=deck.CurrentPosition;var passenger=Hero().transform.position;yield return .65;
        Check(Time.timeScale==0&&Vector2.Distance(deck.CurrentPosition,held)<.02f&&Vector3.Distance(Hero().transform.position,passenger)<.02f,"Actual pause freezes the low recovery deck and passenger.");
        Keys(Key.P);yield return .3;Keys();yield return .15;
        float start=Hero().transform.position.y;double end=EditorApplication.timeSinceStartup+20;
        while(deck.CurrentPosition.y<13.2f)
        {
            if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Low deck top timeout.");
            var p=Hero().transform.position;var d=deck.CurrentPosition;
            Check(Mathf.Abs(p.x-d.x)<1.2f&&Mathf.Abs(p.y-d.y-2.24f)<.95f,"Continuous low-deck passenger ride at "+d.y.ToString("F2"));yield return .25;
        }
        Check(Hero().transform.position.y>=15f&&Hero().transform.position.y>start+6f&&!Hero().isSwimming,"Actual low-deck ascent clears water and reaches dry rim.");
        foreach(var w in Move(west?-37.2f:-10.8f,15.74f,true))yield return w;
        Check(Hero().isGrounded&&!Hero().isSwimming,"Real exit from initially low or drained tank; no softlock.");
    }

    static IEnumerable<double> TransferAndReturn()
    {
        Devices();Isolate();Place(49.6f,28.74f);yield return .6;
        foreach(var w in Move(53.3f,28.74f,false))yield return w;foreach(var w in Press(false))yield return w;yield return 1.2;
        Check(SceneManager.GetActiveScene().name==Decant,"New branch refuses without actual prior basin refill flag.");
        Check(UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement.Q<Label>("DoorInstruction")?.text=="Locked: Settling basin refill required","Actual locked doorway shows readable requirement, not an internal item ID.");
        // Restore prerequisite already tested at the Decanting Gallery, not a new reward.
        PlayerData.TryGrantUniqueInventoryItem(Entry);yield return .2;foreach(var w in Press(false))yield return w;yield return 2.3;
        Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded&&Hero().transform.position.x<-77,"Actual unlocked Decanting entry is safe.");
        Check(All<EncounterActivationZone>().Length==11,"Eleven encounter bands retained.");
        // Offscreen prewarming intentionally activates nearby opponents; safety
        // means the real arriving player remains unharmed, not an empty room.
        Check(PlayerData.HP==PlayerData.MaxHP,"Actual entrance has lost no health.");
        var arrivalAnchor=Hero().transform.position;Keys();
        for(int i=0;i<14;i++){yield return .25;Check(PlayerData.HP==PlayerData.MaxHP&&Hero().isGrounded&&Vector3.Distance(Hero().transform.position,arrivalAnchor)<2.5f,"Enemy-on arrival remains unharmed and grounded.");}
        Check(All<EnemyBase>().Any(e=>!e.gameObject.activeInHierarchy),"Distant encounter population remains dormant.");
        Debug.Log("Equalization QA: active enemies after safe arrival="+All<EnemyBase>().Count(e=>e.gameObject.activeInHierarchy));
        var c=Chamber();yield return .2;VerifyVolumes(c);Check(c.WestSurface==14&&c.EastSurface==2&&!c.Transferred&&!PlayerData.HasInventoryItem(Permit),"Initial unequal state, neither switch nor return silently granted.");
        Isolate();
        // The valve is a separate localized fixture after actual entry.
        Place(-20.5f,17.74f);yield return .45;foreach(var w in Press(false))yield return w;
        Check(!c.Transferred&&!PlayerData.HasInventoryItem(Stable),"Actual valve refuses without Millhand.");
        PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);
        foreach(var w in Press(true))yield return w;Check(c.Transferred&&!c.AtEquilibrium,"Controller really starts transfer without prematurely granting the settled token.");
        yield return 1.1;float mid=c.TransferProgress;Check(mid>.05f&&mid<.9f&&!PlayerData.HasInventoryItem(Stable)&&c.WestSurface<14&&c.EastSurface>2,"Both physical tanks change in opposing directions at intermediate time.");VerifyVolumes(c);
        Keys(Key.P);yield return .35;Keys();yield return .15;float paused=c.TransferProgress;Check(Time.timeScale==0,"Actual pause during liquid transfer.");yield return 1.1;Check(Mathf.Abs(c.TransferProgress-paused)<.001f,"Actual transfer freezes while paused.");VerifyVolumes(c);
        Keys(Key.P);yield return .35;Keys();yield return .15;Check(Time.timeScale>0,"Resume transfer.");
        foreach(var w in Until(()=>c.AtEquilibrium&&PlayerData.HasInventoryItem(Stable),8,"Actual equalization settles before granting distinct stable token."))yield return w;
        VerifyVolumes(c);Check(c.WestSurface==2&&c.EastSurface==14&&!PlayerData.HasInventoryItem(Permit),"Final opposing heights with no automatic summit passage.");
        // Separate summit fixture verifies physical authorization and reciprocal world transition.
        Place(37.2f,32.74f);yield return .5;foreach(var w in Press(false))yield return w;
        Check(PlayerData.HasInventoryItem(Permit),"Actual summit latch authorizes passage only after settled water.");
        foreach(var w in Move(40,32.74f,false))yield return w;foreach(var w in Press(true))yield return w;yield return 2.35;
        Check(SceneManager.GetActiveScene().name==Rail&&Hero().isGrounded&&Hero().transform.position.x>21,"Actual return reaches separate Railhead alcove.");
        Isolate();foreach(var w in Move(26.6f,2.74f,false))yield return w;foreach(var w in Press(false))yield return w;yield return 2.35;
        Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded,"Actual reciprocal Railhead entrance.");
        c=Chamber();yield return .4;VerifyVolumes(c);Check(c.AtEquilibrium&&c.WestSurface==2&&c.EastSurface==14,"Scene reload reconstructs actual final water levels.");
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);
        Check(PlayerData.HasInventoryItem(Transfer)&&PlayerData.HasInventoryItem(Stable)&&PlayerData.HasInventoryItem(Permit),"Three separate earned tokens survive isolated JSON.");
        Isolate();Place(-79.2f,2.74f);yield return .5;foreach(var w in Move(-83.8f,2.74f,false))yield return w;foreach(var w in Press(false))yield return w;yield return 2.35;Check(SceneManager.GetActiveScene().name==Decant&&Hero().isGrounded,"Actual reciprocal Decanting landing in scoped extension.");
    }
    static IEnumerable<double> WetRoutes()
    {
        Devices();Isolate();yield return .65;Place(-79.2f,2.74f);yield return .5;
        foreach(var t in new[]{(-77.1f,2.74f,false),(-74.6f,4.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        var inspection=All<MovingPlatform2D>().Single(x=>x.name=="Equalization west inspection hoist");
        foreach(var w in Until(()=>Mathf.Abs(inspection.CurrentPosition.y-2.5f)<.35f,20,"Actual inspection hoist reaches lower approach."))yield return w;
        foreach(var w in Board(inspection))yield return w;float westBoard=Hero().transform.position.y;
        // Boarding can finish after the deck has already risen several units.
        // Measure actual continuous passenger alignment all the way to the rim,
        // rather than assuming a fixed amount of ascent remains after boarding.
        double rideDeadline=EditorApplication.timeSinceStartup+20;
        while(inspection.CurrentPosition.y<13.2f)
        {
            if(EditorApplication.timeSinceStartup>rideDeadline)throw new InvalidOperationException("Inspection hoist did not reach the rim.");
            var at=Hero().transform.position;var deck=inspection.CurrentPosition;
            Check(Mathf.Abs(at.x-deck.x)<1.2f&&Mathf.Abs(at.y-deck.y-2.24f)<.95f,"Continuous passenger alignment on inspection hoist at "+deck.y.ToString("F2"));
            yield return .25;
        }
        var rim=Hero().transform.position;var top=inspection.CurrentPosition;
        Check(rim.y>=15f&&rim.y-westBoard>5f&&Mathf.Abs(rim.x-top.x)<1.2f&&Mathf.Abs(rim.y-top.y-2.24f)<.95f,"Actual uninterrupted inspection hoist delivers player to rim: boarded "+westBoard.ToString("F2")+", arrived "+rim.y.ToString("F2")+", deck "+top.y.ToString("F2"));
        foreach(var w in Move(-69.6f,15.74f,true))yield return w;
        // Genuine descent into the central open lane. No fixture jump across the room.
        Keys(Key.D);yield return .85;Keys(Key.D,Key.S);yield return .55;Keys();yield return .3;
        Check(Hero().isSwimming,"Actual west-bank jump enters initially deep west pool.");
        foreach(var t in new[]{new Vector2(-55.3f,13.3f),new Vector2(-53.5f,3f),new Vector2(-52,-2.25f),new Vector2(-52,3f),new Vector2(-52,13.3f),new Vector2(-40.8f,13.3f)})foreach(var w in Swim(t))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("equalization-west-low"),"Actual initial deep swim earns west cache.");
        // Continuous route, not a fixture teleport: emerge from west reservoir,
        // climb the dry manifold, operate the actual valve and enter the east.
        foreach(var w in SurfaceJump(-38.65f,14f,-37.1f,15.74f))yield return w;
        foreach(var t in new[]{(-32.4f,17.74f,true),(-28.8f,17.74f,false),(-23.1f,17.74f,true),(-20.5f,17.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(!Chamber().Transferred,"Actual connected west route reaches the valve before transfer.");
        PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName); // Previously earned prerequisite, not this room's reward.
        foreach(var w in Press(true))yield return w;
        Check(Chamber().Transferred,"Actual interaction starts transfer during continuous route.");
        foreach(var w in Until(()=>Chamber().AtEquilibrium,8,"Opposing real levels reach final state."))yield return w;
        yield return .5;VerifyVolumes(Chamber());
        foreach(var t in new[]{(-17.2f,17.74f,false),(-11.5f,15.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Keys(Key.D);yield return 1.0;Keys();yield return .25;
        Check(Hero().isSwimming,"Actual connected route enters newly filled east volume.");
        foreach(var t in new[]{new Vector2(6,13.3f),new Vector2(6,-2.25f),new Vector2(6,4),new Vector2(6,9),new Vector2(6,13.3f),new Vector2(16,13.55f)})foreach(var w in Swim(t))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("equalization-east-low"),"Actual east swim earns submerged cache.");
        foreach(var w in SurfaceJump(19.35f,14f,22.1f,15.74f))yield return w;
        Check(!Hero().isSwimming&&Hero().isGrounded&&Hero().transform.position.x>20,"Actual newly filled tank exits onto east receiving shelf.");
        // Low west remains a real shallow pool, not a deleted water object.
        Place(-52,-1.8f);yield return .35;Check(Hero().isSwimming,"West low water still swimmable after transfer.");
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(PlayerData.HasCollectedCoinPickup("equalization-east-low")&&PlayerData.HasCollectedCoinPickup("equalization-west-low"),"Both independently earned caches persist.");
    }
    static IEnumerable<double> RecoveryAndCombat()
    {
        Devices();var guard=All<EnemyBase>().Single(x=>x.name=="West bank sentry");
        foreach(var z in All<EncounterActivationZone>())if(!z.name.Contains("West bank sentry"))z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())if(e!=guard)e.gameObject.SetActive(false);
        BestiaryProgress.Reset();yield return .85;Check(guard.gameObject.activeInHierarchy&&guard.hp>0&&PlayerData.HP==PlayerData.MaxHP&&Hero().isGrounded,"West sentry prewarms before physical approach without damaging the arrival.");
        Place(-77.8f,4.74f);yield return .45;Check(guard.gameObject.activeInHierarchy,"Local sentry activates after actual encounter proximity.");
        Place(guard.transform.position.x-3.5f,guard.transform.position.y);Keys(Key.D);yield return .08;Keys();foreach(var w in Attack())yield return w;
        Check((guard==null||guard.hp<=0)&&BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==1,"Actual sword kill updates exact Bestiary count.");
        Isolate();Place(22.4f,4.74f);yield return .5;
        var mover=All<MovingPlatform2D>().Single(x=>x.name=="Equalization east recovery cage");
        foreach(var w in Until(()=>Mathf.Abs(mover.CurrentPosition.y-2.5f)<.35f,28,"Actual independent cage reaches lower landing."))yield return w;
        foreach(var w in Board(mover))yield return w;float starting=Hero().transform.position.y;
        // The deck reverses instantly at 22.5; a .3s sample can miss the
        // entire >22.1 interval even when the passenger rides it correctly.
        // Observe at physics-scale cadence and retain the original physical
        // alignment, ascent height and actual upper landing assertions.
        double cageDeadline=EditorApplication.timeSinceStartup+30;
        double nextRideLog=0;
        while(mover.CurrentPosition.y<22.1f)
        {
            if(EditorApplication.timeSinceStartup>cageDeadline)throw new InvalidOperationException("East cage did not reach upper gantry.");
            var p=Hero().transform.position;var d=mover.CurrentPosition;
            if(Mathf.Abs(p.x-d.x)>=1.2f||Mathf.Abs(p.y-d.y-2.24f)>=.95f)throw new InvalidOperationException("Lost continuous east cage passenger alignment: "+p+" deck "+d);
            if(EditorApplication.timeSinceStartup>=nextRideLog){Debug.Log("Equalization QA: Continuous passenger alignment on east cage at "+d.y.ToString("F3"));nextRideLog=EditorApplication.timeSinceStartup+.3;}
            yield return .035;
        }
        var cageTop=Hero().transform.position;var deckTop=mover.CurrentPosition;
        Check(cageTop.y>=24f&&cageTop.y-starting>13f&&Mathf.Abs(cageTop.x-deckTop.x)<1.2f&&Mathf.Abs(cageTop.y-deckTop.y-2.24f)<.95f,"Actual independent passenger ride recovers substantial height.");
        foreach(var t in new[]{(30.1f,26.74f,true),(34.2f,26.74f,false),(37.3f,28.74f,true),(36.3f,28.74f,false),(31.7f,30.74f,true),(34.2f,30.74f,false),(37.2f,32.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        foreach(var w in Press(false))yield return w;Check(!PlayerData.HasInventoryItem(Permit),"Actual summit cannot release return before transfer even when reached by alternative cage.");
    }
    static IEnumerable<double> Swim(Vector2 target)
    {
        double end=EditorApplication.timeSinceStartup+16;
        while(true){var h=Hero();Vector2 p=h.transform.position,d=target-p;if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual swim failed toward "+target+" from "+p);if(Mathf.Abs(d.x)<.5f&&Mathf.Abs(d.y)<.5f){Keys();Check(h.isSwimming,"Actual swim reaches "+p+" near "+target);yield break;}var keys=new List<Key>();if(Mathf.Abs(d.x)>.25f)keys.Add(d.x>0?Key.D:Key.A);if(Mathf.Abs(d.y)>.25f)keys.Add(d.y>0?Key.W:Key.S);Keys(keys.ToArray());yield return .035;}
    }
    static IEnumerable<double> SurfaceJump(float edgeX,float surface,float landingX,float landingY)
    {
        // Swimming jumps may reenter the physical trigger after their short
        // grace period. First swim to the surface using the actual body bounds.
        // This is normal player input, not a transform, velocity or state edit.
        double end=EditorApplication.timeSinceStartup+12;
        while(Mathf.Abs(Hero().transform.position.x-edgeX)>.14f)
        {
            if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Swim approach timeout at "+Hero().transform.position);
            Keys(Hero().transform.position.x<edgeX?Key.D:Key.A);yield return .035;
        }
        Keys();yield return .15;
        var body=Hero().GetComponent<Collider2D>();if(body==null||body.isTrigger)body=Hero().GetComponents<Collider2D>().First(c=>!c.isTrigger);
        while(body.bounds.min.y<surface-.25f)
        {
            if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Reached wall but could not swim to surface, body bottom "+body.bounds.min.y+" at "+Hero().transform.position);
            Keys(Key.W);yield return .035;
        }
        Check(Hero().isSwimming&&body.bounds.min.y>=surface-.35f,"Actual swimming body approaches waterline, feet "+body.bounds.min.y.ToString("F2")+" / surface "+surface);
        Keys(Key.Space,Key.D);yield return .13;foreach(var w in Move(landingX,landingY,true))yield return w;
        Check(!Hero().isSwimming&&Hero().isGrounded,"Actual jump clears water and lands on dry bank.");
    }
    static IEnumerable<double> Move(float x,float y,bool jump)
    {
        double end=EditorApplication.timeSinceStartup+17;var start=Hero().transform.position;bool started=false;
        while(Mathf.Abs(Hero().transform.position.x-x)>.25f||(jump&&!started)){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual movement timeout "+x+","+y);if(Mathf.Abs(Hero().transform.position.x-x)<.25f){Keys(Key.Space);started=true;yield return .18;break;}var dir=Hero().transform.position.x<x?Key.D:Key.A;Keys(jump?new[]{dir,Key.Space}:new[]{dir});started=true;yield return .035;}
        Keys();yield return Mathf.Abs(y-start.y)>8?2.7:1.1;var p=Hero().transform.position;Check(Mathf.Abs(p.x-x)<1&&Mathf.Abs(p.y-y)<.9f&&Hero().isGrounded,"Actual landing "+p+" expected "+x+","+y);
    }
    static IEnumerable<double> Board(MovingPlatform2D mover){double end=EditorApplication.timeSinceStartup+8;while(Mathf.Abs(Hero().transform.position.x-mover.CurrentPosition.x)>.25f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Board timeout");Keys(Hero().transform.position.x<mover.CurrentPosition.x?Key.D:Key.A,Key.Space);yield return .035;}Keys();yield return 1;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-mover.CurrentPosition.y-2.24f)<.95f,"Actual jump boards recovery cage.");}
    static IEnumerable<double> Press(bool controller){if(controller){InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.North));yield return .25;InputSystem.QueueStateEvent(pad,new GamepadState());yield return .22;}else{Keys(Key.E);yield return .25;Keys();yield return .22;}}
    static IEnumerable<double> Attack(){var a=InputSystem.actions.FindAction("Attack");a.Disable();a.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();yield return .24;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .65;}
    static IEnumerable<double> Until(Func<bool> condition,double timeout,string label){double end=EditorApplication.timeSinceStartup+timeout;while(!condition()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(label+" timeout");yield return .035;}Check(true,label);}
    static void Isolate(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    static void Place(float x,float y){var h=Hero();var r=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);r.position=h.transform.position;r.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool v,string msg){if(!v)throw new InvalidOperationException(msg);Debug.Log("Equalization QA: "+msg);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif
