using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

/// <summary>Original archive guardian. The fork's locked warning and ground
/// sweep must be dodged; Millhand pulls a real toast rack only during Reload,
/// opening a brief sword-damage window. Defeat and lens claim are persistent.</summary>
public sealed class ArchiveStackerBoss : EnemyBase
{
    public const string CompletionKey="waffle-archive-stacker";
    public enum EncounterStage { Awaiting, Warning, Sweep, Reload, Exposed, Defeated }
    public GameObject[] arenaGates;
    public GameObject completionReward;
    public Transform[] racks;
    public SpriteRenderer[] rackIndicators;
    public float leftLimit=-66.5f,rightLimit=-34.5f,floorY=1f;
    public float warningSeconds=1.25f,sweepSeconds=.60f,reloadSeconds=3.8f,exposedSeconds=4.4f;
    public float attackRange=12.8f,attackHeight=3.2f;
    static Sprite solid;
    private SpriteRenderer art,lane;
    private Vector3[] rackOrigins;
    private Color artColor;
    private JonCharacterController player;
    private float deadline;
    private int initialHealth,direction=1,sweepsLeft,pulledIndex=-1;
    private bool hit;
    private VisualElement hud,fill;
    private Label stateLabel,healthLabel;
    public EncounterStage Stage{get;private set;}
    public int InitialHealth=>initialHealth;
    public bool IsEnraged=>hp<=initialHealth*.5f;
    public int Direction=>direction;
    public int PulledIndex=>pulledIndex;
    public float StageRemaining=>Mathf.Max(0,deadline-Time.time);
    public bool HasMillhand=>PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName);
    protected override void Awake()
    {
        base.Awake();ThemedBossAttackArt.First(ThemedBossAttackArt.Kind.Fork);initialHealth=Mathf.Max(1,hp);rb2d.bodyType=RigidbodyType2D.Kinematic;rb2d.linearVelocity=Vector2.zero;
        art=GetComponentInChildren<SpriteRenderer>();artColor=art!=null?art.color:Color.white;
        RegionalBossBodyMotion.Install(this,art,RegionalBossBodyMotion.Kind.Stacker);
        rackOrigins=new Vector3[racks?.Length??0];for(int i=0;i<rackOrigins.Length;i++)if(racks[i]!=null)rackOrigins[i]=racks[i].localPosition;
        Stage=EncounterStage.Awaiting;SetGates(false);RefreshRacks();if(completionReward!=null)completionReward.SetActive(false);
        if(PlayerData.HasCompletedGauntlet(new[]{CompletionKey})||PlayerData.HasInventoryItem(MarginLensPickup.ItemName)){Stage=EncounterStage.Defeated;if(completionReward!=null)completionReward.SetActive(true);gameObject.SetActive(false);}
    }
    private void OnEnable()=>PlayerData.PlayerDied+=ResetAfterDeath;
    protected override void OnDisable(){PlayerData.PlayerDied-=ResetAfterDeath;ClearLane();HideHud();base.OnDisable();}
    protected override void FixedUpdate(){}
    protected override void Update()
    {
        base.Update();if(isDead||Stage==EncounterStage.Defeated||Time.timeScale<=0||PlayerData.HP<=0)return;
        if(player==null)player=FindAnyObjectByType<JonCharacterController>();if(player==null)return;
        if(Stage==EncounterStage.Awaiting)
        {
            if(HasMillhand&&player.transform.position.x>leftLimit+2.6f&&player.transform.position.x<rightLimit-2.6f){SetGates(true);ShowHud();BeginCycle();}
            return;
        }
        if(Stage==EncounterStage.Sweep)TrySweepHit();
        if(Stage==EncounterStage.Reload)TryPullRack();
        if(PlayerData.HP<=0||Stage==EncounterStage.Awaiting)return;
        if(Time.time>=deadline)
        {
            switch(Stage)
            {
                case EncounterStage.Warning:BeginSweep();break;
                case EncounterStage.Sweep:if(--sweepsLeft>0)BeginWarning(-direction);else BeginReload();break;
                case EncounterStage.Reload:case EncounterStage.Exposed:BeginCycle();break;
            }
        }
        RefreshHud();
    }
    protected override void TryDamagePlayer(GameObject hitObject){} // only clearly marked fork sweeps hurt
    public override void TakeDamage(int amount){if(Stage!=EncounterStage.Exposed||amount<=0||isDead)return;base.TakeDamage(amount);RefreshHud();}
    private void BeginCycle()
    {
        pulledIndex=-1;RefreshRacks();sweepsLeft=IsEnraged?2:1;
        BeginWarning(player.transform.position.x<transform.position.x?-1:1);
    }
    private void BeginWarning(int side)
    {
        ClearLane();direction=side;Stage=EncounterStage.Warning;hit=false;deadline=Time.time+Mathf.Max(.95f,warningSeconds-(IsEnraged?.23f:0));
        if(art!=null){art.flipX=side>0;art.color=artColor*new Color(1f,.77f,.42f);}
        if(solid==null)solid=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f),Texture2D.whiteTexture.width);
        var obj=new GameObject("Stacker locked fork lane");obj.transform.SetParent(transform,true);obj.transform.position=new Vector3(transform.position.x+side*attackRange*.5f,floorY+attackHeight*.5f,0);obj.transform.localScale=new Vector3(attackRange/solid.bounds.size.x,attackHeight/solid.bounds.size.y,1);
        lane=obj.AddComponent<SpriteRenderer>();lane.sprite=solid;lane.sortingLayerName="Foreground";lane.sortingOrder=3;lane.color=new Color(1,.62f,.18f,.28f);
        var border=new GameObject("Fork floor mark");border.transform.SetParent(obj.transform,false);border.transform.localPosition=new Vector3(0,-.46f,0);border.transform.localScale=new Vector3(1,.07f,1);var r=border.AddComponent<SpriteRenderer>();r.sprite=solid;r.sortingLayerName="Foreground";r.sortingOrder=4;r.color=new Color(1,.68f,.28f,.92f);
        RefreshRacks();
    }
    private void BeginSweep(){Stage=EncounterStage.Sweep;hit=false;deadline=Time.time+sweepSeconds;if(lane!=null){lane.color=new Color(1f,.18f,.10f,.22f);ThemedBossAttackArt.Attach(lane.gameObject,ThemedBossAttackArt.Kind.Fork,Vector3.one,Vector3.zero,5,direction<0,14);}if(art!=null)art.color=artColor*new Color(1f,.45f,.24f);TrySweepHit();}
    private void TrySweepHit()
    {
        if(hit||player==null||PlayerData.HP<=0)return;
        Vector2 pos=player.transform.position;float dx=(pos.x-transform.position.x)*direction;
        if(dx<-.1f||dx>attackRange+.2f||pos.y<floorY-.2f||pos.y>floorY+attackHeight)return;
        int before=PlayerData.HP;PlayerData.RemoveHP(1);
        if(PlayerData.LastCombatHitShielded&&Stage==EncounterStage.Sweep)hit=true;else if(PlayerData.HP<before&&Stage==EncounterStage.Sweep){hit=true;player.GetComponent<Rigidbody2D>()?.AddForce(new Vector2(direction*3.7f,2.2f),ForceMode2D.Impulse);}
    }
    private void BeginReload()
    {
        ClearLane();pulledIndex=-1;Stage=EncounterStage.Reload;deadline=Time.time+Mathf.Max(2.9f,reloadSeconds-(IsEnraged?.35f:0));
        if(art!=null)art.color=artColor*new Color(1,.82f,.63f);RefreshRacks();
    }
    private void TryPullRack()
    {
        if(!HasMillhand||racks==null||player==null)return;
        var interact=InputSystem.actions?.FindAction("Interact",false);if(interact==null||!interact.enabled||!interact.WasPressedThisFrame())return;
        float best=3.1f*3.1f;int nearest=-1;
        for(int i=0;i<racks.Length;i++){if(racks[i]==null)continue;float sq=((Vector2)(racks[i].position-player.transform.position)).sqrMagnitude;if(sq<best){best=sq;nearest=i;}}
        if(nearest<0)return;
        pulledIndex=nearest;Stage=EncounterStage.Exposed;deadline=Time.time+exposedSeconds;
        if(art!=null)art.color=artColor*new Color(.70f,1f,.78f);RefreshRacks();Debug.Log("Stacker toast rack released by actual Millhand interaction: "+nearest);
    }
    private void RefreshRacks()
    {
        if(racks==null||rackOrigins==null)return;
        for(int i=0;i<racks.Length;i++)
        {
            if(racks[i]==null)continue;
            racks[i].localPosition=rackOrigins[i]+(i==pulledIndex?Vector3.right*(i==0?-1.25f:1.25f):Vector3.zero);
            if(rackIndicators!=null&&i<rackIndicators.Length&&rackIndicators[i]!=null)rackIndicators[i].color=i==pulledIndex?new Color(.42f,1f,.65f):Stage==EncounterStage.Reload?new Color(1f,.69f,.23f):new Color(.50f,.42f,.37f);
        }
    }
    private void ClearLane(){if(lane!=null){lane.gameObject.SetActive(false);Destroy(lane.gameObject);}lane=null;}
    private void SetGates(bool closed){if(arenaGates!=null)foreach(var gate in arenaGates)if(gate!=null)gate.SetActive(closed);}
    private void ResetAfterDeath(){if(Stage==EncounterStage.Defeated||isDead)return;Stage=EncounterStage.Awaiting;hp=initialHealth;hit=false;pulledIndex=-1;ClearLane();SetGates(false);RefreshRacks();if(art!=null){art.color=artColor;art.flipX=false;}HideHud();}
    protected override void Die()
    {
        if(isDead)return;Stage=EncounterStage.Defeated;ClearLane();SetGates(false);HideHud();PlayerData.MarkGauntletCompleted(new[]{CompletionKey});
        if(completionReward!=null)completionReward.SetActive(true);Debug.Log("Archive Stacker defeated: Margin Lens cage released.");base.Die();
    }
    private void ShowHud()
    {
        HideHud();var root=FindAnyObjectByType<UIDocument>()?.rootVisualElement;if(root==null)return;
        hud=new VisualElement{name="ArchiveStackerHud",pickingMode=PickingMode.Ignore};hud.style.position=Position.Absolute;hud.style.top=22;hud.style.left=Length.Percent(29);hud.style.right=Length.Percent(29);hud.style.alignItems=Align.Center;hud.style.paddingTop=7;hud.style.paddingBottom=8;hud.style.backgroundColor=new Color(.04f,.025f,.07f,.88f);
        hud.Add(StoryJournalOverlay.Text("THE STACKER",20,new Color(.95f,.80f,.44f),true));var rail=new VisualElement();rail.style.width=Length.Percent(83);rail.style.height=12;rail.style.backgroundColor=new Color(.16f,.09f,.19f);
        fill=new VisualElement();fill.style.height=Length.Percent(100);fill.style.backgroundColor=new Color(.83f,.50f,.24f);rail.Add(fill);hud.Add(rail);
        healthLabel=StoryJournalOverlay.Text("",14,new Color(.91f,.87f,.78f),true);stateLabel=StoryJournalOverlay.Text("",15,new Color(.91f,.84f,.68f),true);hud.Add(healthLabel);hud.Add(stateLabel);root.Add(hud);RefreshHud();
    }
    private void RefreshHud()
    {
        if(hud==null)return;fill.style.width=Length.Percent(100*Mathf.Clamp01(hp/(float)initialHealth));healthLabel.text=hp+" / "+initialHealth+(IsEnraged?"  |  DOUBLE SWEEP":"");
        stateLabel.text=Stage==EncounterStage.Warning?"Fork warning - jump or leave the marked side":Stage==EncounterStage.Sweep?"FORK SWEEP":Stage==EncounterStage.Reload?"RELOADING - E / north: pull a toast rack":Stage==EncounterStage.Exposed?"EXPOSED - strike!":"";
    }
    private void HideHud(){hud?.RemoveFromHierarchy();hud=null;fill=null;stateLabel=null;healthLabel=null;}
}
