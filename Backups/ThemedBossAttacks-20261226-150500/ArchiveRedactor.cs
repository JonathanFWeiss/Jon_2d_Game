using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

/// <summary>An archive guardian that prints false copies of itself. Jump the lower
/// ink ribbon, stay low beneath the second ribbon, then use the Margin Lens near
/// the true turquoise binding to expose it. False impressions have no hurtbox.</summary>
public sealed class ArchiveRedactor : EnemyBase
{
    public const string CompletionKey="archive-redactor-defeated", PassageItem="ArchiveBinderyReturn";
    public enum RedactionStage { Waiting, LowWarning, LowSweep, HighWarning, HighSweep, Impressions, Exposed, Defeated }
    public GameObject leftArenaGate,rightArenaGate;
    public float leftLimit=-44,rightLimit=-7,floorY=1,warningSeconds=1.5f,sweepSpeed=10,impressionSeconds=12,exposedSeconds=6;
    public float[] bindingPositions={-36,-25.5f,-15};
    public RedactionStage Stage{get;private set;}
    public int TrueBinding{get;private set;}=-1;
    public int InitialHealth=>initialHealth;
    public bool Enraged=>hp<=initialHealth*.5f;
    public float SweepX{get;private set;}
    public int SweepDirection{get;private set;}
    public int LowSweeps{get;private set;}
    public int HighSweeps{get;private set;}
    public bool SweepDamaged{get;private set;}
    public float StageRemaining=>Mathf.Max(0,deadline-Time.time);
    int initialHealth,cycle,lowDirection;
    float deadline;
    Vector3 home;
    JonCharacterController hero;
    SpriteRenderer body;
    Color baseColor;
    GameObject ink,copies;
    static Sprite pixel;
    VisualElement hud,fill;
    Label healthLabel,stateLabel;

