using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>Flight encounter: bait a locked exhaust warning onto a powered lamp,
/// dodge, then attack the temporarily grounded harness. All health and retry
/// state is local; only genuine victory persists.</summary>
public sealed class PancakeKingFlight : EnemyBase
{
    public const string CompletionKey = "dropfields-pancake-king";
    public enum EncounterStage { Awaiting, Hover, Warning, Exhaust, Crashing, Grounded, Defeated }
    [SerializeField] private GameObject[] arenaGates;
    [SerializeField] private GameObject completionReward;
    [SerializeField] private SpriteRenderer[] lampIndicators;
    [SerializeField] private float leftLimit = -67f, rightLimit = -33f;
    [SerializeField] private float floorY = 1f, ceilingY = 15f, hoverY = 11.5f, landedY = 3.1f;
    [SerializeField] private float warningDuration = 1.5f, exhaustDuration = .60f, groundedDuration = 4.6f;
    private const float LaneWidth = 3.1f;
    private static Sprite square;
    private readonly List<float> lanes = new List<float>();
    private readonly List<GameObject> visuals = new List<GameObject>();
    private JonCharacterController player;
    private SpriteRenderer art;
    private SpriteRenderer[] lampLenses;
    private Color artColor;
    private Vector2 origin;
    private Vector2 goal;
    private float deadline;
    private int initialHealth, cycle, overloaded = -1;
    private bool exhaustHit;
    private VisualElement hud, fill;
    private Label status, number;

    public EncounterStage Stage { get; private set; }
    public bool IsEnraged => hp <= initialHealth * .5f;
    public int InitialHealth => initialHealth;
    public int OverloadedLamp => overloaded;
    public IReadOnlyList<float> WarningCenters => lanes;

    protected override void Awake()
    {
        base.Awake();
        initialHealth = Mathf.Max(1, hp);
        art = GetComponentInChildren<SpriteRenderer>();
        artColor = art != null ? art.color : Color.white;
        if (art != null) { art.sortingLayerName = "Hero"; art.sortingOrder = -1; }
        SlimeFlightMotion.Install(this,art);CacheHitFlashRenderers();
        rb2d.bodyType = RigidbodyType2D.Kinematic;
        rb2d.linearVelocity = Vector2.zero;
        origin = new Vector2(rb2d.position.x, hoverY);
        rb2d.position = origin;
        goal = origin;
        Stage = EncounterStage.Awaiting;
        SetGates(false);
        CreateLampLenses();
        PowerLamps();
        if (completionReward != null) completionReward.SetActive(false);
        if (PlayerData.HasCompletedGauntlet(new[] { CompletionKey }) ||
            PlayerData.HasInventoryItem(PlayerData.SecondWindItemName))
        {
            Stage = EncounterStage.Defeated;
            DarkenLamps();
            if (completionReward != null) completionReward.SetActive(true);
            gameObject.SetActive(false);
        }
    }

    private void OnEnable() => PlayerData.PlayerDied += ResetAfterDeath;
    protected override void OnDisable()
    {
        PlayerData.PlayerDied -= ResetAfterDeath;
        ClearLanes();
        HideHud();
        base.OnDisable();
    }

    protected override void FixedUpdate()
    {
        if (isDead || Stage == EncounterStage.Defeated || Time.timeScale <= 0f) return;
        float speed = Stage == EncounterStage.Crashing ? 20f : (Stage == EncounterStage.Warning ? 24f : 8f);
        Vector2 step = Vector2.MoveTowards(rb2d.position, goal, speed * Time.fixedDeltaTime);
        rb2d.MovePosition(step);
    }

