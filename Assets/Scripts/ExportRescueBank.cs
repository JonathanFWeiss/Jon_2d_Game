using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

/// <summary>Non-combat rescue set-piece. A warned falling lane must meet the actual moving sack.
/// A miss is recycled into the same queue entry, never counted as a casualty. Only full banks persist.</summary>
public sealed class ExportRescueBank : MonoBehaviour
{
    public const string DiversionItem="ExportDiversion",BankOneItem="ExportBankOneSecured",BankTwoItem="ExportBankTwoSecured",BankThreeItem="ExportBankThreeSecured";
    public enum Phase { Idle, Warning, Falling, Caught, Recycle, Complete, WaitingKit }
    public string bankItem=BankOneItem,prerequisiteItem=DiversionItem,abilityItem=MillhandPullSwitch.AbilityItemName,bankName="BANK I — CATCH WORKS";
    public string extraRequiredItem,lockedInstruction="Millhand and yard diversion required.";
    public Transform[] stations,dropOrigins;
    public SpriteRenderer[] laneLights,stationLights;
    public TextMeshPro[] laneLabels;
    public SpriteRenderer sack,falling;
    public Sprite[] soldierSprites;
    public Sprite finalKitSprite,finalBrindleSprite;
    public Transform completionAnchor;
    public TextMeshPro worldStatus;
    public int[] laneSequence={1,0,2,1,2,0,1,0,2,1,2,0,1,1};
    [Min(.5f)]public float stationRadius=1.65f,warningSeconds=2.6f,fallSeconds=1.7f,catchTolerance=1.35f,sackSpeed=12f;
    public float sackY=14.9f,catchY=15.6f,netY=11.5f;
    private JonCharacterController hero;
    private UIDocument document;
    private Label hud;
    private float remaining,refreshAt;
    private int selectedLane=1,misses,caught;
    private bool initialized;
    private SpriteRenderer finalCompanion,kitStandingMark;
    public Phase State{get;private set;}
    public int CaughtInBank=>IsSecured?laneSequence.Length:caught;
    public int Misses=>misses;
    public int TargetLane=>caught<laneSequence.Length?laneSequence[caught]:-1;
    public int SelectedLane=>selectedLane;
    public float Remaining=>remaining;
    public bool IsSecured=>PlayerData.HasInventoryItem(bankItem);
    private bool IsFinalKit=>bankItem==BankThreeItem&&caught==laneSequence.Length-1;
    public bool FinalKitNinth=>IsFinalKit&&PlayerData.HasTriggeredDiscoverableVisibility(KitCharacterArc.NinthFlag);
    public bool FinalKitWaited=>IsFinalKit&&PlayerData.HasTriggeredDiscoverableVisibility(KitCharacterArc.WaitedFlag);
    public bool FinalKitCompanionVisible=>finalCompanion!=null&&finalCompanion.enabled;
    public bool FinalKitStandingMarkVisible=>kitStandingMark!=null&&kitStandingMark.enabled;
    public bool HasPrerequisites=>PlayerData.HasInventoryItem(prerequisiteItem)&&PlayerData.HasInventoryItem(abilityItem)&&(string.IsNullOrWhiteSpace(extraRequiredItem)||PlayerData.HasInventoryItem(extraRequiredItem));
    public static int SecuredTotal=>(PlayerData.HasInventoryItem(BankOneItem)?14:0)+(PlayerData.HasInventoryItem(BankTwoItem)?13:0)+(PlayerData.HasInventoryItem(BankThreeItem)?13:0);

