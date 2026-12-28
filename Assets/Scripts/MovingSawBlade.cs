using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingSawBlade : EnemyBase
{
    [Header("Saw Rotation")]
    public Vector3 rotationSpeed = new Vector3(0, 0, 90);

    [Header("Movement")]
    [Tooltip("How fast the saw blade moves, in world units per second.")]
    public float speed = 2f;

    [Tooltip("How close the saw blade must get to a waypoint before moving to the next one.")]
    public float arrivalDistance = 0.02f;

    [Header("Hazard Response")]
    [SerializeField] private Vector2 respawnOffset = Vector2.zero;
    [SerializeField] private float teleportDelay = 0.5f;

    [Tooltip("Move the saw blade to Waypoint 1 immediately when play starts.")]
    public bool snapToFirstWaypointOnStart = false;

    [Header("Waypoints")]
    [Tooltip("First waypoint in the travel cycle.")]
    public Transform waypoint1;

    [Tooltip("Second waypoint in the travel cycle.")]
    public Transform waypoint2;

    [Tooltip("Third waypoint in the travel cycle.")]
    public Transform waypoint3;

    [Tooltip("Fourth waypoint in the travel cycle.")]
    public Transform waypoint4;

    [Tooltip("Fifth waypoint in the travel cycle.")]
    public Transform waypoint5;

    private const int MaxWaypointCount = 5;

    private readonly Vector2[] cachedWaypointPositions = new Vector2[MaxWaypointCount];
    private readonly bool[] cachedWaypointIsAssigned = new bool[MaxWaypointCount];
    private readonly HashSet<Rigidbody2D> passengerRigidbodies = new HashSet<Rigidbody2D>();
    private readonly List<Rigidbody2D> passengerRemovalBuffer = new List<Rigidbody2D>();
    private readonly Dictionary<JonCharacterController, float> nextAllowedDamageTimes =
        new Dictionary<JonCharacterController, float>();
    private int currentWaypointIndex;

    protected override void Awake()
    {
        base.Awake();
        hp = Mathf.Max(hp, 1);
        contactDamage = 1;
        coinDropCount = 0;
        ConfigureRigidbody();
        CacheWaypointPositions();
        if(gameObject.scene.name=="Castle3"&&name=="Sawblade")CreateReturnLesson();

        currentWaypointIndex = GetFirstValidWaypointIndex();

        if (snapToFirstWaypointOnStart && currentWaypointIndex >= 0)
        {
            Vector2 waypointPosition = GetWaypointPosition(currentWaypointIndex);
            rb2d.position = waypointPosition;
            transform.position = new Vector3(waypointPosition.x, waypointPosition.y, transform.position.z);
            currentWaypointIndex = GetNextValidWaypointIndex(currentWaypointIndex);
        }
    }

    // One original readable sign for the mandatory reverse passage. No
    // change to hazard hitbox, damage, movement, collision or reset.
    void CreateReturnLesson()
    {
        var ob=new GameObject("First Stack returning saw lesson");
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(ob,gameObject.scene);
        ob.transform.position=new Vector3(-66.5f,7.3f,0);
        var label=ob.AddComponent<TMPro.TextMeshPro>();
        label.text="<color=#F3C77A><b>OVER THE BLADE</b></color>\n<size=78%>Hold jump, then down-strike to bounce.\nQ / down + attack.</size>";
        label.fontSize=3.7f;label.alignment=TMPro.TextAlignmentOptions.Center;label.rectTransform.sizeDelta=new Vector2(12,2.3f);label.color=new Color(.9f,.9f,.84f);
        var renderer=label.GetComponent<MeshRenderer>();renderer.sortingLayerName="Ground Structure";renderer.sortingOrder=6;
    }
    private void Reset()
    {
        ConfigureRigidbody();
    }

    private void OnValidate()
    {
        speed = Mathf.Max(0f, speed);
        arrivalDistance = Mathf.Max(0.001f, arrivalDistance);
        teleportDelay = Mathf.Max(0f, teleportDelay);
    }

    protected override void FixedUpdate()
    {
        if (isDead || rb2d == null || speed <= 0f)
            return;

        currentWaypointIndex = GetValidWaypointIndex(currentWaypointIndex);

        if (currentWaypointIndex < 0)
            return;

        Vector2 targetPosition = GetWaypointPosition(currentWaypointIndex);
        Vector2 previousPosition = rb2d.position;
        Vector2 nextPosition = Vector2.MoveTowards(
            previousPosition,
            targetPosition,
            speed * Time.fixedDeltaTime
        );
        Vector2 platformDelta = nextPosition - previousPosition;

        rb2d.MovePosition(nextPosition);
        MovePassengers(platformDelta);

        if (Vector2.Distance(nextPosition, targetPosition) <= arrivalDistance)
        {
            currentWaypointIndex = GetNextValidWaypointIndex(currentWaypointIndex);
        }
    }

    protected override void Update()
    {
        base.Update();
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }

    public override void TakeDamage(int amount)
    {
        // Saw blades are permanent hazards and ignore incoming damage.
    }

    protected override void Die()
    {
        hp = Mathf.Max(hp, 1);
        isDead = false;
    }

    private void ConfigureRigidbody()
    {
        Rigidbody2D sawRigidbody = rb2d != null ? rb2d : GetComponent<Rigidbody2D>();

        if (sawRigidbody == null)
            return;

        sawRigidbody.bodyType = RigidbodyType2D.Kinematic;
        sawRigidbody.gravityScale = 0f;
        sawRigidbody.freezeRotation = true;
    }

    private int GetValidWaypointIndex(int index)
    {
        if (IsWaypointAssigned(index))
            return index;

        return GetFirstValidWaypointIndex();
    }

    private int GetFirstValidWaypointIndex()
    {
        for (int i = 0; i < MaxWaypointCount; i++)
        {
            if (IsWaypointAssigned(i))
                return i;
        }

        return -1;
    }

    private int GetNextValidWaypointIndex(int currentIndex)
    {
        for (int offset = 1; offset <= MaxWaypointCount; offset++)
        {
            int nextIndex = (currentIndex + offset) % MaxWaypointCount;

            if (IsWaypointAssigned(nextIndex))
                return nextIndex;
        }

        return -1;
    }

    private void CacheWaypointPositions()
    {
        for (int i = 0; i < MaxWaypointCount; i++)
        {
            Transform waypoint = GetWaypoint(i);
            cachedWaypointIsAssigned[i] = waypoint != null;

            if (waypoint != null)
            {
                cachedWaypointPositions[i] = waypoint.position;
            }
        }
    }

    private bool IsWaypointAssigned(int index)
    {
        return index >= 0 &&
            index < MaxWaypointCount &&
            cachedWaypointIsAssigned[index];
    }

    private Transform GetWaypoint(int index)
    {
        switch (index)
        {
            case 0:
                return waypoint1;
            case 1:
                return waypoint2;
            case 2:
                return waypoint3;
            case 3:
                return waypoint4;
            case 4:
                return waypoint5;
            default:
                return null;
        }
    }

    private Vector2 GetWaypointPosition(int index)
    {
        return IsWaypointAssigned(index)
            ? cachedWaypointPositions[index]
            : transform.position;
    }

    private void MovePassengers(Vector2 platformDelta)
    {
        if (platformDelta == Vector2.zero || passengerRigidbodies.Count == 0)
            return;

        passengerRemovalBuffer.Clear();

        foreach (Rigidbody2D passengerRigidbody in passengerRigidbodies)
        {
            if (passengerRigidbody == null)
            {
                passengerRemovalBuffer.Add(passengerRigidbody);
                continue;
            }

            passengerRigidbody.position = new Vector2(
                passengerRigidbody.position.x + platformDelta.x,
                passengerRigidbody.position.y
            );
        }

        foreach (Rigidbody2D passengerRigidbody in passengerRemovalBuffer)
        {
            passengerRigidbodies.Remove(passengerRigidbody);
        }
    }

    private void TrackPassenger(Collision2D collision)
    {
        if (collision.rigidbody == null || collision.rigidbody == rb2d||GetPlayerController(collision)!=null)
            return;

        passengerRigidbodies.Add(collision.rigidbody);
    }

    private void HandleHazardCollision(Collision2D collision)
    {
        JonCharacterController playerController = GetPlayerController(collision);
        if (playerController == null)
            return;

        if (nextAllowedDamageTimes.TryGetValue(playerController, out float nextAllowedTime) &&
            Time.time < nextAllowedTime)
        {
            return;
        }

        nextAllowedDamageTimes[playerController] =
            Time.time + Mathf.Max(contactDamageCooldown, teleportDelay);

        playerController.RecoverFromEnvironmentalHazard(this,contactDamage,respawnOffset);
    }

    private static JonCharacterController GetPlayerController(Collision2D collision)
    {
        if (collision == null)
            return null;

        if (TryGetPlayerController(collision.rigidbody, out JonCharacterController rigidbodyController))
            return rigidbodyController;

        if (TryGetPlayerController(collision.otherRigidbody, out JonCharacterController otherRigidbodyController))
            return otherRigidbodyController;

        if (TryGetPlayerController(collision.collider, out JonCharacterController colliderController))
            return colliderController;

        if (TryGetPlayerController(collision.otherCollider, out JonCharacterController otherColliderController))
            return otherColliderController;

        return null;
    }

    private static bool TryGetPlayerController(Rigidbody2D body, out JonCharacterController playerController)
    {
        playerController = body != null ? body.GetComponent<JonCharacterController>() : null;
        return playerController != null;
    }

    private static bool TryGetPlayerController(Collider2D collider, out JonCharacterController playerController)
    {
        playerController = collider != null ? collider.GetComponentInParent<JonCharacterController>() : null;
        return playerController != null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;

        Vector3 previousPoint = Vector3.zero;
        Vector3 firstPoint = Vector3.zero;
        bool hasPreviousPoint = false;
        bool hasFirstPoint = false;

        for (int i = 0; i < MaxWaypointCount; i++)
        {
            Transform waypoint = GetWaypoint(i);

            if (waypoint == null)
                continue;

            Vector3 waypointPosition = waypoint.position;
            Gizmos.DrawWireSphere(waypointPosition, 0.15f);

            if (!hasFirstPoint)
            {
                firstPoint = waypointPosition;
                hasFirstPoint = true;
            }

            if (hasPreviousPoint)
            {
                Gizmos.DrawLine(previousPoint, waypointPosition);
            }

            previousPoint = waypointPosition;
            hasPreviousPoint = true;
        }

        if (hasFirstPoint && hasPreviousPoint && firstPoint != previousPoint)
        {
            Gizmos.DrawLine(previousPoint, firstPoint);
        }
    }

    protected override void OnCollisionEnter2D(Collision2D collision)
    {
        HandleHazardCollision(collision);
        TrackPassenger(collision);
    }

    protected override void OnCollisionStay2D(Collision2D collision)
    {
        HandleHazardCollision(collision);
        TrackPassenger(collision);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.rigidbody == null)
            return;

        passengerRigidbodies.Remove(collision.rigidbody);
    }
}

