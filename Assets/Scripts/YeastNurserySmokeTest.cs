#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class YeastNurserySmokeTest
{
    const string Room="YeastCultureNursery",Proof="YeastProofingGalleries",Chimney="YeastFermentationChimneys";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double deadline,next;static string test;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static CultureSpringBud Bud(string id)=>All<CultureSpringBud>().Single(b=>b.stableId==id);
    [MenuItem("Tools/Adventure QA/Smoke Test Nursery Root Chain")]
    static void Main()=>Begin(Proof,"ROOT CHAIN",Chain());
    [MenuItem("Tools/Adventure QA/Smoke Test Nursery Alternative Routes")]
    static void Alt()=>Begin(Room,"ALTERNATIVE ROUTES",Branches());
    static void Begin(string scene,string label,IEnumerable<double> seq){if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=scene){Debug.LogWarning("Start "+scene+" directly in Play Mode without an active slot.");return;}test=label;run=seq.GetEnumerator();next=EditorApplication.timeSinceStartup+.7;deadline=next+420;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    static void Tick(){if(EditorApplication.timeSinceStartup<next)return;try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolation or timeout");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("NURSERY "+test+" SMOKE TEST PASSED");}catch(Exception e){Debug.LogError("NURSERY "+test+" SMOKE TEST FAILED: "+e+" hero="+Hero()?.transform.position);}Stop();EditorApplication.ExitPlaymode();}
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("Nursery QA keyboard");pad=InputSystem.AddDevice<Gamepad>("Nursery QA controller");}
    static IEnumerable<double> Chain()
    {
        Devices();Isolate();Place(-40.2f,7.74f);yield return .4;foreach(var w in Press())yield return w;yield return 2.1;Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded&&All<EncounterActivationZone>().Length==12&&All<CultureSpringBud>().Length==6,"Actual Proofing doorway reaches Nursery; 12 encounters and six genuine pressure props");Isolate();BestiaryProgress.Reset();
        Check(RoomMapAtlas.Get(Room).landmarks.Count(m=>m.kind=="spring")==6&&RoomMapAtlas.Get(Chimney).landmarks.Count(m=>m.kind=="air")==2,"Original atlas records all six springs and both warm-air shafts");
        Place(45f,29.74f);yield return .4;foreach(var w in Press())yield return w;Check(!PlayerData.HasInventoryItem(CultureNurseryProgress.PassageItem),"Actual latch denies before any marked spring strike");Place(49.5f,29.74f);yield return .4;foreach(var w in Press())yield return w;Check(SceneManager.GetActiveScene().name==Room,"Actual far gate cannot be used before latch");
        // Scoped failure fixture: gravity brings a missed jump to real lower floor.
        int hp=PlayerData.HP,energy=PlayerData.Energy;Place(-35f,18f);yield return 2.0;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y+1.26f)<.9f&&PlayerData.HP==hp&&CultureNurseryProgress.MarkedCount==0,"A missed leap falls to actual recoverable basin without damage or invented progress");
        Place(-44.9f,10.1f);Keys(Key.D);yield return .08;Keys();foreach(var w in Sword(Vector2.zero))yield return w;Check(Bud("nursery-one").ActualHits==0&&CultureNurseryProgress.MarkedCount==0&&PlayerData.Energy==energy,"Actual horizontal sword cannot charge a pogo flag or farm energy");
        Place(-79.4f,2.74f);yield return .5;foreach(var t in new[]{(-73.3f,4.74f,true),(-70.4f,4.74f,false),(-65.3f,6.74f,true),(-62.4f,6.74f,false),(-57.2f,8.74f,true),(-54.4f,8.74f,false),(-49.3f,10.74f,true),(-47.4f,10.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        foreach(var w in Pogo(Bud("nursery-one"),true,false,-37.5f))yield return w;Check(CultureNurseryProgress.MarkedCount==1,"Genuine Q strike earns marked bud I only");foreach(var w in Pogo(Bud("nursery-two"),false,false,-32.5f))yield return w;Check(CultureNurseryProgress.MarkedCount==2,"Second genuine pogo earns bud II");foreach(var w in Pogo(Bud("nursery-three"),false,false,-27.5f))yield return w;Check(CultureNurseryProgress.MarkedCount==3,"Third genuine pogo earns bud III");foreach(var w in Pogo(Bud("nursery-crossing"),false,false,-21.2f))yield return w;foreach(var w in Move(-21.2f,15.74f,false))yield return w;Check(PlayerData.HasCollectedCoinPickup("yeast-nursery-root-cache")&&Bud("nursery-one").Charged&&PlayerData.Energy==energy&&BestiaryProgress.DiscoveredCount==0,"Full genuine four-bud chain, actual landing and reserve, reset and no false combat rewards");
        foreach(var t in new[]{(-16.4f,15.74f,false),(-10f,17.74f,true),(-7.4f,17.74f,false),(-1f,19.74f,true),(2.2f,19.74f,false),(8.1f,21.74f,true),(11.2f,21.74f,false),(17.1f,23.74f,true),(20.2f,23.74f,false),(26.1f,25.74f,true),(29.2f,25.74f,false),(35.1f,27.74f,true),(38.2f,27.74f,false),(45f,29.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);foreach(var w in Press())yield return w;Check(!PlayerData.HasInventoryItem(CultureNurseryProgress.PassageItem),"Three real spring strikes and Millhand still require established Spore ventilation");PlayerData.TryGrantUniqueInventoryItem(YeastSporeHollowsProgress.VentPermit);foreach(var w in Press())yield return w;Check(PlayerData.HasInventoryItem(CultureNurseryProgress.PassageItem),"Actual root latch grants distinct return after all conditions");foreach(var w in Move(49.5f,29.74f,false))yield return w;Check(PlayerData.HasCollectedCoinPickup("yeast-nursery-hatch-cache"),"Actual root hatch reserve collected");foreach(var w in Press())yield return w;yield return 2.1;Check(SceneManager.GetActiveScene().name==Chimney&&Hero().isGrounded&&Hero().transform.position.y>24,"Actual earned shortcut reaches Chimneys east shelf");Isolate();Place(29.5f,24.74f);yield return .35;foreach(var w in Press())yield return w;yield return 2.1;Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded&&Hero().transform.position.y>29,"Actual reciprocal root hatch reaches high Nursery arrival");
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(CultureNurseryProgress.MarkedCount==3&&PlayerData.HasInventoryItem(CultureNurseryProgress.PassageItem)&&PlayerData.HasCollectedCoinPickup("yeast-nursery-hatch-cache"),"Three real marked flags and passage survive JSON and revisit");Isolate();Place(-83.8f,2.74f);yield return .45;foreach(var w in Press())yield return w;yield return 2.1;Check(SceneManager.GetActiveScene().name==Proof&&Hero().isGrounded,"Actual original reciprocal entrance returns to Proofing shelf");
    }
    static IEnumerable<double> Branches()
    {
        Devices();Isolate();int hp=PlayerData.HP;Place(-35f,18f);yield return 2.0;Check(Hero().isGrounded&&PlayerData.HP==hp&&PlayerData.HasCollectedCoinPickup("yeast-nursery-basin-cache"),"Genuine missed leap lands in recoverable basin and earns reserve");
        foreach(var t in new[]{(-30.4f,-1.26f,false),(-27.4f,.74f,true),(-25f,.74f,false),(-21.5f,2.74f,true),(-18.5f,4.74f,true),(-16.4f,4.74f,false),(-10.5f,6.74f,true),(-8.4f,6.74f,false),(-2.2f,8.74f,true),(.8f,8.74f,false),(7.1f,10.74f,true),(10.1f,10.74f,false),(16.1f,12.74f,true),(19.1f,12.74f,false),(25.1f,14.74f,true),(28.1f,14.74f,false),(34.1f,16.74f,true),(37.1f,16.74f,false),(43f,18.74f,true),(45.2f,18.74f,false),(49.1f,20.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;Check(PlayerData.HasCollectedCoinPickup("yeast-nursery-low-cache"),"Actual complete lower root circuit earns far reserve");
        // Independent canopy start: verify the timed buds really disable their colliders and then recharge.
        Place(-3.4f,19.74f);yield return .5;var first=Bud("nursery-canopy-one");foreach(var w in Until(()=>!first.Charged,6,"Timed bud visibly loses charge"))yield return w;Check(!first.GetComponent<BoxCollider2D>().enabled,"Closed timed bud has no actual pogo collider");foreach(var w in Until(()=>first.Charged&&first.UntilTimedClose>1.9f,7,"Timed bud recharges for fair leap"))yield return w;foreach(var w in Pogo(first,true,true))yield return w;foreach(var w in Move(-14.1f,23.74f,false))yield return w;Check(first.ActualHits==1,"Actual controller down-sword springs from timed prop onto canopy rest");foreach(var w in Move(-16.4f,23.74f,false))yield return w;var second=Bud("nursery-canopy-two");foreach(var w in Until(()=>second.Charged&&second.UntilTimedClose>1.9f,7,"Second timed bud read from safe shelf"))yield return w;foreach(var w in Pogo(second,true,false))yield return w;foreach(var w in Move(-23.6f,26.74f,false))yield return w;
        foreach(var t in new[]{(-25.5f,26.74f,false),(-30.2f,28.74f,true),(-32.5f,28.74f,false),(-38.1f,30.74f,true),(-40.5f,30.74f,false),(-46.1f,32.74f,true),(-48.5f,32.74f,false),(-54.1f,34.74f,true),(-56.5f,34.74f,false),(-62.1f,36.74f,true),(-64.5f,36.74f,false),(-70.1f,38.74f,true),(-72.5f,38.74f,false),(-79.8f,36.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;Check(PlayerData.HasCollectedCoinPickup("yeast-nursery-canopy-cache")&&PlayerData.HasCollectedCoinPickup("yeast-nursery-low-cache")&&PlayerData.HasCollectedCoinPickup("yeast-nursery-basin-cache"),"Both timed springs, continuous high canopy circuit, three alternative reserves");
    }
    static IEnumerable<double> Pogo(CultureSpringBud bud,bool jump,bool controller,float? nextX=null)
    {
        int count=bud.ActualHits,energy=PlayerData.Energy,hp=PlayerData.HP;float target=bud.transform.position.x;double end=EditorApplication.timeSinceStartup+6;
        while(true)
        {
            if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Did not reach physical downward strike range: "+bud.name+" delta="+(Hero().transform.position-bud.transform.position));
            Vector2 p=Hero().transform.position;float dx=target-p.x,dy=p.y-bud.transform.position.y,vy=Hero().GetComponent<Rigidbody2D>().linearVelocity.y;
            if(Mathf.Abs(dx)<1.0f&&dy>1.7f&&dy<3.8f&&vy<=.5f&&bud.Charged)break;
            if(Mathf.Abs(dx)>.22f){var dir=dx>0?Key.D:Key.A;Keys(jump?new[]{dir,Key.Space}:new[]{dir});}else Keys();yield return .025;
        }
        if(controller){Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();InputSystem.QueueStateEvent(pad,new GamepadState{leftStick=Vector2.down});InputSystem.Update();yield return .035;InputSystem.QueueStateEvent(pad,new GamepadState{leftStick=Vector2.down}.WithButton(GamepadButton.West));InputSystem.Update();}
        else {Keys(Key.Q);InputSystem.Update();}
        // The initial upward velocity decays by about 29 units/s each second.
        // Observe the exact physical hit at sub-physics cadence instead of assuming its peak survives a .15s batch wait.
        float peak=0;double release=EditorApplication.timeSinceStartup+.15;var strikeAt=Hero().transform.position;
                do
        {
            if(bud.ActualHits==count+1){peak=Mathf.Max(peak,Hero().GetComponent<Rigidbody2D>().linearVelocity.y);if(nextX.HasValue)break;}
            yield return .012;
        }while(EditorApplication.timeSinceStartup<release);
        if(controller){InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();}else if(nextX.HasValue)Keys(nextX.Value>Hero().transform.position.x?Key.D:Key.A);else Keys();
        Check(bud.ActualHits==count+1&&!bud.Charged&&!bud.GetComponent<BoxCollider2D>().enabled&&peak>4&&PlayerData.Energy==energy&&PlayerData.HP==hp,"Actual directional spring bounce without damage or energy: "+bud.name+" hits="+bud.ActualHits+" charged="+bud.Charged+" peakVy="+peak+" energy="+PlayerData.Energy+" strikeAt="+strikeAt+" observed="+Hero().transform.position);
    }
    static IEnumerable<double> Move(float x,float y,bool jump){float start=Hero().transform.position.y;double end=EditorApplication.timeSinceStartup+12;bool started=false;while(Mathf.Abs(Hero().transform.position.x-x)>.28f||jump&&!started){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual movement timed out "+x);var dir=Hero().transform.position.x<x?Key.D:Key.A;Keys(jump?new[]{dir,Key.Space}:new[]{dir});started=true;yield return .035;}Keys();yield return Mathf.Abs(y-start)>9?2.7:1.15;var p=Hero().transform.position;Check(Hero().isGrounded&&Mathf.Abs(p.x-x)<1&&Mathf.Abs(p.y-y)<.9f,"Actual landed "+p+" expected "+x+","+y);}
    static IEnumerable<double> Press(){Keys(Key.E);yield return .22;Keys();yield return .18;}
    static IEnumerable<double> Sword(Vector2 direction){var a=InputSystem.actions.FindAction("Attack");a.Disable();a.Enable();InputSystem.QueueStateEvent(pad,new GamepadState{leftStick=direction}.WithButton(GamepadButton.West));InputSystem.Update();yield return .24;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .65;}
    static IEnumerable<double> Until(Func<bool> condition,double timeout,string title){double end=EditorApplication.timeSinceStartup+timeout;while(!condition()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(title+" timed out");yield return .04;}Check(true,title);}
    static void Isolate(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    static void Place(float x,float y){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool ok,string title){if(!ok)throw new InvalidOperationException(title);Debug.Log("Nursery QA: "+title);}
    static void OnPlay(PlayModeStateChange c){if(c==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif
