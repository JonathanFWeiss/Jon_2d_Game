using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>A one-way persistent world-state change: raises the pressure platforms
/// and releases a return bypass to the old intake.</summary>
public sealed class SyrupworksSluiceControl : MonoBehaviour
{
    public const string SluiceItemName = "SyrupworksSluiceOpen";
    [SerializeField] private TextMeshPro statusLabel;
    [SerializeField] private GameObject raisedDecks;
    private JonCharacterController player;
    public bool IsOpen => PlayerData.HasInventoryItem(SluiceItemName);
    private bool appliedOpen;

    private void OnEnable() => Refresh();
    private void Update()
    {
        if (IsOpen != appliedOpen) Refresh();
        if (IsOpen || Time.timeScale <= 0 || PlayerData.HP <= 0) return;
        if (player == null) player=FindAnyObjectByType<JonCharacterController>();
        if (player == null || ((Vector2)(player.transform.position-transform.position)).sqrMagnitude > 16f) return;
        InputAction interact=InputSystem.actions?.FindAction("Interact",throwIfNotFound:false);
        if (interact==null || !interact.enabled || !interact.WasPressedThisFrame()) return;
        if (PlayerData.TryGrantUniqueInventoryItem(SluiceItemName))
        {
            Refresh();
            Debug.Log("Pressure bypass opened: platforms raised and intake shortcut released.");
        }
    }
    private void Refresh()
    {
        appliedOpen=IsOpen;
        if(raisedDecks!=null)raisedDecks.SetActive(appliedOpen);
        if(statusLabel!=null)statusLabel.text=appliedOpen
            ? "<color=#A0E2BA><b>PRESSURE BYPASS OPEN</b></color>\n<size=80%>Decks raised. The old intake is now connected.</size>"
            : "<color=#F3C77A><b>PRESSURE CONTROL</b></color>\n<size=80%>E / north button: raise decks and release bypass.</size>";
    }
}
