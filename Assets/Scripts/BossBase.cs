using System.Collections.Generic;
using UnityEngine;

public class BossBase : EnemyBase
{
    public enum BossBehaviorState
    {
        Inactive,
        Intro,
        Idle,
        Attack,
        JumpAttack,
        Recovery,
        SummonHelpers,
        PhaseTransition,
        Stunned,
        Dead,
        GroundCharge
    }

    public enum BossPhaseSelectionMode
    {
        OrderedLoop,
        Random
    }

    [System.Serializable]
    public class BossStateStep
    {
        [Tooltip("Behavior state entered for this step.")]
        public BossBehaviorState state = BossBehaviorState.Attack;

        [Tooltip("How long the boss remains in this state. Set to 0 to wait until CompleteCurrentState is called.")]
        [Min(0f)]
        public float duration = 1f;

        [Tooltip("Face the player when this state begins.")]
        public bool facePlayerOnEnter = true;

        [Tooltip("Optional Animator trigger fired when this step starts. If empty, the default trigger for this state is used.")]
        public string animatorTrigger;

        public BossStateStep()
        {
        }

        public BossStateStep(
            BossBehaviorState state,
            float duration,
            bool facePlayerOnEnter = true,
            string animatorTrigger = ""
        )
        {
            this.state = state;
            this.duration = duration;
            this.facePlayerOnEnter = facePlayerOnEnter;
            this.animatorTrigger = animatorTrigger;
        }
    }

    [System.Serializable]
    public class BossPhase
    {
        [Tooltip("Designer-facing name for this phase.")]
        public string phaseName = "Phase";

        [Tooltip("This phase starts when current HP percent is at or below this value.")]
        [Range(0f, 1f)]
        public float enterAtHealthPercent = 1f;

        [Tooltip("Tint multiplied into the boss sprite colors while this phase is active.")]
        public Color phaseTint = Color.white;

        [Tooltip("How this phase chooses its next behavior state.")]
        public BossPhaseSelectionMode selectionMode = BossPhaseSelectionMode.OrderedLoop;

        [Tooltip("When using Random selection, avoid picking the same step twice in a row when possible.")]
        public bool avoidRandomRepeats = true;

        [Tooltip("Behavior states used by this phase.")]
        public BossStateStep[] behaviorLoop =
        {
            new BossStateStep(BossBehaviorState.Attack, 1f),
            new BossStateStep(BossBehaviorState.Recovery, 1f, false)
        };

        public BossPhase()
        {
        }

        public BossPhase(
            string phaseName,
            float enterAtHealthPercent,
            BossPhaseSelectionMode selectionMode,
            BossStateStep[] behaviorLoop
        )
        {
            this.phaseName = phaseName;
            this.enterAtHealthPercent = enterAtHealthPercent;
            this.selectionMode = selectionMode;
            this.behaviorLoop = behaviorLoop;
        }

        public BossPhase(
            string phaseName,
            float enterAtHealthPercent,
            Color phaseTint,
            BossPhaseSelectionMode selectionMode,
            BossStateStep[] behaviorLoop
        )
            : this(phaseName, enterAtHealthPercent, selectionMode, behaviorLoop)
        {
            this.phaseTint = phaseTint;
        }
    }

    [Header("Boss Activation")]
    [Tooltip("Start the boss state machine automatically when the scene begins.")]
    [SerializeField] private bool startsActive = true;

    [Tooltip("Delay after activation before the first behavior begins.")]
    [SerializeField] private float activationDelay = 0f;

    [Tooltip("When Start Active is off, activate the boss when the player enters this radius.")]
    [SerializeField] private bool useActivationZone = true;

    [Tooltip("How close the player must be before an inactive boss activates.")]
    [SerializeField] private float activationRadius = 8f;

    [Tooltip("Optional point to measure activation distance from. If empty, the boss transform is used.")]
    [SerializeField] private Transform activationCheck;

    [Header("Boss Phases")]
    [Tooltip("Phases are selected from HP percentage. Lower thresholds represent later phases.")]
    [SerializeField] private BossPhase[] phases =
    {
        new BossPhase(
            "Phase 1",
            1f,
            Color.white,
            BossPhaseSelectionMode.OrderedLoop,
            new[]
            {
                new BossStateStep(BossBehaviorState.Attack, 1.25f),
                new BossStateStep(BossBehaviorState.Recovery, 0.75f, false),
                new BossStateStep(BossBehaviorState.JumpAttack, 1f),
                new BossStateStep(BossBehaviorState.Recovery, 1f, false)
            }
        ),
        new BossPhase(
            "Phase 2",
            0.65f,
            new Color(1f, 0.85f, 0.7f, 1f),
            BossPhaseSelectionMode.OrderedLoop,
            new[]
            {
                new BossStateStep(BossBehaviorState.Attack, 1f),
                new BossStateStep(BossBehaviorState.JumpAttack, 1f),
                new BossStateStep(BossBehaviorState.Recovery, 0.6f, false),
                new BossStateStep(BossBehaviorState.SummonHelpers, 0.75f),
                new BossStateStep(BossBehaviorState.Recovery, 0.8f, false)
            }
        ),
        new BossPhase(
            "Phase 3",
            0.33f,
            new Color(1f, 0.55f, 0.55f, 1f),
            BossPhaseSelectionMode.Random,
            new[]
            {
                new BossStateStep(BossBehaviorState.Attack, 0.85f),
                new BossStateStep(BossBehaviorState.JumpAttack, 0.9f),
                new BossStateStep(BossBehaviorState.SummonHelpers, 0.65f),
                new BossStateStep(BossBehaviorState.Recovery, 0.45f, false)
            }
        )
    };

    [Tooltip("Restart the behavior loop when the boss enters a new phase.")]
    [SerializeField] private bool restartBehaviorOnPhaseChange = true;

    [Tooltip("Allow the boss to move back to an earlier phase if it is healed above a phase threshold.")]
    [SerializeField] private bool allowPhaseRegression = false;