    protected override void Awake()
    {
        base.Awake();initialHealth=Mathf.Max(1,hp);home=transform.position;rb2d.bodyType=RigidbodyType2D.Kinematic;rb2d.linearVelocity=Vector2.zero;contactDamage=0;
        body=GetComponentInChildren<SpriteRenderer>();if(body!=null)baseColor=body.color;
        if(PlayerData.HasInventoryItem(PassageItem)||PlayerData.HasCompletedGauntlet(new[]{CompletionKey}))
        {PlayerData.TryGrantUniqueInventoryItem(PassageItem);Stage=RedactionStage.Defeated;Gates(false,false);gameObject.SetActive(false);return;}
        Stage=RedactionStage.Waiting;Gates(false,true);
    }
    void OnEnable()=>PlayerData.PlayerDied+=ResetAfterDeath;
    protected override void OnDisable(){PlayerData.PlayerDied-=ResetAfterDeath;ClearInk();ClearCopies();HideHud();base.OnDisable();}
    protected override void FixedUpdate(){}
    protected override void TryDamagePlayer(GameObject hitObject){}
    public override void TakeDamage(int amount){if(Stage!=RedactionStage.Exposed||isDead||amount<=0)return;base.TakeDamage(amount);RefreshHud();}
    protected override void Update()
    {
        base.Update();if(isDead||Stage==RedactionStage.Defeated||PlayerData.HP<=0||Time.timeScale<=0)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null)return;
        switch(Stage)
        {
            case RedactionStage.Waiting:
                var p=hero.transform.position;if(p.x>leftLimit+2.5f&&p.x<rightLimit-2.5f&&p.y<floorY+5){Gates(true,true);ShowHud();BeginCycle();}break;
            case RedactionStage.LowWarning: if(Time.time>=deadline)LaunchSweep(false);break;
            case RedactionStage.HighWarning: if(Time.time>=deadline)LaunchSweep(true);break;
            case RedactionStage.LowSweep: AdvanceSweep(false);break;
            case RedactionStage.HighSweep: AdvanceSweep(true);break;
            case RedactionStage.Impressions:
                if(Time.time>=deadline){BeginCycle();break;}
                var interact=InputSystem.actions?.FindAction("Interact",false);
                if(interact!=null&&interact.enabled&&interact.WasPressedThisFrame()&&PlayerData.HasInventoryItem(MarginLensPickup.ItemName)&&Vector2.Distance(hero.transform.position,transform.position)<=3.5f)
                {Stage=RedactionStage.Exposed;deadline=Time.time+exposedSeconds;ClearCopies();if(body!=null)body.color=new Color(.72f,1,.88f);}
                break;
            case RedactionStage.Exposed: if(Time.time>=deadline)BeginCycle();break;
        }
        RefreshHud();
    }
    void BeginCycle()
    {
        ClearCopies();TrueBinding=-1;cycle++;lowDirection=cycle%2==1?1:-1;LowSweeps=HighSweeps=0;
        transform.position=home;rb2d.position=home;if(body!=null)body.color=baseColor;
        BeginWarning(false);
    }
    void BeginWarning(bool high)
    {
        ClearInk();Stage=high?RedactionStage.HighWarning:RedactionStage.LowWarning;SweepDirection=high?-lowDirection:lowDirection;SweepX=SweepDirection>0?leftLimit+1:rightLimit-1;deadline=Time.time+warningSeconds;SweepDamaged=false;
        float y=high?floorY+4.4f:floorY+1.05f;
        ink=new GameObject(high?"Raised ink ribbon warning":"Floor ink ribbon warning");ink.transform.position=new Vector3((leftLimit+rightLimit)*.5f,y,0);
        Bar(ink.transform,Vector3.zero,new Vector2(rightLimit-leftLimit-1,high?.2f:.23f),new Color(.91f,.54f,.36f,.55f));
        Bar(ink.transform,new Vector3(SweepX-ink.transform.position.x,0),new Vector2(.9f,2.05f),new Color(1,.62f,.36f,.90f));
        if(body!=null)body.color=new Color(1,.79f,.65f);
    }
    void LaunchSweep(bool high)
    {
        ClearInk();Stage=high?RedactionStage.HighSweep:RedactionStage.LowSweep;if(high)HighSweeps++;else LowSweeps++;SweepDamaged=false;
        ink=new GameObject(high?"Physical raised ink ribbon":"Physical floor ink ribbon");ink.transform.position=new Vector3(SweepX,high?floorY+4.4f:floorY+1.05f,0);
        Bar(ink.transform,Vector3.zero,new Vector2(1.5f,2.0f),new Color(.44f,.20f,.63f,.88f));Bar(ink.transform,new Vector3(SweepDirection*.65f,0),new Vector2(.22f,2.1f),new Color(1,.69f,.43f));Bar(ink.transform,new Vector3(-SweepDirection*.44f,0),new Vector2(.18f,1.82f),new Color(.77f,.54f,.91f,.76f));
    }
    void AdvanceSweep(bool high)
    {
        float old=SweepX;SweepX+=SweepDirection*sweepSpeed*Time.deltaTime;if(ink!=null)ink.transform.position=new Vector3(SweepX,ink.transform.position.y,0);
        var h=hero.transform.position;bool inHeight=high?h.y>floorY+3.2f&&h.y<floorY+6.1f:h.y<floorY+2.45f&&h.y>floorY;
        if(!SweepDamaged&&inHeight&&h.x>=Mathf.Min(old,SweepX)-1.05f&&h.x<=Mathf.Max(old,SweepX)+1.05f){int before=PlayerData.HP;PlayerData.RemoveHP(1);if(Stage!=RedactionStage.LowSweep&&Stage!=RedactionStage.HighSweep)return;if(PlayerData.HP<before||PlayerData.LastCombatHitShielded)SweepDamaged=true;}
        if(SweepDirection>0?SweepX>=rightLimit:SweepX<=leftLimit){ClearInk();if(!high&&Enraged)BeginWarning(true);else MakeImpressions();}
    }
    void MakeImpressions()
    {
        Stage=RedactionStage.Impressions;deadline=Time.time+impressionSeconds;TrueBinding=(cycle-1)%bindingPositions.Length;
        Vector3 at=new Vector3(bindingPositions[TrueBinding],home.y,0);transform.position=at;rb2d.position=at;Physics2D.SyncTransforms();
        if(body!=null)body.color=new Color(.67f,.95f,.96f);
        copies=new GameObject("False paper impressions");
        for(int i=0;i<bindingPositions.Length;i++)
        {
            var basePos=new Vector3(bindingPositions[i],floorY+.15f,0);
            if(i==TrueBinding){Bar(copies.transform,basePos,new Vector2(3.5f,.27f),new Color(.28f,1,.83f));continue;}
            if(body!=null){var decoy=new GameObject("False impression (no hurtbox)");decoy.transform.SetParent(copies.transform);decoy.transform.position=new Vector3(bindingPositions[i],home.y,0);decoy.transform.localScale=body.transform.lossyScale;var r=decoy.AddComponent<SpriteRenderer>();r.sprite=body.sprite;r.sortingLayerName=body.sortingLayerName;r.sortingOrder=body.sortingOrder;r.color=new Color(.66f,.51f,.79f,.68f);}
            Bar(copies.transform,basePos,new Vector2(3.5f,.18f),new Color(.55f,.37f,.68f,.65f));
        }
    }
    void Gates(bool left,bool right){if(leftArenaGate!=null)leftArenaGate.SetActive(left);if(rightArenaGate!=null)rightArenaGate.SetActive(right);}
    void ClearInk(){if(ink!=null){ink.SetActive(false);Destroy(ink);}ink=null;}
    void ClearCopies(){if(copies!=null){copies.SetActive(false);Destroy(copies);}copies=null;}
    static void Bar(Transform parent,Vector3 local,Vector2 size,Color color)
    {
        if(pixel==null)pixel=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f),Texture2D.whiteTexture.width);
        var o=new GameObject("Ink ribbon marking");o.transform.SetParent(parent,false);o.transform.localPosition=local;o.transform.localScale=new Vector3(size.x/pixel.bounds.size.x,size.y/pixel.bounds.size.y,1);var r=o.AddComponent<SpriteRenderer>();r.sprite=pixel;r.color=color;r.sortingLayerName="Foreground";r.sortingOrder=7;
    }
    void ResetAfterDeath(){if(isDead||Stage==RedactionStage.Defeated)return;hp=initialHealth;Stage=RedactionStage.Waiting;cycle=LowSweeps=HighSweeps=0;TrueBinding=-1;ClearInk();ClearCopies();transform.position=home;rb2d.position=home;if(body!=null)body.color=baseColor;Gates(false,true);HideHud();}
    protected override void Die(){if(isDead)return;Stage=RedactionStage.Defeated;ClearInk();ClearCopies();Gates(false,false);HideHud();PlayerData.MarkGauntletCompleted(new[]{CompletionKey});PlayerData.TryGrantUniqueInventoryItem(PassageItem);Debug.Log("Redactor defeated: sealed bindery return released.");base.Die();}
    void ShowHud()
    {
        HideHud();var root=FindAnyObjectByType<UIDocument>()?.rootVisualElement;if(root==null)return;
        hud=new VisualElement{name="RedactorHud",pickingMode=PickingMode.Ignore};hud.style.position=Position.Absolute;hud.style.top=22;hud.style.left=Length.Percent(27);hud.style.right=Length.Percent(27);hud.style.alignItems=Align.Center;hud.style.paddingTop=7;hud.style.paddingBottom=8;hud.style.backgroundColor=new Color(.045f,.045f,.08f,.92f);hud.Add(StoryJournalOverlay.Text("THE REDACTOR",20,new Color(.84f,.78f,.98f),true));
        var rail=new VisualElement();rail.style.width=Length.Percent(83);rail.style.height=12;rail.style.backgroundColor=new Color(.16f,.11f,.22f);fill=new VisualElement();fill.style.height=Length.Percent(100);fill.style.backgroundColor=new Color(.56f,.44f,.78f);rail.Add(fill);hud.Add(rail);
        healthLabel=StoryJournalOverlay.Text("",14,new Color(.91f,.87f,.98f),true);stateLabel=StoryJournalOverlay.Text("",15,new Color(.94f,.85f,.65f),true);hud.Add(healthLabel);hud.Add(stateLabel);root.Add(hud);RefreshHud();
    }
    void RefreshHud()
    {
        if(hud==null)return;fill.style.width=Length.Percent(100*Mathf.Clamp01(hp/(float)initialHealth));healthLabel.text=hp+" / "+initialHealth+(Enraged?"  |  DOUBLE IMPRESSION":"");string direction=SweepDirection>0?"LEFT TO RIGHT":"RIGHT TO LEFT";
        stateLabel.text=Stage==RedactionStage.LowWarning?"LOW INK RIBBON • "+direction+" • jump":Stage==RedactionStage.LowSweep?"JUMP THE MOVING INK":Stage==RedactionStage.HighWarning?"HIGH INK RIBBON • "+direction+" • stay low":Stage==RedactionStage.HighSweep?"STAY BENEATH THE INK":Stage==RedactionStage.Impressions?$"FIND THE TEAL BINDING • E / north with Lens • {StageRemaining:F0}s":Stage==RedactionStage.Exposed?"TRUE IMPRESSION EXPOSED • strike now":"";
        stateLabel.style.color=Stage==RedactionStage.Impressions||Stage==RedactionStage.Exposed?new Color(.64f,1,.91f):new Color(1,.74f,.47f);
    }
    void HideHud(){hud?.RemoveFromHierarchy();hud=null;fill=null;stateLabel=null;healthLabel=null;}
}
