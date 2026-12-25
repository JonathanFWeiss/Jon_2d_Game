using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>A permanent equipment purchase with a unique persistent reward ID.</summary>
public sealed class GarrisonSupplyPost : MonoBehaviour
{
    public const string HarnessRewardId = "garrison-harness-01";
    public const int HarnessCost = 25;
    [SerializeField] private string rewardId = HarnessRewardId;
    [SerializeField, Min(1)] private int coinCost = HarnessCost;
    [SerializeField] private TextMeshPro statusLabel;
    [SerializeField] private SpriteRenderer stockDisplay;
    [SerializeField, Min(.1f)] private float interactionRadius = 4f;
    private JonCharacterController player;
    private int cachedCoins = -1;
    private bool cachedPurchased;
    public string PersistentRewardId => rewardId;
    public int CoinCost => coinCost;
    public bool Purchased => PlayerData.HasCollectedHealthPickup(rewardId);

    private void OnEnable() => RefreshStatus();

    private void Update()
    {
        if (cachedCoins != PlayerData.Coins || cachedPurchased != Purchased) RefreshStatus();
        if (Time.timeScale <= 0 || PlayerData.HP <= 0 || Purchased) return;
        if (player == null) player = FindAnyObjectByType<JonCharacterController>();
        if (player == null || ((Vector2)(player.transform.position-transform.position)).sqrMagnitude > interactionRadius*interactionRadius)
            return;
        InputAction interact = InputSystem.actions?.FindAction("Interact", throwIfNotFound: false);
        if (interact == null || !interact.enabled || !interact.WasPressedThisFrame()) return;
        if (PlayerData.TryPurchaseHealthReward(rewardId, coinCost))
        {
            RefreshStatus();
            Debug.Log("Reinforced harness purchased: permanent +1 max health.");
        }
    }

    private void RefreshStatus()
    {
        cachedCoins = PlayerData.Coins;
        cachedPurchased = Purchased;
        if(stockDisplay != null) stockDisplay.enabled = !cachedPurchased;
        if (statusLabel == null) return;
        if (cachedPurchased)
        {
            statusLabel.text = "<color=#A0E2BA><b>SUPPLY POST</b></color>\n<size=84%>Harness issued. Max health +1.</size>\n<size=70%>Save at a checkpoint.</size>";
            return;
        }
        string action = cachedCoins >= coinCost
            ? "<color=#A0E2BA>E / north button: purchase</color>"
            : $"<color=#F3C77A>Need {coinCost-cachedCoins} more coins</color>";
        statusLabel.text = $"<color=#F3C77A><b>SUPPLY POST</b></color>\n<size=84%>Reinforced harness: +1 permanent heart</size>\n<size=76%>{coinCost} coins | {action}</size>";
    }
}