    [Header("Animation")]
    [Tooltip("Animator used for boss state triggers. If empty, one is searched for on this object or its children.")]
    [SerializeField] private Animator bossAnimator;

    [Tooltip("Fire the matching default trigger when a state step does not provide its own trigger name.")]
    [SerializeField] private bool useDefaultAnimatorTriggers = true;

    [SerializeField] private string introTrigger = "Intro";
    [SerializeField] private string idleTrigger = "Idle";
    [SerializeField] private string attackTrigger = "Attack";
    [SerializeField] private string jumpAttackTrigger = "JumpAttack";
    [SerializeField] private string groundChargeTrigger = "GroundCharge";
    [SerializeField] private string recoveryTrigger = "Recovery";
    [SerializeField] private string summonHelpersTrigger = "SummonHelpers";
    [SerializeField] private string phaseTransitionTrigger = "PhaseTransition";
    [SerializeField] private string stunnedTrigger = "Stunned";

    [Header("Boss Targeting")]
    [Tooltip("Optional player target. If empty, the boss searches for JonCharacterController or Hero.")]
    [SerializeField] private Transform playerTargetOverride;

    [Tooltip("How often the boss searches for the player if no target is assigned.")]
    [SerializeField] private float playerSearchInterval = 0.5f;

    [Header("Attack")]
    [Tooltip("Optional extra collider enabled during the Attack state.")]
    [SerializeField] private Collider2D attackCollider;

    [Tooltip("Delay after entering Attack before the attack collider becomes active.")]
    [SerializeField] private float attackColliderActivationDelay = 0.2f;

    [Header("Jump Attack")]
    [Tooltip("Use this generic jump impulse when entering JumpAttack. Override OnJumpAttackStateEntered for custom jumps.")]
    [SerializeField] private bool useDefaultJumpAttackImpulse = true;

    [Tooltip("Impulse applied toward the player when the default JumpAttack begins.")]
    [SerializeField] private Vector2 jumpAttackImpulse = new Vector2(8f, 10f);

    [Tooltip("Clear current velocity before the default JumpAttack impulse.")]
    [SerializeField] private bool resetVelocityBeforeJumpAttack = true;

    [Header("Ground Charge")]
    [Tooltip("Use this generic ground charge movement when entering GroundCharge. Override the GroundCharge state hooks for custom charges.")]
    [SerializeField] private bool useDefaultGroundCharge = true;

    [Tooltip("How quickly GroundCharge accelerates toward its locked charge speed.")]
    [SerializeField] private float groundChargeAcceleration = 40f;

    [Tooltip("Maximum horizontal speed during GroundCharge.")]
    [SerializeField] private float groundChargeMaxSpeed = 12f;

    [Tooltip("Clear horizontal velocity before GroundCharge begins.")]
    [SerializeField] private bool resetHorizontalVelocityBeforeGroundCharge = true;

    [Tooltip("Stop horizontal movement when GroundCharge ends or hits a stopping collider.")]
    [SerializeField] private bool stopHorizontalVelocityAfterGroundCharge = true;

    [Tooltip("Layers that stop GroundCharge. Leave empty to stop on any non-child collider.")]
    [SerializeField] private LayerMask groundChargeStopMask = 0;

    [Tooltip("Allow trigger contacts to complete GroundCharge.")]
    [SerializeField] private bool groundChargeStopsOnTriggers = true;

    [Header("Helper Summons")]
    [Tooltip("Helper prefabs spawned by the default SummonHelpers state.")]
    [SerializeField] private GameObject[] helperPrefabs;

    [Tooltip("Graphic to spawn behind helpers when they are summoned. This is optional and can be used for effects like a shadow or spawn flash.")]
    [SerializeField] private GameObject[] helperSpawnEffects;

    [Tooltip("Spawn points used by the default SummonHelpers state. If empty, helpers spawn beside the boss.")]
    [SerializeField] private Transform[] helperSpawnPoints;

    [Tooltip("How many helpers are spawned each time SummonHelpers begins.")]
    [SerializeField] private int helpersPerSummon = 2;

   

    [Tooltip("Maximum active helpers spawned by this boss. Set to 0 for no cap.")]
    public int maxActiveHelpers = 6;

    [Tooltip("Fallback offset used when no helper spawn points are assigned.")]
    [SerializeField] private Vector2 fallbackHelperSpawnOffset = new Vector2(2f, 0f);

    [Header("Recovery")]
    [Tooltip("Stop horizontal movement when entering recovery, phase transition, or stun states.")]
    [SerializeField] private bool stopHorizontalVelocityDuringRecovery = true;

    [Header("Debug")]
    [SerializeField] private bool logStateChanges = false;

    private Transform playerTransform;
    private float nextPlayerSearchTime = float.NegativeInfinity;
    private float stateStartTime;
    private float stateEndTime = float.PositiveInfinity;
    private float phaseStartTime;
    private int maxHp;
    private int currentPhaseIndex = -1;
    private int currentStateStepIndex = -1;
    private readonly List<GameObject> activeHelpers = new List<GameObject>();
    private SpriteRenderer[] phaseTintRenderers;
    private Color[] phaseTintBaseColors;
    private float attackColliderActivationTime = float.PositiveInfinity;
    private bool attackColliderIsActive;
    private float groundChargeDirection = 1f;
    private bool groundChargeIsActive;
    private bool isBossActive;
    private bool currentStateCompleted;
    private BossBehaviorState currentState = BossBehaviorState.Inactive;

    public BossBehaviorState CurrentState => currentState;
    public int CurrentPhaseIndex => currentPhaseIndex;
    public BossPhase CurrentPhase => IsValidPhaseIndex(currentPhaseIndex) ? phases[currentPhaseIndex] : null;
    public float CurrentHealthPercent => maxHp > 0 ? Mathf.Clamp01((float)hp / maxHp) : 0f;
    public float CurrentStateElapsed => Time.time - stateStartTime;
    public float CurrentPhaseElapsed => Time.time - phaseStartTime;
    public bool IsBossActive => isBossActive;