    private void OnEnable()=>PlayerData.PlayerDied+=OnDied;
    private void OnDisable(){PlayerData.PlayerDied-=OnDied;hud?.RemoveFromHierarchy();hud=null;}
    private void Start()
    {
        if(stations==null||stations.Length!=3||dropOrigins==null||dropOrigins.Length!=3||laneSequence==null||laneSequence.Length==0||sack==null||falling==null||soldierSprites==null||soldierSprites.Length==0){Debug.LogError("Rescue bank missing required authored references.",this);enabled=false;return;}
        foreach(int lane in laneSequence)if(lane<0||lane>2){Debug.LogError("Invalid rescue lane.",this);enabled=false;return;}
        if(bankItem==BankThreeItem){if(finalBrindleSprite!=null){var o=new GameObject("Brindle at Kit's chosen end of the sack");o.transform.SetParent(transform,false);finalCompanion=o.AddComponent<SpriteRenderer>();finalCompanion.sprite=finalBrindleSprite;finalCompanion.sortingLayerName="Ground Structure";finalCompanion.sortingOrder=5;o.transform.localScale=Vector3.one*(1.8f/finalBrindleSprite.bounds.size.y);finalCompanion.enabled=false;}var mark=new GameObject("Kit's scuffed standing square");mark.transform.SetParent(transform,false);kitStandingMark=mark.AddComponent<SpriteRenderer>();var t=Texture2D.whiteTexture;kitStandingMark.sprite=Sprite.Create(t,new Rect(0,0,t.width,t.height),new Vector2(.5f,.5f),t.width);kitStandingMark.sortingLayerName="Foreground";kitStandingMark.sortingOrder=4;kitStandingMark.color=new Color(.95f,.78f,.39f,.72f);mark.transform.localScale=new Vector3(1.6f,.12f,1);kitStandingMark.enabled=false;}
        initialized=true;ResetAttempt();
    }
    private void OnDied(){if(initialized&&!IsSecured)ResetAttempt();}
    private void ResetAttempt()
    {
        selectedLane=1;misses=0;caught=0;State=IsSecured?Phase.Complete:Phase.Idle;remaining=0;
        sack.transform.position=new Vector3(stations[selectedLane].position.x,sackY,0);falling.enabled=false;RefreshPresentation();
    }
    private void Update()
    {
        if(!initialized)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();
        if(IsSecured&&State!=Phase.Complete){State=Phase.Complete;falling.enabled=false;RefreshPresentation();}
        if(!IsSecured&&State==Phase.Complete)ResetAttempt();
        if(hero==null||PlayerData.HP<=0||Time.timeScale<=0){if(hud!=null)hud.style.display=DisplayStyle.None;return;}
        // Walking out of the catcher area pauses an unfinished bank. Never levy an off-screen miss.
        if(Mathf.Abs(hero.transform.position.x-stations[1].position.x)>15||Mathf.Abs(hero.transform.position.y-stations[1].position.y)>8){if(hud!=null)hud.style.display=DisplayStyle.None;return;}
        if(State!=Phase.Complete)
        {
            int station=NearbyStation(hero.transform.position);var action=InputSystem.actions?.FindAction("Interact",false);
            if(station>=0&&HasPrerequisites&&action!=null&&action.enabled&&action.WasPressedThisFrame()&&!PersistentConversation.ClaimsInteract(hero.transform.position))
            {
                bool inviteKit=State==Phase.WaitingKit&&station==TargetLane&&selectedLane==station&&Mathf.Abs(sack.transform.position.x-stations[station].position.x)<=catchTolerance;
                selectedLane=station;
                if(State==Phase.Idle){State=Phase.Warning;remaining=warningSeconds;Debug.Log("Rescue bank started at chain.");}
                else if(inviteKit){StartFall();Debug.Log("KIT: Permission to sit down, sir? BRINDLE: Granted.");}
                RefreshPresentation();
            }
            Vector3 target=new Vector3(stations[selectedLane].position.x,sackY+.12f*Mathf.Sin(Time.time*3),0);
            sack.transform.position=Vector3.MoveTowards(sack.transform.position,target,sackSpeed*Time.deltaTime);
            if(State!=Phase.Idle&&State!=Phase.WaitingKit)
            {
                remaining-=Time.deltaTime;
                switch(State)
                {
                    case Phase.Warning:
                        if(remaining<=0)StartFall();break;
                    case Phase.Falling:
                        falling.transform.position=Vector3.Lerp(dropOrigins[TargetLane].position,new Vector3(dropOrigins[TargetLane].position.x,catchY,0),Mathf.Clamp01(1-remaining/fallSeconds));
                        if(remaining<=0)ResolveCatch();break;
                    case Phase.Caught:
                        falling.transform.position=sack.transform.position+Vector3.up*.4f;
                        if(remaining<=0)BeginWarning();break;
                    case Phase.Recycle:
                        falling.transform.position=Vector3.Lerp(new Vector3(dropOrigins[TargetLane].position.x,catchY,0),new Vector3(dropOrigins[TargetLane].position.x,netY,0),Mathf.Clamp01(1-remaining/.65f));
                        if(remaining<=0)BeginWarning();break;
                }
            }
        }
        RefreshKitCallback();if(Time.unscaledTime>=refreshAt){refreshAt=Time.unscaledTime+.12f;RefreshPresentation();}
    }
    private int NearbyStation(Vector2 position)
    {
        int nearest=-1;float dist=stationRadius*stationRadius;
        for(int i=0;i<stations.Length;i++){float d=((Vector2)stations[i].position-position).sqrMagnitude;if(d<=dist){dist=d;nearest=i;}}return nearest;
    }
    private void StartFall()
    {
        State=Phase.Falling;remaining=fallSeconds;SetFallingSprite(IsFinalKit&&finalKitSprite!=null?finalKitSprite:soldierSprites[caught%soldierSprites.Length]);falling.transform.position=dropOrigins[TargetLane].position;falling.enabled=true;RefreshPresentation();
    }
    private void ResolveCatch()
    {
        bool hit=Mathf.Abs(falling.transform.position.x-sack.transform.position.x)<=catchTolerance;
        if(hit)
        {
            caught++;Debug.Log("Rescue catch: "+caught+"/"+laneSequence.Length);
            if(caught>=laneSequence.Length){SecureBank();return;}
            State=Phase.Caught;remaining=.5f;
        }
        else
        {
            misses++;State=Phase.Recycle;remaining=.65f;int hp=PlayerData.HP;PlayerData.RemoveHP(1);
            Debug.Log("Rescue miss: recycled safely; same queue entry. HP "+hp+" -> "+PlayerData.HP);
        }
        RefreshPresentation();
    }
    private void BeginWarning()
    {
        if(IsFinalKit){State=Phase.WaitingKit;remaining=0;SetFallingSprite(finalKitSprite!=null?finalKitSprite:soldierSprites[0]);falling.transform.position=dropOrigins[TargetLane].position;falling.enabled=true;Debug.Log("BRINDLE: Thirty-nine. Kit waits at the portal; no timer.");}
        else{falling.enabled=false;State=Phase.Warning;remaining=warningSeconds;}
        RefreshPresentation();
    }
    private void SetFallingSprite(Sprite sprite){falling.sprite=sprite;falling.transform.localScale=Vector3.one*(1.8f/sprite.bounds.size.y);}
    private void SecureBank()
    {
        State=Phase.Complete;falling.enabled=false;
        if(PlayerData.TryGrantUniqueInventoryItem(bankItem))
        {
            var gm=FindAnyObjectByType<GameMaster>();if(gm!=null&&completionAnchor!=null)gm.TrySetCheckpointRespawnPosition(completionAnchor.position,0);
            if(PlayerData.HP>0)PlayerData.RestoreFullHP();if(PlayerSaveSystem.HasActiveSlot)PlayerSaveSystem.TrySaveActiveSlot();
            Debug.Log("RESCUE BANK SECURED: "+bankItem+"; "+SecuredTotal+" of 40 rescued.");
        }
        RefreshPresentation();
    }
    private void RefreshKitCallback()
    {
        bool active=IsFinalKit&&(State==Phase.WaitingKit||State==Phase.Falling);if(finalCompanion!=null){finalCompanion.enabled=active&&FinalKitNinth;if(finalCompanion.enabled)finalCompanion.transform.position=sack.transform.position+new Vector3(-1.25f,1.0f,0);}
        if(kitStandingMark!=null){kitStandingMark.enabled=active&&FinalKitWaited&&!FinalKitNinth&&TargetLane>=0;if(kitStandingMark.enabled)kitStandingMark.transform.position=stations[TargetLane].position+new Vector3(0,-1.26f,0);}
    }
    private void RefreshPresentation()
    {
        RefreshKitCallback();
        bool warned=State==Phase.Warning||State==Phase.Falling||State==Phase.WaitingKit;
        if(laneLights!=null)for(int i=0;i<laneLights.Length;i++)if(laneLights[i]!=null)laneLights[i].color=State==Phase.Complete?new Color(.42f,.95f,.65f):(warned&&TargetLane==i)?new Color(1f,.75f,.24f):new Color(.40f,.65f,.75f);
        string LaneName(int i)=>i==0?"LEFT":i==1?"CENTRE":"RIGHT";
        if(stationLights!=null)for(int i=0;i<stationLights.Length;i++)if(stationLights[i]!=null)stationLights[i].color=State==Phase.Complete?new Color(.62f,.95f,.71f):warned&&TargetLane==i?new Color(1f,.97f,.40f):new Color(.73f,.83f,.9f);
        if(laneLabels!=null)for(int i=0;i<laneLabels.Length;i++)if(laneLabels[i]!=null)laneLabels[i].text=warned&&TargetLane==i?"<color=#FFE08B><b>"+LaneName(i)+(State==Phase.WaitingKit?" - KIT WAITS":" - DROP!")+"</b></color>":"<color=#D7E5F5><b>"+LaneName(i)+"</b></color>";
        string instruction=State==Phase.Complete?(bankItem==BankThreeItem?"KIT: Forty. — 40/40 SAFE":"BANK SECURED - "+SecuredTotal+" / 40 SAFE"):!HasPrerequisites?lockedInstruction:State==Phase.Idle?"At a chain, E / north: begin.":State==Phase.WaitingKit?"BRINDLE: Thirty-nine.\nKit is waiting. Align the sling, then E / north.":State==Phase.Warning?LaneName(TargetLane)+" portal! E / north at chain.":State==Phase.Falling?LaneName(TargetLane)+(IsFinalKit?" - Permission to sit down, sir? Granted.":" - catch the soldier!"):State==Phase.Recycle?"Safe net: same soldier returns.":"Safe! Next portal incoming.";
        if(State==Phase.WaitingKit&&FinalKitNinth)instruction="BRINDLE: Thirty-nine.\nKIT: That end, please. Where I can see you.\nAlign the sling, then E / north.";
        else if(State==Phase.WaitingKit&&FinalKitWaited)instruction="BRINDLE: Thirty-nine.\nKit looks for Robin in the scuffed square.\nStand at the marked chain, align the sling, then E / north.";
        if(worldStatus!=null)worldStatus.text="<color=#F6D68E><b>"+bankName+"</b></color>\n"+(State==Phase.Complete?"<color=#9CF2C2>SECURED</color>":"<size=78%>"+instruction+"</size>");
        if(document==null)document=FindAnyObjectByType<UIDocument>();if(document==null||document.rootVisualElement==null)return;
        if(hud==null||hud.parent==null){hud=StoryJournalOverlay.Text("",18,new Color(.96f,.92f,.78f),true);hud.name="ExportRescueHud";hud.pickingMode=PickingMode.Ignore;hud.style.position=Position.Absolute;hud.style.top=10;hud.style.right=15;hud.style.maxWidth=370;hud.style.paddingLeft=12;hud.style.paddingRight=12;hud.style.paddingTop=7;hud.style.paddingBottom=7;hud.style.backgroundColor=new Color(.035f,.043f,.049f,.91f);document.rootVisualElement.Add(hud);}
        bool near=hero!=null&&Mathf.Abs(hero.transform.position.x-stations[1].position.x)<15&&Mathf.Abs(hero.transform.position.y-stations[1].position.y)<8&&Time.timeScale>0&&PlayerData.HP>0;hud.style.display=near?DisplayStyle.Flex:DisplayStyle.None;
        string shortName=bankItem==BankThreeItem?"BANK III":bankItem==BankTwoItem?"BANK II":"BANK I";hud.text=shortName+"   •   "+CaughtInBank+"/"+laneSequence.Length+" SAFE\n"+instruction;
    }
}
