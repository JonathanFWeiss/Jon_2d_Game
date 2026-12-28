using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

/// <summary>The discarded weighing engine has a locked falling counterweight.
/// Survive its drop, then physically pull the lit calibration brake with Millhand.
/// Two consecutive brakes are required after half health. No permanent gate is
/// released until actual sword damage defeats the unshielded engine.</summary>
public sealed class HarvestReclaimer:EnemyBase
{
    public const string CompletionKey="harvest-reclaimer-defeated",PassageItem="HarvestReclaimerReturn";
    public enum ReclaimerStage{Waiting,Warning,Falling,BrakeWindow,Exposed,Defeated}
    public GameObject leftArenaGate,rightArenaGate;
    public Transform[] brakes;
    public SpriteRenderer[] brakeArt;
    public TextMeshPro[] brakeLabels;
    public float leftLimit=-43f,rightLimit=-8f,floorY=1f,warningSeconds=1.6f,fallSpeed=14f,brakeSeconds=10f,exposedSeconds=6f;
    public ReclaimerStage Stage{get;private set;}
    public int RequiredBrake{get;private set;}=-1;
    public int RemainingBrakes{get;private set;}
    public int DropsLaunched{get;private set;}
    public int BrakesPulled{get;private set;}
    public float LockedX{get;private set;}
    public bool HasDamagedDrop{get;private set;}
    public int InitialHealth=>initialHealth;
    public bool Enraged=>hp<=initialHealth*.5f;
    public float StageRemaining=>Mathf.Max(0,deadline-Time.time);
    int initialHealth,cycle,dropsRemaining;
    float deadline;
    bool nextDrop;
    JonCharacterController hero;
    SpriteRenderer art;
    Color baseColor;
    Vector3 baseScale;
    GameObject warning,mass;
    static Sprite pixel;
    VisualElement hud,fill;
    Label stateLabel,healthLabel;