    protected virtual void Reset()
    {
        moveSpeed = 0f;
    }

    protected override void Awake()
    {
        base.Awake();
        maxHp = Mathf.Max(1, hp);
        ResolveAnimator();
        CachePhaseTintRenderers();
        SetAttackColliderActive(false);
        gameObject.layer = LayerMask.NameToLayer("Boss");
    }

    protected virtual void Start()
    {
        maxHp = Mathf.Max(Mathf.Max(maxHp, hp), 1);
        EnsurePhaseConfiguration();
        currentPhaseIndex = GetPhaseIndexForHealth();
        ApplyCurrentPhaseTint();

        if (startsActive)
        {
            ActivateBoss();
        }
        else
        {
            EnterState(BossBehaviorState.Inactive, 0f, false);
        }
    }

    protected override void Update()
    {
        if (isDead)
            return;

        base.Update();

        if (isDead)
            return;

        UpdatePhaseFromHealth();

        if (!isBossActive)
            return;

        UpdateCurrentState(Time.deltaTime);

        if (ShouldAdvanceCurrentState())
        {
            AdvanceState();
        }
    }

    protected override void FixedUpdate()
    {
        if (isDead)
            return;

        if (!isBossActive)
        {
            if (!startsActive && useActivationZone && IsPlayerInActivationZone())
            {
                ActivateBoss();
            }

            return;
        }

        FixedUpdateCurrentState(Time.fixedDeltaTime);
        Move();
    }

    protected override void Move()
    {
    }

    public virtual void ActivateBoss()
    {
        if (isDead || isBossActive)
            return;

        EnsurePhaseConfiguration();
        isBossActive = true;
        currentPhaseIndex = GetPhaseIndexForHealth();
        phaseStartTime = Time.time;
        ApplyCurrentPhaseTint();
        OnBossActivated();

        if (activationDelay > 0f)
        {
            EnterState(BossBehaviorState.Intro, activationDelay, false);
            return;
        }

        StartPhaseBehavior(currentPhaseIndex);
    }

    public virtual void DeactivateBoss()
    {
        if (!isBossActive)
            return;

        ExitCurrentState();
        isBossActive = false;
        EnterState(BossBehaviorState.Inactive, 0f, false);
        OnBossDeactivated();
    }

    public virtual void Stun(float duration)
    {
        if (isDead || !isBossActive)
            return;

        ExitCurrentState();
        EnterState(BossBehaviorState.Stunned, Mathf.Max(0f, duration), false);
    }

    public override void TakeDamage(int amount)
    {
        bool wasAlive = !isDead;

        base.TakeDamage(amount);

        if (!wasAlive || isDead || amount <= 0)
            return;

        UpdatePhaseFromHealth();
    }

    protected override void OnCollisionEnter2D(Collision2D collision)
    {
        base.OnCollisionEnter2D(collision);
        TryCompleteGroundChargeFromCollision(collision);
    }

    protected override void OnCollisionStay2D(Collision2D collision)
    {
        base.OnCollisionStay2D(collision);
        TryCompleteGroundChargeFromCollision(collision);
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        base.OnTriggerEnter2D(other);
        TryCompleteGroundChargeFromTrigger(other);
    }

    protected override void OnTriggerStay2D(Collider2D other)
    {
        base.OnTriggerStay2D(other);
        TryCompleteGroundChargeFromTrigger(other);
    }

    protected void CompleteCurrentState()
    {
        if (!isBossActive || currentState == BossBehaviorState.Inactive || currentState == BossBehaviorState.Dead)
            return;

        currentStateCompleted = true;
    }

    protected void ForceState(BossBehaviorState nextState, float duration, bool facePlayerOnEnter = true)
    {
        if (isDead || !isBossActive)
            return;

        ExitCurrentState();
        EnterState(nextState, Mathf.Max(0f, duration), facePlayerOnEnter);
    }

    protected void ForceNextState()
    {
        if (!isBossActive || isDead)
            return;

        AdvanceState();
    }

    protected Transform GetPlayerTransform(bool forceSearch = false)
    {
        ResolvePlayerTransform(forceSearch);
        return playerTransform;
    }

    protected bool TryGetDirectionToPlayer(out float direction)
    {
        direction = facingDirection == 0f ? 1f : facingDirection;
        Transform target = GetPlayerTransform();

        if (target == null)
            return false;

        float deltaX = target.position.x - transform.position.x;

        if (Mathf.Approximately(deltaX, 0f))
            return false;

        direction = Mathf.Sign(deltaX);
        return true;
    }

    protected float GetDirectionToPlayerOrFacing()
    {
        if (TryGetDirectionToPlayer(out float direction))
        {
            return direction;
        }

        return facingDirection == 0f ? 1f : Mathf.Sign(facingDirection);
    }

    protected void FacePlayer()
    {
        FaceDirection(GetDirectionToPlayerOrFacing());
    }

    protected void FaceDirection(float direction)
    {
        if (Mathf.Approximately(direction, 0f))
            return;

        float newFacingDirection = Mathf.Sign(direction);

        if (Mathf.Approximately(newFacingDirection, facingDirection))
            return;

        facingDirection = newFacingDirection;
        UpdateSpriteDirection();
    }

    public void RefreshPhaseTint()
    {
        ApplyCurrentPhaseTint();
    }

    protected virtual void OnBossActivated()
    {
    }

    protected virtual void OnBossDeactivated()
    {
    }

    protected virtual void OnBossPhaseChanged(int previousPhaseIndex, int newPhaseIndex, BossPhase phase)
    {
    }

    protected virtual void OnBossStateEntered(BossBehaviorState state)
    {
    }

    protected virtual void OnBossStateUpdated(BossBehaviorState state, float deltaTime)
    {
    }

    protected virtual void OnBossStateFixedUpdated(BossBehaviorState state, float fixedDeltaTime)
    {
    }

