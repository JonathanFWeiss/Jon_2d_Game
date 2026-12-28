using TMPro;
using UnityEngine;

/// <summary>Original East Mill duel. A visible movable chalk mark becomes a
/// committed landing coordinate. Brindle falls through that coordinate, then
/// recovers with a real vulnerable collider. The logical duel ends at zero
/// accepted strikes remaining (one visible health pip); the captain yields.
/// </summary>
public sealed class BrindleDropCaptain:EnemyBase
{
    public const string CompletionKey="brindle-roof-duel-complete",DuelItem="BrindleRoofDuel",IntroFlag="brindle-duel-intro",FatalDropFlag="brindle-last-drop-fatal";
    public enum DuelStage {Waiting,Chalk,Locked,Dropping,Exposed,Yielded}
    public GameObject westGate,eastGate,marker,conversationRoot;
    public BrindleChalkTile chalkTile;
    public TextMeshPro fightLabel;
    public SpriteRenderer art;
    public float left=-47,right=-8,floorTop=1,bodyHeight=2.6f,dropHeight=13,dropSpeed=27;
    public float chalkSeconds=1.7f,lockSeconds=.65f,exposedSeconds=3.3f,markShift=4.5f,impactHalfWidth=1.85f;
    public DuelStage Stage{get;private set;}
    public float MarkX{get;private set;}
    public int InitialDuelStrikes=>initialHealth;
    public int VisiblePips=>Mathf.Max(1,hp+1);
    public int Attempt{get;private set;}=1;
    public int DropsThisCycle{get;private set;}
    public bool MarkShifted{get;private set;}
    public bool DropDamaged{get;private set;}
    public bool Enraged=>hp<=initialHealth*.5f;
    public bool Completed=>PlayerData.HasInventoryItem(DuelItem)||PlayerData.HasCompletedGauntlet(new[]{CompletionKey});
    public float GroundCenter=>floorTop+bodyHeight*.5f;
    int initialHealth,plannedDrops,groundMask;
    float deadline,previousY;
    bool fatalDropCandidate;
    Vector2 home;
    Color originalColor=Color.white;
    Collider2D body;
    JonCharacterController hero;
    bool AttemptReady=>Attempt==1?PlayerData.HasTriggeredDiscoverableVisibility(IntroFlag):Attempt>6||PlayerData.HasTriggeredDiscoverableVisibility("brindle-rematch-"+Attempt+"-heard");
    protected override void Awake()
    {
        base.Awake();initialHealth=Mathf.Max(1,hp);rb2d.bodyType=RigidbodyType2D.Kinematic;rb2d.gravityScale=0;contactDamage=0;
        body=GetComponent<Collider2D>();home=rb2d.position;groundMask=LayerMask.GetMask("Ground");if(art==null)art=GetComponentInChildren<SpriteRenderer>();if(art!=null)originalColor=art.color;RegionalBossBodyMotion.Install(this,art,RegionalBossBodyMotion.Kind.Brindle);
        for(int i=2;i<=7;i++)if(PlayerData.HasTriggeredDiscoverableVisibility("brindle-attempt-"+i))Attempt=i;
        if(Completed){PlayerData.TryGrantUniqueInventoryItem(DuelItem);hp=0;Yield(false);return;}ResetWaiting();
    }
    void OnEnable()=>PlayerData.PlayerDied+=Retry;
    protected override void OnDisable(){PlayerData.PlayerDied-=Retry;ClearMark();SetGates(false);base.OnDisable();}
    protected override void TryDamagePlayer(GameObject other){} // one explicit damage window, not contact spam
    protected override void Update()
    {
        if(Stage==DuelStage.Yielded||Time.timeScale<=0||PlayerData.HP<=0)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null)return;
        if(Stage==DuelStage.Waiting)
        {
            var h=hero.transform.position;
            if(AttemptReady&&h.x>left+2.5f&&h.x<right-2.5f&&h.y<floorTop+5f){SetGates(true);plannedDrops=Enraged?2:1;DropsThisCycle=0;BeginChalk();}
        }
        else if(Stage==DuelStage.Chalk&&Time.time>=deadline)Lock();
        else if(Stage==DuelStage.Locked&&Time.time>=deadline)Launch();
        else if(Stage==DuelStage.Exposed&&Time.time>=deadline){plannedDrops=Enraged?2:1;DropsThisCycle=0;BeginChalk();}
        RefreshLabel();
    }
    protected override void FixedUpdate()
    {
        if(Stage!=DuelStage.Dropping||rb2d==null||hero==null||Time.timeScale<=0)return;
        Vector2 next=Vector2.MoveTowards(rb2d.position,new Vector2(MarkX,GroundCenter),dropSpeed*Time.fixedDeltaTime);rb2d.MovePosition(next);
        var h=(Vector2)hero.transform.position;
        if(!DropDamaged&&Mathf.Abs(h.x-MarkX)<=impactHalfWidth&&h.y<=previousY+bodyHeight*.5f&&h.y>=next.y-bodyHeight*.5f&&
            !Physics2D.Linecast(new Vector2(MarkX,Mathf.Max(GroundCenter,next.y)),h,groundMask).collider)
        {
            int before=PlayerData.HP;fatalDropCandidate=before==1;PlayerData.RemoveHP(1);
            if(Stage!=DuelStage.Dropping)return;fatalDropCandidate=false;if(PlayerData.HP<before||PlayerData.LastCombatHitShielded)DropDamaged=true;
        }
        previousY=next.y;
        if(next.y<=GroundCenter+.015f)
        {
            ClearMark();DropsThisCycle++;
            if(DropsThisCycle<plannedDrops){BeginChalk();return;}
            Stage=DuelStage.Exposed;deadline=Time.time+exposedSeconds;SetBody(true);if(art!=null)art.color=new Color(.74f,1,.80f);RefreshLabel();
        }
    }
    public bool TryMoveChalk()
    {
        if(Stage!=DuelStage.Chalk||MarkShifted||hero==null)return false;
        float sign=hero.transform.position.x<=MarkX?1:-1;float moved=Mathf.Clamp(MarkX+sign*markShift,left+2,right-2);
        if(Mathf.Abs(moved-MarkX)<1)moved=Mathf.Clamp(MarkX-sign*markShift,left+2,right-2);
        if(Mathf.Abs(moved-MarkX)<1)return false;
        MarkX=moved;MarkShifted=true;PresentMark(false);RefreshLabel();return true;
    }
    void BeginChalk()
    {
        MarkX=Mathf.Clamp(Mathf.Round(hero.transform.position.x*2)*.5f,left+2,right-2);
        Stage=DuelStage.Chalk;deadline=Time.time+chalkSeconds;MarkShifted=false;DropDamaged=false;SetBody(false);if(conversationRoot!=null)conversationRoot.SetActive(false);
        if(art!=null){art.enabled=true;art.color=originalColor;}PresentMark(false);if(chalkTile!=null)chalkTile.BeginMark(MarkX,floorTop+.22f);RefreshLabel();
    }
    void Lock(){Stage=DuelStage.Locked;deadline=Time.time+lockSeconds;if(chalkTile!=null)chalkTile.EndMark();if(art!=null)art.enabled=false;PresentMark(true);RefreshLabel();}
    void Launch(){Stage=DuelStage.Dropping;Vector2 from=new Vector2(MarkX,GroundCenter+dropHeight);rb2d.position=from;transform.position=new Vector3(from.x,from.y,transform.position.z);previousY=from.y;DropDamaged=false;if(art!=null){art.enabled=true;art.color=originalColor;}RefreshLabel();}
    public override void TakeDamage(int amount)
    {
        if(Stage!=DuelStage.Exposed||amount<=0||hp<=0||isDead)return;
        base.TakeDamage(Mathf.Min(amount,hp));if(hp<=0)Yield(true);else RefreshLabel();
    }
    protected override void Die()=>Yield(true);
    void Yield(bool award)
    {
        hp=0;isDead=true;Stage=DuelStage.Yielded;ClearMark();SetBody(false);SetGates(false);if(conversationRoot!=null){conversationRoot.transform.position=transform.position;conversationRoot.SetActive(true);}if(art!=null){art.enabled=true;art.color=originalColor;}
        if(award){PlayerData.TryGrantUniqueInventoryItem(DuelItem);PlayerData.MarkGauntletCompleted(new[]{CompletionKey});}
        RefreshLabel();
    }
    void Retry()
    {
        if(Stage==DuelStage.Waiting||Stage==DuelStage.Yielded)return;
        bool fromDrop=fatalDropCandidate;
        if(fromDrop)PlayerData.MarkDiscoverableVisibilityTriggered(FatalDropFlag);else PlayerData.ClearDiscoverableVisibilityTriggered(FatalDropFlag);
        fatalDropCandidate=false;Attempt=Mathf.Min(7,Attempt+1);PlayerData.MarkDiscoverableVisibilityTriggered("brindle-attempt-"+Attempt);
        if(Attempt==3)PlayerData.MarkDiscoverableVisibilityTriggered(fromDrop?"brindle-attempt-3-fatal":"brindle-attempt-3-other");
        hp=initialHealth;isDead=false;rb2d.position=home;transform.position=new Vector3(home.x,home.y,transform.position.z);ResetWaiting();
    }
    void ResetWaiting(){Stage=DuelStage.Waiting;SetBody(false);SetGates(false);ClearMark();if(conversationRoot!=null){conversationRoot.transform.position=new Vector3(home.x,home.y,conversationRoot.transform.position.z);conversationRoot.SetActive(true);}if(art!=null){art.enabled=true;art.color=originalColor;}RefreshLabel();}
    void SetBody(bool state){if(body!=null)body.enabled=state;}
    void SetGates(bool state){if(westGate!=null)westGate.SetActive(state);if(eastGate!=null)eastGate.SetActive(state);}
    void PresentMark(bool locked){if(marker==null)return;marker.SetActive(true);marker.transform.position=new Vector3(MarkX,floorTop+.07f,marker.transform.position.z);foreach(var sr in marker.GetComponentsInChildren<SpriteRenderer>(true))sr.color=locked?new Color(1,.42f,.2f,.9f):new Color(.98f,.86f,.56f,.85f);}
    void ClearMark(){if(marker!=null)marker.SetActive(false);if(chalkTile!=null)chalkTile.EndMark();}
    void RefreshLabel()
    {
        if(fightLabel==null)return;string instruction=Stage==DuelStage.Waiting?AttemptReady?"Approach the chalked square.":"Speak to Brindle first.":Stage==DuelStage.Chalk?"Move the loose chalk tile, then clear the mark.":Stage==DuelStage.Locked?"MARK LOCKED - move clear.":Stage==DuelStage.Dropping?"LANDING":Stage==DuelStage.Exposed?"Open guard - strike.":"Brindle yields.";
        fightLabel.text=$"<color=#F3C77A>CAPTAIN BRINDLE · {VisiblePips}/{initialHealth+1}</color>\n<size=76%>{instruction}</size>";
    }
}
