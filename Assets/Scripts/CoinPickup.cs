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
        NormalizeCoinVisual();
        if (PlayerData.HasCollectedCoinPickup(persistentPickupId))
        {
            collected = true;
            Destroy(gameObject);
        }
    }

    // A common world-space diameter for loose drops, placed coins and caches.
    // Leave root scale, rigidbody, pickup colliders, values and persistence alone:
    // the two original prefabs deliberately have different collection physics.
    public const float VisualDiameter = 0.56f;
    private void NormalizeCoinVisual()
    {
        var source = GetComponent<SpriteRenderer>();
        if (source == null || !source.enabled || source.sprite == null) return;
        // The old eight-coin treasure chest also uses CoinPickup. It is a
        // container, not a loose coin; keep its own large chest artwork.
        if (!string.Equals(source.sprite.name, "Coin", System.StringComparison.OrdinalIgnoreCase)) return;
        var spriteSize = source.sprite.bounds.size;
        var inherited = transform.lossyScale;
        if (spriteSize.x <= .001f || spriteSize.y <= .001f ||
            Mathf.Abs(inherited.x) <= .001f || Mathf.Abs(inherited.y) <= .001f) return;
        var obj = new GameObject("Uniform coin art");
        obj.layer = gameObject.layer;
        obj.transform.SetParent(transform, false);
        // Preserve the sprite's aspect ratio and pivot while cancelling inherited
        // prefab/room scaling. The largest rendered dimension is VisualDiameter.
        float factor = VisualDiameter / Mathf.Max(spriteSize.x, spriteSize.y);
        obj.transform.localScale = new Vector3(factor / Mathf.Abs(inherited.x),
            factor / Mathf.Abs(inherited.y), 1f);
        var visual = obj.AddComponent<SpriteRenderer>();
        visual.sprite = source.sprite;
        visual.color = source.color;
        visual.sharedMaterial = source.sharedMaterial;
        visual.sortingLayerID = source.sortingLayerID;
        visual.sortingOrder = source.sortingOrder;
        visual.flipX = source.flipX;
        visual.flipY = source.flipY;
        visual.maskInteraction = source.maskInteraction;
        visual.spriteSortPoint = source.spriteSortPoint;
        source.enabled = false;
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
