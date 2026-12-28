using UnityEngine;

/// <summary>Local castle scavenger. Its conspicuous valve protects the front
/// until the committed shove ends; the soft rear is never armored.</summary>
public sealed class CastleSluiceShell:EnemyBase
{
    public enum ShellPhase { Guard, Warn, Shove, Recover }
    public ShellPhase Phase { get; private set; }
    public Vector2 LockedStart { get; private set; }
    public Vector2 LockedEnd { get; private set; }
    public bool HurtThisShove { get; private set; }
    public float alertRange=5.7f, warningSeconds=1.25f, shoveSeconds=.65f, recoverySeconds=2.4f, shoveDistance=4.8f;
    float phaseStart; Vector2 home; JonCharacterController hero; SpriteRenderer art; Vector3 idleScale; Color normalColor; int ground;
    LineRenderer warning; Material material;
    protected override void Awake()
    {
        base.Awake(); rb2d.bodyType=RigidbodyType2D.Kinematic;rb2d.gravityScale=0;contactDamage=0;home=rb2d.position;ground=LayerMask.GetMask("Ground");
        art=GetComponentInChildren<SpriteRenderer>();if(art!=null){idleScale=art.transform.localScale;normalColor=art.color;}RegionalArmorMotion.Install(this,art);CacheHitFlashRenderers();
    }
    protected override void TryDamagePlayer(GameObject obj){}
    protected override void OnDisable(){ClearLine();base.OnDisable();}
    public override void TakeDamage(int damage)
    {
        if(damage<=0||isDead)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();
        if(Phase!=ShellPhase.Recover&&hero!=null&&(hero.transform.position.x-rb2d.position.x)*facingDirection>-.15f&&hero.transform.position.y<rb2d.position.y+1.4f)return;
        base.TakeDamage(damage);
    }
    protected override void Update()
    {
        base.Update();if(isDead||Time.timeScale<=0||PlayerData.HP<=0)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null)return;
        float elapsed=Time.time-phaseStart;Vector2 target=hero.transform.position;
        if(Phase==ShellPhase.Guard)
        {
            if(art!=null){art.color=normalColor;art.transform.localScale=idleScale;}
            if(Vector2.Distance(target,rb2d.position)>alertRange||Mathf.Abs(target.y-rb2d.position.y)>2.5f||Physics2D.Linecast(rb2d.position,target,ground).collider!=null)return;
            facingDirection=target.x<rb2d.position.x?-1:1;UpdateSpriteDirection();LockedStart=rb2d.position;LockedEnd=LockedStart+Vector2.right*facingDirection*shoveDistance;
            var obstacle=Physics2D.Linecast(LockedStart,LockedEnd,ground);if(obstacle.collider!=null)LockedEnd=obstacle.point-Vector2.right*facingDirection*.9f;
            HurtThisShove=false;Phase=ShellPhase.Warn;phaseStart=Time.time;DrawLine();
        }
        else if(Phase==ShellPhase.Warn)
        {
            if(art!=null){art.color=Color.Lerp(normalColor,new Color(1,.72f,.26f),Mathf.Clamp01(elapsed/warningSeconds));art.transform.localScale=new Vector3(idleScale.x*(1+.07f*Mathf.Sin(elapsed*21)),idleScale.y*.96f,idleScale.z);}
            if(elapsed>=warningSeconds){ClearLine();Phase=ShellPhase.Shove;phaseStart=Time.time;}
        }
        else if(Phase==ShellPhase.Shove&&elapsed>=shoveSeconds)
        {Phase=ShellPhase.Recover;phaseStart=Time.time;if(art!=null){art.color=new Color(.72f,.94f,.72f);art.transform.localScale=new Vector3(idleScale.x*.87f,idleScale.y*.82f,idleScale.z);}}
        else if(Phase==ShellPhase.Recover&&elapsed>=recoverySeconds)
        {rb2d.MovePosition(home);Phase=ShellPhase.Guard;phaseStart=Time.time;}
    }
    protected override void FixedUpdate()
    {
        if(isDead||Time.timeScale<=0||PlayerData.HP<=0)return;
        if(Phase==ShellPhase.Recover){rb2d.MovePosition(Vector2.Lerp(LockedEnd,home,Mathf.Clamp01((Time.time-phaseStart-recoverySeconds*.65f)/(recoverySeconds*.35f))));return;}
        if(Phase!=ShellPhase.Shove)return;
        Vector2 from=rb2d.position,to=Vector2.Lerp(LockedStart,LockedEnd,Mathf.Clamp01((Time.time-phaseStart)/shoveSeconds));rb2d.MovePosition(to);
        if(hero==null||HurtThisShove)return;Vector2 p=hero.transform.position,d=to-from;float t=d.sqrMagnitude>.00001f?Mathf.Clamp01(Vector2.Dot(p-from,d)/d.sqrMagnitude):0;Vector2 nearest=from+d*t;
        if(Mathf.Abs(p.y-nearest.y)<1.15f&&Mathf.Abs(p.x-nearest.x)<1.55f&&!Physics2D.Linecast(nearest,p,ground).collider)
        {int before=PlayerData.HP;PlayerData.RemoveHP(1);if(PlayerData.LastCombatHitShielded)HurtThisShove=true;else if(PlayerData.HP<before){HurtThisShove=true;hero.GetComponent<Rigidbody2D>()?.AddForce(new Vector2(facingDirection*2.3f,2.3f),ForceMode2D.Impulse);}}
    }
    void DrawLine()
    {
        if(warning==null){var go=new GameObject("Sluice shell locked lane");go.transform.SetParent(transform,true);warning=go.AddComponent<LineRenderer>();warning.useWorldSpace=true;warning.positionCount=2;warning.sortingLayerName="Foreground";warning.sortingOrder=6;var shader=Shader.Find("Sprites/Default");if(shader!=null){material=new Material(shader);warning.material=material;}}
        warning.SetPosition(0,LockedStart+Vector2.down*.55f);warning.SetPosition(1,LockedEnd+Vector2.down*.55f);warning.startWidth=warning.endWidth=.16f;warning.startColor=warning.endColor=new Color(1,.77f,.28f,.82f);
    }
    void ClearLine(){if(warning!=null){warning.gameObject.SetActive(false);Destroy(warning.gameObject);warning=null;}if(material!=null){Destroy(material);material=null;}}
}
