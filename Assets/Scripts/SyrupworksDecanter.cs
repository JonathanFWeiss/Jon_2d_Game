using UnityEngine;
using UnityEngine.UIElements;

/// <summary>Original settling-machine guardian. Physical tide changes precede a separately committed horizontal pressure front.</summary>
public sealed class SyrupworksDecanter:EnemyBase
{
    public const string CompletionKey="syrupworks-decanter-defeated",PassageItem="SyrupDecanterReturn";
    public enum EncounterStage{Waiting,Warning,Sweep,Draining,Exposed,Defeated}
    public SyrupTideChamber tide;
    public GameObject leftGate,rightGate;
    public float leftLimit=-49,rightLimit=-8,warningSeconds=3.35f,sweepSeconds=2.35f,exposedSeconds=7.0f;
    public EncounterStage Stage{get;private set;}
    public int InitialHealth=>initialHealth;
    public bool Enraged=>hp<=initialHealth*.5f;
    public float LockedY{get;private set;}
    public bool RaisedSweep{get;private set;}
    public int LockedDirection{get;private set;}
    public int SweepsLaunched{get;private set;}
    public float FrontX{get;private set;}
    public bool SweepDamaged{get;private set;}
    public float StageRemaining=>Mathf.Max(0,deadline-Time.time);
    int initialHealth,cycle,sweepsRemaining,ground;
    float deadline,started,lastX;
    JonCharacterController hero; SpriteRenderer art; Color original;
    GameObject warning,front; static Sprite pixel;
    VisualElement hud,fill; Label state,health;

    protected override void Awake()
    {
        base.Awake();ThemedBossAttackArt.First(ThemedBossAttackArt.Kind.SyrupFront);initialHealth=Mathf.Max(1,hp);rb2d.bodyType=RigidbodyType2D.Kinematic;rb2d.gravityScale=0;contactDamage=0;ground=LayerMask.GetMask("Ground");art=GetComponentInChildren<SpriteRenderer>();if(art!=null)original=art.color;RegionalBossBodyMotion.Install(this,art,RegionalBossBodyMotion.Kind.Decanter);
        if(PlayerData.HasInventoryItem(PassageItem)||PlayerData.HasCompletedGauntlet(new[]{CompletionKey})){PlayerData.TryGrantUniqueInventoryItem(PassageItem);Stage=EncounterStage.Defeated;SetGates(false,false);if(tide!=null)tide.Snap(false);gameObject.SetActive(false);return;}
        Stage=EncounterStage.Waiting;SetGates(false,true);
    }
    void OnEnable()=>PlayerData.PlayerDied+=Retry;
    protected override void OnDisable(){PlayerData.PlayerDied-=Retry;ClearFront();HideHud();base.OnDisable();}
    protected override void FixedUpdate(){}
    protected override void TryDamagePlayer(GameObject other){}
    public override void TakeDamage(int amount){if(Stage!=EncounterStage.Exposed||isDead||amount<=0)return;base.TakeDamage(amount);RefreshHud();}

