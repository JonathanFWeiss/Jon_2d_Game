using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Six authored optical decoys. The Margin Lens distinguishes the one real passage.
/// Merely approaching or inspecting a decoy never awards the real exit.</summary>
public sealed class ExportReflectionPanel : MonoBehaviour
{
    public const string RealExitItem="ExportRealReflectionExit";
    public string panelId;
    public bool isRealExit;
    public SpriteRenderer reflection;
    public TextMeshPro readout;
    public GameObject realGate;
    [Min(.5f)]public float interactionRadius=1.8f;
    private JonCharacterController hero;
    private bool previousReady,previousRead,previousRevealed;
    public bool HasLens=>PlayerData.HasInventoryItem(MarginLensPickup.ItemName);
    public bool Ready=>HasLens&&PlayerData.HasInventoryItem(ExportRescueBank.BankOneItem);
    public bool Read=>!string.IsNullOrWhiteSpace(panelId)&&PlayerData.HasTriggeredDiscoverableVisibility("export-reflection:"+panelId);
    public bool RealExitRevealed=>PlayerData.HasInventoryItem(RealExitItem);
    private void Start(){if(string.IsNullOrWhiteSpace(panelId)){Debug.LogError("Export reflection requires unique panel ID.",this);enabled=false;return;}Refresh();}
    private void Update()
    {
        if(previousReady!=Ready||previousRead!=Read||previousRevealed!=RealExitRevealed)Refresh();
        if(!Ready||Read||Time.timeScale<=0||PlayerData.HP<=0)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null||((Vector2)hero.transform.position-(Vector2)transform.position).sqrMagnitude>interactionRadius*interactionRadius)return;
        var act=InputSystem.actions?.FindAction("Interact",false);if(act==null||!act.enabled||!act.WasPressedThisFrame()||PersistentConversation.ClaimsInteract(hero.transform.position))return;
        if(PlayerData.MarkDiscoverableVisibilityTriggered("export-reflection:"+panelId))
        {
            if(isRealExit)PlayerData.TryGrantUniqueInventoryItem(RealExitItem);
            Debug.Log("Margin Lens: reflection "+panelId+(isRealExit?" is the real passage.":" is a false image."));Refresh();
        }
    }
    private void Refresh()
    {
        previousReady=Ready;previousRead=Read;previousRevealed=RealExitRevealed;
        bool trueVisible=isRealExit&&RealExitRevealed;
        if(isRealExit&&realGate!=null&&realGate.activeSelf==trueVisible)realGate.SetActive(!trueVisible);
        if(reflection!=null)reflection.color=trueVisible?new Color(.45f,1f,.72f):Read?new Color(.43f,.37f,.56f):Ready?new Color(.72f,.83f,1f):new Color(.38f,.40f,.58f);
        if(readout!=null)readout.text="<color=#D5E0FF><b>REFLECTION "+panelId+"</b></color>\n<size=75%>"+(trueVisible?"<color=#9AF4BE>Real exit. Bank II aligned.</color>":Read?"False image. Try another.":Ready?"E / north: check with Margin Lens.":"Bank I and Margin Lens required.")+"</size>";
    }
}
