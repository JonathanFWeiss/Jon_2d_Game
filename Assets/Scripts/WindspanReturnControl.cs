using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>The late freight shortcut opens only when the player reaches the far end
/// of the Windspan and authorizes it after using the burst receiver.</summary>
public sealed class WindspanReturnControl : MonoBehaviour
{
    public const string PermitItemName = "WindspanReturnPermit";
    [SerializeField] private TextMeshPro statusLabel;
    [SerializeField, Min(.5f)] private float interactionRadius=3.0f;
    private JonCharacterController player;
    public bool IsAuthorized=>PlayerData.HasInventoryItem(PermitItemName);

    private void OnEnable()=>Refresh();
    private void Update()
    {
        if(IsAuthorized||Time.timeScale<=0||PlayerData.HP<=0||!PlayerData.HasInventoryItem(WindspanBurstReceiver.LatchItemName))return;
        if(player==null)player=FindAnyObjectByType<JonCharacterController>();
        if(player==null||((Vector2)(player.transform.position-transform.position)).sqrMagnitude>interactionRadius*interactionRadius)return;
        var action=InputSystem.actions?.FindAction("Interact",throwIfNotFound:false);
        if(action==null||!action.enabled||!action.WasPressedThisFrame())return;
        if(PlayerData.TryGrantUniqueInventoryItem(PermitItemName))
        {
            Refresh();
            Debug.Log("Windspan freight return route authorized.");
        }
    }
    private void Refresh()
    {
        if(statusLabel==null)return;
        statusLabel.text=IsAuthorized?
            "<color=#A7FAE3><b>RETURN LIFT AUTHORIZED</b></color>\n<size=76%>Castle Crossroads shortcut open.</size>":
            "<color=#F3C77A><b>RETURN LIFT CONTROL</b></color>\n<size=76%>E / north: open Castle Crossroads shortcut.</size>";
    }
}

