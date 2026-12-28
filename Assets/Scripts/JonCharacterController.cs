using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

public class JonCharacterController : MonoBehaviour
{
    [Header("Movement Parameters")]
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float jumpSustainTime = 0.11f;
    [SerializeField] private float minimumJumpCutTime = 0.05f;
    [SerializeField] private float doubleJumpSpeedMultiplier = 1f;
    [SerializeField] private float groundedRecheckDelay = 0.08f;
    [SerializeField][Range(0.05f, 1f)] private float airHangGravityMultiplier = 0.45f;
    [SerializeField] private float airHangGravityRestoreRate = 8f;
    [SerializeField] private float dashSpeed = 10f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 0.5f;
    [SerializeField] private float dashAirCarryDecay = 4f;
    [SerializeField] private float dashHeldSpeedMultiplier = 2f;
    [SerializeField][Range(0f, 1f)] private float dashHeldInputThreshold = 0.5f;
    //[SerializeField] private float dashHeldGroundedCarryTime = 0.25f;
    [SerializeField] private float jumpCutMultiplier = .5f;
    [SerializeField] private float maxFallSpeed = 20f;
    [SerializeField] private float coyoteTime = 0.3f;
    [SerializeField] private float jumpBufferTime = 0.15f;
    private bool doubleJumpAvailable = true; // Tracks if the player can still double jump
    private bool airDashAvailable = true; // Tracks if the player can still air dash
    // Second Wind is an additional, rising midair burst granted by the later flight harness.
    private bool secondWindAvailable = true, secondWindRequested, isSecondWindBurst;
    [SerializeField, Min(.05f)] private float secondWindDuration = .18f;
    [SerializeField, Min(0f)] private float secondWindRiseSpeed = 5.5f;
    [SerializeField, Min(.1f)] private float secondWindHorizontalMultiplier = 1.2f;
    [SerializeField] private bool canDash = true; // For if the player can air dash or not, set in inspector
    [SerializeField] private bool canDoubleJump = true;//for if the player can double jump or not, set in inspector
    [SerializeField] private bool canWallJump = true;//for if the player can wall jump or not, set in inspector
    private Rigidbody2D rb;
    public bool CanDash
    {
        get => canDash;
        set
        {
            canDash = value;
            airDashAvailable = value;
        }
    }

    public bool CanDoubleJump
    {
        get => canDoubleJump;
        set
        {
            canDoubleJump = value;
            doubleJumpAvailable = value;
        }
    }

    public bool CanWallJump
    {
        get => canWallJump;
        set => canWallJump = value;
    }

    public bool IsDashing => isDashing;
    public bool HasSecondWind => PlayerData.HasInventoryItem(PlayerData.SecondWindItemName);
    public bool SecondWindAvailable => HasSecondWind && secondWindAvailable;
    public bool IsSecondWindBurst => isSecondWindBurst;

    public bool isGrounded { get; private set; }
    private float canBeGroundedTime = 0f;
    //private float delayBeforeGrounded = 0.2f;

    [Header("Run Dust")]
    [Tooltip("Prefab template to spawn under the hero at runtime.")]
    [SerializeField] private ParticleSystem runDustParticlePrefab;
    [Tooltip("Optional live scene instance. Leave empty when using a prefab template.")]
    [SerializeField] private ParticleSystem runDustParticles;
    [SerializeField] private Vector2 runDustLocalOffset = new Vector2(0f, -0.55f);
    [SerializeField] private float runDustMinSpeed = 0.25f;
    [SerializeField] private float runDustParticlesPerSecond = 24f;
    [SerializeField] private float runDustStartLifetime = 0.28f;
    [SerializeField] private float runDustStartSize = 0.18f;
    [SerializeField] private Color runDustColor = new Color(0.8f, 0.76f, 0.65f, 0.55f);
    private float runDustEmissionAccumulator;

    [Header("Melee Attack")]
    [SerializeField] private Vector2 attackBoxSize = new Vector2(1.25f, 0.85f);
    [SerializeField] private Vector2 attackBoxOffset = new Vector2(0.9f, 0f);

    [SerializeField] private LayerMask attackLayerMask;
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private int energyGainPerSuccessfulHit = 1;
    [SerializeField] private Vector2 attackPushbackImpulse = new Vector2(4f, 1.5f);
    [SerializeField] private float attackDuration = 1f;
    [SerializeField] private float attackHitDelay = 0f;
    [SerializeField] private GameObject attackSlashEffect;

    [Header("Attack Audio")]
    [SerializeField] private AudioClip[] attackVoiceClips;
    [SerializeField] private AudioSource attackVoiceAudioSource;

    [Header("Pogo Parameters")]
    //[SerializeField] private float pogoForce = 10f;
    [SerializeField] private float pogoDuration = 1.5f;
    //[SerializeField] private float pogoAttackDelay = 0.5f;
    [SerializeField] private Vector2 pogoAttackBoxSize = new Vector2(1.25f, 0.85f);
    [SerializeField] private Vector2 pogoAttackBoxOffset = new Vector2(0f, -2f);
    [SerializeField] private float pogoBounceCooldown = 0.2f;
    [SerializeField] private GameObject pogoSlashEffect;
    private float nextPogoBounceTime;

    [Header("UpSlash Parameters")]
    [SerializeField] private float UpSlashDuration = .5f;
    [SerializeField] private Vector2 upSlashBoxSize = new Vector2(1.25f, 0.85f);
    [SerializeField] private Vector2 upSlashBoxOffset = new Vector2(0f, 2f);
    //[SerializeField] private float upSlashCooldown = 0.5f;
    [SerializeField] private GameObject upSlashEffect;

    [Header("Hit State")]
    [SerializeField] private float gettingHitDuration = 1f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheckTransform;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;
    [Header("Wall Jump")]
    [SerializeField] private float wallCheckDistance = 0.1f;
    [SerializeField][Range(0.25f, 1f)] private float wallCheckHeightMultiplier = 0.8f;
    [SerializeField] private float wallContactGraceTime = 0.15f;
    [SerializeField] private Vector2 wallJumpImpulse = new Vector2(6f, 5f);
    [SerializeField] private float wallJumpMovementLockTime = 0.15f;
    [SerializeField] private float sameWallJumpLockTime = 0.2f;
    [SerializeField] private float wallSlideMaxFallSpeed = 3f;
    [Header("Ledge Grab")]
    [SerializeField] private bool canLedgeGrab = true;
    [SerializeField] private LayerMask ledgeGrabLayer;
    [SerializeField] private bool ledgeGrabRequiresForwardInput = true;
    [SerializeField] private bool ledgeGrabAutoPullUpWhenPressingForward = true;
    [SerializeField][Range(0f, 1f)] private float ledgeGrabInputThreshold = 0.2f;
    [SerializeField] private float ledgeGrabDashVelocityThreshold = 0.1f;
    [SerializeField] private float ledgeGrabForwardDistance = 0.45f;
    [SerializeField][Range(0.1f, 0.9f)] private float ledgeGrabWallRayHeight = 0.55f;
    [SerializeField][Range(0.5f, 1f)] private float ledgeGrabClearRayHeight = 0.9f;
    [SerializeField] private float ledgeTopProbeHeight = 0.4f;
    [SerializeField] private float ledgeTopRayDistance = 1.1f;
    [SerializeField] private float ledgeTopProbeInset = 0.08f;
    [SerializeField] private float ledgeTopProbeSpacing = 0.4f;
    [SerializeField] private float ledgeTopHeightTolerance = 0.1f;
    [SerializeField] private float ledgeHangHorizontalOffset = 0.05f;
    [SerializeField] private float ledgeHangVerticalOffset = 0.12f;
    [SerializeField] private float ledgePullUpForwardOffset = 0.12f;
    [SerializeField] private float ledgePullUpGroundClearance = 0.03f;
    [SerializeField] private float ledgePullUpDuration = 0.16f;
    [SerializeField] private float LedgeClingMinumHangTime = 0.08f;
    [SerializeField] private float ledgeRegrabCooldown = 0.18f;
    [SerializeField] private float ledgeGrabMaxUpwardSpeed = 0.75f;
    [SerializeField][Range(0.1f, 1f)] private float ledgeTopNormalMinY = 0.65f;
    [SerializeField] private float ledgeClearanceSkin = 0.04f;
    private bool jumpRequested, dashRequested, attackRequested, isDashing, jumpcutRequested, pogoRequested, upSlashRequested;
    private bool isDashButtonHeld;
    private bool isDashSpeedBoostActive;
    private bool isDashSpeedBoostArmed;
    private float dashDirection = 1f;
    private float dashSpeedBoostDirection = 1f;
    //private bool dashSpeedBoostWentAirborne;
    private float dashSpeedBoostGroundedSince = float.NegativeInfinity;
    private float nextDashTime;
    private float jumpBufferExpireTime = float.NegativeInfinity;
    private float lastGroundedTime = float.NegativeInfinity;
    private float defaultGravityScale = 3f;
    private bool isJumpSustaining;
    private float jumpSustainEndTime = float.NegativeInfinity;
    private float earliestJumpCutTime = float.NegativeInfinity;
    private bool didAirHang;
    private Vector3 lastGroundedPosition;
    private bool hasLastGroundedPosition;
    private readonly List<Vector3> hazardSafeGround = new List<Vector3>(48);
    private float nextSafeGroundSample;
    private float nextHazardRecovery;
    private float nextHazardDamage;
    public int EnvironmentalRecoveryCount { get; private set; }
    private Vector3 localScale;
    private Collider2D bodyCollider;
    private bool isTouchingWallLeft;
    private bool isTouchingWallRight;
    private bool isWallSliding;
    private float lastWallContactTime = float.NegativeInfinity;
    private int lastWallContactDirection;
    private int lastWallJumpedFromDirection;
    private float sameWallJumpLockUntil = float.NegativeInfinity;
    private float wallJumpMovementLockUntil = float.NegativeInfinity;
    private bool isLedgeGrabbing;
    private bool isLedgePullingUp;
    private int ledgeGrabDirection;
    private Vector2 ledgeHangPosition;
    private Vector2 ledgeClimbTargetPosition;
    private float ledgeGrabStartedTime = float.NegativeInfinity;
    private float ledgeGrabDisabledUntil = float.NegativeInfinity;
    private Coroutine dashCoroutine;
    private Coroutine ledgePullUpCoroutine;
    private MovingPlatform2D ledgePassengerMovingPlatform;
    private CircularMovingPlatform2D ledgePassengerCircularMovingPlatform;
    private Vector2 ledgePassengerPlatformPosition;


    private Vector2 movementVector;
    private readonly List<DecayingMovementVelocity> extraHorizontalMovementVelocities = new List<DecayingMovementVelocity>();
    private bool isAttacking;
    private bool isPogoing;
    private bool isJumping = false;
    private bool isAttackHitActive;
    public bool isDead;
    public bool isGettingHit { get; private set; }
    private bool isUpSlashing;
    private Coroutine gettingHitCoroutine;

    public Animator animator;
    [Header("Animation")]
    [SerializeField] private float animationCrossFadeDuration = 0f;
    [SerializeField] private float idleWalkAnimationThreshold = 0.03f;
    [SerializeField] private float walkRunAnimationThreshold = 0.5f;
    [SerializeField] private float jumpStallAnimationVelocityThreshold = 3f;
    [SerializeField] private string idleAnimationState = "idle";
    [SerializeField] private string walkAnimationState = "Walk";
    [SerializeField] private string runAnimationState = "Run";
    [SerializeField] private string jumpUpAnimationState = "JumpUp";
    [SerializeField] private string jumpStallAnimationState = "JumpStall";
    [SerializeField] private string jumpFallAnimationState = "JumpFall";
    [SerializeField] private string attackAnimationState = "Attack";
    [SerializeField] private string pogoAnimationState = "Pogo";
    [SerializeField] private string upSlashAnimationState = "Attack";
    [SerializeField] private string takingDamageAnimationState = "TakingDamage";
    [SerializeField] private string ledgeHangAnimationState = "LedgeHang";
    [SerializeField] private string spellCastAnimationState = "Spellcast";
    [SerializeField] private string deathAnimationState = "Death";
    private string currentAnimationState;
    // Presentation-only transition tracking. Never writes movement, input,
    // collision, attack state, player data or ability timing.
    private bool landVisualPrimed,landWasGround;
    private int landLastDirection;
    private float landFallSpeed,landVisualUntil,nextLandLook;
    private string landVisualState;
    private bool isSpellCasting;
    public bool IsHealingSpellCasting=>isSpellCasting;
    private bool SpellCastRequested;

    [Header("Spell")]
    [SerializeField] private int spellEnergyCost = 5;
    [SerializeField] private AudioClip insufficientSpellEnergyClip;
    public GameObject SpellPrefab;

    [Header("Swimming Parameters")]
    [SerializeField] private float swimSpeed = 5f;
    [SerializeField] private float swimAcceleration = 35f;
    [SerializeField] private float swimDeceleration = 25f;
    [SerializeField] private float sprintSwimSpeed = 8f;
    [SerializeField] private float sprintSwimAcceleration = 24f;
    [SerializeField] private float sprintBurstSwimSpeed = 10f;
    [SerializeField] private float sprintBurstSwimDuration = 0.12f;
    [SerializeField] private float sprintEndSwimAcceleration = 18f;
    [SerializeField][Range(0f, 1f)] private float swimInputThreshold = 0.1f;
    [SerializeField] private float swimJumpReentryDelay = 0.08f;
   // [SerializeField] private float buoyancy = 6f;
    [SerializeField] private float waterDrag = 3f;
    public bool isSwimming;
    private float normalDrag;
    private bool wasSwimming;
    private bool isSwimSprinting;
    private bool swimSprintRequested;
    private bool decelerateFromSwimSprint;
    private float currentSwimSpeed;
    private float currentSwimVerticalSpeed;
    private bool allowVerticalSwimming;
    private float swimSprintDirection = 1f;
    private float swimSprintBurstEndTime = float.NegativeInfinity;
    private float swimReentryDisabledUntil = float.NegativeInfinity;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        attackVoiceAudioSource = attackVoiceAudioSource != null ? attackVoiceAudioSource : GetComponent<AudioSource>();