    protected override void Update()
    {
        base.Update();if(isDead||Stage==EncounterStage.Defeated||Time.timeScale<=0||PlayerData.HP<=0)return;if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null)return;
        if(Stage==EncounterStage.Waiting){var h=hero.transform.position;if(h.x>leftLimit+2.7f&&h.x<rightLimit-2.7f&&h.y<10){SetGates(true,true);ShowHud();BeginCycle();}return;}
        if(Stage==EncounterStage.Warning&&Time.time>=deadline&&(tide==null||tide.AtTarget))LaunchSweep();
        else if(Stage==EncounterStage.Sweep)
        {
            float t=Mathf.Clamp01((Time.time-started)/sweepSeconds);FrontX=Mathf.Lerp(LockedDirection>0?leftLimit+.5f:rightLimit-.5f,LockedDirection>0?rightLimit-.5f:leftLimit+.5f,t);
            if(front!=null)front.transform.position=new Vector3(FrontX,LockedY,0);
            var h=hero.transform.position;
            if(!SweepDamaged&&h.x>=Mathf.Min(lastX,FrontX)-1.0f&&h.x<=Mathf.Max(lastX,FrontX)+1.0f&&Mathf.Abs(h.y-LockedY)<1.24f&&!Physics2D.Linecast(new Vector2(FrontX,LockedY),h,ground).collider)
            {int before=PlayerData.HP;PlayerData.RemoveHP(1);if(Stage!=EncounterStage.Sweep)return;if(PlayerData.HP<before||PlayerData.LastCombatHitShielded)SweepDamaged=true;}
            lastX=FrontX;
            if(t>=1){ClearFront();if(sweepsRemaining>0)LockSweep(!RaisedSweep,-LockedDirection);else{Stage=EncounterStage.Draining;if(tide!=null)tide.Request(false);if(art!=null)art.color=new Color(.78f,.88f,.76f);}}
        }
        else if(Stage==EncounterStage.Draining&&(tide==null||tide.AtTarget)){Stage=EncounterStage.Exposed;deadline=Time.time+exposedSeconds;if(art!=null)art.color=new Color(.63f,1,.85f);}
        else if(Stage==EncounterStage.Exposed&&Time.time>=deadline)BeginCycle();
        RefreshHud();
    }
    void BeginCycle(){cycle++;sweepsRemaining=Enraged?2:1;SweepsLaunched=0;LockSweep(cycle%2==0,cycle%2==1?1:-1);}
    void LockSweep(bool raised,int direction)
    {
        ClearFront();Stage=EncounterStage.Warning;RaisedSweep=raised;LockedDirection=direction;LockedY=raised?Mathf.Clamp(hero.transform.position.y,3.3f,7.4f):2.74f;deadline=Time.time+warningSeconds;SweepDamaged=false;
        if(tide!=null)tide.Request(raised);if(art!=null)art.color=new Color(1,.73f,.40f);
        warning=Visual("Committed syrup sweep warning",new Vector3((leftLimit+rightLimit)*.5f,LockedY,0),new Vector2(rightLimit-leftLimit-1,2.34f),new Color(1,.57f,.22f,.25f),4);
        front=Visual("Syrup sweep start marker",new Vector3(direction>0?leftLimit+.7f:rightLimit-.7f,LockedY,0),new Vector2(.35f,2.6f),new Color(1,.71f,.28f,.95f),8);
    }
    void LaunchSweep()
    {
        Stage=EncounterStage.Sweep;SweepsLaunched++;sweepsRemaining--;started=Time.time;FrontX=lastX=LockedDirection>0?leftLimit+.5f:rightLimit-.5f;SweepDamaged=false;
        if(front!=null){front.transform.localScale=new Vector3(1.8f,2.34f,1);front.GetComponent<SpriteRenderer>().color=new Color(1,.78f,.32f,.10f);ThemedBossAttackArt.Attach(front,ThemedBossAttackArt.Kind.SyrupFront,Vector3.one,Vector3.zero,9,LockedDirection<0,16);}
        if(warning!=null)warning.GetComponent<SpriteRenderer>().color=new Color(1,.67f,.24f,.10f);
    }
    GameObject Visual(string name,Vector3 p,Vector2 size,Color color,int order)
    {var o=new GameObject(name);o.transform.position=p;o.transform.localScale=new Vector3(size.x,size.y,1);if(pixel==null)pixel=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f),Texture2D.whiteTexture.width);var sr=o.AddComponent<SpriteRenderer>();sr.sprite=pixel;sr.color=color;sr.sortingLayerName="Foreground";sr.sortingOrder=order;return o;}
    void ClearFront(){if(warning!=null){warning.SetActive(false);Destroy(warning);}if(front!=null){front.SetActive(false);Destroy(front);}warning=front=null;}
    void SetGates(bool l,bool r){if(leftGate!=null)leftGate.SetActive(l);if(rightGate!=null)rightGate.SetActive(r);}
    void Retry(){if(isDead||Stage==EncounterStage.Defeated)return;hp=initialHealth;Stage=EncounterStage.Waiting;cycle=sweepsRemaining=SweepsLaunched=0;SweepDamaged=false;ClearFront();if(tide!=null)tide.Snap(false);SetGates(false,true);HideHud();if(art!=null)art.color=original;}
    protected override void Die(){if(isDead)return;Stage=EncounterStage.Defeated;ClearFront();if(tide!=null)tide.Snap(false);SetGates(false,false);HideHud();PlayerData.MarkGauntletCompleted(new[]{CompletionKey});PlayerData.TryGrantUniqueInventoryItem(PassageItem);Debug.Log("Decanter defeated: Pump Hall return released.");base.Die();}
    void ShowHud()
    {HideHud();var root=FindAnyObjectByType<UIDocument>()?.rootVisualElement;if(root==null)return;hud=new VisualElement{name="DecanterHud",pickingMode=PickingMode.Ignore};hud.style.position=Position.Absolute;hud.style.top=22;hud.style.left=Length.Percent(27);hud.style.right=Length.Percent(27);hud.style.alignItems=Align.Center;hud.style.paddingTop=7;hud.style.paddingBottom=8;hud.style.backgroundColor=new Color(.025f,.075f,.068f,.92f);hud.Add(StoryJournalOverlay.Text("THE DECANTER",21,new Color(.91f,.76f,.46f),true));var rail=new VisualElement();rail.style.width=Length.Percent(82);rail.style.height=12;rail.style.backgroundColor=new Color(.17f,.16f,.08f);fill=new VisualElement();fill.style.height=Length.Percent(100);fill.style.backgroundColor=new Color(.85f,.56f,.24f);rail.Add(fill);hud.Add(rail);health=StoryJournalOverlay.Text("",14,new Color(.92f,.90f,.72f),true);state=StoryJournalOverlay.Text("",15,new Color(.99f,.77f,.48f),true);hud.Add(health);hud.Add(state);root.Add(hud);RefreshHud();}
    void RefreshHud()
    {if(hud==null)return;fill.style.width=Length.Percent(100*Mathf.Clamp01(hp/(float)initialHealth));health.text=hp+" / "+initialHealth+(Enraged?"  |  DOUBLE TRANSFER":"");state.text=Stage==EncounterStage.Warning?(RaisedSweep?"FILLING — SWIM ABOVE OR BELOW THE MARK":"LOW TIDE — JUMP THE MARKED FRONT")+(LockedDirection>0?"  →":"  ←"):Stage==EncounterStage.Sweep?"PRESSURE FRONT SWEEPING":Stage==EncounterStage.Draining?"COLLAR DRAINING — WAIT":Stage==EncounterStage.Exposed?"COLLAR OPEN — STRIKE NOW  "+StageRemaining.ToString("F0")+"s":"";state.style.color=Stage==EncounterStage.Exposed?new Color(.63f,1,.85f):new Color(1,.75f,.39f);}
    void HideHud(){hud?.RemoveFromHierarchy();hud=null;fill=null;state=health=null;}
}