    protected override void Update()
    {
        base.Update();
        if (isDead || Stage == EncounterStage.Defeated || Time.timeScale <= 0 || PlayerData.HP <= 0) return;
        if (player == null) player = FindAnyObjectByType<JonCharacterController>();
        if (player == null) return;
        if (Stage == EncounterStage.Awaiting)
        {
            float x = player.transform.position.x;
            if (x > leftLimit + 2.6f && x < rightLimit - 2.6f)
            {
                SetGates(true);
                ShowHud();
                BeginHover();
            }
            return;
        }
        if (Stage == EncounterStage.Exhaust) TryExhaustHit();
        if (PlayerData.HP <= 0 || Stage == EncounterStage.Awaiting) return;
        if (Time.time >= deadline)
        {
            switch (Stage)
            {
                case EncounterStage.Hover: BeginWarning(); break;
                case EncounterStage.Warning: BeginExhaust(); break;
                case EncounterStage.Exhaust: FinishExhaust(); break;
                case EncounterStage.Crashing: BeginGrounded(); break;
                case EncounterStage.Grounded: BeginHover(); break;
            }
        }
        RefreshHud();
    }

    public override void TakeDamage(int amount)
    {
        if (Stage != EncounterStage.Grounded || amount <= 0 || isDead) return;
        base.TakeDamage(amount);
        RefreshHud();
    }

    // The moving body isn't an untelegraphed source of damage; the exhaust is.
    protected override void TryDamagePlayer(GameObject hitObject) { }

    private void BeginHover()
    {
        ClearLanes();
        PowerLamps();
        Stage = EncounterStage.Hover;
        cycle++;
        float center = (leftLimit + rightLimit) * .5f;
        goal = new Vector2(center + (cycle % 2 == 0 ? 7f : -7f), hoverY);
        deadline = Time.time + (IsEnraged ? 1.0f : 1.5f);
        SetArt(new Color(1f, .84f, .48f));
    }

    private void BeginWarning()
    {
        Stage = EncounterStage.Warning;
        float x = Mathf.Clamp(player.transform.position.x, leftLimit + 2f, rightLimit - 2f);
        lanes.Add(x);
        goal = new Vector2(x, hoverY);
        if (IsEnraged)
        {
            // Offset the second lane, never cover the full arena.
            float second = x + (x < (leftLimit + rightLimit) * .5f ? 7.5f : -7.5f);
            if (second > leftLimit + 2f && second < rightLimit - 2f) lanes.Add(second);
        }
        foreach (float lane in lanes) CreateLane(lane);
        SetLaneColors(false);
        SetArt(new Color(1f, .68f, .35f));
        deadline = Time.time + Mathf.Max(1.05f, warningDuration - (IsEnraged ? .25f : 0f));
    }

    private void BeginExhaust()
    {
        Stage = EncounterStage.Exhaust;
        exhaustHit = false;
        SetLaneColors(true);
        deadline = Time.time + exhaustDuration;
        // A lamp is physically overlapped by the exhaust lane; not a timer reward.
        if (lampIndicators != null)
            for (int i = 0; i < lampIndicators.Length && overloaded < 0; i++)
            {
                var lamp = lampIndicators[i];
                if (lamp == null) continue;
                foreach (float x in lanes)
                    if (Mathf.Abs(x - lamp.transform.position.x) <= LaneWidth * .5f)
                    {
                        overloaded = i;
                        SetLampColor(i, new Color(.20f, .84f, .91f));
                        Debug.Log("Pancake King harness overloaded at lamp " + i);
                        break;
                    }
            }
        TryExhaustHit();
    }

    private void FinishExhaust()
    {
        ClearLanes();
        if (overloaded < 0) { BeginHover(); return; }
        Stage = EncounterStage.Crashing;
        float lampX = lampIndicators[overloaded].transform.position.x;
        float center = (leftLimit + rightLimit) * .5f;
        float side = lampX < center ? 1f : -1f;
        // Change the crash position in phase two but keep it reachable by normal movement.
        goal = new Vector2(lampX + side * (IsEnraged ? 3.5f : 2.2f), landedY);
        deadline = Time.time + Mathf.Max(.65f, Vector2.Distance(rb2d.position, goal) / 20f + .12f);
        SetArt(new Color(.64f, .91f, 1f));
    }

    private void BeginGrounded()
    {
        rb2d.position = goal;
        Stage = EncounterStage.Grounded;
        deadline = Time.time + groundedDuration;
        SetArt(new Color(.65f, 1f, .83f));
    }

