using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Persistent chain interaction unlocked by the brass Millhand glove.
/// A pull can lower a real platform, reveal a reward, and release a route latch.</summary>
public sealed class MillhandPullSwitch : MonoBehaviour
{
    public const string AbilityItemName="Millhand";
    public const string AnnexLatchItemName="MillAnnexLatch";
    [SerializeField] private string persistentId;
    [SerializeField] private string controlName="MILLHAND CHAIN";
    [SerializeField] private string grantedRouteItem;
    [SerializeField] private TextMeshPro statusLabel;
    [SerializeField] private Transform movingLoad;
    [SerializeField] private Vector3 pulledLocalPosition;
    [SerializeField, Min(.1f)] private float pullSpeed=5f;
    [SerializeField] private GameObject[] revealAfterPull;
    [SerializeField, Min(.2f)] private float interactionRadius=3.25f;
    private JonCharacterController player;
    private bool lastAbility,lastPulled;
    public string PersistentId=>persistentId;
    public bool IsPulled=>!string.IsNullOrWhiteSpace(persistentId)&&PlayerData.HasTriggeredDiscoverableVisibility("millhand-chain:"+persistentId);
    public bool HasAbility=>PlayerData.HasInventoryItem(AbilityItemName);
    public bool MotionComplete=>IsPulled&&(movingLoad==null||(movingLoad.localPosition-pulledLocalPosition).sqrMagnitude<.001f);

    private void OnEnable()
    {
        if(string.IsNullOrWhiteSpace(persistentId)){Debug.LogError("Millhand chain requires a stable ID.",this);return;}
        if(IsPulled)
        {
            if(movingLoad!=null)movingLoad.localPosition=pulledLocalPosition;
            if(!string.IsNullOrWhiteSpace(grantedRouteItem))PlayerData.TryGrantUniqueInventoryItem(grantedRouteItem);
        }
        SetReveal(MotionComplete);
        RefreshLabel();
    }

    private void Update()
    {
        if(IsPulled&&movingLoad!=null)
            movingLoad.localPosition=Vector3.MoveTowards(movingLoad.localPosition,pulledLocalPosition,pullSpeed*Time.deltaTime);
        SetReveal(MotionComplete);
        if(lastAbility!=HasAbility||lastPulled!=IsPulled)RefreshLabel();
        if(IsPulled||!HasAbility||Time.timeScale<=0||PlayerData.HP<=0||string.IsNullOrWhiteSpace(persistentId))return;
        if(player==null)player=FindAnyObjectByType<JonCharacterController>();
        if(player==null||((Vector2)(player.transform.position-transform.position)).sqrMagnitude>interactionRadius*interactionRadius)return;
        InputAction interact=InputSystem.actions?.FindAction("Interact",throwIfNotFound:false);
        if(interact==null||!interact.enabled||!interact.WasPressedThisFrame())return;
        if(PlayerData.MarkDiscoverableVisibilityTriggered("millhand-chain:"+persistentId))
        {
            if(!string.IsNullOrWhiteSpace(grantedRouteItem))PlayerData.TryGrantUniqueInventoryItem(grantedRouteItem);
            RefreshLabel();
            Debug.Log("Millhand chain pulled: "+persistentId);
        }
    }

    private void SetReveal(bool reveal)
    {
        if(revealAfterPull==null)return;
        foreach(GameObject target in revealAfterPull)if(target!=null&&target.activeSelf!=reveal)target.SetActive(reveal);
    }

    private void RefreshLabel()
    {
        lastAbility=HasAbility;lastPulled=IsPulled;
        if(statusLabel==null)return;
        if(Draft3StoryRoute.Enabled&&grantedRouteItem==AnnexLatchItemName&&!HasAbility){statusLabel.text="<color=#F3C77A><b>MILL ANNEX</b></color>\n<size=80%>Rescue Bess beyond the First Stack. Return with Dash.</size>";return;}
        statusLabel.text=$"<color=#{(IsPulled?"A0E2BA":"F3C77A")}><b>{controlName}</b></color>\n<size=80%>"+
            (IsPulled?"Chain released.":HasAbility?"E / north button: pull with Millhand.":"Millhand glove required.")+"</size>";
    }
}