    protected virtual void OnBossStateExited(BossBehaviorState state)
    {
    }

    protected virtual void OnIntroStateEntered()
    {
    }

    protected virtual void OnIntroStateUpdated(float deltaTime)
    {
    }

    protected virtual void OnIntroStateFixedUpdated(float fixedDeltaTime)
    {
    }

    protected virtual void OnIntroStateExited()
    {
    }

    protected virtual void OnIdleStateEntered()
    {
    }

    protected virtual void OnIdleStateUpdated(float deltaTime)
    {
    }

    protected virtual void OnIdleStateFixedUpdated(float fixedDeltaTime)
    {
    }

    protected virtual void OnIdleStateExited()
    {
    }

    protected virtual void OnAttackStateEntered()
    {
        BeginAttackColliderWindow();
    }

    protected virtual void OnAttackStateUpdated(float deltaTime)
    {
        UpdateAttackColliderWindow();
    }

    protected virtual void OnAttackStateFixedUpdated(float fixedDeltaTime)
    {
    }

    protected virtual void OnAttackStateExited()
    {
        EndAttackColliderWindow();
    }

    protected virtual void OnJumpAttackStateEntered()
    {
        if (!useDefaultJumpAttackImpulse || rb2d == null)
            return;

        float jumpDirection = GetDirectionToPlayerOrFacing();

        if (resetVelocityBeforeJumpAttack)
        {
            rb2d.linearVelocity = Vector2.zero;
        }

        rb2d.AddForce(
            new Vector2(jumpDirection * Mathf.Abs(jumpAttackImpulse.x), jumpAttackImpulse.y),
            ForceMode2D.Impulse
        );
    }

    protected virtual void OnJumpAttackStateUpdated(float deltaTime)
    {
    }

    protected virtual void OnJumpAttackStateFixedUpdated(float fixedDeltaTime)
    {
    }

    protected virtual void OnJumpAttackStateExited()
    {
    }

    protected virtual void OnGroundChargeStateEntered()
    {
        BeginGroundCharge();
    }

    protected virtual void OnGroundChargeStateUpdated(float deltaTime)
    {
    }

    protected virtual void OnGroundChargeStateFixedUpdated(float fixedDeltaTime)
    {
        UpdateGroundChargeMovement(fixedDeltaTime);
    }

    protected virtual void OnGroundChargeStateExited()
    {
        EndGroundCharge();
    }

    protected virtual void OnRecoveryStateEntered()
    {
        StopHorizontalVelocityForRecovery();
    }

    protected virtual void OnRecoveryStateUpdated(float deltaTime)
    {
    }

    protected virtual void OnRecoveryStateFixedUpdated(float fixedDeltaTime)
    {
    }

    protected virtual void OnRecoveryStateExited()
    {
    }

    protected virtual void OnSummonHelpersStateEntered()
    {
        SummonHelpers();
    }

    protected virtual void OnSummonHelpersStateUpdated(float deltaTime)
    {
    }

    protected virtual void OnSummonHelpersStateFixedUpdated(float fixedDeltaTime)
    {
    }

    protected virtual void OnSummonHelpersStateExited()
    {
    }

    protected virtual void OnPhaseTransitionStateEntered()
    {
        StopHorizontalVelocityForRecovery();
    }

    protected virtual void OnPhaseTransitionStateUpdated(float deltaTime)
    {
    }

    protected virtual void OnPhaseTransitionStateFixedUpdated(float fixedDeltaTime)
    {
    }

    protected virtual void OnPhaseTransitionStateExited()
    {
    }

    protected virtual void OnStunnedStateEntered()
    {
        StopHorizontalVelocityForRecovery();
    }

    protected virtual void OnStunnedStateUpdated(float deltaTime)
    {
    }

    protected virtual void OnStunnedStateFixedUpdated(float fixedDeltaTime)
    {
    }

    protected virtual void OnStunnedStateExited()
    {
    }

    protected virtual void SummonHelpers()
    {
        if (helperPrefabs == null || helperPrefabs.Length == 0 || helpersPerSummon <= 0)
            return;

        PruneDestroyedHelpers();

        int spawnCount = GetAvailableHelperSpawnCount();

        if (spawnCount <= 0)
            return;

        for (int i = 0; i < spawnCount; i++)
        {



            GameObject helperPrefab = GetHelperPrefab(i);

            if (helperPrefab == null)
                continue;

            Vector3 spawnPosition = GetHelperSpawnPosition(i);
            Quaternion spawnRotation = helperPrefab.transform.rotation;
            GameObject helper = Instantiate(helperPrefab, spawnPosition, spawnRotation);
            activeHelpers.Add(helper);


            GameObject spawnEffect = GetHelperSpawnEffect(i);
            if (spawnEffect != null)
            {
                Instantiate(spawnEffect, spawnPosition, spawnRotation);
            }
        }
    }

    public virtual void DestroyActiveHelpers()
    {
        for (int i = activeHelpers.Count - 1; i >= 0; i--)
        {
            GameObject helper = activeHelpers[i];

            if (helper != null)
            {
                Destroy(helper);
            }
        }

        activeHelpers.Clear();
    }

    protected override void Die()
    {
        if (isDead)
            return;

        ExitCurrentState();
        currentState = BossBehaviorState.Dead;
        isBossActive = false;
        DestroyActiveHelpers();
        base.Die();
    }

    private void EnsurePhaseConfiguration()
    {
        if (phases != null && phases.Length > 0)
            return;

        phases = new[]
        {
            new BossPhase(
                "Phase 1",
                1f,
                Color.white,
                BossPhaseSelectionMode.OrderedLoop,
                new[]
                {
                    new BossStateStep(BossBehaviorState.Attack, 1f),
                    new BossStateStep(BossBehaviorState.Recovery, 1f, false)
                }
            )
        };
    }

