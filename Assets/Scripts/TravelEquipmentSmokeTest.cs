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

public static class TravelEquipmentSmokeTest
{
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;static int checks;
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static TravelEquipmentPost Post()=>UnityEngine.Object.FindAnyObjectByType<TravelEquipmentPost>();
    static VisualElement Ui()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
    [MenuItem("Tools/Travel/Smoke Test Optional Equipment")]
    static void Begin()
    {
        if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!="Castle12"){Debug.LogWarning("Start Neutral Station directly in Play Mode without an active save.");return;}
        run=Trial().GetEnumerator();checks=0;next=EditorApplication.timeSinceStartup+.75;deadline=next+220;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick(){if(EditorApplication.timeSinceStartup<next)return;try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolation or timeout");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("OPTIONAL EQUIPMENT SMOKE TEST PASSED: "+checks+" checks");}catch(Exception ex){Debug.LogError("OPTIONAL EQUIPMENT SMOKE TEST FAILED: "+ex+" at "+SceneManager.GetActiveScene().name+" hero="+Hero()?.transform.position);}Stop();EditorApplication.ExitPlaymode();}
    static IEnumerable<double> Trial()
    {
        kb=InputSystem.AddDevice<Keyboard>("EquipmentQAKeyboard");pad=InputSystem.AddDevice<Gamepad>("EquipmentQAPad");
        Check(PlayerData.Coins==0&&!TravelEquipment.Owned(TravelEquipment.Ledger)&&TravelEquipment.SpellCost(5)==5,"Fresh save has no optional equipment or discounts");
        Check(!PlayerData.TryPurchaseTravelEquipment(PlayerData.DashPickupItemName),"Non-catalogue progression item cannot be purchased");
        var spire=RoomMapAtlas.Get("DropfieldTetherSpire");Check(spire?.caches?.Count==3,"Actual atlas captures three authored spire caches");
        RoomMapProgress.Observe(spire.scene,new Vector2(-19.4f,2.74f));Check(spire.VisibleUnclaimedCaches==0,"Unowned ledger hides surveyed cache marks");RoomMapProgress.Reset();
        Check(Post()!=null&&Post().itemId==TravelEquipment.Ledger,"Actual Neutral Station survey merchant exists");Place(-55.7f,2.74f);yield return .5;foreach(var w in Move(Post().Offer.X))yield return w;
        var post=Post();foreach(var w in Press(Key.E))yield return w;Check(!post.Previewing&&!post.Purchased&&PlayerData.Coins==0&&post.statusLabel.text.Contains("Need 45"),"Actual unaffordable interaction cannot reserve or charge");
        PlayerData.AddCoins(200);foreach(var w in Press(Key.E))yield return w;Check(post.Previewing&&PlayerData.Coins==200&&!post.Purchased&&post.statusLabel.text.Contains("confirm"),"First real E previews the exact price without charging");
        foreach(var w in Move(post.Offer.X-3.5f))yield return w;Check(!post.Previewing,"Actual walking away cancels preview");foreach(var w in Press(Key.E))yield return w;Check(!post.Purchased&&PlayerData.Coins==200,"Distant interaction cannot charge");
        foreach(var w in Move(post.Offer.X))yield return w;foreach(var w in Press(Key.E))yield return w;foreach(var w in Press(Key.P))yield return w;Check(!post.Previewing&&Time.timeScale==0,"Opening pause cancels preview");foreach(var w in Press(Key.P))yield return w;Check(Time.timeScale>0,"Actual pause closes before purchase");
        foreach(var w in Press(Key.E))yield return w;Check(post.Previewing,"Renewed preview after pause");foreach(var w in Pad(GamepadButton.North))yield return w;Check(post.Purchased&&PlayerData.Coins==155&&!post.stock.enabled&&post.statusLabel.text.Contains("ISSUED"),"Real controller confirmation buys ledger once for 45 coins and removes stock");foreach(var w in Press(Key.E))yield return w;Check(PlayerData.Coins==155,"Purchased goods cannot charge again");
        foreach(var w in Press(Key.P))yield return w;Check(Ui().Q<Label>("PauseEquipmentManifest")?.text.Contains("Survey Ledger")==true&&Time.timeScale==0,"Pause shows owned equipment and coin balance");foreach(var w in Press(Key.P))yield return w;
        SceneManager.LoadScene("DropfieldTetherSpire");yield return 2.1;foreach(var z in UnityEngine.Object.FindObjectsByType<EncounterActivationZone>(FindObjectsInactive.Include,FindObjectsSortMode.None))z.gameObject.SetActive(false);foreach(var e in UnityEngine.Object.FindObjectsByType<EnemyBase>(FindObjectsInactive.Include,FindObjectsSortMode.None))e.gameObject.SetActive(false);
        Place(-19.4f,2.74f);yield return .7;Check(spire.VisibleUnclaimedCaches==1,"Only one unclaimed cache in actually explored cell is visible");foreach(var w in Chart())yield return w;Check(Ui().Q<Label>("SurveyCacheCount")?.text.Contains("1 unclaimed")==true&&Time.timeScale==0,"Real local chart displays surveyed cache count");foreach(var w in Press(Key.M))yield return w;
        foreach(var w in Move(-17f))yield return w;Check(PlayerData.HasCollectedCoinPickup("tether-floor-cache")&&spire.VisibleUnclaimedCaches==0&&PlayerData.Coins==179,"Actual physical cache removes chart marker and gives exact currency");foreach(var w in Chart())yield return w;Check(Ui().Q<Label>("SurveyCacheCount")?.text.Contains("0 unclaimed")==true,"Live local chart removes collected cache without revealing others");foreach(var w in Press(Key.M))yield return w;
        SceneManager.LoadScene("SyrupworksServiceTunnel");yield return 2.1;post=Post();Check(post?.itemId==TravelEquipment.Coil,"Actual Service Tunnel merchant exists");Place(-44.5f,2.74f);yield return .5;foreach(var w in Move(post.Offer.X))yield return w;foreach(var w in Press(Key.E))yield return w;foreach(var w in Press(Key.E))yield return w;Check(post.Purchased&&PlayerData.Coins==114&&!post.stock.enabled,"Real Reserve Coil purchase costs exactly 65 coins");
        PlayerData.RemoveEnergy(PlayerData.MaxEnergy);Place(-70.2f,2.74f);yield return .5;Check(PlayerData.Energy==0,"No energy before actually visiting rest beacon");foreach(var w in Move(-74f))yield return w;Check(PlayerData.Energy==5,"Actual rest interaction restores reserve to five energy");PlayerData.AddEnergy(4);foreach(var w in Move(-70.2f))yield return w;foreach(var w in Move(-74f))yield return w;Check(PlayerData.Energy==9,"Rest never lowers a higher reserve");
        SceneManager.LoadScene("YeastRestOven");yield return 2.1;post=Post();Check(post?.itemId==TravelEquipment.Wrap,"Actual Rest Oven merchant exists");Place(-55f,2.74f);yield return .5;foreach(var w in Move(post.Offer.X))yield return w;
        PlayerData.RemoveEnergy(PlayerData.MaxEnergy);PlayerData.AddEnergy(4);PlayerData.RemoveHP(1);yield return .5;int hp=PlayerData.HP;foreach(var w in Pad(GamepadButton.LeftShoulder))yield return w;yield return 1;Check(PlayerData.Energy==4&&PlayerData.HP==hp&&hp<PlayerData.MaxHP,"Actual healing spell is denied with only four energy before Focus Wrap");
        foreach(var w in Press(Key.E))yield return w;int coins=PlayerData.Coins;foreach(var w in Pad(GamepadButton.North))yield return w;Check(post.Purchased&&PlayerData.Coins==coins-90&&TravelEquipment.SpellCost(5)==4,"Real Focus Wrap purchase costs exactly 90 and reduces spell cost");foreach(var w in Pad(GamepadButton.LeftShoulder))yield return w;yield return 1.2;Check(PlayerData.HP==PlayerData.MaxHP&&PlayerData.Energy==0,"Actual healing spell now succeeds and spends exactly four energy");
        foreach(var w in Press(Key.P))yield return w;Check(TravelEquipment.Offers.All(o=>Ui().Q<Label>("PauseEquipmentManifest")?.text.Contains(o.Name)==true),"Pause manifest shows all three actual purchases");foreach(var w in Press(Key.P))yield return w;
        var payload=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));int balance=PlayerData.Coins;PlayerData.ApplySaveData(payload);Check(TravelEquipment.Offers.All(o=>TravelEquipment.Owned(o.Id))&&PlayerData.Coins==balance&&PlayerData.HasCollectedCoinPickup("tether-floor-cache")&&TravelEquipment.SpellCost(5)==4,"Three purchases, coin balance and collected cache persist through actual save serialization");
        SceneManager.LoadScene("Castle12");yield return 2.1;Check(Post().Purchased&&!Post().stock.enabled,"Ledger stays issued on actual revisit");
    }
    static IEnumerable<double> Chart(){foreach(var w in Press(Key.M))yield return w;foreach(var w in Press(Key.I))yield return w;}
    static IEnumerable<double> Move(float x){double end=EditorApplication.timeSinceStartup+14;while(Mathf.Abs(Hero().transform.position.x-x)>.24f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual movement timeout "+x);Keys(Hero().transform.position.x<x?Key.D:Key.A);yield return .035;}Keys();yield return .55;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x-x)<.8f,"Actual walking reached "+x);}
    static IEnumerable<double> Press(Key key){Keys(key);yield return .22;Keys();yield return .22;}
    static IEnumerable<double> Pad(GamepadButton button){InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(button));yield return .25;InputSystem.QueueStateEvent(pad,new GamepadState());yield return .25;}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Place(float x,float y){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Check(bool yes,string s){if(!yes)throw new InvalidOperationException(s);checks++;Debug.Log("Equipment QA: "+s);}
    static void OnPlay(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif
