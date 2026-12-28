using UnityEngine;
using UnityEngine.UIElements;

/// <summary>Bellwright's physical pendulum follows one visible locked arc. A
/// genuinely struck elevated tuning peg exposes the core; at half health both
/// distinct pegs must be struck in order after two arcs.</summary>
public sealed class GarrisonBellwright:EnemyBase
{
    public const string CompletionKey="garrison-bellwright-defeated",PassageItem="GarrisonBellwrightReturn";
    public enum BellwrightStage{Waiting,ArcWarning,ArcSwing,TuneWindow,Exposed,Defeated}
    public GameObject leftArenaGate,rightArenaGate;
    public BellwrightTuningPeg[] pegs;
    public float leftLimit=-44,rightLimit=-7,floorY=1,warningSeconds=1.5f,swingSeconds=1.10f,tuningSeconds=13,exposedSeconds=6;
    public BellwrightStage Stage{get;private set;}
    public int InitialHealth=>initialHealth;
    public bool Enraged=>hp<=initialHealth*.5f;
    public int RequiredPeg{get;private set;}=-1;
    public int RemainingPegs{get;private set;}
    public int PegHits{get;private set;}
    public int ArcsLaunched{get;private set;}
    public int LockedDirection{get;private set;}
    public Vector2 LockedPivot{get;private set;}
    public Vector2 PendulumPosition{get;private set;}
    public bool ArcDamaged{get;private set;}
    public float StageRemaining=>Mathf.Max(0,deadline-Time.time);
    int initialHealth,cycle,arcsRemaining,ground;
    float deadline,phaseStart;
    Vector2 lastPendulum;
    JonCharacterController hero;SpriteRenderer art;Color original;
    GameObject effects,ball;LineRenderer path,cord;Material material;static Sprite pixel;
    VisualElement hud,fill;Label stateLabel,healthLabel;

    protected override void Awake()
    {
        base.Awake();ThemedBossAttackArt.First(ThemedBossAttackArt.Kind.Bell);initialHealth=Mathf.Max(1,hp);rb2d.bodyType=RigidbodyType2D.Kinematic;rb2d.gravityScale=0;contactDamage=0;ground=LayerMask.GetMask("Ground");art=GetComponentInChildren<SpriteRenderer>();if(art!=null)original=art.color;RegionalBossBodyMotion.Install(this,art,RegionalBossBodyMotion.Kind.Bellwright);
        if(PlayerData.HasInventoryItem(PassageItem)||PlayerData.HasCompletedGauntlet(new[]{CompletionKey}))
        {PlayerData.TryGrantUniqueInventoryItem(PassageItem);Stage=BellwrightStage.Defeated;Gates(false,false);RefreshPegs();gameObject.SetActive(false);return;}
        Stage=BellwrightStage.Waiting;Gates(false,true);RefreshPegs();
    }
    void OnEnable()=>PlayerData.PlayerDied+=Retry;
    protected override void OnDisable(){PlayerData.PlayerDied-=Retry;ClearArc();HideHud();base.OnDisable();}
    protected override void FixedUpdate(){}
    protected override void TryDamagePlayer(GameObject other){}
    public override void TakeDamage(int amount){if(Stage!=BellwrightStage.Exposed||isDead||amount<=0)return;base.TakeDamage(amount);RefreshHud();}
    public bool TryTune(int index)
    {
        if(Stage!=BellwrightStage.TuneWindow||index!=RequiredPeg||RemainingPegs<=0||isDead||PlayerData.HP<=0||Time.timeScale<=0)return false;
        RemainingPegs--;PegHits++;if(RemainingPegs>0){RequiredPeg=1;RefreshPegs();}
        else{RequiredPeg=-1;Stage=BellwrightStage.Exposed;deadline=Time.time+exposedSeconds;if(art!=null)art.color=new Color(.67f,1,.82f);RefreshPegs();}
        RefreshHud();return true;
    }
    protected override void Update()
    {
        base.Update();if(isDead||Stage==BellwrightStage.Defeated||Time.timeScale<=0||PlayerData.HP<=0)return;if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null)return;
        if(Stage==BellwrightStage.Waiting){var h=hero.transform.position;if(h.x>leftLimit+2.7f&&h.x<rightLimit-2.7f&&h.y<floorY+6){Gates(true,true);ShowHud();BeginCycle();}return;}
        if(Stage==BellwrightStage.ArcWarning&&Time.time>=deadline)LaunchArc();
        else if(Stage==BellwrightStage.ArcSwing)
        {
            float progress=Mathf.Clamp01((Time.time-phaseStart)/swingSeconds);PendulumPosition=Arc(progress);if(ball!=null){ball.transform.position=PendulumPosition;var arm=PendulumPosition-LockedPivot;ball.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(arm.x,-arm.y)*Mathf.Rad2Deg);}cord?.SetPosition(0,LockedPivot);cord?.SetPosition(1,PendulumPosition);
            if(!ArcDamaged){Vector2 h=hero.transform.position,d=PendulumPosition-lastPendulum;float f=d.sqrMagnitude>.00001f?Mathf.Clamp01(Vector2.Dot(h-lastPendulum,d)/d.sqrMagnitude):0;Vector2 nearest=lastPendulum+d*f;if(Vector2.Distance(h,nearest)<1.50f&&!Physics2D.Linecast(nearest,h,ground).collider){int before=PlayerData.HP;PlayerData.RemoveHP(1);if(Stage!=BellwrightStage.ArcSwing)return;if(PlayerData.HP<before||PlayerData.LastCombatHitShielded)ArcDamaged=true;}}
            lastPendulum=PendulumPosition;if(progress>=1){ClearArc();if(arcsRemaining>0)LockArc(-LockedDirection);else BeginTuning();}
        }
        else if((Stage==BellwrightStage.TuneWindow||Stage==BellwrightStage.Exposed)&&Time.time>=deadline)BeginCycle();
        RefreshHud();
    }
    void BeginCycle(){ClearArc();cycle++;arcsRemaining=Enraged?2:1;ArcsLaunched=0;RequiredPeg=-1;RemainingPegs=0;if(pegs!=null)foreach(var p in pegs)if(p!=null)p.ResetPeg();RefreshPegs();LockArc(cycle%2==1?1:-1);}
    void LockArc(int direction)
    {
        ClearArc();Stage=BellwrightStage.ArcWarning;LockedDirection=direction;LockedPivot=new Vector2(Mathf.Clamp(hero.transform.position.x,leftLimit+6,rightLimit-6),floorY+7.3f);deadline=Time.time+warningSeconds;ArcDamaged=false;if(art!=null)art.color=new Color(1,.76f,.38f);
        effects=new GameObject("Locked bell pendulum arc");path=MakeLine("Visible pendulum warning",.19f,new Color(1,.72f,.24f,.86f));path.positionCount=25;for(int i=0;i<25;i++)path.SetPosition(i,Arc(i/24f));
    }
    Vector2 Arc(float t){float a=Mathf.Lerp(-145,-35,LockedDirection>0?t:1-t)*Mathf.Deg2Rad;return LockedPivot+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*6;}
    void LaunchArc()
    {
        Stage=BellwrightStage.ArcSwing;phaseStart=Time.time;ArcsLaunched++;arcsRemaining--;ArcDamaged=false;PendulumPosition=lastPendulum=Arc(0);if(path!=null)path.startColor=path.endColor=new Color(1,.72f,.30f,.25f);cord=MakeLine("Pendulum chain",.21f,new Color(.78f,.59f,.37f));cord.positionCount=2;
        ball=new GameObject("Physical swinging bell weight");ball.transform.SetParent(effects.transform);ball.transform.position=PendulumPosition;ball.transform.localScale=Vector3.one*2.65f;var arm=PendulumPosition-LockedPivot;ball.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(arm.x,-arm.y)*Mathf.Rad2Deg);ThemedBossAttackArt.Attach(ball,ThemedBossAttackArt.Kind.Bell,Vector3.one,Vector3.zero,8,false,13);
    }
    void BeginTuning(){Stage=BellwrightStage.TuneWindow;RequiredPeg=0;RemainingPegs=Enraged?2:1;deadline=Time.time+tuningSeconds;if(art!=null)art.color=new Color(.88f,.73f,.51f);RefreshPegs();}
    public void RefreshPegs(){if(pegs==null)return;for(int i=0;i<pegs.Length;i++)if(pegs[i]!=null)pegs[i].Present(Stage==BellwrightStage.TuneWindow,Stage==BellwrightStage.TuneWindow&&RequiredPeg==i,pegs[i].hp==0,Stage==BellwrightStage.Defeated);}
    void Gates(bool left,bool right){if(leftArenaGate!=null)leftArenaGate.SetActive(left);if(rightArenaGate!=null)rightArenaGate.SetActive(right);}
    LineRenderer MakeLine(string name,float width,Color color){var o=new GameObject(name);o.transform.SetParent(effects.transform);var line=o.AddComponent<LineRenderer>();line.useWorldSpace=true;line.sortingLayerName="Foreground";line.sortingOrder=6;line.startWidth=line.endWidth=width;line.startColor=line.endColor=color;if(material==null){var shader=Shader.Find("Sprites/Default");if(shader!=null)material=new Material(shader);}if(material!=null)line.material=material;return line;}
    void ClearArc(){if(effects!=null){effects.SetActive(false);Destroy(effects);}effects=ball=null;path=cord=null;if(material!=null){Destroy(material);material=null;}}
    void Retry(){if(isDead||Stage==BellwrightStage.Defeated)return;hp=initialHealth;Stage=BellwrightStage.Waiting;cycle=RemainingPegs=PegHits=ArcsLaunched=0;RequiredPeg=-1;ClearArc();Gates(false,true);if(pegs!=null)foreach(var p in pegs)if(p!=null)p.ResetPeg();RefreshPegs();HideHud();if(art!=null)art.color=original;}
    protected override void Die(){if(isDead)return;Stage=BellwrightStage.Defeated;RequiredPeg=-1;ClearArc();Gates(false,false);RefreshPegs();HideHud();PlayerData.MarkGauntletCompleted(new[]{CompletionKey});PlayerData.TryGrantUniqueInventoryItem(PassageItem);Debug.Log("Bellwright defeated: battlements foundry passage released.");base.Die();}
    void ShowHud(){HideHud();var root=FindAnyObjectByType<UIDocument>()?.rootVisualElement;if(root==null)return;hud=new VisualElement{name="BellwrightHud",pickingMode=PickingMode.Ignore};hud.style.position=Position.Absolute;hud.style.top=22;hud.style.left=Length.Percent(27);hud.style.right=Length.Percent(27);hud.style.alignItems=Align.Center;hud.style.paddingTop=7;hud.style.paddingBottom=8;hud.style.backgroundColor=new Color(.055f,.042f,.032f,.92f);hud.Add(StoryJournalOverlay.Text("THE BELLWRIGHT",21,new Color(.97f,.78f,.49f),true));var rail=new VisualElement();rail.style.width=Length.Percent(82);rail.style.height=12;rail.style.backgroundColor=new Color(.20f,.13f,.09f);fill=new VisualElement();fill.style.height=Length.Percent(100);fill.style.backgroundColor=new Color(.76f,.47f,.20f);rail.Add(fill);hud.Add(rail);healthLabel=StoryJournalOverlay.Text("",14,new Color(.95f,.88f,.73f),true);stateLabel=StoryJournalOverlay.Text("",15,new Color(.99f,.77f,.48f),true);hud.Add(healthLabel);hud.Add(stateLabel);root.Add(hud);RefreshHud();}
    void RefreshHud(){if(hud==null)return;fill.style.width=Length.Percent(100*Mathf.Clamp01(hp/(float)initialHealth));healthLabel.text=hp+" / "+initialHealth+(Enraged?"  |  DOUBLE TUNING":"");stateLabel.text=Stage==BellwrightStage.ArcWarning?"PENDULUM ARC MARKED • step outside the curve":Stage==BellwrightStage.ArcSwing?"PENDULUM SWINGING":Stage==BellwrightStage.TuneWindow?($"{(RequiredPeg==0?"STRIKE THE UPPER PEG (UP + SWORD)":"STRIKE THE LOWER PEG (SWORD)")} • {RemainingPegs} remaining • {StageRemaining:F0}s"):Stage==BellwrightStage.Exposed?"TUNED • core exposed, strike now":"";stateLabel.style.color=Stage==BellwrightStage.TuneWindow||Stage==BellwrightStage.Exposed?new Color(.64f,1,.83f):new Color(1,.74f,.39f);}
    void HideHud(){hud?.RemoveFromHierarchy();hud=null;fill=null;stateLabel=null;healthLabel=null;}
}