    private void UpdatePhaseFromHealth()
    {
        if (!isBossActive || phases == null || phases.Length == 0)
            return;

        int nextPhaseIndex = GetPhaseIndexForHealth();

        if (nextPhaseIndex == currentPhaseIndex)
            return;

        if (!allowPhaseRegression && IsPhaseRegression(nextPhaseIndex))
            return;

        int previousPhaseIndex = currentPhaseIndex;
        currentPhaseIndex = nextPhaseIndex;
        phaseStartTime = Time.time;
        ApplyCurrentPhaseTint();
        OnBossPhaseChanged(previousPhaseIndex, currentPhaseIndex, CurrentPhase);

        if (logStateChanges)
        {
            Debug.Log($"{gameObject.name} entered boss phase {GetCurrentPhaseName()}.");
        }

        if (restartBehaviorOnPhaseChange)
        {
            ExitCurrentState();
            StartPhaseBehavior(currentPhaseIndex);
        }
    }

    private void StartPhaseBehavior(int phaseIndex)
    {
        if (!IsValidPhaseIndex(phaseIndex))
        {
            EnterState(BossBehaviorState.Idle, 0f, false);
            return;
        }

        currentStateStepIndex = GetFirstStepIndex(phases[phaseIndex]);
        EnterCurrentStep();
    }

    private void AdvanceState()
    {
        ExitCurrentState();

        if (currentState == BossBehaviorState.Intro)
        {
            StartPhaseBehavior(currentPhaseIndex);
            return;
        }

        BossPhase phase = CurrentPhase;

        if (phase == null || phase.behaviorLoop == null || phase.behaviorLoop.Length == 0)
        {
            EnterState(BossBehaviorState.Idle, 0f, false);
            return;
        }

        currentStateStepIndex = GetNextStepIndex(phase, currentStateStepIndex);
        EnterCurrentStep();
    }

    private void EnterCurrentStep()
    {
        BossStateStep step = GetCurrentStep();

        if (step == null)
        {
            EnterState(BossBehaviorState.Idle, 0f, false);
            return;
        }

        EnterState(step.state, step.duration, step.facePlayerOnEnter, step.animatorTrigger);
    }

    private void EnterState(
        BossBehaviorState nextState,
        float duration,
        bool facePlayerOnEnter,
        string animatorTrigger = ""
    )
    {
        currentState = nextState;
        currentStateCompleted = false;
        stateStartTime = Time.time;
        stateEndTime = duration > 0f ? Time.time + duration : float.PositiveInfinity;

        if (facePlayerOnEnter)
        {
            FacePlayer();
        }

        if (logStateChanges)
        {
            Debug.Log($"{gameObject.name} boss state: {currentState} ({GetCurrentPhaseName()}).");
        }

        FireAnimatorTrigger(currentState, animatorTrigger);
        OnBossStateEntered(currentState);
        DispatchStateEntered(currentState);
    }

    private void UpdateCurrentState(float deltaTime)
    {
        OnBossStateUpdated(currentState, deltaTime);
        DispatchStateUpdated(currentState, deltaTime);
    }

    private void FixedUpdateCurrentState(float fixedDeltaTime)
    {
        OnBossStateFixedUpdated(currentState, fixedDeltaTime);
        DispatchStateFixedUpdated(currentState, fixedDeltaTime);
    }

    private void ExitCurrentState()
    {
        if (currentState == BossBehaviorState.Inactive || currentState == BossBehaviorState.Dead)
            return;

        DispatchStateExited(currentState);
        OnBossStateExited(currentState);
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        EndAttackColliderWindow();
        EndGroundCharge();
    }

    private void OnDestroy()
    {
        DestroyActiveHelpers();
    }

    private bool ShouldAdvanceCurrentState()
    {
        if (currentState == BossBehaviorState.Inactive || currentState == BossBehaviorState.Dead)
            return false;

        return currentStateCompleted || Time.time >= stateEndTime;
    }

    private BossStateStep GetCurrentStep()
    {
        BossPhase phase = CurrentPhase;

        if (phase == null || phase.behaviorLoop == null)
            return null;

        if (currentStateStepIndex < 0 || currentStateStepIndex >= phase.behaviorLoop.Length)
            return null;

        return phase.behaviorLoop[currentStateStepIndex];
    }

    private int GetFirstStepIndex(BossPhase phase)
    {
        if (phase == null || phase.behaviorLoop == null || phase.behaviorLoop.Length == 0)
            return -1;

        if (phase.selectionMode == BossPhaseSelectionMode.Random)
        {
            return UnityEngine.Random.Range(0, phase.behaviorLoop.Length);
        }

        return 0;
    }

    private int GetNextStepIndex(BossPhase phase, int previousStepIndex)
    {
        if (phase == null || phase.behaviorLoop == null || phase.behaviorLoop.Length == 0)
            return -1;

        if (phase.selectionMode == BossPhaseSelectionMode.Random)
        {
            return GetRandomStepIndex(phase, previousStepIndex);
        }

        return (previousStepIndex + 1 + phase.behaviorLoop.Length) % phase.behaviorLoop.Length;
    }

    private int GetRandomStepIndex(BossPhase phase, int previousStepIndex)
    {
        int stepCount = phase.behaviorLoop.Length;

        if (stepCount <= 1)
            return 0;

        int nextStepIndex = UnityEngine.Random.Range(0, stepCount);

        if (!phase.avoidRandomRepeats || nextStepIndex != previousStepIndex)
            return nextStepIndex;

        return (nextStepIndex + UnityEngine.Random.Range(1, stepCount)) % stepCount;
    }
    

    private int GetPhaseIndexForHealth()
    {
        EnsurePhaseConfiguration();

        float healthPercent = CurrentHealthPercent;
        int bestPhaseIndex = 0;
        float bestThreshold = float.PositiveInfinity;

        for (int i = 0; i < phases.Length; i++)
        {
            BossPhase phase = phases[i];

            if (phase == null)
                continue;

            float threshold = Mathf.Clamp01(phase.enterAtHealthPercent);

            if (healthPercent <= threshold && threshold < bestThreshold)
            {
                bestThreshold = threshold;
                bestPhaseIndex = i;
            }
        }

        return bestPhaseIndex;
    }

