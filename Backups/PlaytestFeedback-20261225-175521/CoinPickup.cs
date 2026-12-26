using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CoinPickup : MonoBehaviour
{
    [Tooltip("Number of coins granted when the hero touches this pickup.")]
    public int coinValue = 1;

    [Tooltip("Layer mask used to identify the player object.")]
    public LayerMask playerLayer;

    [Tooltip("Time in seconds before the pickup can be collected after spawning.")]
    public float pickupDelay = 5f;

    [Tooltip("Optional unique ID for a hand-placed one-time reward. Leave blank for enemy drops.")]
    [SerializeField] private string persistentPickupId;
    public string PersistentPickupId=>persistentPickupId;

    private float currentPickupDelay;
    private bool collected;

    void Awake()
    {
        currentPickupDelay = pickupDelay;
        if (PlayerData.HasCollectedCoinPickup(persistentPickupId))
        {
            collected = true;
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (currentPickupDelay > 0)
            currentPickupDelay -= Time.deltaTime;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        TryCollect(collision.gameObject);
    }

    // Hand-authored fixed treasure may use a nonblocking trigger; dropped coins
    // preserve their existing collision behavior and pickup delay.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!string.IsNullOrWhiteSpace(persistentPickupId)) TryCollect(other.gameObject);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!string.IsNullOrWhiteSpace(persistentPickupId)) TryCollect(other.gameObject);
    }

    private void TryCollect(GameObject other)
    {
        if (collected || currentPickupDelay > 0 || other == null)
            return;
        if ((playerLayer.value & (1 << other.layer)) == 0)
            return;

        collected = true;
        if (string.IsNullOrWhiteSpace(persistentPickupId))
            PlayerData.AddCoins(coinValue);
        else if (!PlayerData.TryCollectCoinPickup(persistentPickupId, coinValue))
        {
            Destroy(gameObject);
            return;
        }

        Debug.Log("Coin collected! Total coins: " + PlayerData.Coins);
        Destroy(gameObject);
    }
}