    protected override void Awake()
    {
        base.Awake();ThemedBossAttackArt.First(ThemedBossAttackArt.Kind.Counterweight);initialHealth=Mathf.Max(1,hp);rb2d.bodyType=RigidbodyType2D.Kinematic;rb2d.linearVelocity=Vector2.zero;contactDamage=0;
        art=GetComponentInChildren<SpriteRenderer>();if(art!=null){baseColor=art.color;baseScale=art.transform.localScale;}
        RegionalBossBodyMotion.Install(this,art,RegionalBossBodyMotion.Kind.Reclaimer);
        if(PlayerData.HasInventoryItem(PassageItem)||PlayerData.HasCompletedGauntlet(new[]{CompletionKey}))
        {PlayerData.TryGrantUniqueInventoryItem(PassageItem);Stage=ReclaimerStage.Defeated;Gates(false,false);RefreshBrakes();gameObject.SetActive(false);return;}
        Stage=ReclaimerStage.Waiting;Gates(false,true);RefreshBrakes();
    }
    void OnEnable()=>PlayerData.PlayerDied+=ResetAfterDeath;
    protected override void OnDisable(){PlayerData.PlayerDied-=ResetAfterDeath;ClearDrop();HideHud();base.OnDisable();}
    protected override void FixedUpdate(){}
    protected override void TryDamagePlayer(GameObject hitObject){}
    public override void TakeDamage(int amount){if(Stage!=ReclaimerStage.Exposed||isDead||amount<=0)return;base.TakeDamage(amount);RefreshHud();}
    protected override void Update()
    {
        base.Update();if(isDead||Stage==ReclaimerStage.Defeated||PlayerData.HP<=0||Time.timeScale<=0)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null)return;
        if(Stage==ReclaimerStage.Waiting)
        {
            var p=hero.transform.position;if(p.x>leftLimit+2.5f&&p.x<rightLimit-2.5f&&p.y<floorY+5f){Gates(true,true);ShowHud();BeginCycle();}return;
        }
        if(Stage==ReclaimerStage.Warning)
        {
            // The floor stripe and column stay at the locked x, never chase.
            if(Time.time>=deadline){if(nextDrop){nextDrop=false;LockWarning();}else LaunchDrop();}
        }
        else if(Stage==ReclaimerStage.Falling)
        {
            if(mass==null){BeginBrakeWindow();return;}
            Vector3 p=mass.transform.position;float oldY=p.y;p.y=Mathf.Max(floorY+1.05f,p.y-fallSpeed*Time.deltaTime);mass.transform.position=p;
            var h=hero.transform.position;
            if(!HasDamagedDrop&&Mathf.Abs(h.x-LockedX)<1.65f&&h.y>=p.y-1.1f&&h.y<=oldY+1.5f)
            {int before=PlayerData.HP;PlayerData.RemoveHP(1);if(Stage!=ReclaimerStage.Falling)return;if(PlayerData.HP<before||PlayerData.LastCombatHitShielded)HasDamagedDrop=true;}
            if(p.y<=floorY+1.06f)
            {
                ClearDrop();if(dropsRemaining>0){Stage=ReclaimerStage.Warning;nextDrop=true;deadline=Time.time+.45f;}else BeginBrakeWindow();
            }
        }
        else if(Stage==ReclaimerStage.BrakeWindow)
        {
            if(Time.time>=deadline){BeginCycle();return;}
            var interact=InputSystem.actions?.FindAction("Interact",false);
            if(interact!=null&&interact.enabled&&interact.WasPressedThisFrame()&&PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName)&&RequiredBrake>=0&&brakes!=null&&RequiredBrake<brakes.Length&&brakes[RequiredBrake]!=null&&Vector2.Distance(hero.transform.position,brakes[RequiredBrake].position)<=2.3f)
            {
                BrakesPulled++;RemainingBrakes--;if(RemainingBrakes>0){RequiredBrake=1-RequiredBrake;RefreshBrakes();}else{RequiredBrake=-1;Stage=ReclaimerStage.Exposed;deadline=Time.time+exposedSeconds;Appearance(new Color(.67f,1,.76f),.96f);RefreshBrakes();}
            }
        }
        else if(Stage==ReclaimerStage.Exposed&&Time.time>=deadline)BeginCycle();
        RefreshHud();
    }
    void BeginCycle(){ClearDrop();cycle++;dropsRemaining=Enraged?2:1;DropsLaunched=0;RemainingBrakes=0;RequiredBrake=-1;nextDrop=false;Appearance(baseColor,1);RefreshBrakes();LockWarning();}
    void LockWarning()
    {
        ClearDrop();Stage=ReclaimerStage.Warning;HasDamagedDrop=false;LockedX=Mathf.Clamp(hero.transform.position.x,leftLimit+2,rightLimit-2);deadline=Time.time+warningSeconds;
        warning=new GameObject("Locked counterweight warning");warning.transform.SetParent(transform,true);warning.transform.position=new Vector3(LockedX,floorY,0);
        Bar(warning,new Vector3(0,.13f),new Vector2(3.25f,.25f),new Color(1,.56f,.19f,.96f));Bar(warning,new Vector3(0,6),new Vector2(2.9f,12),new Color(1,.42f,.12f,.15f));Bar(warning,new Vector3(-1.45f,6),new Vector2(.12f,12),new Color(1,.67f,.31f,.62f));Bar(warning,new Vector3(1.45f,6),new Vector2(.12f,12),new Color(1,.67f,.31f,.62f));
        Appearance(new Color(1,.78f,.46f),1.02f);
    }
    void LaunchDrop()
    {
        ClearDrop();Stage=ReclaimerStage.Falling;dropsRemaining--;DropsLaunched++;HasDamagedDrop=false;
        mass=new GameObject("Physical falling counterweight");mass.transform.SetParent(transform,true);mass.transform.position=new Vector3(LockedX,floorY+12,0);
        ThemedBossAttackArt.Attach(mass,ThemedBossAttackArt.Kind.Counterweight,new Vector3(3.15f,2.35f,1),Vector3.zero,8,false,14);Bar(mass,new Vector3(0,2.7f),new Vector2(.17f,4.3f),new Color(.54f,.42f,.30f));
        Appearance(new Color(1,.54f,.29f),1.04f);
    }
    void BeginBrakeWindow(){Stage=ReclaimerStage.BrakeWindow;RemainingBrakes=Enraged?2:1;RequiredBrake=(cycle-1)%2;deadline=Time.time+brakeSeconds;Appearance(new Color(.88f,.76f,.52f),1);RefreshBrakes();}
    void RefreshBrakes()
    {
        if(brakeLabels==null)return;
        for(int i=0;i<brakeLabels.Length;i++)
        {
            bool ready=Stage==ReclaimerStage.BrakeWindow&&RequiredBrake==i;
            if(brakeLabels[i]!=null)brakeLabels[i].text=Stage==ReclaimerStage.Defeated?"<color=#A7F7C8>RECLAIMER DISARMED</color>":ready?"<color=#A7F7C8>CALIBRATION BRAKE</color>\n<size=78%>E / north • Millhand now</size>":"<color=#B9A78D>CALIBRATION BRAKE</color>\n<size=78%>Await green signal</size>";
            if(brakeArt!=null&&i<brakeArt.Length&&brakeArt[i]!=null)brakeArt[i].color=ready?new Color(.65f,1,.72f):new Color(.62f,.59f,.51f);
        }
    }
    void Appearance(Color c,float scale){if(art==null)return;art.color=c;art.transform.localScale=baseScale*scale;}
    void Gates(bool left,bool right){if(leftArenaGate!=null)leftArenaGate.SetActive(left);if(rightArenaGate!=null)rightArenaGate.SetActive(right);}
    void ClearDrop(){if(warning!=null){warning.SetActive(false);Destroy(warning);}if(mass!=null){mass.SetActive(false);Destroy(mass);}warning=null;mass=null;}
    static void Bar(GameObject parent,Vector3 pos,Vector2 size,Color color)
    {
        if(pixel==null)pixel=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f),Texture2D.whiteTexture.width);
        var o=new GameObject("Counterweight marking");o.transform.SetParent(parent.transform,false);o.transform.localPosition=pos;o.transform.localScale=new Vector3(size.x/pixel.bounds.size.x,size.y/pixel.bounds.size.y,1);var r=o.AddComponent<SpriteRenderer>();r.sprite=pixel;r.color=color;r.sortingLayerName="Foreground";r.sortingOrder=7;
    }
    void ResetAfterDeath(){if(isDead||Stage==ReclaimerStage.Defeated)return;hp=initialHealth;Stage=ReclaimerStage.Waiting;cycle=0;DropsLaunched=BrakesPulled=RemainingBrakes=0;RequiredBrake=-1;nextDrop=false;ClearDrop();Gates(false,true);RefreshBrakes();HideHud();Appearance(baseColor,1);}
    protected override void Die(){if(isDead)return;Stage=ReclaimerStage.Defeated;RequiredBrake=-1;ClearDrop();Gates(false,false);RefreshBrakes();HideHud();PlayerData.MarkGauntletCompleted(new[]{CompletionKey});PlayerData.TryGrantUniqueInventoryItem(PassageItem);Debug.Log("Reclaimer defeated: reject freight return released.");base.Die();}
    void ShowHud()
    {
        HideHud();var root=FindAnyObjectByType<UIDocument>()?.rootVisualElement;if(root==null)return;
        hud=new VisualElement{name="ReclaimerHud",pickingMode=PickingMode.Ignore};hud.style.position=Position.Absolute;hud.style.top=22;hud.style.left=Length.Percent(29);hud.style.right=Length.Percent(29);hud.style.alignItems=Align.Center;hud.style.paddingTop=7;hud.style.paddingBottom=8;hud.style.backgroundColor=new Color(.045f,.045f,.04f,.90f);hud.Add(StoryJournalOverlay.Text("THE RECLAIMER",20,new Color(.95f,.79f,.47f),true));
        var rail=new VisualElement();rail.style.width=Length.Percent(83);rail.style.height=12;rail.style.backgroundColor=new Color(.17f,.14f,.09f);fill=new VisualElement();fill.style.height=Length.Percent(100);fill.style.backgroundColor=new Color(.72f,.49f,.26f);rail.Add(fill);hud.Add(rail);
        healthLabel=StoryJournalOverlay.Text("",14,new Color(.91f,.87f,.78f),true);stateLabel=StoryJournalOverlay.Text("",15,new Color(.94f,.85f,.65f),true);hud.Add(healthLabel);hud.Add(stateLabel);root.Add(hud);RefreshHud();
    }
    void RefreshHud()
    {
        if(hud==null)return;fill.style.width=Length.Percent(100*Mathf.Clamp01(hp/(float)initialHealth));healthLabel.text=hp+" / "+initialHealth+(Enraged?"  |  DOUBLE CALIBRATION":"");stateLabel.text=Stage==ReclaimerStage.Warning?"COUNTERWEIGHT MARKED • move away":Stage==ReclaimerStage.Falling?"COUNTERWEIGHT FALLING":Stage==ReclaimerStage.BrakeWindow?$"PULL THE {(RequiredBrake==0?"LEFT":"RIGHT")} BRAKE • {RemainingBrakes} remaining • {StageRemaining:F0}s":Stage==ReclaimerStage.Exposed?"ARMOR RELEASED • strike now":"";stateLabel.style.color=Stage==ReclaimerStage.Exposed||Stage==ReclaimerStage.BrakeWindow?new Color(.64f,1,.73f):new Color(1,.74f,.41f);
    }
    void HideHud(){hud?.RemoveFromHierarchy();hud=null;fill=null;stateLabel=null;healthLabel=null;}
}