    private bool IsPhaseRegression(int nextPhaseIndex)
    {
        if (!IsValidPhaseIndex(currentPhaseIndex) || !IsValidPhaseIndex(nextPhaseIndex))
            return false;

        float currentThreshold = Mathf.Clamp01(phases[currentPhaseIndex].enterAtHealthPercent);
        float nextThreshold = Mathf.Clamp01(phases[nextPhaseIndex].enterAtHealthPercent);
        return nextThreshold > currentThreshold;
    }

    private bool IsValidPhaseIndex(int phaseIndex)
    {
        return phases != null && phaseIndex >= 0 && phaseIndex < phases.Length && phases[phaseIndex] != null;
    }

    private void ResolveAnimator()
    {
        if (bossAnimator != null)
            return;

        bossAnimator = GetComponent<Animator>();

        if (bossAnimator == null)
        {
            bossAnimator = GetComponentInChildren<Animator>();
        }
    }

    private void FireAnimatorTrigger(BossBehaviorState state, string overrideTrigger)
    {
        ResolveAnimator();

        if (bossAnimator == null)
            return;

        string triggerName = !string.IsNullOrWhiteSpace(overrideTrigger)
            ? overrideTrigger
            : GetDefaultAnimatorTrigger(state);

        if (string.IsNullOrWhiteSpace(triggerName))
            return;

        bossAnimator.SetTrigger(triggerName);
    }

    private string GetDefaultAnimatorTrigger(BossBehaviorState state)
    {
        if (!useDefaultAnimatorTriggers)
            return string.Empty;

        switch (state)
        {
            case BossBehaviorState.Intro:
                return introTrigger;
            case BossBehaviorState.Idle:
                return idleTrigger;
            case BossBehaviorState.Attack:
                return attackTrigger;
            case BossBehaviorState.JumpAttack:
                return jumpAttackTrigger;
            case BossBehaviorState.GroundCharge:
                return groundChargeTrigger;
            case BossBehaviorState.Recovery:
                return recoveryTrigger;
            case BossBehaviorState.SummonHelpers:
                return summonHelpersTrigger;
            case BossBehaviorState.PhaseTransition:
                return phaseTransitionTrigger;
            case BossBehaviorState.Stunned:
                return stunnedTrigger;
            default:
                return string.Empty;
        }
    }

    private void CachePhaseTintRenderers()
    {
        if (hitFlashRenderers == null || hitFlashRenderers.Length == 0)
        {
            CacheHitFlashRenderers();
        }

        phaseTintRenderers = hitFlashRenderers;

        if (phaseTintRenderers == null)
            return;

        phaseTintBaseColors = new Color[phaseTintRenderers.Length];

        for (int i = 0; i < phaseTintRenderers.Length; i++)
        {
            SpriteRenderer spriteRenderer = phaseTintRenderers[i];
            phaseTintBaseColors[i] = spriteRenderer != null ? spriteRenderer.color : Color.white;
        }
    }

    private void ApplyCurrentPhaseTint()
    {
        BossPhase phase = CurrentPhase;
        ApplyPhaseTint(phase != null ? phase.phaseTint : Color.white);
    }

    private void ApplyPhaseTint(Color tint)
    {
        if (phaseTintRenderers == null || phaseTintBaseColors == null)
        {
            CachePhaseTintRenderers();
        }

        if (phaseTintRenderers == null || phaseTintBaseColors == null)
            return;

        for (int i = 0; i < phaseTintRenderers.Length; i++)
        {
            SpriteRenderer spriteRenderer = phaseTintRenderers[i];

            if (spriteRenderer == null)
                continue;

            spriteRenderer.color = MultiplyColors(phaseTintBaseColors[i], tint);
        }
    }

    private Color MultiplyColors(Color baseColor, Color tint)
    {
        return new Color(
            baseColor.r * tint.r,
            baseColor.g * tint.g,
            baseColor.b * tint.b,
            baseColor.a * tint.a
        );
    }

    private void ResolvePlayerTransform(bool forceSearch = false)
    {
        if (playerTargetOverride != null)
        {
            playerTransform = playerTargetOverride;
            return;
        }

        if (playerTransform != null)
            return;

        if (!forceSearch && Time.time < nextPlayerSearchTime)
            return;

        nextPlayerSearchTime = Time.time + Mathf.Max(0.05f, playerSearchInterval);

        JonCharacterController jonCharacter = FindAnyObjectByType<JonCharacterController>();

        if (jonCharacter != null)
        {
            playerTransform = jonCharacter.transform;
            return;
        }

        Hero hero = FindAnyObjectByType<Hero>();

        if (hero != null)
        {
            playerTransform = hero.transform;
        }
    }

    private bool IsPlayerInActivationZone()
    {
        Vector2 checkPosition = activationCheck != null
            ? activationCheck.position
            : transform.position;

        Collider2D[] nearbyColliders = Physics2D.OverlapCircleAll(
            checkPosition,
            Mathf.Max(0f, activationRadius)
        );

        foreach (Collider2D nearbyCollider in nearbyColliders)
        {
            if (nearbyCollider == null)
                continue;

            GameObject rootObject = nearbyCollider.transform.root.gameObject;

            if (IsPlayerObject(rootObject))
            {
                return true;
            }
        }

        return false;
    }

    private void StopHorizontalVelocityForRecovery()
    {
        if (!stopHorizontalVelocityDuringRecovery || rb2d == null)
            return;

        rb2d.linearVelocity = new Vector2(0f, rb2d.linearVelocity.y);
    }

