using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>A persistent, localized factory control. The same earned item drives
/// door gating, physical barrier and machinery state on revisit and save load.</summary>
public sealed class HarvestMachineControl : MonoBehaviour
{
    public const string CutoffItem="HarvestMasterCutoff";
    public const string ShortcutItem="HarvestServicePermit";
    public const string FreightWatchKey="FreightWatchKey";
    public const string FreightRegisterReadItem="FreightRegisterRead";
    public const string LivingBellItem="HarvestLivingBell";
    public string grantedItem=CutoffItem,requiredItem;
    public string secondaryRequiredItem,requiredJournalClue,grantedJournalClue;
    public string controlName="MASTER CUTOFF",readyText="E / north button: shut down stamping line.",doneText="Presses parked. Service passage released.",lockedText="Master cutoff required.";
    public TextMeshPro statusLabel;
    public TimedStampPress[] presses;
    public ConveyorBelt[] belts;
    public GameObject barrier;
    public GameObject[] revealAfterAuthorize;
    public SpriteRenderer indicator;
    [Min(.5f)]public float interactionRadius=3.1f;
    private JonCharacterController player;
    private bool applied,hasApplied,wasReady;
    public bool IsAuthorized=>!string.IsNullOrWhiteSpace(grantedItem)&&PlayerData.HasInventoryItem(grantedItem);
    public bool CanAuthorize=>Draft3StoryRoute.Enabled&&grantedItem=="WhiteCartRoadReturn"?PlayerData.HasTriggeredDiscoverableVisibility(Draft3CivilInterval.Finished)&&PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName)&&PlayerData.HasInventoryItem("JulianGraveWarrant"):(string.IsNullOrWhiteSpace(requiredItem)||PlayerData.HasInventoryItem(requiredItem))&&
        (!Draft3StoryRoute.Enabled||grantedItem!="WhiteCartRoadOpen"||(PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Wage)&&PlayerData.HasInventoryItem("JulianGraveWarrant")))&&
        (string.IsNullOrWhiteSpace(secondaryRequiredItem)||PlayerData.HasInventoryItem(secondaryRequiredItem))&&
        (string.IsNullOrWhiteSpace(requiredJournalClue)||StoryJournal.IsRecorded(requiredJournalClue));
    private void Start()=>Refresh();
    private void Update()
    {
        if(!hasApplied||applied!=IsAuthorized||wasReady!=CanAuthorize)Refresh();
        if(IsAuthorized||!CanAuthorize||Time.timeScale<=0||PlayerData.HP<=0||string.IsNullOrWhiteSpace(grantedItem))return;
        if(player==null)player=FindAnyObjectByType<JonCharacterController>();
        if(player==null||((Vector2)(player.transform.position-transform.position)).sqrMagnitude>interactionRadius*interactionRadius)return;
        var interact=InputSystem.actions?.FindAction("Interact",false);
        if(interact==null||!interact.enabled||!interact.WasPressedThisFrame())return;
        if(PlayerData.TryGrantUniqueInventoryItem(grantedItem)){if(!string.IsNullOrEmpty(grantedJournalClue))StoryJournal.Record(grantedJournalClue);Refresh();Debug.Log("Harvestworks control authorized: "+grantedItem);}
    }
    private void Refresh()
    {
        applied=IsAuthorized;wasReady=CanAuthorize;hasApplied=true;
        if(Draft3StoryRoute.Enabled&&grantedItem=="WhiteCartRoadReturn"){lockedText="Resolve the encounter at the grate with Millhand and retain Julian\u0027s warrant.";readyText="E / north: release the Depot hatch.";}
        if(Draft3StoryRoute.Enabled&&grantedItem=="WhiteCartRoadOpen")lockedText="Return to the King for Julian\u0027s warrant, then pull with Millhand.";
        if(presses!=null)foreach(var press in presses)if(press!=null)press.SetParked(applied);
        if(belts!=null)foreach(var belt in belts)if(belt!=null)belt.SetParked(applied);
        if(barrier!=null)barrier.SetActive(!applied);
        if(revealAfterAuthorize!=null)foreach(var obj in revealAfterAuthorize)if(obj!=null)obj.SetActive(applied);
        if(indicator!=null)indicator.color=applied?new Color(.42f,.95f,.65f):new Color(.94f,.66f,.22f);
        if(statusLabel!=null)statusLabel.text=$"<color=#{(applied?"A7FAE3":"F3C77A")}><b>{controlName}</b></color>\n<size=76%>"+(applied?doneText:wasReady?readyText:lockedText)+"</size>";
    }
}
