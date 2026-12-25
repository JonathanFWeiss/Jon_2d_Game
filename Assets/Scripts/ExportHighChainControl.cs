using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>A high receiver chain with two distinct, persistent ways to stop its conveyor.</summary>
public sealed class ExportHighChainControl : MonoBehaviour
{
    public const string ChainItem="ExportHighChainSecured",BrakeItem="ExportBrakeStopped",LenFlag="len-held-export-belt";
    public ConveyorBelt[] belts;
    public TextMeshPro status;
    public SpriteRenderer indicator;
    public GameObject lenActor;
    public ExportBrakeTarget brake;
    private JonCharacterController hero;
    public bool IsSecured=>PlayerData.HasInventoryItem(ChainItem);
    public bool Bell=>PlayerData.HasInventoryItem(HarvestMachineControl.LivingBellItem);
    public bool HasPrerequisites=>PlayerData.HasInventoryItem(ExportRescueBank.BankTwoItem)&&PlayerData.HasInventoryItem(PlayerData.SecondWindItemName);
    public bool IsParked=>IsSecured||PlayerData.HasInventoryItem(BrakeItem);
    private void Start()=>Refresh();
    private void Update()
    {
        Refresh();
        if(IsSecured||!HasPrerequisites||(!Bell&&!PlayerData.HasInventoryItem(BrakeItem))||Time.timeScale<=0||PlayerData.HP<=0)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();
        if(hero==null||Vector2.Distance(hero.transform.position,transform.position)>2.2f)return;
        var interact=InputSystem.actions?.FindAction("Interact",false);
        if(interact==null||!interact.enabled||!interact.WasPressedThisFrame())return;
        if(!PlayerData.TryGrantUniqueInventoryItem(ChainItem))return;
        if(Bell)PlayerData.MarkDiscoverableVisibilityTriggered(LenFlag);
        Refresh();if(PlayerSaveSystem.HasActiveSlot)PlayerSaveSystem.TrySaveActiveSlot();
        Debug.Log("EXPORT HIGH CHAIN SECURED: "+(Bell?"Len held the belt":"actual brake was struck"));
    }
    private void Refresh()
    {
        if(belts!=null)foreach(var belt in belts)if(belt!=null)belt.SetParked(IsParked);
        if(lenActor!=null&&lenActor.activeSelf!=Bell)lenActor.SetActive(Bell);
        if(indicator!=null)indicator.color=IsSecured?new Color(.35f,.95f,.68f):new Color(.98f,.72f,.32f);
        if(status!=null)status.text="<color=#F3D29B><b>HIGH CHAIN</b></color>\n<size=76%>"+(IsSecured?(Bell?"LEN: I can hold it here for you. Mind your fingers when I let go, please.":"MOTHER: Under the lip, love. Feel for it. Now!"):!HasPrerequisites?"Bank II and Second Wind required.":Bell?"E / north: ask Len to hold the belt.":PlayerData.HasInventoryItem(BrakeItem)?"E / north: pull the high chain.":"Strike the brake before pulling the chain.")+"</size>";
    }
}