    private void BeginGroundCharge()
    {
        groundChargeIsActive = true;
        ResolvePlayerTransform(true);
        groundChargeDirection = GetDirectionToPlayerOrFacing();
        FaceDirection(groundChargeDirection);

        if (!useDefaultGroundCharge || rb2d == null)
            return;

        if (resetHorizontalVelocityBeforeGroundCharge)
        {
            rb2d.linearVelocity = new Vector2(0f, rb2d.linearVelocity.y);
        }
    }

    private void UpdateGroundChargeMovement(float fixedDeltaTime)
    {
        if (!groundChargeIsActive || !useDefaultGroundCharge || rb2d == null)
            return;

        float targetVelocityX = groundChargeDirection * Mathf.Max(0f, groundChargeMaxSpeed);
        float currentVelocityX = rb2d.linearVelocity.x;
        float maxVelocityChange = Mathf.Max(0f, groundChargeAcceleration) * fixedDeltaTime;
        float velocityChange = Mathf.Clamp(
            targetVelocityX - currentVelocityX,
            -maxVelocityChange,
            maxVelocityChange
        );

        rb2d.linearVelocity = new Vector2(currentVelocityX + velocityChange, rb2d.linearVelocity.y);
    }

    private void EndGroundCharge()
    {
        bool shouldStopHorizontalVelocity = groundChargeIsActive || currentState == BossBehaviorState.GroundCharge;
        groundChargeIsActive = false;

        if (!shouldStopHorizontalVelocity || !stopHorizontalVelocityAfterGroundCharge || rb2d == null)
            return;

        rb2d.linearVelocity = new Vector2(0f, rb2d.linearVelocity.y);
    }

    private void TryCompleteGroundChargeFromCollision(Collision2D collision)
    {
        if (!groundChargeIsActive || collision == null)
            return;

        if (!CanGroundChargeStopOnObject(collision.gameObject))
            return;

        if (!IsGroundChargePlayerContact(collision.gameObject) && !HasGroundChargeStoppingContact(collision))
            return;

        CompleteGroundChargeFromContact();
    }

    private void TryCompleteGroundChargeFromTrigger(Collider2D other)
    {
        if (!groundChargeIsActive || !groundChargeStopsOnTriggers || other == null)
            return;

        if (!CanGroundChargeStopOnObject(other.gameObject))
            return;

        CompleteGroundChargeFromContact();
    }

    private void CompleteGroundChargeFromContact()
    {
        EndGroundCharge();
        CompleteCurrentState();
    }

    private bool HasGroundChargeStoppingContact(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint2D contact = collision.GetContact(i);

            if (Mathf.Abs(contact.normal.x) > 0.5f)
            {
                return true;
            }
        }