    private void TryExhaustHit()
    {
        if (exhaustHit || player == null || PlayerData.HP <= 0) return;
        Vector3 p = player.transform.position;
        if (p.y < floorY - .5f || p.y > ceilingY + .5f) return;
        foreach (float x in lanes)
        {
            if (Mathf.Abs(p.x - x) > LaneWidth * .5f + .27f) continue;
            int before = PlayerData.HP;
            PlayerData.RemoveHP(1);
            if(PlayerData.LastCombatHitShielded&&Stage==EncounterStage.Exhaust)exhaustHit=true;
            else if (PlayerData.HP < before)
            {
                // A fatal hit invokes retry reset synchronously; don't reapply post-death state.
                if (Stage != EncounterStage.Exhaust) return;
                exhaustHit = true;
                player.GetComponent<Rigidbody2D>()?.AddForce(new Vector2(p.x >= x ? 4f : -4f, 3f), ForceMode2D.Impulse);
            }
            break;
        }
    }

    private void CreateLane(float x)
    {
        if (square == null)
            square = Sprite.Create(Texture2D.whiteTexture, new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height), new Vector2(.5f,.5f),Texture2D.whiteTexture.width);
        float height = ceilingY - floorY;
        GameObject column = new GameObject("Locked exhaust lane");
        column.transform.SetParent(transform.parent, true); // does not move with the flying boss
        column.transform.position = new Vector3(x, floorY + height * .5f);
        column.transform.localScale = new Vector3(LaneWidth, height, 1);
        var sr = column.AddComponent<SpriteRenderer>();
        sr.sprite = square; sr.sortingLayerName = "Foreground"; sr.sortingOrder = 4;
        for (int i = 0; i < 4; i++)
        {
            var item = new GameObject(i == 0 ? "Floor telegraph" : "Exhaust streak");
            item.transform.SetParent(column.transform, false);
            item.transform.localPosition = i == 0 ? new Vector3(0,-.46f) : new Vector3((i-2)*.27f,0);
            item.transform.localScale = i == 0 ? new Vector3(1,.05f,1) : new Vector3(i == 2 ? .19f : .08f,.94f,1);
            var r = item.AddComponent<SpriteRenderer>();r.sprite=i==0?square:OriginalAttackArt.FlameStreak();r.sortingLayerName="Foreground";r.sortingOrder=5;if(i>0)item.AddComponent<ExhaustStreakMotion>();
        }
        visuals.Add(column);
    }

    private void SetLaneColors(bool active)
    {
        foreach (var lane in visuals)
        {
            if (lane == null) continue;
            lane.GetComponent<SpriteRenderer>().color = active ? new Color(1f,.34f,.12f,.42f) : new Color(1f,.67f,.18f,.19f);
            for (int i=0; i<lane.transform.childCount; i++)
                lane.transform.GetChild(i).GetComponent<SpriteRenderer>().color = i == 0 ?
                    (active ? Color.white : new Color(1f,.75f,.25f)) :
                    (active ? new Color(1f,.91f,.58f,.75f) : new Color(1f,.68f,.21f,.10f));
        }
    }
    private void ClearLanes()
    {
        foreach (var lane in visuals) if (lane != null) { lane.SetActive(false); Destroy(lane); }
        visuals.Clear(); lanes.Clear();
    }
    private void SetGates(bool closed)
    {
        if (arenaGates == null) return;
        foreach (var gate in arenaGates) if (gate != null) gate.SetActive(closed);
    }
    private void CreateLampLenses()
    {
        if(lampIndicators==null)return;
        if(square==null)square=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f),Texture2D.whiteTexture.width);
        lampLenses=new SpriteRenderer[lampIndicators.Length];
        for(int i=0;i<lampIndicators.Length;i++)
        {
            var frame=lampIndicators[i];if(frame==null)continue;
            var lens=new GameObject("Signal lens");
            lens.transform.SetParent(frame.transform,false);
            lens.transform.localPosition=new Vector3(0,.03f,0);
            lens.transform.localScale=new Vector3(.68f,.55f,1);
            var r=lens.AddComponent<SpriteRenderer>();r.sprite=OriginalAttackArt.LampGlass();r.sortingLayerName="Foreground";r.sortingOrder=3;lampLenses[i]=r;
        }
    }
    private void SetLampColor(int index,Color color)
    {
        var frame=lampIndicators[index];if(frame!=null)frame.color=color;
        if(lampLenses!=null&&lampLenses[index]!=null)lampLenses[index].color=color;
    }
    private void PowerLamps()
    {
        overloaded = -1;
        if (lampIndicators == null) return;
        for (int i=0;i<lampIndicators.Length;i++) SetLampColor(i,new Color(1f,.18f,.11f));
    }
    private void DarkenLamps()
    {
        if (lampIndicators == null) return;
        for (int i=0;i<lampIndicators.Length;i++) SetLampColor(i,new Color(.28f,.42f,.42f));
    }
    private void SetArt(Color tint) { if (art != null) art.color = artColor * tint; }

    private void ResetAfterDeath()
    {
        if (isDead || Stage == EncounterStage.Defeated) return;
        Stage = EncounterStage.Awaiting; hp = initialHealth; cycle = 0; exhaustHit = false;
        ClearLanes(); SetGates(false); PowerLamps(); HideHud();
        goal = origin; rb2d.position = origin;
        SetArt(Color.white);
    }

    protected override void Die()
    {
        if (isDead) return;
        Stage = EncounterStage.Defeated;
        ClearLanes(); SetGates(false); DarkenLamps(); HideHud();
        PlayerData.MarkGauntletCompleted(new[] { CompletionKey });
        if (completionReward != null) completionReward.SetActive(true);
        Debug.Log("Pancake King defeated: flight harness available.");
        base.Die();
    }

    private void ShowHud()
    {
        HideHud();
        var doc = FindAnyObjectByType<UIDocument>();
        if (doc == null || doc.rootVisualElement == null) return;
        hud = new VisualElement { name="PancakeKingHud", pickingMode=PickingMode.Ignore };
        hud.style.position=Position.Absolute; hud.style.bottom=24; hud.style.left=Length.Percent(27); hud.style.right=Length.Percent(27);
        hud.style.alignItems=Align.Center; hud.style.paddingTop=7; hud.style.paddingBottom=10;
        hud.style.backgroundColor=new Color(.03f,.04f,.035f,.85f);
        hud.Add(StoryJournalOverlay.Text("PANCAKE KING",20,new Color(.99f,.84f,.52f),true));
        var bar = new VisualElement { pickingMode=PickingMode.Ignore };
        bar.style.width=Length.Percent(90);bar.style.height=10;bar.style.backgroundColor=new Color(.20f,.18f,.15f);
        fill=new VisualElement { pickingMode=PickingMode.Ignore };fill.style.height=Length.Percent(100);
        fill.style.backgroundColor=new Color(.92f,.60f,.22f);bar.Add(fill);hud.Add(bar);
        number=StoryJournalOverlay.Text("",13,new Color(.77f,.83f,.79f));hud.Add(number);
        status=StoryJournalOverlay.Text("",15,new Color(.97f,.77f,.40f),true);hud.Add(status);
        doc.rootVisualElement.Add(hud);RefreshHud();
    }
    private void RefreshHud()
    {
        if (fill == null || number == null || status == null) return;
        fill.style.width=Length.Percent(100f*Mathf.Clamp01(hp/(float)initialHealth));
        number.text=$"{Mathf.Max(0,hp)} / {initialHealth}"+(IsEnraged?"  |  OVERDRIVE":"");
        status.text=Stage==EncounterStage.Grounded?"HARNESS GROUNDED - STRIKE":
            Stage==EncounterStage.Crashing?"HARNESS OVERLOADED":
            Stage==EncounterStage.Exhaust?"EXHAUST - CLEAR THE LANES":
            Stage==EncounterStage.Warning?"TARGET LOCKED - DODGE":"ARMORED - BAIT EXHAUST ONTO RED LAMPS";
        status.style.color=Stage==EncounterStage.Grounded?new Color(.62f,1f,.79f):new Color(.98f,.72f,.38f);
    }
    private void HideHud()
    {
        hud?.RemoveFromHierarchy();hud=null;fill=null;number=null;status=null;
    }
}

