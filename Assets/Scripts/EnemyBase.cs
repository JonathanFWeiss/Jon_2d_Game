using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyBase : MonoBehaviour
{
    private const string HitFlashMaterialResourcePath = "Materials/AllWhiteMaterial";
    private const string GroundLayerName = "Ground";

    [Header("Stats")]
    public int hp = 3;

    [Header("Movement")]
    public float moveSpeed = 2f;
    [Tooltip("How quickly the enemy accelerates toward its target move speed.")]
    public float moveAcceleration = 20f;
    public bool startFacingRight = true;

    [Header("Contact Damage")]
    [Tooltip("How much HP the player loses when touching this enemy.")]
    public int contactDamage = 1;

    [Tooltip("Cooldown between repeated contact-damage hits.")]
    public float contactDamageCooldown = 1f;

    [Tooltip("Which layers count as the player for contact damage. Defaults to the Player layer.")]
    public LayerMask playerLayerMask = 0;

    [Tooltip("Impulse applied to the player when this enemy deals contact damage.")]
    public Vector2 contactPushbackImpulse = new Vector2(6f, 6f);

    [Header("Drops")]
    [Tooltip("Prefab to spawn when this enemy dies. Leave empty for no corpse.")]
    public GameObject CorpsePrefab;

    [Tooltip("How many seconds spawned corpses stay in the scene. Set to 0 or lower to keep them forever.")]
    public float corpseLifetime = 15f;

    [Tooltip("Prefab to spawn on death.")]
    public GameObject coinPrefab;

    [Tooltip("How many coins this enemy drops.")]
    public int coinDropCount = 0;

    [Header("Drop Motion")]
    [Tooltip("Maximum random horizontal velocity applied to coins and corpse pieces on death.")]
    public float deathDropHorizontalVelocity = 2f;

    [Tooltip("Random upward velocity range applied to coins and corpse pieces on death.")]
    public Vector2 deathDropUpwardVelocityRange = new Vector2(1.5f, 3.5f);

    [Tooltip("Maximum random spin speed in degrees per second applied to coins and corpse pieces on death.")]
    public float deathDropAngularVelocity = 240f;

    [Header("Hit Flash")]
    [Tooltip("How long enemies flash white after taking damage.")]
    public float hitFlashDuration = 0.1f;

    [HideInInspector]
    public Color hitFlashColor = Color.red;

    protected Rigidbody2D rb2d;
    protected float facingDirection = 1f;
    protected bool isDead = false;
    protected float lastContactDamageTime = -Mathf.Infinity;
    protected SpriteRenderer[] hitFlashRenderers;
    protected SpriteRenderer[] hitFlashOriginalRenderers;
    protected Material[] hitFlashOriginalMaterials;
    protected Coroutine hitFlashCoroutine;
    protected float hitFlashEndTime = -Mathf.Infinity;
    private static Material hitFlashMaterial;

    protected virtual void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        rb2d.freezeRotation = true;

        if (playerLayerMask == 0)
        {
            playerLayerMask = LayerMask.GetMask("Player");
        }

        facingDirection = startFacingRight ? 1f : -1f;
        UpdateSpriteDirection();
        CacheHitFlashRenderers();

//        Debug.Log($"{gameObject.name} remaining {hp}");
        gameObject.layer = LayerMask.NameToLayer("NPCs");
    }

    protected virtual void FixedUpdate()
    {
        if (isDead) return;
        //Debug.Log($"{gameObject.name} is moving with speed {moveSpeed} in direction {facingDirection}");
        Move();
    }

    protected virtual void Update()
    {
        
        if (!isDead && hp <= 0)
        {
            Die();
        }
    }

    protected virtual void Move()
    {
        float targetVelocityX = facingDirection * moveSpeed;
        float currentVelocityX = rb2d.linearVelocity.x;
        float maxVelocityChange = moveAcceleration * Time.fixedDeltaTime;
        float velocityChange = Mathf.Clamp(
            targetVelocityX - currentVelocityX,
            -maxVelocityChange,
            maxVelocityChange
        );

        rb2d.AddForce(Vector2.right * (velocityChange * rb2d.mass), ForceMode2D.Impulse);
    }

    public virtual void TakeDamage(int amount)
    {
        if (isDead) return;

        hp -= amount;

        if (amount > 0)
        {
            TriggerHitFlash();
        }

        //        Debug.Log($"{gameObject.name} lost {amount} hp, remaining {hp}");
    }

    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamagePlayer(collision.gameObject);
    }

    protected virtual void OnCollisionStay2D(Collision2D collision)
    {
        TryDamagePlayer(collision.gameObject);
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        TryDamagePlayer(other.gameObject);
    }

    protected virtual void OnTriggerStay2D(Collider2D other)
    {
        TryDamagePlayer(other.gameObject);
    }

    protected virtual void OnDisable()
    {
        if (hitFlashCoroutine != null)
        {
            StopCoroutine(hitFlashCoroutine);
            hitFlashCoroutine = null;
        }

        RestoreHitFlashMaterials();
    }

    protected virtual void Die()
    {
        if (isDead) return;

        isDead = true;

        if (hitFlashCoroutine != null)
        {
            StopCoroutine(hitFlashCoroutine);
            hitFlashCoroutine = null;
        }

        SpawnCorpse();
        DropCoins();
        Destroy(gameObject);
    }

    protected virtual void SpawnCorpse()
    {
        if (CorpsePrefab == null)
            return;

        GameObject corpse = Instantiate(CorpsePrefab, transform.position, transform.rotation);

        if (IsDropInsideGroundCollider(corpse))
        {
            Destroy(corpse);
            return;
        }

        ApplyDeathDropMotion(corpse);

        if (corpseLifetime > 0f)
        {
            Destroy(corpse, corpseLifetime);
        }
    }

    protected virtual void DropCoins()
    {
        if (coinPrefab == null || coinDropCount <= 0)
            return;

        for (int i = 0; i < coinDropCount; i++)
        {
            GameObject coin = Instantiate(coinPrefab, transform.position, Quaternion.identity);

            if (IsDropInsideGroundCollider(coin))
            {
                Destroy(coin);
                continue;
            }

            ApplyDeathDropMotion(coin);
        }
    }

    protected virtual bool IsDropInsideGroundCollider(GameObject drop)
    {
        if (drop == null)
            return false;

        int groundLayerMask = LayerMask.GetMask(GroundLayerName);

        if (groundLayerMask == 0)
            return false;

        Collider2D[] dropColliders = drop.GetComponentsInChildren<Collider2D>(true);
        Collider2D[] groundOverlapResults = new Collider2D[1];
        ContactFilter2D groundFilter = new ContactFilter2D();
        groundFilter.SetLayerMask(groundLayerMask);
        groundFilter.useTriggers = true;

        foreach (Collider2D dropCollider in dropColliders)
        {
            if (dropCollider == null || !dropCollider.enabled || !dropCollider.gameObject.activeInHierarchy)
                continue;

            if (dropCollider.Overlap(groundFilter, groundOverlapResults) > 0)
            {
                return true;
            }
        }

        return false;
    }

    protected virtual void ApplyDeathDropMotion(GameObject drop)
    {
        if (drop == null)
            return;

        Rigidbody2D[] dropRigidbodies = drop.GetComponentsInChildren<Rigidbody2D>(true);

        foreach (Rigidbody2D dropRigidbody in dropRigidbodies)
        {
            if (dropRigidbody == null || dropRigidbody.bodyType == RigidbodyType2D.Static)
                continue;

            dropRigidbody.linearVelocity += GetRandomDeathDropVelocity();
            dropRigidbody.angularVelocity += Random.Range(
                -Mathf.Abs(deathDropAngularVelocity),
                Mathf.Abs(deathDropAngularVelocity)
            );
        }
    }

    protected virtual Vector2 GetRandomDeathDropVelocity()
    {
        float horizontalVelocity = Mathf.Abs(deathDropHorizontalVelocity);
        float minUpwardVelocity = Mathf.Min(deathDropUpwardVelocityRange.x, deathDropUpwardVelocityRange.y);
        float maxUpwardVelocity = Mathf.Max(deathDropUpwardVelocityRange.x, deathDropUpwardVelocityRange.y);

        return new Vector2(
            Random.Range(-horizontalVelocity, horizontalVelocity),
            Random.Range(minUpwardVelocity, maxUpwardVelocity)
        );
    }

    protected virtual void TurnAround()
    {
        facingDirection *= -1f;
        UpdateSpriteDirection();
    }

    protected virtual void TryDamagePlayer(GameObject hitObject)
    {
        if (!isActiveAndEnabled || RoomTransition.IsRoomTransitionInProgress || isDead || contactDamage <= 0 || hitObject == null)
            return;

        if (Time.time < lastContactDamageTime + contactDamageCooldown)
            return;

        GameObject rootObject = hitObject.transform.root.gameObject;

        if (!IsPlayerObject(rootObject))
            return;

        lastContactDamageTime = Time.time;
        PlayerData.RemoveHP(contactDamage);
        Debug.Log($"{gameObject.name} dealt {contactDamage} contact damage to player. Player HP: {PlayerData.HP}");
        if(!PlayerData.LastCombatHitShielded)ApplyContactPushback(hitObject, rootObject);
    }

    protected virtual bool IsPlayerObject(GameObject obj)
    {
        if (obj == null)
            return false;

        if (obj.CompareTag("Player"))
            return true;

        return ((1 << obj.layer) & playerLayerMask.value) != 0;
    }

    protected virtual void ApplyContactPushback(GameObject hitObject, GameObject playerObject)
    {
        if (hitObject == null && playerObject == null)
            return;

        JonCharacterController playerController = GetPlayerController(hitObject, playerObject);
        Rigidbody2D playerRb = playerController != null
            ? playerController.GetComponent<Rigidbody2D>()
            : null;

        if (playerRb == null)
        {
            playerRb = GetPlayerRigidbody(hitObject, playerObject);
        }

        if (playerRb == null)
        {
            Debug.LogWarning(
                $"{gameObject.name} could not apply contact pushback. " +
                $"Hit object: {(hitObject != null ? hitObject.name : "null")}, " +
                $"player object: {(playerObject != null ? playerObject.name : "null")}. " +
                "No player Rigidbody2D was found.",
                this
            );
            return;
        }

        Vector2 direction = playerRb.worldCenterOfMass - rb2d.worldCenterOfMass;
        float horizontalDirection = Mathf.Sign(direction.x);

        if (horizontalDirection == 0f)
        {
            horizontalDirection = facingDirection == 0f ? 1f : facingDirection;
        }

        Vector2 impulse = new Vector2(
            horizontalDirection * contactPushbackImpulse.x,
            contactPushbackImpulse.y
        );

        if (playerController != null)
        {
            Debug.Log(
                $"{gameObject.name} applying contact pushback through {playerController.name}. " +
                $"Hit object: {(hitObject != null ? hitObject.name : "null")}, impulse: {impulse}, " +
                $"direction: {direction}, player velocity before: {playerRb.linearVelocity}, " +
                $"simulationMode: {Physics2D.simulationMode}.",
                this
            );
            playerController.ApplyKnockback(impulse);
            return;
        }

        Debug.Log(
            $"{gameObject.name} applying fallback Rigidbody2D contact pushback to {playerRb.name}. " +
            $"Hit object: {(hitObject != null ? hitObject.name : "null")}, impulse: {impulse}, " +
            $"direction: {direction}, velocity before reset: {playerRb.linearVelocity}, " +
            $"simulationMode: {Physics2D.simulationMode}.",
            this
        );
        playerRb.linearVelocity = Vector2.zero;
        playerRb.AddForce(impulse, ForceMode2D.Impulse);
        Debug.Log(
            $"{gameObject.name} fallback contact pushback applied to {playerRb.name}. " +
            $"Velocity after AddForce: {playerRb.linearVelocity}, simulationMode: {Physics2D.simulationMode}.",
            this
        );
    }

    protected static Rigidbody2D GetPlayerRigidbody(GameObject hitObject, GameObject playerObject)
    {
        if (hitObject != null)
        {
            Rigidbody2D hitRigidbody = hitObject.GetComponentInParent<Rigidbody2D>();
            if (hitRigidbody != null)
                return hitRigidbody;
        }

        if (playerObject == null)
            return null;

        Rigidbody2D playerRigidbody = playerObject.GetComponent<Rigidbody2D>();
        if (playerRigidbody != null)
            return playerRigidbody;

        return playerObject.GetComponentInChildren<Rigidbody2D>();
    }

    protected static JonCharacterController GetPlayerController(GameObject hitObject, GameObject playerObject)
    {
        if (hitObject != null)
        {
            JonCharacterController hitController = hitObject.GetComponentInParent<JonCharacterController>();
            if (hitController != null)
                return hitController;
        }

        if (playerObject == null)
            return null;

        JonCharacterController playerController = playerObject.GetComponent<JonCharacterController>();
        if (playerController != null)
            return playerController;

        return playerObject.GetComponentInChildren<JonCharacterController>();
    }

    protected virtual void UpdateSpriteDirection()
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * facingDirection;
        transform.localScale = scale;
    }

    protected virtual void CacheHitFlashRenderers()
    {
        hitFlashRenderers = GetComponentsInChildren<SpriteRenderer>(true);
    }

    protected virtual void TriggerHitFlash()
    {
        if (hitFlashDuration <= 0f)
            return;

        Material flashMaterial = GetHitFlashMaterial();
        if (flashMaterial == null)
            return;

        if (hitFlashRenderers == null || hitFlashRenderers.Length == 0)
        {
            CacheHitFlashRenderers();
        }

        if (hitFlashRenderers == null || hitFlashRenderers.Length == 0)
            return;

        hitFlashEndTime = Time.time + hitFlashDuration;

        if (hitFlashCoroutine == null)
        {
            CacheHitFlashOriginalMaterials();
            hitFlashCoroutine = StartCoroutine(HitFlashRoutine());
            return;
        }

        SetHitFlashMaterial(flashMaterial);
    }

    protected virtual Material GetHitFlashMaterial()
    {
        if (hitFlashMaterial == null)
        {
            hitFlashMaterial = Resources.Load<Material>(HitFlashMaterialResourcePath);

            if (hitFlashMaterial == null)
            {
                Debug.LogWarning(
                    $"Missing hit flash material at Assets/Resources/{HitFlashMaterialResourcePath}.mat",
                    this
                );
            }
        }

        return hitFlashMaterial;
    }

    protected virtual void CacheHitFlashOriginalMaterials()
    {
        hitFlashOriginalRenderers = hitFlashRenderers;
        hitFlashOriginalMaterials = new Material[hitFlashRenderers.Length];

        for (int i = 0; i < hitFlashRenderers.Length; i++)
        {
            SpriteRenderer spriteRenderer = hitFlashRenderers[i];
            hitFlashOriginalMaterials[i] = spriteRenderer != null ? spriteRenderer.sharedMaterial : null;
        }
    }

    protected virtual IEnumerator HitFlashRoutine()
    {
        SetHitFlashMaterial(GetHitFlashMaterial());

        while (Time.time < hitFlashEndTime)
        {
            yield return null;
        }

        RestoreHitFlashMaterials();
        hitFlashCoroutine = null;
    }

    protected virtual void SetHitFlashMaterial(Material flashMaterial)
    {
        if (flashMaterial == null)
            return;

        foreach (SpriteRenderer spriteRenderer in hitFlashRenderers)
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.sharedMaterial = flashMaterial;
            }
        }
    }

    protected virtual void RestoreHitFlashMaterials()
    {
        if (hitFlashOriginalRenderers == null || hitFlashOriginalMaterials == null)
            return;

        int restoreCount = Mathf.Min(hitFlashOriginalRenderers.Length, hitFlashOriginalMaterials.Length);

        for (int i = 0; i < restoreCount; i++)
        {
            SpriteRenderer spriteRenderer = hitFlashOriginalRenderers[i];
            if (spriteRenderer != null)
            {
                spriteRenderer.sharedMaterial = hitFlashOriginalMaterials[i];
            }
        }

        hitFlashOriginalRenderers = null;
        hitFlashOriginalMaterials = null;
    }
}