        return false;
    }

    private bool IsGroundChargePlayerContact(GameObject hitObject)
    {
        if (hitObject == null)
            return false;

        return IsPlayerObject(hitObject.transform.root.gameObject);
    }

    private bool CanGroundChargeStopOnObject(GameObject hitObject)
    {
        if (hitObject == null || hitObject.transform.IsChildOf(transform))
            return false;

        return groundChargeStopMask == 0 ||
            ((1 << hitObject.layer) & groundChargeStopMask.value) != 0;
    }

    private void BeginAttackColliderWindow()
    {
        attackColliderIsActive = false;
        attackColliderActivationTime = Time.time + Mathf.Max(0f, attackColliderActivationDelay);
        SetAttackColliderActive(false);

        if (attackColliderActivationDelay <= 0f)
        {
            ActivateAttackCollider();
        }
    }

    private void UpdateAttackColliderWindow()
    {
        if (attackColliderIsActive || Time.time < attackColliderActivationTime)
            return;

        ActivateAttackCollider();
    }

    private void EndAttackColliderWindow()
    {
        attackColliderIsActive = false;
        attackColliderActivationTime = float.PositiveInfinity;
        SetAttackColliderActive(false);
    }

    private void ActivateAttackCollider()
    {
        attackColliderIsActive = true;
        SetAttackColliderActive(true);
    }

    private void SetAttackColliderActive(bool active)
    {
        if (attackCollider != null)
        {
            attackCollider.enabled = active;
        }
    }

    private GameObject GetHelperPrefab(int helperIndex)
    {
        if (helperPrefabs == null || helperPrefabs.Length == 0)
            return null;

        int prefabIndex = Mathf.Abs(helperIndex) % helperPrefabs.Length;
        return helperPrefabs[prefabIndex];
    }
    private GameObject GetHelperSpawnEffect(int helperIndex)
    {
        if (helperSpawnEffects == null || helperSpawnEffects.Length == 0)
            return null;

        int effectIndex = Mathf.Abs(helperIndex) % helperSpawnEffects.Length;
        Debug.Log($"Spawning helper effect {effectIndex} for helper {helperIndex}");
        return helperSpawnEffects[effectIndex];
        

    }

    private int GetAvailableHelperSpawnCount()
    {
        int requestedCount = Mathf.Max(0, helpersPerSummon);

        if (maxActiveHelpers <= 0)
            return requestedCount;

        int remainingHelperSlots = Mathf.Max(0, maxActiveHelpers - activeHelpers.Count);
        return Mathf.Min(requestedCount, remainingHelperSlots);
    }

    private void PruneDestroyedHelpers()
    {
        activeHelpers.RemoveAll(helper => helper == null);
    }

    private Vector3 GetHelperSpawnPosition(int helperIndex)
    {
        if (helperSpawnPoints != null && helperSpawnPoints.Length > 0)
        {
            Transform spawnPoint = helperSpawnPoints[Mathf.Abs(helperIndex) % helperSpawnPoints.Length];

            if (spawnPoint != null)
            {
                return spawnPoint.position;
            }
        }

        float side = helperIndex % 2 == 0 ? 1f : -1f;
        float direction = (facingDirection == 0f ? 1f : facingDirection) * side;

        return transform.position + new Vector3(
            fallbackHelperSpawnOffset.x * direction,
            fallbackHelperSpawnOffset.y,
            0f
        );
    }

    private string GetCurrentPhaseName()
    {
        BossPhase phase = CurrentPhase;

        if (phase == null || string.IsNullOrEmpty(phase.phaseName))
            return "No Phase";

        return phase.phaseName;
    }

    private void DispatchStateEntered(BossBehaviorState state)
    {
        switch (state)
        {
            case BossBehaviorState.Intro:
                OnIntroStateEntered();
                break;
            case BossBehaviorState.Idle:
                OnIdleStateEntered();
                break;
            case BossBehaviorState.Attack:
                OnAttackStateEntered();
                break;
            case BossBehaviorState.JumpAttack:
                OnJumpAttackStateEntered();
                break;
            case BossBehaviorState.GroundCharge:
                OnGroundChargeStateEntered();
                break;
            case BossBehaviorState.Recovery:
                OnRecoveryStateEntered();
                break;
            case BossBehaviorState.SummonHelpers:
                OnSummonHelpersStateEntered();
                break;
            case BossBehaviorState.PhaseTransition:
                OnPhaseTransitionStateEntered();
                break;
            case BossBehaviorState.Stunned:
                OnStunnedStateEntered();
                break;
        }
    }

    private void DispatchStateUpdated(BossBehaviorState state, float deltaTime)
    {
        switch (state)
        {
            case BossBehaviorState.Intro:
                OnIntroStateUpdated(deltaTime);
                break;
            case BossBehaviorState.Idle:
                OnIdleStateUpdated(deltaTime);
                break;
            case BossBehaviorState.Attack:
                OnAttackStateUpdated(deltaTime);
                break;
            case BossBehaviorState.JumpAttack:
                OnJumpAttackStateUpdated(deltaTime);
                break;
            case BossBehaviorState.GroundCharge:
                OnGroundChargeStateUpdated(deltaTime);
                break;
            case BossBehaviorState.Recovery:
                OnRecoveryStateUpdated(deltaTime);
                break;
            case BossBehaviorState.SummonHelpers:
                OnSummonHelpersStateUpdated(deltaTime);
                break;
            case BossBehaviorState.PhaseTransition:
                OnPhaseTransitionStateUpdated(deltaTime);
                break;
            case BossBehaviorState.Stunned:
                OnStunnedStateUpdated(deltaTime);
                break;
        }
    }

    private void DispatchStateFixedUpdated(BossBehaviorState state, float fixedDeltaTime)
    {
        switch (state)
        {
            case BossBehaviorState.Intro:
                OnIntroStateFixedUpdated(fixedDeltaTime);
                break;
            case BossBehaviorState.Idle:
                OnIdleStateFixedUpdated(fixedDeltaTime);
                break;
            case BossBehaviorState.Attack:
                OnAttackStateFixedUpdated(fixedDeltaTime);
                break;
            case BossBehaviorState.JumpAttack:
                OnJumpAttackStateFixedUpdated(fixedDeltaTime);
                break;
            case BossBehaviorState.GroundCharge:
                OnGroundChargeStateFixedUpdated(fixedDeltaTime);
                break;
            case BossBehaviorState.Recovery:
                OnRecoveryStateFixedUpdated(fixedDeltaTime);
                break;
            case BossBehaviorState.SummonHelpers:
                OnSummonHelpersStateFixedUpdated(fixedDeltaTime);
                break;
            case BossBehaviorState.PhaseTransition:
                OnPhaseTransitionStateFixedUpdated(fixedDeltaTime);
                break;
            case BossBehaviorState.Stunned:
                OnStunnedStateFixedUpdated(fixedDeltaTime);
                break;
        }
    }

    private void DispatchStateExited(BossBehaviorState state)
    {
        switch (state)
        {
            case BossBehaviorState.Intro:
                OnIntroStateExited();
                break;
            case BossBehaviorState.Idle:
                OnIdleStateExited();
                break;
            case BossBehaviorState.Attack:
                OnAttackStateExited();
                break;
            case BossBehaviorState.JumpAttack:
                OnJumpAttackStateExited();
                break;
            case BossBehaviorState.GroundCharge:
                OnGroundChargeStateExited();
                break;
            case BossBehaviorState.Recovery:
                OnRecoveryStateExited();
                break;
            case BossBehaviorState.SummonHelpers:
                OnSummonHelpersStateExited();
                break;
            case BossBehaviorState.PhaseTransition:
                OnPhaseTransitionStateExited();
                break;
            case BossBehaviorState.Stunned:
                OnStunnedStateExited();
                break;
        }
    }

    private void OnValidate()
    {
        activationDelay = Mathf.Max(0f, activationDelay);
        activationRadius = Mathf.Max(0f, activationRadius);
        playerSearchInterval = Mathf.Max(0.05f, playerSearchInterval);
        attackColliderActivationDelay = Mathf.Max(0f, attackColliderActivationDelay);
        groundChargeAcceleration = Mathf.Max(0f, groundChargeAcceleration);
        groundChargeMaxSpeed = Mathf.Max(0f, groundChargeMaxSpeed);
        helpersPerSummon = Mathf.Max(0, helpersPerSummon);
        maxActiveHelpers = Mathf.Max(0, maxActiveHelpers);

        if (phases == null)
            return;

        foreach (BossPhase phase in phases)
        {
            if (phase == null)
                continue;

            phase.enterAtHealthPercent = Mathf.Clamp01(phase.enterAtHealthPercent);

            if (phase.behaviorLoop == null)
                continue;

            foreach (BossStateStep step in phase.behaviorLoop)
            {
                if (step != null)
                {
                    step.duration = Mathf.Max(0f, step.duration);
                }
            }
        }
    }

    protected virtual void OnDrawGizmosSelected()
    {
        if (startsActive || !useActivationZone)
            return;

        Gizmos.color = isBossActive ? Color.red : Color.yellow;

        Vector3 checkPosition = activationCheck != null
            ? activationCheck.position
            : transform.position;

        Gizmos.DrawWireSphere(checkPosition, Mathf.Max(0f, activationRadius));
    }
}