        //        Debug.Log("Rigidbody2D component found: " + rb);
        defaultGravityScale = rb.gravityScale;
        normalDrag = rb.linearDamping;
        rb.freezeRotation = true;
        lastGroundedPosition = transform.position;
        hasLastGroundedPosition = true;
        SetupRunDustParticles();
        SyncAbilityUnlocksFromInventory();

        if (attackLayerMask == 0)
        {
            attackLayerMask = LayerMask.GetMask("Player", "NPCs", "Enemy", "Boss");
        }
    }

    private void SyncAbilityUnlocksFromInventory()
    {
        CanDash = PlayerData.HasInventoryItem(PlayerData.DashPickupItemName);
        CanDoubleJump = PlayerData.HasInventoryItem(PlayerData.DoubleJumpPickupItemName);
        CanWallJump = PlayerData.HasInventoryItem(PlayerData.WallJumpPickupItemName);
    }

    public void Move(Vector2 move)
    {
        movementVector = new Vector2(
            Mathf.Clamp(move.x, -1f, 1f),
            Mathf.Clamp(move.y, -1f, 1f)
        );

        if (Mathf.Abs(movementVector.x) < 0.01f)
        {
            movementVector.x = 0f;
        }

        if (Mathf.Abs(movementVector.y) < 0.01f)
        {
            movementVector.y = 0f;
        }

        //Debug.Log("Move input from character controller: " + move);
    }

    private void SetupRunDustParticles()
    {
        ParticleSystem runDustTemplate = null;
        if (runDustParticles != null && !runDustParticles.gameObject.scene.IsValid())
        {
            runDustTemplate = runDustParticles;
            runDustParticles = null;
        }

        if (runDustParticles == null)
        {
            runDustTemplate = runDustTemplate != null ? runDustTemplate : runDustParticlePrefab;
            if (runDustTemplate != null)
            {
                runDustParticles = Instantiate(runDustTemplate, transform);
                runDustParticles.name = runDustTemplate.name;
                runDustParticles.transform.localPosition = runDustLocalOffset;
            }
            else
            {
                GameObject dustObject = new GameObject("Run Dust Particles");
                dustObject.transform.SetParent(transform, false);
                dustObject.transform.localPosition = runDustLocalOffset;
                runDustParticles = dustObject.AddComponent<ParticleSystem>();
            }
        }
        else
        {
            if (runDustParticles.transform.parent != transform)
            {
                runDustParticles.transform.SetParent(transform, false);
            }

            runDustParticles.transform.localPosition = runDustLocalOffset;
        }

        ParticleSystem.MainModule main = runDustParticles.main;
        main.loop = true;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startSpeed = 0f;
        main.startLifetime = runDustStartLifetime;
        main.startSize = runDustStartSize;
        main.startColor = runDustColor;
        main.gravityModifier = 0.15f;

        ParticleSystem.EmissionModule emission = runDustParticles.emission;
        emission.enabled = true;
        emission.rateOverTime = 0f;

        ParticleSystem.ShapeModule shape = runDustParticles.shape;
        shape.enabled = false;

        ParticleSystem.ColorOverLifetimeModule colorOverLifetime = runDustParticles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient fadeGradient = new Gradient();
        fadeGradient.SetKeys(
            new[]
            {
                new GradientColorKey(runDustColor, 0f),
                new GradientColorKey(runDustColor, 1f)
            },
            new[]
            {
                new GradientAlphaKey(runDustColor.a, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(fadeGradient);

        ParticleSystemRenderer renderer = runDustParticles.GetComponent<ParticleSystemRenderer>();
        // Material defaultParticleMaterial = Resources.GetBuiltinResource<Material>("Default-ParticleSystem.mat");
        // if (defaultParticleMaterial != null)
        // {
        //     renderer.sharedMaterial = defaultParticleMaterial;
        // }

        renderer.sortingLayerName = "Foreground";
        renderer.sortingOrder = 2;

        runDustParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private void UpdateRunDustEffect()
    {
        if (!ShouldPlayRunDustEffect())
        {
            StopRunDustEffect();
            return;
        }

        if (!runDustParticles.isPlaying)
        {
            runDustParticles.Play();
        }

        float speedPercent = Mathf.Clamp01(Mathf.Abs(rb.linearVelocity.x) / Mathf.Max(0.01f, movementSpeed));
        runDustEmissionAccumulator += runDustParticlesPerSecond * speedPercent * Time.fixedDeltaTime;

        int particleCount = Mathf.Min(4, Mathf.FloorToInt(runDustEmissionAccumulator));
        if (particleCount <= 0)
        {
            return;
        }

        runDustEmissionAccumulator -= particleCount;

        for (int i = 0; i < particleCount; i++)
        {
            EmitRunDustParticle();
        }
    }

    private bool ShouldPlayRunDustEffect()
    {
        return runDustParticles != null &&
            isGrounded &&
            !isSwimming &&
            !isDashing &&
            !isAttacking &&
            !isGettingHit &&
            !isLedgeGrabbing &&
            !isLedgePullingUp &&
            Mathf.Abs(rb.linearVelocity.x) >= runDustMinSpeed;
    }

    private void EmitRunDustParticle()
    {
        float horizontalDirection = Mathf.Sign(rb.linearVelocity.x);
        if (horizontalDirection == 0f)
        {
            horizontalDirection = GetSpriteFacingDirection();
        }

        Vector3 emitPosition = transform.TransformPoint(runDustLocalOffset);
        emitPosition.x += Random.Range(-0.08f, 0.08f);
        emitPosition.y += Random.Range(-0.02f, 0.03f);

        ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams
        {
            position = emitPosition,
            velocity = new Vector3(
                -horizontalDirection * Random.Range(0.45f, 1.2f),
                Random.Range(0.15f, 0.55f),
                0f
            ),
            startLifetime = Random.Range(runDustStartLifetime * 0.75f, runDustStartLifetime * 1.25f),
            startSize = Random.Range(runDustStartSize * 0.75f, runDustStartSize * 1.35f),
            startColor = runDustColor,
            rotation = Random.Range(0f, 360f)
        };

        runDustParticles.Emit(emitParams, 1);
    }

    private void StopRunDustEffect()
    {
        runDustEmissionAccumulator = 0f;

        if (runDustParticles != null && runDustParticles.isPlaying)
        {
            runDustParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    private void OnDisable()
    {
        BossRewardUpgrades.EndHealing(this);isSpellCasting=false;
        StopRunDustEffect();
        DetachFromLedgePassengerPlatform();

        if (rb != null && wasSwimming)
        {
            isSwimming = false;
            EndSwimming();
            wasSwimming = false;
        }
    }

    // Update is called once per frame
    void Update()
    {


        if (animator == null)
            return;

        float xSpeedAbs = isSwimming
            ? Mathf.Abs(rb.linearVelocity.x) / Mathf.Max(0.01f, swimSpeed)
            : Mathf.Abs(movementVector.x);

        UpdateLandVisualTransitions(xSpeedAbs);
        SyncAnimatorParameters(xSpeedAbs);
        CrossFadeToAnimatorState(GetTargetAnimationState(xSpeedAbs));

    }


    private void UpdateLandVisualTransitions(float input)
    {
        bool ground=isGrounded&&!isSwimming;int direction=input>idleWalkAnimationThreshold?(movementVector.x>0?1:-1):0;
        bool free=!isDead&&!isGettingHit&&!isPogoing&&!isAttacking&&!isUpSlashing&&!isSpellCasting&&!isDashing&&!isLedgeGrabbing&&!isLedgePullingUp&&!isSwimming;
        if(!landVisualPrimed){landVisualPrimed=true;landWasGround=ground;landLastDirection=direction;nextLandLook=Time.time+4.5f;return;}
        if(!ground||!free)
        {
            landVisualUntil=0;nextLandLook=Time.time+4.5f;
            if(!ground&&!isSwimming)landFallSpeed=Mathf.Min(landFallSpeed,rb.linearVelocity.y);
            else if(isSwimming)landFallSpeed=0;
        }
        else
        {
            // Real contact first, then direction changes; no animation can
            // keep movement or attack input from reaching the controller.
            if(!landWasGround&&landFallSpeed<-.65f)SetLandVisual("LandBrace",.20f);
            else if(landWasGround&&direction!=0&&landLastDirection!=0&&direction!=landLastDirection)SetLandVisual("TurnPlant",.167f);
            else if(landWasGround&&direction!=0&&landLastDirection==0)SetLandVisual("StrideStart",.167f);
            else if(landWasGround&&direction==0&&landLastDirection!=0)SetLandVisual("StrideBrake",.20f);
            else if(direction==0&&landLastDirection==0&&Time.time>=nextLandLook&&Time.time>=landVisualUntil)
            {SetLandVisual("IdleLook",1.0f);nextLandLook=Time.time+6f;}
            landFallSpeed=0;
            if(direction!=0||landLastDirection!=0)nextLandLook=Time.time+4.5f;
        }
        landWasGround=ground;landLastDirection=direction;
    }
    private void SetLandVisual(string state,float seconds){landVisualState=state;landVisualUntil=Time.time+seconds;}

    private void SyncAnimatorParameters(float xSpeedAbs)
    {
        animator.SetFloat("xSpeedABS", xSpeedAbs);
        animator.SetFloat("ySpeed", rb.linearVelocity.y);
        animator.SetBool("isGrounded", isGrounded);
        animator.SetBool("isAttacking", isAttacking);
        animator.SetBool("isGettingHit", isGettingHit);
        animator.SetBool("isDashing", isDashing);
        animator.SetBool("isPogoing", isPogoing);
        animator.SetBool("isUpSlashing", isUpSlashing);
        animator.SetBool("isLedgeGrabbing", isLedgeGrabbing);
        animator.SetBool("isLedgePullingUp", isLedgePullingUp);
        animator.SetBool("isSwimming", isSwimming);
        animator.SetBool("isSpellCasting", isSpellCasting);
    }

    private string GetTargetAnimationState(float xSpeedAbs)
    {
        if (isDead)
        {
            return HasNativeAction("DeathHold") ? "DeathHold" : deathAnimationState;
        }
        if (isGettingHit)
        {
            return HasNativeAction("HurtRecoil") ? "HurtRecoil" : takingDamageAnimationState;
        }

        if (isPogoing)
        {
            return HasNativeAction("PogoCut") ? "PogoCut" : pogoAnimationState;
        }

        if (isAttacking)
        {
            return HasNativeAction("SwordFollow") ? "SwordFollow" : attackAnimationState;
        }

        if (isUpSlashing)
        {
            return HasNativeAction("UpwardCut") ? "UpwardCut" : upSlashAnimationState;
        }



        if (isLedgeGrabbing)
        {
            return HasNativeAction("LedgeHold") ? "LedgeHold" : ledgeHangAnimationState;
        }

        if (isSpellCasting)
        {
            return HasNativeAction("HealFocus") ? "HealFocus" : spellCastAnimationState;
        }

        // Visual-only native states follow existing action flags. The authored
        // motion never controls a Rigidbody, collider or gameplay timer.
        if (isLedgePullingUp && HasNativeAction("LedgeClimb")) return "LedgeClimb";
        if (isDashing && !isSwimming)
        {
            string dashPose = isSecondWindBurst ? "SecondWindPose" : "DashPose";
            if (HasNativeAction(dashPose)) return dashPose;
        }
        if (!isGrounded && !isSwimming && Time.time < wallJumpMovementLockUntil && HasNativeAction("WallKick")) return "WallKick";
        if (isWallSliding && !isSwimming && HasNativeAction("WallSlide")) return "WallSlide";

        // Swim visuals are chosen from actual swim movement; collision,
        // swimming acceleration, abilities and attack precedence stay unchanged.
        if (isSwimming)
        {
            float h=Mathf.Abs(currentSwimSpeed),v=Mathf.Abs(currentSwimVerticalSpeed);
            string swim=isSwimSprinting?"SwimSprint":v>.25f&&v>h*.8f?(currentSwimVerticalSpeed>0?"SwimRise":"SwimDive"):h>.25f?"SwimStroke":"SwimTread";
            if(animator!=null&&animator.HasState(0,Animator.StringToHash("Base Layer."+swim)))return swim;
        }

        if (!isGrounded)
        {
            if (rb.linearVelocity.y > jumpStallAnimationVelocityThreshold)
            {
                return jumpUpAnimationState;
            }

            if (rb.linearVelocity.y < -jumpStallAnimationVelocityThreshold)
            {
                return jumpFallAnimationState;
            }

            return jumpStallAnimationState;
        }

        if(!isSwimming&&isGrounded&&Time.time<landVisualUntil&&!string.IsNullOrEmpty(landVisualState)&&HasNativeAction(landVisualState))return landVisualState;

        if (xSpeedAbs > walkRunAnimationThreshold)
        {
            return runAnimationState;
        }

        if (xSpeedAbs > idleWalkAnimationThreshold)
        {
            return walkAnimationState;
        }

        return idleAnimationState;
    }

    private bool HasNativeAction(string state) => animator != null && animator.HasState(0, Animator.StringToHash("Base Layer." + state));

    private void CrossFadeToAnimatorState(string animationState)
    {
        if (string.IsNullOrEmpty(animationState))
        {
            animationState = idleAnimationState;
        }

        if (string.IsNullOrEmpty(animationState) || animationState == currentAnimationState)
        {
            return;
        }

        animator.CrossFade(animationState, Mathf.Max(0f, animationCrossFadeDuration), 0);
        currentAnimationState = animationState;
    }




    void FixedUpdate()
    {
        doGroundCheck();
        RecordHazardSafeGround();
        doWallCheck();
        UpdateDecayingHorizontalMovementVelocities();
        SyncSwimmingState();

        if (isLedgePullingUp)
        {
            StopRunDustEffect();
            return;
        }

        if (isLedgeGrabbing)
        {
            if (UpdateLedgeGrabState())
            {
                StopRunDustEffect();
                return;
            }
        }
        else if (TryStartLedgeGrab())
        {
            StopRunDustEffect();
            return;
        }


        if (pogoRequested && !isGettingHit)
        {

            pogoRequested = false;
            attackRequested = false; // Cancel attack if pogo is performed
            upSlashRequested = false; // Cancel upslash if pogo is performed
            SpellCastRequested = false; // Cancel spell cast if pogo is performed
            StartCoroutine(PogoAttackCoroutine(pogoDuration));
            //            Debug.Log("Pogo executed with jump force: " + jumpForce);
        }
        if (upSlashRequested && !isGettingHit)
        {
            upSlashRequested = false;
            attackRequested = false; // Cancel attack if upslash is performed
            SpellCastRequested = false; // Cancel spell cast if upslash is performed
            StartCoroutine(UpSlashCoroutine(
                UpSlashDuration));

        }
        if (attackRequested && !isGettingHit)
        {
            StartCoroutine(AttackCoroutine(attackDuration));
            attackRequested = false;
            SpellCastRequested = false;
        }
        if (isGrounded)
        {
            doubleJumpAvailable = canDoubleJump;
            airDashAvailable = canDash;
            secondWindAvailable = true;
        }
        if (SpellCastRequested && !isGettingHit)
        {
            SpellCastRequested = false;

            StartCoroutine(SpellCastCoroutine());//Probably change to a coroutine if there will be a casting time or animation
        }

        bool wallJumpMovementLocked = Time.time < wallJumpMovementLockUntil;

        UpdateDashSpeedBoost();

        // Don't apply normal movement during dash or attack
        if (!isDashing && !isAttacking && !isGettingHit && !wallJumpMovementLocked && !isSwimming)
        {
            ApplyHorizontalMovement();
        }

        if (isSwimming && !isGettingHit)
        {
            ApplySwimmingMovement();
        }
        //Debug.Log("Current velocity: " + rb.linearVelocityX);

        bool hasBufferedJumpRequest = HasBufferedJumpRequest();
        if (!hasBufferedJumpRequest)
        {
            ClearBufferedJump();
        }

        bool hasGroundJumpAvailable = HasGroundJumpAvailable();
        bool hasWallJumpAvailable = HasWallJumpAvailable();

        if (hasBufferedJumpRequest && !isDashing && !isGettingHit && hasWallJumpAvailable)
        {
            PerformWallJump();
            ClearBufferedJump();
            Debug.Log("Wall jump performed");
        }
        else if (hasBufferedJumpRequest && !isDashing && !isGettingHit && (hasGroundJumpAvailable || doubleJumpAvailable || isSwimming))
        {
            bool usingGroundJump = hasGroundJumpAvailable;
            bool usingSwimmingJump = isSwimming;

            PerformJump(usingGroundJump);
            ClearBufferedJump();

            if (!usingGroundJump && !usingSwimmingJump && doubleJumpAvailable)
            {
                doubleJumpAvailable = false;
              //  Debug.Log("Double jump used");
            }


        }

        ApplyJumpSustainAndCut();
        ApplyAirHangGravity();
        ClampFallSpeed();


        if (dashRequested && !isSwimming && !isGettingHit)
        {
            // Store current direction before starting dash
            if (movementVector.x != 0)
            {
                dashDirection = Mathf.Sign(movementVector.x);
            }
            else if (movementVector.x == 0f)
            {
                dashDirection = Mathf.Sign(transform.localScale.x); // Default to facing direction if no input
            }
            // Implement dash logic here
            //rb.AddForce(new Vector2(dashForce, 0), ForceMode2D.Impulse);
            dashCoroutine = StartCoroutine(DashCoroutine(secondWindRequested ? secondWindDuration : dashDuration, secondWindRequested));
            secondWindRequested = false;
            dashRequested = false;
        }

        if (!isDashing && !isAttacking && !isGettingHit && Time.time >= wallJumpMovementLockUntil)
        {
            if (Mathf.Abs(movementVector.x) > 0.1f)
            {
                float newFacingDirection = Mathf.Sign(movementVector.x);
                if (Mathf.Sign(transform.localScale.x) != newFacingDirection)
                {
                    ClearExtraHorizontalMovementVelocities(true);
                }

                localScale = new Vector3(newFacingDirection * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                transform.localScale = localScale;
            }
        }

        UpdateRunDustEffect();
    }

    public void Jump()
    {
        if(Draft3OpeningCinematic.InputLocked)return;
        BufferJumpRequest();
        //        Debug.Log("Jump input buffered");
        jumpcutRequested = false; // Reset jump cut request when a new jump is initiated
    }

    public void Dash()
    {
        if (isGettingHit)
        {
            return;
        }

        if (!canDash)
        {
            return;
        }

        if (isSwimming)
        {
            QueueSwimSprint();
            return;
        }

        if (isDashing || dashRequested || Time.time < nextDashTime)
        {
            return;
        }

        bool useSecondWind = !isGrounded && !airDashAvailable;
        if (useSecondWind && !SecondWindAvailable)
            return;
        if (useSecondWind)
        {
            secondWindAvailable = false;
            secondWindRequested = true;
        }
        else
        {
            secondWindRequested = false;
            if (!isGrounded) airDashAvailable = false;
        }
        dashRequested = true;
        nextDashTime = Time.time + dashCooldown;

        Debug.Log("Dash action triggered");

    }

    public void SetDashHeld(bool isHeld)
    {
        if (isDashButtonHeld == isHeld)
        {
            return;
        }

        isDashButtonHeld = isHeld;

        if (isDashButtonHeld)
        {
            isDashSpeedBoostArmed = true;
            if (isSwimming)
            {
                QueueSwimSprint();
            }
        }
        else
        {
            isDashSpeedBoostArmed = false;
            StopDashSpeedBoost();
        }
    }

    private void StartDashSpeedBoost()
    {
        dashSpeedBoostDirection = GetDashBoostDirection();
        //dashSpeedBoostWentAirborne = false;
        dashSpeedBoostGroundedSince = isGrounded
            ? Time.time
            : float.NegativeInfinity;
        isDashSpeedBoostArmed = false;
        isDashSpeedBoostActive = true;
    }

    private void StopDashSpeedBoost()
    {
        isDashSpeedBoostActive = false;
        //dashSpeedBoostWentAirborne = false;
        dashSpeedBoostGroundedSince = float.NegativeInfinity;
    }

    private void CancelDashSpeedBoost()
    {
        isDashSpeedBoostArmed = false;
        StopDashSpeedBoost();
    }

    private void UpdateDashSpeedBoost()
    {
        if (isGettingHit)
        {
            CancelDashSpeedBoost();
            return;
        }

        if (!isDashButtonHeld)
        {
            StopDashSpeedBoost();
            return;
        }

        if (!canDash)
        {
            CancelDashSpeedBoost();
            return;
        }

        if (isSwimming)
        {
            CancelDashSpeedBoost();
            return;
        }

        if (isDashSpeedBoostActive)
        {
            if (ShouldStopDashSpeedBoostFromInput())
            {
                StopDashSpeedBoost();
                return;
            }

            //UpdateDashSpeedBoostGroundedCarry();
        }

        if (!isDashSpeedBoostActive && CanStartDashSpeedBoost())
        {
            StartDashSpeedBoost();
        }
    }

    private bool ShouldStopDashSpeedBoostFromInput()
    {
        float directionalInput = movementVector.x * dashSpeedBoostDirection;
        return directionalInput < dashHeldInputThreshold;
    }

    // private void UpdateDashSpeedBoostGroundedCarry()
    // {
    //     if (!isGrounded)
    //     {
    //         dashSpeedBoostWentAirborne = true;
    //         dashSpeedBoostGroundedSince = float.NegativeInfinity;
    //         return;
    //     }

    //     if (!dashSpeedBoostWentAirborne)
    //     {
    //         dashSpeedBoostGroundedSince = Time.time;
    //         return;
    //     }

    //     if (float.IsNegativeInfinity(dashSpeedBoostGroundedSince))
    //     {
    //         dashSpeedBoostGroundedSince = Time.time;
    //     }

    //     if (Time.time - dashSpeedBoostGroundedSince > dashHeldGroundedCarryTime)
    //     {
    //         StopDashSpeedBoost();
    //     }
    // }

    private bool CanStartDashSpeedBoost()
    {
        return canDash &&
            isGrounded &&
            isDashSpeedBoostArmed &&
            !isSwimming &&
            Mathf.Abs(movementVector.x) >= dashHeldInputThreshold;
    }

    private float GetCurrentMovementSpeed()
    {
        return isDashSpeedBoostActive
            ? movementSpeed * dashHeldSpeedMultiplier
            : movementSpeed;
    }

    private void ApplyHorizontalMovement()
    {
        Vector2 velocity = rb.linearVelocity;

        if (!isWallSliding && !isGettingHit)
        {
            velocity.x = movementVector.x * GetCurrentMovementSpeed();
            if(isGrounded&&groundCheckTransform!=null)
                velocity.x+=ConveyorBelt.VelocityAt(groundCheckTransform.position,gameObject.scene);
            else if(!isGrounded&&!isSwimming)
                velocity.x+=WindGustField.At(rb.position,gameObject.scene,true);
        }

        foreach (DecayingMovementVelocity extraVelocity in extraHorizontalMovementVelocities)
        {
            if (ShouldSkipExtraHorizontalMovement(extraVelocity))
            {
                continue;
            }

            velocity += extraVelocity.Velocity;
        }

        rb.linearVelocity = velocity;
    }

    public void SetSwimming(bool shouldSwim, bool allowVerticalMovement = false)
    {
        if (shouldSwim && Time.time < swimReentryDisabledUntil)
        {
            return;
        }

        // Existing shallow-water volumes remain horizontal-only; deep pools opt in.
        allowVerticalSwimming = shouldSwim && allowVerticalMovement;
        if (isSwimming == shouldSwim && wasSwimming == shouldSwim)
        {
            return;
        }

        isSwimming = shouldSwim;
        SyncSwimmingState();
    }

    private void SyncSwimmingState()
    {
        if (isGettingHit)
        {
            return;
        }

        if (isSwimming == wasSwimming)
        {
            return;
        }

        if (isSwimming)
        {
            BeginSwimming();
        }
        else
        {
            EndSwimming();
        }

        wasSwimming = isSwimming;
    }

    private void BeginSwimming()
    {
        CancelDash();
        CancelDashSpeedBoost();
        CancelLedgeGrabAndPullUp(false);
        ClearExtraHorizontalMovementVelocities();

        rb.linearDamping = Mathf.Max(0f, waterDrag);
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        dashRequested = false;
        secondWindRequested = false;
        secondWindAvailable = true;
        isJumpSustaining = false;
        didAirHang = false;
        isWallSliding = false;
        isSwimSprinting = false;
        decelerateFromSwimSprint = false;
        currentSwimSpeed = 0f;
        currentSwimVerticalSpeed = 0f;
        doubleJumpAvailable = canDoubleJump;
        airDashAvailable = canDash;

        if (isDashButtonHeld)
        {
            QueueSwimSprint();
        }
    }

    private void EndSwimming()
    {
        rb.linearDamping = normalDrag;

        if (!isDashing && !isLedgeGrabbing && !isLedgePullingUp)
        {
            rb.gravityScale = defaultGravityScale;
        }

        isSwimSprinting = false;
        swimSprintRequested = false;
        decelerateFromSwimSprint = false;
        currentSwimSpeed = 0f;
        currentSwimVerticalSpeed = 0f;
    }

    private void ApplySwimmingMovement()
    {
        dashRequested = false;
        rb.gravityScale = 0f;

        if (swimSprintRequested && !isSwimSprinting && CanStartSwimSprint())
        {
            StartSwimSprint();
        }

        if (!isDashButtonHeld && swimSprintRequested)
        {
            swimSprintRequested = false;
        }

        bool isInSprintBurst = isSwimSprinting && Time.time < swimSprintBurstEndTime;
        if (isSwimSprinting && !isDashButtonHeld && !isInSprintBurst)
        {
            StopSwimSprint();
        }

        int inputDirection = GetSwimInputDirection();
        float targetSpeed;
        float acceleration;

        if (isSwimSprinting)
        {
            if (!isInSprintBurst && inputDirection != 0)
            {
                swimSprintDirection = inputDirection;
            }

            targetSpeed = swimSprintDirection * (isInSprintBurst ? sprintBurstSwimSpeed : sprintSwimSpeed);
            acceleration = sprintSwimAcceleration;
            FaceSwimDirection(swimSprintDirection);
        }
        else
        {
            targetSpeed = inputDirection * swimSpeed;
            acceleration = decelerateFromSwimSprint
                ? sprintEndSwimAcceleration
                : (inputDirection == 0 ? swimDeceleration : swimAcceleration);

            if (inputDirection != 0)
            {
                FaceSwimDirection(inputDirection);
            }
        }

        currentSwimSpeed = Mathf.MoveTowards(
            currentSwimSpeed,
            targetSpeed,
            Mathf.Max(0f, acceleration) * Time.fixedDeltaTime
        );

        if (decelerateFromSwimSprint && Mathf.Abs(currentSwimSpeed - targetSpeed) <= 0.01f)
        {
            decelerateFromSwimSprint = false;
        }

        float verticalTarget = allowVerticalSwimming ? movementVector.y * swimSpeed : 0f;
        float verticalAcceleration = Mathf.Abs(verticalTarget) > swimInputThreshold
            ? swimAcceleration : swimDeceleration;
        currentSwimVerticalSpeed = allowVerticalSwimming
            ? Mathf.MoveTowards(currentSwimVerticalSpeed, verticalTarget,
                Mathf.Max(0f, verticalAcceleration) * Time.fixedDeltaTime)
            : 0f;
        rb.linearVelocity = new Vector2(currentSwimSpeed, currentSwimVerticalSpeed) + SwimmingFlowField.At(rb.position);
    }

    private void QueueSwimSprint()
    {
        if (!canDash || isSwimSprinting)
        {
            return;
        }

        swimSprintRequested = true;
    }

    private bool CanStartSwimSprint()
    {
        return canDash &&
            !isGettingHit &&
            Time.time >= nextDashTime;
    }

    private void StartSwimSprint()
    {
        swimSprintRequested = false;
        isSwimSprinting = true;
        decelerateFromSwimSprint = false;
        swimSprintDirection = GetSwimSprintStartDirection();
        swimSprintBurstEndTime = Time.time + Mathf.Max(0f, sprintBurstSwimDuration);
        nextDashTime = swimSprintBurstEndTime + dashCooldown;
        currentSwimSpeed = swimSprintDirection * sprintBurstSwimSpeed;
        FaceSwimDirection(swimSprintDirection);
    }

    private void StopSwimSprint()
    {
        isSwimSprinting = false;
        decelerateFromSwimSprint = true;
    }

    private int GetSwimInputDirection()
    {
        if (movementVector.x > swimInputThreshold)
        {
            return 1;
        }

        if (movementVector.x < -swimInputThreshold)
        {
            return -1;
        }

        return 0;
    }

    private float GetSwimSprintStartDirection()
    {
        int inputDirection = GetSwimInputDirection();
        if (inputDirection != 0)
        {
            return inputDirection;
        }

        if (Mathf.Abs(currentSwimSpeed) > 0.01f)
        {
            return Mathf.Sign(currentSwimSpeed);
        }

        return GetSpriteFacingDirection();
    }

    private void FaceSwimDirection(float direction)
    {
        if (Mathf.Abs(direction) <= Mathf.Epsilon)
        {
            return;
        }

        float facing = Mathf.Sign(direction);
        localScale = new Vector3(facing * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        transform.localScale = localScale;
    }

    private void UpdateDecayingHorizontalMovementVelocities()
    {
        for (int i = extraHorizontalMovementVelocities.Count - 1; i >= 0; i--)
        {
            DecayingMovementVelocity extraVelocity = extraHorizontalMovementVelocities[i];
            extraVelocity.Velocity -= extraVelocity.Velocity * (extraVelocity.Decay * Time.fixedDeltaTime);

            if (extraVelocity.Velocity.magnitude < 0.01f)
            {
                extraHorizontalMovementVelocities.RemoveAt(i);
            }
            else
            {
                extraHorizontalMovementVelocities[i] = extraVelocity;
            }
        }
    }

    private bool ShouldSkipExtraHorizontalMovement(DecayingMovementVelocity extraVelocity)
    {
        float inputX = movementVector.x;
        float facing = GetSpriteFacingDirection();

        switch (extraVelocity.SkipBehaviour)
        {
            case ExtraMovementSkipBehaviour.None:
                return false;
            case ExtraMovementSkipBehaviour.WhileMoving:
                return Mathf.Abs(inputX) > Mathf.Epsilon;
            case ExtraMovementSkipBehaviour.WhileMovingForward:
                return inputX * facing > Mathf.Epsilon;
            case ExtraMovementSkipBehaviour.WhileMovingBackward:
                return inputX * facing < -Mathf.Epsilon;
            default:
                return false;
        }
    }

    private void AddExtraHorizontalMovementVelocity(DecayingMovementVelocity extraVelocity)
    {
        if (extraVelocity.Velocity == Vector2.zero)
        {
            return;
        }

        extraHorizontalMovementVelocities.Add(extraVelocity);
    }

    private void ClearExtraHorizontalMovementVelocities(bool cancelOnTurnOnly = false)
    {
        if (!cancelOnTurnOnly)
        {
            extraHorizontalMovementVelocities.Clear();
            return;
        }

        for (int i = extraHorizontalMovementVelocities.Count - 1; i >= 0; i--)
        {
            if (extraHorizontalMovementVelocities[i].CancelOnTurn)
            {
                extraHorizontalMovementVelocities.RemoveAt(i);
            }
        }
    }

    private float GetSpriteFacingDirection()
    {
        float facing = Mathf.Sign(transform.localScale.x);
        return facing == 0f ? 1f : facing;
    }

    private void PerformJump(bool usingGroundJump)
    {
        bool jumpingFromSwimming = isSwimming;
        float verticalSpeed = usingGroundJump || jumpingFromSwimming
            ? jumpForce
            : jumpForce * doubleJumpSpeedMultiplier;

        if (jumpingFromSwimming)
        {
            swimReentryDisabledUntil = Time.time + Mathf.Max(0f, swimJumpReentryDelay);
            SetSwimming(false);
        }

        rb.gravityScale = defaultGravityScale;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, verticalSpeed);

        canBeGroundedTime = Time.time + groundedRecheckDelay;
        isGrounded = false;
        isJumping = true;
        isJumpSustaining = true;
        jumpSustainEndTime = Time.time + jumpSustainTime;
        earliestJumpCutTime = Time.time + minimumJumpCutTime;
        lastGroundedTime = float.NegativeInfinity;
        didAirHang = false;
    }

    private void ApplyJumpSustainAndCut()
    {
        bool jumpCutAllowed = jumpcutRequested && Time.time >= earliestJumpCutTime;

        if (isJumpSustaining)
        {
            bool shouldSustainJump =
                !jumpCutAllowed &&
                Time.time < jumpSustainEndTime &&
                rb.linearVelocity.y > 0f &&
                !isDashing &&
                !isGettingHit &&
                !isWallSliding &&
                !isSwimming;

            if (shouldSustainJump)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
            else
            {
                isJumpSustaining = false;
            }
        }

        if (!jumpcutRequested)
        {
            return;
        }

        if (rb.linearVelocity.y > 0f && jumpCutAllowed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
            rb.gravityScale = defaultGravityScale;
            isJumpSustaining = false;
            jumpcutRequested = false;
//            Debug.Log("Jump cut applied");
        }
        else if (rb.linearVelocity.y <= 0f && !HasBufferedJumpRequest())
        {
            jumpcutRequested = false;
        }
    }

    private void ApplyAirHangGravity()
    {
        if (isGrounded)
        {
            didAirHang = false;

            if (!isDashing && !isSwimming)
            {
                rb.gravityScale = defaultGravityScale;
            }

            return;
        }

        if (isDashing || isSwimming || isLedgeGrabbing || isLedgePullingUp || isWallSliding || isJumpSustaining)
        {
            return;
        }

        if (!didAirHang && rb.linearVelocity.y < 0f)
        {
            rb.gravityScale = defaultGravityScale * airHangGravityMultiplier;
            didAirHang = true;
        }

        if (didAirHang && rb.gravityScale < defaultGravityScale)
        {
            rb.gravityScale = Mathf.MoveTowards(
                rb.gravityScale,
                defaultGravityScale,
                airHangGravityRestoreRate * Time.fixedDeltaTime
            );
        }
    }

    private void ClampFallSpeed()
    {
        if (isWallSliding && rb.linearVelocity.y < -wallSlideMaxFallSpeed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -wallSlideMaxFallSpeed);
        }
        else if (rb.linearVelocity.y < -maxFallSpeed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -maxFallSpeed);
        }
    }

    private float GetDashBoostDirection()
    {
        if (Mathf.Abs(movementVector.x) >= dashHeldInputThreshold)
        {
            return Mathf.Sign(movementVector.x);
        }

        float facing = Mathf.Sign(transform.localScale.x);
        return facing == 0f ? 1f : facing;
    }

    IEnumerator DashCoroutine(float seconds, bool secondWind = false)
    {
//        Debug.Log("Starting dash coroutine");
        if (isDashing)
        {
            dashCoroutine = null;
            yield break;
        }
        isDashing = true;
        isSecondWindBurst = secondWind;
        if (secondWind) SecondWindBurstVisual.Spawn(transform.position, dashDirection);
        BeamHazard.IgnorePlayerCollisionsForDash(this);
        isJumpSustaining = false;
        didAirHang = false;
        rb.gravityScale = 0; // Disable gravity
        rb.linearVelocity = secondWind
            ? new Vector2(dashDirection * dashSpeed * secondWindHorizontalMultiplier, secondWindRiseSpeed)
            : new Vector2(dashDirection * dashSpeed, 0);
        yield return new WaitForSeconds(seconds); // Wait for dash duration

        Vector2 dashExitVelocity = rb.linearVelocity;
        if (!isGrounded && Mathf.Abs(dashExitVelocity.x) > 0.01f)
        {
            AddExtraHorizontalMovementVelocity(new DecayingMovementVelocity
            {
                Velocity = new Vector2(dashExitVelocity.x, 0f),
                Decay = dashAirCarryDecay,
                CancelOnTurn = true,
                SkipBehaviour = ExtraMovementSkipBehaviour.WhileMoving
            });
        }

        rb.gravityScale = defaultGravityScale; // Restore gravity
        isDashing = false;
        isSecondWindBurst = false;
        dashCoroutine = null;
    }

    public void Attack()
    {
        if(Draft3OpeningCinematic.InputLocked)return;
        if (isAttacking || attackRequested || isPogoing || isUpSlashing || isLedgeGrabbing || isLedgePullingUp)
            return;

        attackRequested = true;

        Debug.Log("Attack action triggered");

    }

    public void Pogo()
    {
        if(Draft3OpeningCinematic.InputLocked)return;
        if (isAttacking || pogoRequested || isPogoing || isUpSlashing || isLedgeGrabbing || isLedgePullingUp)
            return;
        if (isGrounded)
            return;

        // Implement pogo logic here, for example:
        pogoRequested = true; // Bounce up with jump force
        //        Debug.Log("Pogo action triggered");
    }

    public void UpSlash()
    {
        if(Draft3OpeningCinematic.InputLocked)return;
        if (isAttacking || upSlashRequested || isPogoing || isUpSlashing || isLedgeGrabbing || isLedgePullingUp)
            return;

        upSlashRequested = true;
        Debug.Log("UpSlash action triggered");
    }

    public void Spell()
    {
        if (isAttacking || isPogoing || isUpSlashing || isSpellCasting || SpellCastRequested || isLedgeGrabbing || isLedgePullingUp)
            return;

        if (PlayerData.Energy < TravelEquipment.SpellCost(spellEnergyCost))
        {
            PlayInsufficientSpellEnergyVoice();
            Debug.Log("Not enough energy to cast spell.");
            return;
        }

        SpellCastRequested = true;
        Debug.Log("Spell action triggered");
    }

    public IEnumerator SpellCastCoroutine()
    {
        if (isSpellCasting)
            yield break;

        isSpellCasting = true;
        BossRewardUpgrades.BeginHealing(this);
        Debug.Log("Casting spell...");
        yield return new WaitForSeconds(0.5f); // start the spell 
        isSpellCasting = false;
        BossRewardUpgrades.EndHealing(this);
        if(isDead||PlayerData.HP<=0)yield break;
        GameObject spell = Instantiate(SpellPrefab, rb.position, Quaternion.identity);
        PlayerData.RestoreFullHP(); //do the effect now
        PlayerData.RemoveEnergy(TravelEquipment.SpellCost(spellEnergyCost));
        yield return new WaitForSeconds(3f); // visual after effect
        Destroy(spell);
        
        
    }

    public void JumpCut()
    {
        jumpcutRequested = true;
//        Debug.Log("JumpCut action triggered");
    }

    public void StartGettingHit()
    {
        CancelDash();
        CancelDashSpeedBoost();
        CancelLedgeGrabAndPullUp(true);
        isJumpSustaining = false;
        isWallSliding = false;
        dashRequested = false;
        swimSprintRequested = false;
        isSwimSprinting = false;
        decelerateFromSwimSprint = false;
        currentSwimSpeed = 0f;
        currentSwimVerticalSpeed = 0f;
        ClearExtraHorizontalMovementVelocities();

        if (gettingHitCoroutine != null)
        {
            StopCoroutine(gettingHitCoroutine);
        }

        isGettingHit = true;
        gettingHitCoroutine = StartCoroutine(GettingHitCoroutine(gettingHitDuration));
    }

    public void ApplyKnockback(Vector2 impulse)
    {
        StartGettingHit();

        if (rb == null)
        {
            Debug.LogWarning(
                $"{gameObject.name} could not apply knockback impulse {impulse} because Rigidbody2D is missing.",
                this
            );
            return;
        }

        Vector2 velocityBeforeReset = rb.linearVelocity;
        Debug.Log(
            $"{gameObject.name} received knockback impulse {impulse}. " +
            $"Velocity before reset: {velocityBeforeReset}, grounded: {isGrounded}, " +
            $"swimming: {isSwimming}, dashing: {isDashing}, gettingHit: {isGettingHit}, " +
            $"simulationMode: {Physics2D.simulationMode}.",
            this
        );
        rb.gravityScale = defaultGravityScale;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.AddForce(impulse, ForceMode2D.Impulse);
        Debug.Log(
            $"{gameObject.name} applied knockback impulse {impulse}. " +
            $"Velocity after AddForce: {rb.linearVelocity}, gravityScale: {rb.gravityScale}, " +
            $"gettingHit: {isGettingHit}, simulationMode: {Physics2D.simulationMode}.",
            this
        );
    }

    // A recent grounded body position is not automatically safe: a moving saw,
    // a solid spike, an enemy or a liquid can overlap the last ground check.
    private bool IsHazardSafeGround(Vector3 position,float footMargin=.20f)
    {
        var body=GetBodyCollider();
        if(body==null||groundCheckTransform==null)return false;
        Vector2 delta=(Vector2)(position-transform.position);
        var feet=(Vector2)groundCheckTransform.position+delta;
        bool staticFloor=false;
        foreach(var c in Physics2D.OverlapCircleAll(feet,Mathf.Max(.14f,groundCheckRadius),groundLayer))
        {
            if(c!=null&&c.enabled&&!c.isTrigger&&(c.attachedRigidbody==null||c.attachedRigidbody.bodyType==RigidbodyType2D.Static)&&c.GetComponentInParent<EnemyBase>()==null&&c.GetComponentInParent<WaterHazard>()==null&&c.GetComponentInParent<RoomBoundaryEnclosure>()==null)
            {staticFloor=true;break;}
        }
        if(!staticFloor)return false;
        // Require solid support beneath the center and both inner foot edges;
        // a circle touching a platform lip is useful for movement, not recovery.
        foreach(float dx in new[]{-footMargin,0f,footMargin})
        {
            var rayOrigin=feet+new Vector2(dx,.24f);
            bool supported=false;
            foreach(var hit in Physics2D.RaycastAll(rayOrigin,Vector2.down,.65f,groundLayer))
            {
                var c=hit.collider;
                if(c!=null&&c.enabled&&!c.isTrigger&&(c.attachedRigidbody==null||c.attachedRigidbody.bodyType==RigidbodyType2D.Static)&&c.GetComponentInParent<EnemyBase>()==null&&c.GetComponentInParent<WaterHazard>()==null&&c.GetComponentInParent<RoomBoundaryEnclosure>()==null)
                {supported=true;break;}
            }
            if(!supported)return false;
        }
        var bounds=body.bounds;
        Vector2 center=(Vector2)bounds.center+delta;
        Vector2 size=(Vector2)bounds.size+new Vector2(.7f,.25f);
        foreach(var c in Physics2D.OverlapBoxAll(center,size,0f))
        {
            if(c==null||!c.enabled||c.transform.IsChildOf(transform))continue;
            if(c.GetComponentInParent<WaterHazard>()!=null||c.GetComponentInParent<SwimmableWater>()!=null||c.GetComponentInParent<SpikeHazard>()!=null||c.GetComponentInParent<MovingSawBlade>()!=null||c.GetComponentInParent<Spikes>()!=null||c.GetComponentInParent<RoomBoundaryFallGuard>()!=null)return false;
            var foe=c.GetComponentInParent<EnemyBase>();
            if(foe!=null&&foe.hp>0&&foe.contactDamage>0)return false;
        }
        // Reject head/body clipping into solid terrain but allow the grounded foot.
        Vector2 clearSize=new Vector2(Mathf.Max(.05f,bounds.size.x-.08f),Mathf.Max(.05f,bounds.size.y-.16f));
        foreach(var c in Physics2D.OverlapBoxAll(center+Vector2.up*.09f,clearSize,0f,groundLayer))
            if(c!=null&&c.enabled&&!c.isTrigger&&!c.transform.IsChildOf(transform))return false;
        return true;
    }

    private void RecordHazardSafeGround()
    {
        if(!isGrounded||isDead||isSwimming||isGettingHit||Time.time<nextSafeGroundSample||RoomTransition.IsRoomTransitionInProgress)return;
        nextSafeGroundSample=Time.time+.10f;
        var p=transform.position;
        if(hazardSafeGround.Count>0&&Vector2.Distance(hazardSafeGround[hazardSafeGround.Count-1],p)<.25f)return;
        if(!IsHazardSafeGround(p))return;
        if(hazardSafeGround.Count>=48)hazardSafeGround.RemoveAt(0);
        hazardSafeGround.Add(p);
    }

    private bool TryResolveHazardReturn(Vector2 offset,out Vector3 target)
    {
        Vector3? nearest=null;
        for(int i=hazardSafeGround.Count-1;i>=0;i--)
        {
            var recorded=hazardSafeGround[i];var shifted=recorded+(Vector3)offset;
            Vector3 safe;
            if(IsHazardSafeGround(shifted))safe=shifted;
            else if(IsHazardSafeGround(recorded))safe=recorded;
            else continue;
            if(!nearest.HasValue)nearest=safe;
            // Prefer comfortable support on the same recent bank, not a much
            // earlier platform elsewhere merely because that one is wider.
            if(Vector2.Distance(nearest.Value,safe)>2.5f)break;
            if(IsHazardSafeGround(safe,.65f)){target=safe;return true;}
        }
        if(nearest.HasValue){target=nearest.Value;return true;}
        if(hasLastGroundedPosition&&IsHazardSafeGround(lastGroundedPosition)){target=lastGroundedPosition;return true;}
        var gm=FindAnyObjectByType<GameMaster>();
        if(gm!=null&&gm.TryGetCurrentRespawnPosition(out var anchor)&&IsHazardSafeGround(anchor)){target=anchor;return true;}
        target=default;return false;
    }

    public void RecoverFromEnvironmentalHazard(Component hazard,int damage,Vector2 offset)
    {
        if(isDead||PlayerData.HP<=0||RoomTransition.IsRoomTransitionInProgress||Time.time<nextHazardRecovery)return;
        nextHazardRecovery=Time.time+.18f;
        bool found=TryResolveHazardReturn(offset,out var target);
        int hp=PlayerData.HP;
        if(Time.time>=nextHazardDamage&&damage>0)
        {nextHazardDamage=Time.time+.85f;PlayerData.RemoveEnvironmentalHP(damage);}
        if(PlayerData.HP<=0||isDead)return;
        if(!found)
        {
            // A bad scene cannot leave a surviving player falling forever.
            // Normal checkpoint death/retry is safer than warping forward.
            Debug.LogWarning("No verified local hazard return ground; using ordinary checkpoint retry.");
            PlayerData.RemoveEnvironmentalHP(PlayerData.HP);return;
        }
        TeleportToHazardDestination(target);EnvironmentalRecoveryCount++;
        Debug.Log($"ENVIRONMENT RECOVERY: {(hazard!=null?hazard.name:"outer boundary")} HP {hp}->{PlayerData.HP}; safe ground {target}");
    }

    public void TeleportToLastGroundedPosition(Vector2 offset)
    {
        if(!isDead&&TryResolveHazardReturn(offset,out var target))TeleportToHazardDestination(target);
    }

    private void TeleportToHazardDestination(Vector3 teleportTarget)
    {

        CancelDash();
        CancelDashSpeedBoost();
        CancelLedgeGrabAndPullUp(false);
        ClearExtraHorizontalMovementVelocities();
        swimReentryDisabledUntil=Time.time+.18f;
        isSwimming=false;wasSwimming=false;allowVerticalSwimming=false;isSwimSprinting=false;decelerateFromSwimSprint=false;
        rb.linearDamping=normalDrag;

        transform.position = teleportTarget;
        rb.position=teleportTarget;
        rb.gravityScale = defaultGravityScale;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        lastGroundedTime = Time.time;
        doubleJumpAvailable = canDoubleJump;
        airDashAvailable = canDash;

        ClearBufferedJump();
        dashRequested = false;
        secondWindRequested = false;
        secondWindAvailable = true;
        attackRequested = false;
        jumpcutRequested = false;
        pogoRequested = false;
        SetDashHeld(false);
        isDashing = false;
        isAttacking = false;
        isPogoing = false;
        isWallSliding = false;
        isLedgeGrabbing = false;
        isLedgePullingUp = false;
        ledgeGrabDirection = 0;
        ledgeHangPosition = Vector2.zero;
        ledgeClimbTargetPosition = Vector2.zero;
        ledgeGrabDisabledUntil = Time.time + ledgeRegrabCooldown;
        isTouchingWallLeft = false;
        isTouchingWallRight = false;
        lastWallContactTime = float.NegativeInfinity;
        lastWallContactDirection = 0;
        lastWallJumpedFromDirection = 0;
        sameWallJumpLockUntil = float.NegativeInfinity;
        wallJumpMovementLockUntil = float.NegativeInfinity;
    }

    private void doGroundCheck()
    {
        if (Time.time < canBeGroundedTime)
        {
            isGrounded = false;
            return;
        }
        Collider2D groundCollider = Physics2D.OverlapCircle(groundCheckTransform.position, groundCheckRadius, groundLayer);
        // Optional hub shelves are top-only. A query can see their shape
        // while the hero is passing upward or walking through its side;
        // that is not a landing, and must not refill movement or safe anchors.
        if(groundCollider!=null&&!IsValidGroundContact(groundCollider))
        {
            groundCollider=null;
            foreach(var candidate in Physics2D.OverlapCircleAll(groundCheckTransform.position,groundCheckRadius,groundLayer))
                if(IsValidGroundContact(candidate)){groundCollider=candidate;break;}
        }
        //Debug.Log("Ground check result: " + (groundCollider != null ? "Grounded" : "Not Grounded"));
        if (groundCollider)
        {
            isGrounded = true;
            isJumping = false;
            isJumpSustaining = false;
            isWallSliding = false;
            didAirHang = false;
            ClearExtraHorizontalMovementVelocities();
            lastGroundedTime = Time.time;
            lastGroundedPosition = transform.position;
            hasLastGroundedPosition = true;
            lastWallJumpedFromDirection = 0;
            sameWallJumpLockUntil = float.NegativeInfinity;

            if (!isDashing && !isSwimming)
            {
                rb.gravityScale = defaultGravityScale;
            }
        }
        else isGrounded = false;
    }

    private bool IsValidGroundContact(Collider2D collider)
    {
        if(collider==null)return false;
        if(!collider.usedByEffector)return true;
        var platform=collider.GetComponent<PlatformEffector2D>();
        if(platform==null||!platform.useOneWay)return true;
        return rb.linearVelocity.y<=.15f&&groundCheckTransform.position.y>=collider.bounds.max.y-.16f;
    }

    private bool HasSolidWallContact(Vector2 position,Vector2 size)
    {
        var c=Physics2D.OverlapBox(position,size,0f,groundLayer);if(c==null)return false;
        bool IsWall(Collider2D candidate)=>candidate!=null&&(!candidate.usedByEffector||candidate.GetComponent<PlatformEffector2D>()?.useOneWay!=true);
        if(IsWall(c))return true;
        foreach(var candidate in Physics2D.OverlapBoxAll(position,size,0f,groundLayer))if(IsWall(candidate))return true;
        return false;
    }

    private void doWallCheck()
    {
        isTouchingWallLeft = false;
        isTouchingWallRight = false;
        isWallSliding = false;

        if (GetBodyCollider() == null || isGrounded)
        {
            return;
        }

        Vector2 wallCheckSize = GetWallCheckSize();
        if (wallCheckSize == Vector2.zero)
        {
            return;
        }

        isTouchingWallLeft = HasSolidWallContact(GetWallCheckCenter(Vector2.left),wallCheckSize);
        isTouchingWallRight = HasSolidWallContact(GetWallCheckCenter(Vector2.right),wallCheckSize);

        int currentWallDirection = 0;
        if (isTouchingWallLeft && !isTouchingWallRight)
        {
            currentWallDirection = -1;
        }
        else if (isTouchingWallRight && !isTouchingWallLeft)
        {
            currentWallDirection = 1;
        }
        else if (isTouchingWallLeft && isTouchingWallRight)
        {
            currentWallDirection = movementVector.x != 0f
                ? (int)Mathf.Sign(movementVector.x)
                : (int)GetFacingDirection();
        }

        if (currentWallDirection == 0)
        {
            return;
        }

        lastWallContactTime = Time.time;
        lastWallContactDirection = currentWallDirection;

        bool pressingIntoWall = currentWallDirection < 0
            ? movementVector.x < -0.01f
            : movementVector.x > 0.01f;

        isWallSliding = rb.linearVelocity.y < 0f && pressingIntoWall;
    }

    private bool TryStartLedgeGrab()
    {
        if (!TryFindLedgeGrab(out LedgeGrabInfo ledgeGrabInfo))
        {
            return false;
        }

        BeginLedgeGrab(ledgeGrabInfo);
        return true;
    }

    private bool UpdateLedgeGrabState()
    {
        if (isGrounded || isSwimming || isGettingHit)
        {
            EndLedgeGrab(false);
            return false;
        }

        CancelDashSpeedBoost();
        ApplyLedgePassengerPlatformMotion();
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.position = ledgeHangPosition;
        transform.position = ledgeHangPosition;
        isWallSliding = false;

        float ledgeInput = movementVector.x * ledgeGrabDirection;
        bool wantsForward = ledgeInput > ledgeGrabInputThreshold;
        bool wantsAway = ledgeInput < -ledgeGrabInputThreshold;
        bool wantsDown = movementVector.y < -ledgeGrabInputThreshold;
        bool canPullUp = CanPullUpFromLedge();

        if (canPullUp && ledgeGrabAutoPullUpWhenPressingForward && wantsForward)
        {
            StartLedgePullUp();
            return true;
        }

        if (HasBufferedJumpRequest())
        {
            if (wantsAway)
            {
                ClearBufferedJump();
                PerformLedgeJumpAway();
                return false;
            }

            if (canPullUp)
            {
                ClearBufferedJump();
                StartLedgePullUp();
                return true;
            }
        }

        if (canPullUp && movementVector.y > ledgeGrabInputThreshold)
        {
            StartLedgePullUp();
            return true;
        }

        if (wantsDown || wantsAway || dashRequested || attackRequested || pogoRequested || upSlashRequested || SpellCastRequested)
        {
            EndLedgeGrab(true);
            return false;
        }

        return true;
    }

    private bool TryFindLedgeGrab(out LedgeGrabInfo ledgeGrabInfo)
    {
        ledgeGrabInfo = default(LedgeGrabInfo);

        Collider2D collider = GetBodyCollider();
        LayerMask ledgeMask = GetLedgeGrabMask();
        if (!canLedgeGrab ||
            Time.time < ledgeGrabDisabledUntil ||
            collider == null ||
            ledgeMask.value == 0 ||
            isGrounded ||
            isSwimming ||
            isGettingHit ||
            isLedgePullingUp ||
            isAttacking ||
            isPogoing ||
            isUpSlashing ||
            isSpellCasting ||
            attackRequested ||
            pogoRequested ||
            upSlashRequested ||
            SpellCastRequested ||
            rb.linearVelocity.y > ledgeGrabMaxUpwardSpeed ||
            movementVector.y < -ledgeGrabInputThreshold)
        {
            return false;
        }

        int direction = GetLedgeGrabCheckDirection();
        if (direction == 0)
        {
            return false;
        }

        Bounds bounds = collider.bounds;
        Vector2 rayDirection = Vector2.right * direction;
        Vector2 wallOrigin = new Vector2(
            bounds.center.x,
            bounds.min.y + bounds.size.y * ledgeGrabWallRayHeight
        );
        Vector2 clearOrigin = new Vector2(
            bounds.center.x,
            bounds.min.y + bounds.size.y * ledgeGrabClearRayHeight
        );

        RaycastHit2D wallHit = Physics2D.Raycast(wallOrigin, rayDirection, ledgeGrabForwardDistance, ledgeMask);
        if (wallHit.collider == null)
        {
            return false;
        }

        RaycastHit2D clearHit = Physics2D.Raycast(clearOrigin, rayDirection, ledgeGrabForwardDistance, ledgeMask);
        if (clearHit.collider != null)
        {
            return false;
        }

        float wallX = wallHit.point.x;
        Vector2 topOrigin = new Vector2(
            wallX + direction * ledgeTopProbeInset,
            bounds.max.y + ledgeTopProbeHeight
        );
        RaycastHit2D topHit = Physics2D.Raycast(topOrigin, Vector2.down, ledgeTopRayDistance, ledgeMask);
        if (topHit.collider == null || topHit.normal.y < ledgeTopNormalMinY)
        {
            return false;
        }

        Vector2 secondTopOrigin = topOrigin + Vector2.right * direction * Mathf.Max(0f, ledgeTopProbeSpacing);
        RaycastHit2D secondTopHit = Physics2D.Raycast(secondTopOrigin, Vector2.down, ledgeTopRayDistance, ledgeMask);
        if (secondTopHit.collider == null ||
            secondTopHit.normal.y < ledgeTopNormalMinY ||
            Mathf.Abs(topHit.point.y - secondTopHit.point.y) > Mathf.Max(0f, ledgeTopHeightTolerance))
        {
            return false;
        }

        float clearanceSkin = Mathf.Max(0.01f, ledgeClearanceSkin);
        Vector2 firstClearOrigin = topHit.point + Vector2.up * clearanceSkin;
        Vector2 secondClearOrigin = secondTopHit.point + Vector2.up * clearanceSkin;
        float upwardClearance = Mathf.Max(0.01f, bounds.size.y - clearanceSkin);
        if (Physics2D.Raycast(firstClearOrigin, Vector2.up, upwardClearance, ledgeMask).collider != null ||
            Physics2D.Raycast(secondClearOrigin, Vector2.up, upwardClearance, ledgeMask).collider != null)
        {
            return false;
        }

        float minimumLedgeTopY = bounds.min.y + bounds.size.y * ledgeGrabWallRayHeight;
        if (topHit.point.y < minimumLedgeTopY)
        {
            return false;
        }

        Vector2 colliderCenterOffset = (Vector2)bounds.center - (Vector2)transform.position;
        Vector2 hangCenter = new Vector2(
            wallX - direction * (bounds.extents.x + ledgeHangHorizontalOffset),
            topHit.point.y - ledgeHangVerticalOffset - bounds.extents.y
        );
        Vector2 climbCenter = new Vector2(
            wallX + direction * (bounds.extents.x + ledgePullUpForwardOffset),
            topHit.point.y + ledgePullUpGroundClearance + bounds.extents.y
        );

        Vector2 hangPosition = hangCenter - colliderCenterOffset;
        Vector2 climbPosition = climbCenter - colliderCenterOffset;
        LayerMask pullUpObstacleMask = GetLedgePullUpObstacleMask();
        if (!IsBodyClearAt(climbPosition, bounds, pullUpObstacleMask))
        {
            return false;
        }

        FindLedgePassengerPlatform(
            wallHit.collider,
            topHit.collider,
            secondTopHit.collider,
            out MovingPlatform2D movingPlatform,
            out CircularMovingPlatform2D circularMovingPlatform
        );

        ledgeGrabInfo = new LedgeGrabInfo
        {
            Direction = direction,
            HangPosition = hangPosition,
            ClimbPosition = climbPosition,
            MovingPlatform = movingPlatform,
            CircularMovingPlatform = circularMovingPlatform
        };
        return true;
    }

    private void BeginLedgeGrab(LedgeGrabInfo ledgeGrabInfo)
    {
        CancelDash();
        CancelDashSpeedBoost();

        isLedgeGrabbing = true;
        isLedgePullingUp = false;
        isWallSliding = false;
        isJumpSustaining = false;
        jumpcutRequested = false;
        didAirHang = false;
        ClearExtraHorizontalMovementVelocities();
        ledgeGrabDirection = ledgeGrabInfo.Direction;
        ledgeHangPosition = ledgeGrabInfo.HangPosition;
        ledgeClimbTargetPosition = ledgeGrabInfo.ClimbPosition;
        AttachToLedgePassengerPlatform(ledgeGrabInfo.MovingPlatform, ledgeGrabInfo.CircularMovingPlatform);
        ledgeGrabStartedTime = Time.time;
        lastWallContactTime = Time.time;
        lastWallContactDirection = ledgeGrabDirection;
        doubleJumpAvailable = canDoubleJump;
        airDashAvailable = canDash;

        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.position = ledgeHangPosition;
        transform.position = ledgeHangPosition;

        localScale = new Vector3(ledgeGrabDirection * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        transform.localScale = localScale;
    }

    private void EndLedgeGrab(bool applyCooldown, bool detachFromPlatform = true)
    {
        if (!isLedgeGrabbing)
        {
            return;
        }

        isLedgeGrabbing = false;
        isWallSliding = false;
        if (detachFromPlatform)
        {
            DetachFromLedgePassengerPlatform();
        }
        ledgeGrabStartedTime = float.NegativeInfinity;
        rb.gravityScale = defaultGravityScale;

        if (applyCooldown)
        {
            ledgeGrabDisabledUntil = Time.time + ledgeRegrabCooldown;
        }
    }

    private void StartLedgePullUp()
    {
        if (isLedgePullingUp)
        {
            return;
        }

        EndLedgeGrab(false, false);
        ledgePullUpCoroutine = StartCoroutine(LedgePullUpCoroutine(ledgeClimbTargetPosition, ledgePullUpDuration));
    }

    private bool CanPullUpFromLedge()
    {
        return Time.time >= ledgeGrabStartedTime + Mathf.Max(0f, LedgeClingMinumHangTime);
    }

    private IEnumerator LedgePullUpCoroutine(Vector2 targetPosition, float seconds)
    {
        isLedgePullingUp = true;
        CancelDash();
        CancelDashSpeedBoost();
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        Vector2 startPosition = rb.position;
        Collider2D collider = GetBodyCollider();
        Bounds pullUpBounds = collider != null ? collider.bounds : new Bounds(transform.position, Vector3.one);
        Vector2 colliderCenterOffset = (Vector2)pullUpBounds.center - (Vector2)transform.position;
        Vector2 bodySize = new Vector2(pullUpBounds.size.x, pullUpBounds.size.y);
        LayerMask pullUpObstacleMask = GetLedgePullUpObstacleMask();
        Vector2 lastClearPosition = startPosition;
        bool pullUpBlocked = false;
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, seconds);

        while (elapsed < duration)
        {
            if (isGettingHit || isSwimming)
            {
                break;
            }

            Vector2 platformDelta = ApplyLedgePassengerPlatformMotion();
            if (platformDelta != Vector2.zero)
            {
                startPosition += platformDelta;
                targetPosition = ledgeClimbTargetPosition;
                lastClearPosition += platformDelta;
            }

            float progress = Mathf.Clamp01(elapsed / duration);
            Vector2 nextPosition = GetLedgePullUpPosition(startPosition, targetPosition, progress);

            if (!IsBodyClearAt(nextPosition, colliderCenterOffset, bodySize, pullUpObstacleMask))
            {
                pullUpBlocked = true;
                break;
            }

            rb.position = nextPosition;
            transform.position = nextPosition;
            lastClearPosition = nextPosition;
            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        Vector2 finalPlatformDelta = ApplyLedgePassengerPlatformMotion();
        if (finalPlatformDelta != Vector2.zero)
        {
            targetPosition = ledgeClimbTargetPosition;
            lastClearPosition += finalPlatformDelta;
        }

        if (!pullUpBlocked &&
            !isGettingHit &&
            !isSwimming &&
            IsBodyClearAt(targetPosition, colliderCenterOffset, bodySize, pullUpObstacleMask))
        {
            rb.position = targetPosition;
            transform.position = targetPosition;
            rb.linearVelocity = Vector2.zero;
            isGrounded = true;
            isJumping = false;
            isJumpSustaining = false;
            didAirHang = false;
            lastGroundedTime = Time.time;
            lastGroundedPosition = transform.position;
            hasLastGroundedPosition = true;
            doubleJumpAvailable = canDoubleJump;
            airDashAvailable = canDash;
        }
        else if (pullUpBlocked)
        {
            rb.position = lastClearPosition;
            transform.position = lastClearPosition;
            rb.linearVelocity = Vector2.zero;
        }

        rb.gravityScale = defaultGravityScale;
        isLedgePullingUp = false;
        ledgePullUpCoroutine = null;
        DetachFromLedgePassengerPlatform();
        ledgeGrabDisabledUntil = Time.time + ledgeRegrabCooldown;
    }

    private void PerformLedgeJumpAway()
    {
        int jumpDirection = ledgeGrabDirection;
        EndLedgeGrab(true);
        CancelDashSpeedBoost();

        Vector2 force = new Vector2(-jumpDirection * wallJumpImpulse.x, wallJumpImpulse.y);
        rb.gravityScale = defaultGravityScale;
        rb.linearVelocity = force;

        isGrounded = false;
        isJumping = true;
        isJumpSustaining = true;
        isWallSliding = false;
        jumpSustainEndTime = Time.time + jumpSustainTime;
        earliestJumpCutTime = Time.time + minimumJumpCutTime;
        lastGroundedTime = float.NegativeInfinity;
        canBeGroundedTime = Time.time + groundedRecheckDelay;
        didAirHang = false;
        lastWallJumpedFromDirection = jumpDirection;
        sameWallJumpLockUntil = Time.time + sameWallJumpLockTime;
        wallJumpMovementLockUntil = Time.time + wallJumpMovementLockTime;
        doubleJumpAvailable = canDoubleJump;
        airDashAvailable = canDash;

        localScale = new Vector3(Mathf.Sign(force.x) * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        transform.localScale = localScale;
    }

    private void CancelLedgeGrabAndPullUp(bool restoreGravity)
    {
        if (ledgePullUpCoroutine != null)
        {
            StopCoroutine(ledgePullUpCoroutine);
            ledgePullUpCoroutine = null;
        }

        isLedgePullingUp = false;
        isLedgeGrabbing = false;
        ledgeGrabDirection = 0;
        ledgeGrabStartedTime = float.NegativeInfinity;
        DetachFromLedgePassengerPlatform();
        isWallSliding = false;
        isJumpSustaining = false;
        didAirHang = false;
        ClearExtraHorizontalMovementVelocities();

        if (restoreGravity)
        {
            rb.gravityScale = defaultGravityScale;
        }
    }

    private void CancelDash()
    {
        if (dashCoroutine != null)
        {
            StopCoroutine(dashCoroutine);
            dashCoroutine = null;
        }

        isDashing = false;
        isSecondWindBurst = false;
        secondWindRequested = false;
        if (!isLedgeGrabbing && !isLedgePullingUp && !isSwimming)
        {
            rb.gravityScale = defaultGravityScale;
        }
    }

    private bool IsBodyClearAt(Vector2 targetPosition, Bounds currentBounds, LayerMask obstacleMask)
    {
        Vector2 colliderCenterOffset = (Vector2)currentBounds.center - (Vector2)transform.position;
        Vector2 bodySize = new Vector2(currentBounds.size.x, currentBounds.size.y);
        //Debug.Log($"Checking body clearance at {targetPosition} with offset {colliderCenterOffset} and size {bodySize}");
        //Debug.DrawLine(targetPosition - bodySize * 0.5f, targetPosition + bodySize * 0.5f, Color.red, 1f);
        return IsBodyClearAt(targetPosition, colliderCenterOffset, bodySize, obstacleMask);
    }

    private bool IsBodyClearAt(
        Vector2 targetPosition,
        Vector2 colliderCenterOffset,
        Vector2 bodySize,
        LayerMask obstacleMask
    )
    {
        if (obstacleMask.value == 0)
        {
            return true;
        }

        Vector2 targetCenter = targetPosition + colliderCenterOffset;
        float skin = Mathf.Max(0f, ledgeClearanceSkin);
        Vector2 checkSize = new Vector2(
            Mathf.Max(0.01f, bodySize.x - skin * 2f),
            Mathf.Max(0.01f, bodySize.y - skin * 2f)
        );
        Collider2D blockingCollider = Physics2D.OverlapBox(targetCenter, checkSize, 0f, obstacleMask);
        bool isClear = blockingCollider == null;
        Debug.Log($"Checking {isClear} body clearance at {targetPosition} with center {targetCenter} and size {checkSize}");

        Vector2 halfSize = checkSize * 0.5f;
        Vector2 bottomLeft = targetCenter + new Vector2(-halfSize.x, -halfSize.y);
        Vector2 bottomRight = targetCenter + new Vector2(halfSize.x, -halfSize.y);
        Vector2 topRight = targetCenter + new Vector2(halfSize.x, halfSize.y);
        Vector2 topLeft = targetCenter + new Vector2(-halfSize.x, halfSize.y);
        Color clearanceColor = isClear ? Color.blue : Color.red;

        Debug.DrawLine(bottomLeft, bottomRight, clearanceColor, 1f);
        Debug.DrawLine(bottomRight, topRight, clearanceColor, 1f);
        Debug.DrawLine(topRight, topLeft, clearanceColor, 1f);
        Debug.DrawLine(topLeft, bottomLeft, clearanceColor, 1f);

        return isClear;
    }

    private Vector2 GetLedgePullUpPosition(Vector2 startPosition, Vector2 targetPosition, float progress)
    {
        float clampedProgress = Mathf.Clamp01(progress);
        const float verticalPhaseDuration = 0.55f;

        if (clampedProgress < verticalPhaseDuration)
        {
            float verticalProgress = SmoothStep01(clampedProgress / verticalPhaseDuration);
            return new Vector2(
                startPosition.x,
                Mathf.Lerp(startPosition.y, targetPosition.y, verticalProgress)
            );
        }

        float horizontalProgress = SmoothStep01(
            (clampedProgress - verticalPhaseDuration) / (1f - verticalPhaseDuration)
        );
        return new Vector2(
            Mathf.Lerp(startPosition.x, targetPosition.x, horizontalProgress),
            targetPosition.y
        );
    }

    private float SmoothStep01(float progress)
    {
        float clampedProgress = Mathf.Clamp01(progress);
        return clampedProgress * clampedProgress * (3f - 2f * clampedProgress);
    }

    private LayerMask GetLedgePullUpObstacleMask()
    {
        LayerMask obstacleMask = default(LayerMask);
        obstacleMask.value = GetLedgeGrabMask().value | groundLayer.value;
        return obstacleMask;
    }

    private void AttachToLedgePassengerPlatform(
        MovingPlatform2D movingPlatform,
        CircularMovingPlatform2D circularMovingPlatform
    )
    {
        DetachFromLedgePassengerPlatform();

        if (rb == null)
        {
            return;
        }

        if (movingPlatform != null)
        {
            ledgePassengerMovingPlatform = movingPlatform;
            ledgePassengerMovingPlatform.AddPassenger(rb, true);
            ledgePassengerPlatformPosition = ledgePassengerMovingPlatform.CurrentPosition;
            return;
        }

        if (circularMovingPlatform != null)
        {
            ledgePassengerCircularMovingPlatform = circularMovingPlatform;
            ledgePassengerCircularMovingPlatform.AddPassenger(rb, true);
            ledgePassengerPlatformPosition = ledgePassengerCircularMovingPlatform.CurrentPosition;
        }
    }

    private void DetachFromLedgePassengerPlatform()
    {
        if (rb != null)
        {
            if (ledgePassengerMovingPlatform != null)
            {
                ledgePassengerMovingPlatform.RemovePassenger(rb);
            }

            if (ledgePassengerCircularMovingPlatform != null)
            {
                ledgePassengerCircularMovingPlatform.RemovePassenger(rb);
            }
        }

        ledgePassengerMovingPlatform = null;
        ledgePassengerCircularMovingPlatform = null;
        ledgePassengerPlatformPosition = Vector2.zero;
    }

    private Vector2 ApplyLedgePassengerPlatformMotion()
    {
        if (ledgePassengerMovingPlatform == null && ledgePassengerCircularMovingPlatform == null)
        {
            return Vector2.zero;
        }

        if (!TryGetLedgePassengerPlatformPosition(out Vector2 currentPlatformPosition))
        {
            DetachFromLedgePassengerPlatform();
            return Vector2.zero;
        }

        Vector2 platformDelta = currentPlatformPosition - ledgePassengerPlatformPosition;
        ledgePassengerPlatformPosition = currentPlatformPosition;

        if (platformDelta == Vector2.zero)
        {
            return Vector2.zero;
        }

        ledgeHangPosition += platformDelta;
        ledgeClimbTargetPosition += platformDelta;
        return platformDelta;
    }

    private bool TryGetLedgePassengerPlatformPosition(out Vector2 platformPosition)
    {
        if (ledgePassengerMovingPlatform != null)
        {
            platformPosition = ledgePassengerMovingPlatform.CurrentPosition;
            return true;
        }

        if (ledgePassengerCircularMovingPlatform != null)
        {
            platformPosition = ledgePassengerCircularMovingPlatform.CurrentPosition;
            return true;
        }

        platformPosition = Vector2.zero;
        return false;
    }

    private static void FindLedgePassengerPlatform(
        Collider2D wallCollider,
        Collider2D topCollider,
        Collider2D secondTopCollider,
        out MovingPlatform2D movingPlatform,
        out CircularMovingPlatform2D circularMovingPlatform
    )
    {
        movingPlatform =
            GetMovingPlatform(wallCollider) ??
            GetMovingPlatform(topCollider) ??
            GetMovingPlatform(secondTopCollider);

        if (movingPlatform != null)
        {
            circularMovingPlatform = null;
            return;
        }

        circularMovingPlatform =
            GetCircularMovingPlatform(wallCollider) ??
            GetCircularMovingPlatform(topCollider) ??
            GetCircularMovingPlatform(secondTopCollider);
    }

    private static MovingPlatform2D GetMovingPlatform(Collider2D collider)
    {
        if (collider == null)
        {
            return null;
        }

        if (collider.attachedRigidbody != null)
        {
            MovingPlatform2D platform = collider.attachedRigidbody.GetComponent<MovingPlatform2D>();
            if (platform != null)
            {
                return platform;
            }
        }

        return collider.GetComponentInParent<MovingPlatform2D>();
    }

    private static CircularMovingPlatform2D GetCircularMovingPlatform(Collider2D collider)
    {
        if (collider == null)
        {
            return null;
        }

        if (collider.attachedRigidbody != null)
        {
            CircularMovingPlatform2D platform = collider.attachedRigidbody.GetComponent<CircularMovingPlatform2D>();
            if (platform != null)
            {
                return platform;
            }
        }

        return collider.GetComponentInParent<CircularMovingPlatform2D>();
    }

    private int GetLedgeGrabCheckDirection()
    {
        if (Mathf.Abs(movementVector.x) >= ledgeGrabInputThreshold)
        {
            return (int)Mathf.Sign(movementVector.x);
        }

        if (isDashButtonHeld && Mathf.Abs(rb.linearVelocity.x) >= Mathf.Max(0f, ledgeGrabDashVelocityThreshold))
        {
            return (int)Mathf.Sign(rb.linearVelocity.x);
        }

        if (ledgeGrabRequiresForwardInput)
        {
            return 0;
        }

        return (int)GetFacingDirection();
    }

    private LayerMask GetLedgeGrabMask()
    {
        return ledgeGrabLayer.value != 0
            ? ledgeGrabLayer
            : groundLayer;
    }

    private struct LedgeGrabInfo
    {
        public int Direction;
        public Vector2 HangPosition;
        public Vector2 ClimbPosition;
        public MovingPlatform2D MovingPlatform;
        public CircularMovingPlatform2D CircularMovingPlatform;
    }

    private struct DecayingMovementVelocity
    {
        public Vector2 Velocity;
        public float Decay;
        public bool CancelOnTurn;
        public ExtraMovementSkipBehaviour SkipBehaviour;
    }

    private enum ExtraMovementSkipBehaviour
    {
        None,
        WhileMoving,
        WhileMovingForward,
        WhileMovingBackward
    }

    private bool HasGroundJumpAvailable()
    {
        //return isGrounded || Time.time <= lastGroundedTime + coyoteTime;
        return (isGrounded && Time.time > canBeGroundedTime) ||
            (Time.time <= lastGroundedTime + coyoteTime && !isJumping);
        // This allows the player to still jump for a short time after leaving the ground, making the controls feel more responsive.
    }

    private void BufferJumpRequest()
    {
        jumpRequested = true;
        jumpBufferExpireTime = Time.time + jumpBufferTime;
    }

    private bool HasBufferedJumpRequest()
    {
        return jumpRequested && Time.time <= jumpBufferExpireTime;
    }

    private void ClearBufferedJump()
    {
        jumpRequested = false;
        jumpBufferExpireTime = float.NegativeInfinity;
    }

    private bool HasWallJumpAvailable()
    {
        if (!canWallJump)
        {
            return false;
        }
        //Debug.Log("Checking wall jump availability. isGrounded: " + isGrounded + ", Time since last wall contact: " + (Time.time - lastWallContactTime) + ", wallContactGraceTime: " + wallContactGraceTime + ", sameWallJumpLockUntil: " + sameWallJumpLockUntil + ", lastWallJumpedFromDirection: " + lastWallJumpedFromDirection);
        if (isGrounded || Time.time > lastWallContactTime + wallContactGraceTime)
        {
            return false;
        }

        int wallDirection = GetWallDirectionForJump();
        if (wallDirection == 0)
        {
            return false;
        }

        if (Time.time < sameWallJumpLockUntil && wallDirection == lastWallJumpedFromDirection)
        {
            return false;
        }

        return true;
    }

    private void PerformWallJump()
    {
        int wallDirection = GetWallDirectionForJump();
        if (wallDirection == 0)
        {
            return;
        }

        CancelDashSpeedBoost();

        Vector2 force = new Vector2(-wallDirection * wallJumpImpulse.x, wallJumpImpulse.y);

        jumpRequested = false;
        isGrounded = false;
        isJumping = true;
        isJumpSustaining = true;
        isWallSliding = false;
        jumpSustainEndTime = Time.time + jumpSustainTime;
        earliestJumpCutTime = Time.time + minimumJumpCutTime;
        lastGroundedTime = float.NegativeInfinity;
        canBeGroundedTime = Time.time + groundedRecheckDelay;
        didAirHang = false;
        lastWallJumpedFromDirection = wallDirection;
        sameWallJumpLockUntil = Time.time + sameWallJumpLockTime;
        wallJumpMovementLockUntil = Time.time + wallJumpMovementLockTime;
        doubleJumpAvailable = canDoubleJump;
        airDashAvailable = canDash;

        rb.gravityScale = defaultGravityScale;
        rb.linearVelocity = force;

        localScale = new Vector3(Mathf.Sign(force.x) * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        transform.localScale = localScale;

        Debug.Log("Wall jump used");
    }

    private int GetWallDirectionForJump()
    {
        if (Time.time > lastWallContactTime + wallContactGraceTime)
        {
            return 0;
        }

        if (isTouchingWallLeft && !isTouchingWallRight)
        {
            return -1;
        }

        if (isTouchingWallRight && !isTouchingWallLeft)
        {
            return 1;
        }

        return lastWallContactDirection;
    }

    private Vector2 GetWallCheckSize()
    {
        Collider2D collider = GetBodyCollider();
        if (collider == null)
        {
            return Vector2.zero;
        }

        Bounds bounds = collider.bounds;
        float checkWidth = Mathf.Max(0.01f, wallCheckDistance);
        float checkHeight = Mathf.Max(0.1f, bounds.size.y * wallCheckHeightMultiplier);
        return new Vector2(checkWidth, checkHeight);
    }

    private Vector2 GetWallCheckCenter(Vector2 direction)
    {
        Collider2D collider = GetBodyCollider();
        if (collider == null)
        {
            return transform.position;
        }

        Bounds bounds = collider.bounds;
        float horizontalOffset = bounds.extents.x + (Mathf.Max(0.01f, wallCheckDistance) * 0.5f);
        return (Vector2)bounds.center + direction.normalized * horizontalOffset;
    }

    private Collider2D GetBodyCollider()
    {
        if (bodyCollider == null)
        {
            bodyCollider = GetComponent<Collider2D>();
        }

        return bodyCollider;
    }

    IEnumerator AttackCoroutine(float seconds)
    {
        Debug.Log("Starting attack coroutine");
        if (isAttacking) yield break;

        isAttacking = true;
        PlayRandomAttackVoice();
        rb.linearVelocityX = 0; // Stop horizontal movement during attack 
        float clampedHitDelay = Mathf.Max(0f, attackHitDelay);

        if (clampedHitDelay > 0f)
        {
            yield return new WaitForSeconds(clampedHitDelay);
        }

        isAttackHitActive = true;
        PerformAttackHit();
        yield return null;
        isAttackHitActive = false;

        float remainingAttackTime = Mathf.Max(0f, seconds - clampedHitDelay);
        if (remainingAttackTime > 0f)
        {
            yield return new WaitForSeconds(remainingAttackTime);
        }

        isAttacking = false;
        isAttackHitActive = false;
    }

    private void PlayRandomAttackVoice()
    {
        if (attackVoiceClips == null || attackVoiceClips.Length == 0)
        {
            return;
        }

        AudioClip attackVoiceClip = attackVoiceClips[Random.Range(0, attackVoiceClips.Length)];
        if (attackVoiceClip == null)
        {
            return;
        }

        PlayVoiceClip(attackVoiceClip);
    }

    private void PlayInsufficientSpellEnergyVoice()
    {
        PlayVoiceClip(insufficientSpellEnergyClip);
    }

    private void PlayVoiceClip(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        AudioSource audioSource = GetAttackVoiceAudioSource();
        if (audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    private AudioSource GetAttackVoiceAudioSource()
    {
        if (attackVoiceAudioSource != null)
        {
            return attackVoiceAudioSource;
        }

        attackVoiceAudioSource = GetComponent<AudioSource>();
        if (attackVoiceAudioSource == null)
        {
            attackVoiceAudioSource = gameObject.AddComponent<AudioSource>();
            attackVoiceAudioSource.playOnAwake = false;
            attackVoiceAudioSource.spatialBlend = 0f;
        }

        return attackVoiceAudioSource;
    }


    IEnumerator PogoAttackCoroutine(float seconds)
    {
        //        Debug.Log("Starting pogo attack coroutine");
        if (isPogoing) yield break;


        isPogoing = true;
        PlayRandomAttackVoice();
        //rb.linearVelocityX = 0; // Stop horizontal movement during attack 


        isAttackHitActive = true;
        PerformPogoHit();
        yield return null;
        isAttackHitActive = false;

        float remainingPogoTime = Mathf.Max(0f, seconds);
        if (remainingPogoTime > 0f)
        {
            yield return new WaitForSeconds(remainingPogoTime);
        }

        isPogoing = false;
        isAttackHitActive = false;
    }

    IEnumerator UpSlashCoroutine(float seconds)
    {
        Debug.Log("Starting up slash attack coroutine");
        if (isUpSlashing) yield break;


        isUpSlashing = true;
        PlayRandomAttackVoice();
        //rb.linearVelocityX = 0; // Stop horizontal movement during attack 


        isAttackHitActive = true;
        PerformUpSlashHit();
        yield return null;
        isAttackHitActive = false;

        float remainingUpSlashTime = Mathf.Max(0f, seconds);
        if (remainingUpSlashTime > 0f)
        {
            yield return new WaitForSeconds(remainingUpSlashTime);
        }

        isUpSlashing = false;
        isAttackHitActive = false;
    }

    IEnumerator GettingHitCoroutine(float seconds)
    {
        isGettingHit = true;
        yield return new WaitForSeconds(seconds);
        isGettingHit = false;
//        Debug.Log("Finished getting hit state");
        gettingHitCoroutine = null;
    }

    private void PerformAttackHit()
    {
        Vector2 attackCenter = GetAttackCenter();
        Collider2D[] hits = Physics2D.OverlapBoxAll(attackCenter, attackBoxSize, 0f, attackLayerMask);
        HashSet<Rigidbody2D> processedBodies = new HashSet<Rigidbody2D>();

        foreach (Collider2D hit in hits)
        {
            Debug.Log($"Attack hit detected on {hit.gameObject.name} at position {hit.transform.position}");
            if (hit == null)//||hit.isTrigger == true)
                continue;

            Rigidbody2D hitRigidbody = hit.attachedRigidbody;
            if (hitRigidbody == null || hitRigidbody == rb)
                continue;

            if (hitRigidbody.transform.root == transform.root)
                continue;

            if (!processedBodies.Add(hitRigidbody))
                continue;

            if (!TryDealDamage(hitRigidbody.gameObject))
                continue;
            Debug.Log($"Damage successfully dealt to {hitRigidbody.gameObject.name}");

            ApplyPushback(hitRigidbody, attackCenter);
        }
    }

    private void PerformPogoHit()
    {
        Vector2 attackCenter = GetPogoCenter();
        Collider2D[] hits = Physics2D.OverlapBoxAll(attackCenter, pogoAttackBoxSize, 0f, attackLayerMask);
        HashSet<Rigidbody2D> processedBodies = new HashSet<Rigidbody2D>();

        foreach (Collider2D hit in hits)
        {
            //            Debug.Log($"Attack hit detected on {hit.gameObject.name} at position {hit.transform.position}");
            if (hit == null)//||hit.isTrigger == true)
                continue;
            // A living nursery spring is a traversal prop, not an enemy. It
            // must accept the actual down-strike before giving the normal pogo
            // impulse. Ordinary targets retain their existing behavior below.
            var spring=hit.attachedRigidbody!=null?hit.attachedRigidbody.GetComponent<CultureSpringBud>():null;
            if(spring!=null)
            {
                if(Time.time>=nextPogoBounceTime&&spring.TryPogo(rb.position))
                {
                    rb.gravityScale=defaultGravityScale;
                    rb.linearVelocity=new Vector2(rb.linearVelocity.x,1.2f*jumpForce);
                    isJumpSustaining=false;
                    didAirHang=false;
                    nextPogoBounceTime=Time.time+pogoBounceCooldown;
                }
                continue;
            }
            if (hit.attachedRigidbody != null)
                if (Time.time >= nextPogoBounceTime)
                {
                    rb.gravityScale = defaultGravityScale;
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, 1.2f * jumpForce);
                    isJumpSustaining = false;
                    didAirHang = false;
                    nextPogoBounceTime = Time.time + pogoBounceCooldown;
                    //                    Debug.Log($"Pogo bounce applied to {rb.gameObject.name} with jump force: {1.2 * jumpForce}");
                }



            Rigidbody2D hitRigidbody = hit.attachedRigidbody;
            if (hitRigidbody == null || hitRigidbody == rb)
                continue;

            if (hitRigidbody.transform.root == transform.root)
                continue;

            if (!processedBodies.Add(hitRigidbody))
                continue;

            if (!TryDealDamage(hitRigidbody.gameObject))
                continue;
            //            Debug.Log($"Damage successfully dealt to {hitRigidbody.gameObject.name}");

            ApplyPushback(hitRigidbody, attackCenter);
        }
    }


    private void PerformUpSlashHit()
    {
        Vector2 attackCenter = GetUpSlashCenter();
        Collider2D[] hits = Physics2D.OverlapBoxAll(attackCenter, upSlashBoxSize, 0f, attackLayerMask);
        HashSet<Rigidbody2D> processedBodies = new HashSet<Rigidbody2D>();

        foreach (Collider2D hit in hits)
        {
            Debug.Log($"Attack hit detected on {hit.gameObject.name} at position {hit.transform.position}");
            if (hit == null)//||hit.isTrigger == true)
                continue;

            Rigidbody2D hitRigidbody = hit.attachedRigidbody;
            if (hitRigidbody == null || hitRigidbody == rb)
                continue;

            if (hitRigidbody.transform.root == transform.root)
                continue;

            if (!processedBodies.Add(hitRigidbody))
                continue;

            if (!TryDealDamage(hitRigidbody.gameObject))
                continue;
            Debug.Log($"Damage successfully dealt to {hitRigidbody.gameObject.name}");

            ApplyPushback(hitRigidbody, attackCenter);
        }
    }

    private Vector2 GetAttackCenter()
    {
        return (Vector2)transform.position + new Vector2(
            Mathf.Abs(attackBoxOffset.x) * GetFacingDirection(),
            attackBoxOffset.y
        );
    }

    private Vector2 GetPogoCenter()
    {
        return (Vector2)transform.position + new Vector2(
            Mathf.Abs(pogoAttackBoxOffset.x) * GetFacingDirection(),
            pogoAttackBoxOffset.y
        );
    }

    private Vector2 GetUpSlashCenter()
    {
        return (Vector2)transform.position + new Vector2(
            Mathf.Abs(upSlashBoxOffset.x) * GetFacingDirection(),
            upSlashBoxOffset.y
        );
    }

    private float GetFacingDirection()
    {
        if (movementVector.x != 0f)
            return Mathf.Sign(movementVector.x);

        float facing = Mathf.Sign(transform.localScale.x);
        return facing == 0f ? 1f : facing;
    }

    private bool TryDealDamage(GameObject targetObject)
    {
        foreach (MonoBehaviour component in targetObject.GetComponents<MonoBehaviour>())
        {
            if (component == null)
                continue;

            MethodInfo takeDamageMethod = component.GetType().GetMethod(
                "TakeDamage",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                null,
                new[] { typeof(int) },
                null
            );

            if (takeDamageMethod == null)
                continue;

            bool trackedHealthBeforeDamage = TryGetTrackedHealthValue(component, out int healthBeforeDamage);
            takeDamageMethod.Invoke(component, new object[] { attackDamage });

            if (trackedHealthBeforeDamage &&
                (!TryGetTrackedHealthValue(component, out int healthAfterDamage) || healthAfterDamage >= healthBeforeDamage))
            {
                return false;
            }

            if (trackedHealthBeforeDamage && component is EnemyBase enemy && TryGetTrackedHealthValue(component, out int bestiaryHpAfter))
                BestiaryProgress.ObservePlayerHit(enemy, healthBeforeDamage, bestiaryHpAfter);
            if (!(component is BrindleChalkTile) && !(component is Draft3OpeningBall)) PlayerData.AddEnergy(energyGainPerSuccessfulHit);
            //            Debug.Log($"Energy gained. Total energy: {PlayerData.Energy}");
            return true;
        }


        return false;
    }

    private static bool TryGetTrackedHealthValue(MonoBehaviour component, out int healthValue)
    {
        string[] trackedHealthMemberNames = { "hp", "HP", "health", "Health" };
        System.Type componentType = component.GetType();

        foreach (string memberName in trackedHealthMemberNames)
        {
            FieldInfo healthField = componentType.GetField(
                memberName,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
            );

            if (healthField?.FieldType == typeof(int))
            {
                healthValue = (int)healthField.GetValue(component);
                return true;
            }

            PropertyInfo healthProperty = componentType.GetProperty(
                memberName,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
            );

            if (healthProperty?.PropertyType == typeof(int) &&
                healthProperty.CanRead &&
                healthProperty.GetIndexParameters().Length == 0)
            {
                healthValue = (int)healthProperty.GetValue(component);
                return true;
            }
        }

        healthValue = 0;
        return false;
    }

    private void ApplyPushback(Rigidbody2D hitRigidbody, Vector2 attackCenter)
    {
        if (ShouldIgnorePlayerAttackPushback(hitRigidbody))
            return;

        Vector2 direction = hitRigidbody.worldCenterOfMass - attackCenter;
        float horizontalDirection = Mathf.Sign(direction.x);

        if (horizontalDirection == 0f)
        {
            horizontalDirection = GetFacingDirection();
        }

        Vector2 impulse = new Vector2(
            horizontalDirection * attackPushbackImpulse.x,
            attackPushbackImpulse.y
        );
        //        Debug.Log($"Applying pushback to {hitRigidbody.gameObject.name} with impulse {impulse}");

        hitRigidbody.AddForce(impulse, ForceMode2D.Impulse);
        //otherRb.AddForce(direction * pushForce, ForceMode2D.Impulse);
    }

    private bool ShouldIgnorePlayerAttackPushback(Rigidbody2D hitRigidbody)
    {
        return hitRigidbody != null && (hitRigidbody.GetComponentInParent<BossBase>() != null || hitRigidbody.GetComponent<BrindleChalkTile>() != null || hitRigidbody.GetComponent<BrindleDropCaptain>() != null);
    }


    private void OnDrawGizmos()
    {

    }

    private void OnDrawGizmosSelected()
    {
        DrawWallCheckGizmos();
        DrawLedgeGrabGizmos();
        if (groundCheckTransform != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheckTransform.position, groundCheckRadius);
        }

        if (isAttackHitActive)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(GetEditorAttackCenter(), attackBoxSize);
        }
        Gizmos.color = Color.orange;
        Gizmos.DrawWireCube(GetEditorAttackCenter(), attackBoxSize);
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(GetEditorPogoAttackCenter(), pogoAttackBoxSize);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(GetUpSlashCenter(), upSlashBoxSize);

    }

    private void DrawWallCheckGizmos()
    {
        Vector2 wallCheckSize = GetWallCheckSize();
        if (wallCheckSize == Vector2.zero)
        {
            return;
        }

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(GetWallCheckCenter(Vector2.left), wallCheckSize);
        Gizmos.DrawWireCube(GetWallCheckCenter(Vector2.right), wallCheckSize);
    }

    private void DrawLedgeGrabGizmos()
    {
        Collider2D collider = GetBodyCollider();
        if (collider == null)
        {
            return;
        }

        Bounds bounds = collider.bounds;
        int direction = Mathf.Abs(movementVector.x) >= ledgeGrabInputThreshold
            ? (int)Mathf.Sign(movementVector.x)
            : (transform.localScale.x < 0f ? -1 : 1);
        Vector3 rayDirection = Vector3.right * direction;
        Vector3 wallOrigin = new Vector3(
            bounds.center.x,
            bounds.min.y + bounds.size.y * ledgeGrabWallRayHeight,
            transform.position.z
        );
        Vector3 clearOrigin = new Vector3(
            bounds.center.x,
            bounds.min.y + bounds.size.y * ledgeGrabClearRayHeight,
            transform.position.z
        );
        Vector3 topOrigin = new Vector3(
            bounds.center.x + direction * (bounds.extents.x + ledgeGrabForwardDistance + ledgeTopProbeInset),
            bounds.max.y + ledgeTopProbeHeight,
            transform.position.z
        );
        Vector3 secondTopOrigin = topOrigin + Vector3.right * direction * Mathf.Max(0f, ledgeTopProbeSpacing);

        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(wallOrigin, wallOrigin + rayDirection * ledgeGrabForwardDistance);
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(clearOrigin, clearOrigin + rayDirection * ledgeGrabForwardDistance);
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(topOrigin, topOrigin + Vector3.down * ledgeTopRayDistance);
        Gizmos.DrawLine(secondTopOrigin, secondTopOrigin + Vector3.down * ledgeTopRayDistance);

        if (isLedgeGrabbing)
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(ledgeHangPosition, 0.08f);
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(ledgeClimbTargetPosition, 0.08f);
        }
    }

    private Vector2 GetEditorAttackCenter()
    {
        float facing = transform.localScale.x < 0f ? -1f : 1f;

        return (Vector2)transform.position + new Vector2(
            Mathf.Abs(attackBoxOffset.x) * facing,
            attackBoxOffset.y
        );
    }

    private Vector2 GetEditorPogoAttackCenter()
    {
        float facing = transform.localScale.x < 0f ? -1f : 1f;

        return (Vector2)transform.position + new Vector2(
            Mathf.Abs(pogoAttackBoxOffset.x) * facing,
            pogoAttackBoxOffset.y
        );
    }

    private void LateUpdate()
    {
        SyncSlashEffectVisibility();
    }

    public void ResetGravity()
    {
        rb.gravityScale = defaultGravityScale;
    }

    private void SyncSlashEffectVisibility()
    {
        if (pogoSlashEffect != null)
        {
            bool pogoShouldBeVisible = isPogoing; ;
            if (pogoSlashEffect.activeSelf != pogoShouldBeVisible)
            {
                pogoSlashEffect.SetActive(pogoShouldBeVisible);
            }
        }
        if (upSlashEffect != null)
        {
            bool upSlashShouldBeVisible = isUpSlashing; ;
            if (upSlashEffect.activeSelf != upSlashShouldBeVisible)
            {
                upSlashEffect.SetActive(upSlashShouldBeVisible);
            }
        }
        if (attackSlashEffect != null)
        {
            bool AttackSlashShouldBeVisible = isAttacking; ;
            if (attackSlashEffect.activeSelf != AttackSlashShouldBeVisible)
            {
                attackSlashEffect.SetActive(AttackSlashShouldBeVisible);
            }
        }
    }
}
