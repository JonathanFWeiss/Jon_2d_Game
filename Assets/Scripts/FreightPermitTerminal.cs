using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider2D))]
public class FreightPermitTerminal : MonoBehaviour
{
    public const string PermitItemName = "FreightPermit";
    [SerializeField] private TextMeshPro statusLabel;
    private JonCharacterController player;

    private void OnEnable() => RefreshStatus();
    private void Update()
    {
        if (Time.timeScale <= 0 || PlayerData.HP <= 0 || PlayerData.HasInventoryItem(PermitItemName))
            return;
        if (player == null)
            player = FindAnyObjectByType<JonCharacterController>();
        if (player == null || ((Vector2)(player.transform.position - transform.position)).sqrMagnitude > 16f)
            return;

        InputAction interact = InputSystem.actions?.FindAction("Interact", throwIfNotFound: false);
        if (interact == null || !interact.enabled || !interact.WasPressedThisFrame()) return;
        if (PlayerData.TryGrantUniqueInventoryItem(PermitItemName))
        {
            RefreshStatus();
            // The key opens a permanent shortcut and is saved at the next
            // normal checkpoint or Save & Quit, like other permanent items.
            Debug.Log("Freight permit acquired. Syrupworks shortcut authorized.");
        }
    }

    private void RefreshStatus()
    {
        if (statusLabel == null) return;
        statusLabel.text = PlayerData.HasInventoryItem(PermitItemName)
            ? "<color=#A0E2BA><b>LIFT AUTHORIZED</b></color>\n<size=80%>Shortcut to the Syrupworks opened.</size>"
            : "<color=#F3C77A><b>FREIGHT CONTROL</b></color>\n<size=80%>E / north button: authorize return lift.</size>";
    }
}