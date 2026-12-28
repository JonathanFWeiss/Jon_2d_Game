using UnityEngine;

/// <summary>A weather-signal creature commits to a fixed swooping route. The
/// amber line is the route it will actually follow, not a tracking aim assist.</summary>
public sealed class DropfieldsRibbonWarden:EnemyBase
{
    public enum WardenPhase{Hover,Warn,Swoop,Recover}
    public WardenPhase Phase{get;private set;}
    public Vector2 LockedOrigin{get;private set;}
    public Vector2 LockedDestination{get;private set;}
    public bool HasDamagedThisSwoop{get;private set;}
    public float alertRange=6.5f,warningSeconds=1.05f,swoopSeconds=.75f,recoverySeconds=1.65f,maximumDistance=6.2f;
    Vector2 home;float phaseStart;int groundMask;JonCharacterController hero;SpriteRenderer art;Vector3 originalScale;Color originalColor;
    LineRenderer warning;Material warningMaterial;
    protected override void Awake()
    {
        base.Awake();rb2d.bodyType=RigidbodyType2D.Kinematic;rb2d.gravityScale=0;home=rb2d.position;groundMask=LayerMask.GetMask("Ground");contactDamage=0;
        art=GetComponentInChildren<SpriteRenderer>();if(art!=null){originalScale=art.transform.localScale;originalColor=art.color;}
        FloatingCreatureMotion.Install(this,art);
    }
    protected override void TryDamagePlayer(GameObject o){}
    protected override void OnDisable(){ClearLine();base.OnDisable();}
    protected override void Update()
    {
        base.Update();if(isDead||Time.timeScale<=0||PlayerData.HP<=0)return;if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null)return;
        float elapsed=Time.time-phaseStart;
        if(Phase==WardenPhase.Hover)
        {
            if(art!=null){art.color=originalColor;art.transform.localScale=originalScale;}
            Vector2 target=hero.transform.position;if(Vector2.Distance(home,target)>alertRange||Physics2D.Linecast(rb2d.position,target,groundMask).collider)return;
            LockedOrigin=rb2d.position;Vector2 delta=target-LockedOrigin;if(delta.sqrMagnitude<.05f)delta=Vector2.right;
            LockedDestination=LockedOrigin+Vector2.ClampMagnitude(delta,maximumDistance);var obstacle=Physics2D.Linecast(LockedOrigin,LockedDestination,groundMask);if(obstacle.collider!=null)LockedDestination=obstacle.point-delta.normalized*.55f;
            HasDamagedThisSwoop=false;Phase=WardenPhase.Warn;phaseStart=Time.time;DrawLine(new Color(1,.70f,.22f,.74f),.12f);
            if(art!=null)art.flipX=delta.x<0;
        }
        else if(Phase==WardenPhase.Warn)
        {
            if(art!=null){art.color=Color.Lerp(originalColor,new Color(1,.78f,.30f),Mathf.Clamp01(elapsed/warningSeconds));art.transform.localScale=new Vector3(originalScale.x*(.9f+.1f*Mathf.Sin(elapsed*18)),originalScale.y,originalScale.z);}
            if(elapsed>=warningSeconds){Phase=WardenPhase.Swoop;phaseStart=Time.time;DrawLine(new Color(1,.84f,.48f,.38f),.18f);}
        }
        else if(Phase==WardenPhase.Swoop&&elapsed>=swoopSeconds)
        {Phase=WardenPhase.Recover;phaseStart=Time.time;ClearLine();if(art!=null){art.color=new Color(.67f,.83f,.80f);art.transform.localScale=originalScale*.87f;}}
        else if(Phase==WardenPhase.Recover&&elapsed>=recoverySeconds)
        {rb2d.MovePosition(home);Phase=WardenPhase.Hover;phaseStart=Time.time;}
    }
    protected override void FixedUpdate()
    {
        if(isDead||Time.timeScale<=0||PlayerData.HP<=0)return;
        if(Phase==WardenPhase.Hover){rb2d.MovePosition(home+Vector2.up*Mathf.Sin(Time.time*3f)*.12f);return;}
        if(Phase==WardenPhase.Recover){rb2d.MovePosition(Vector2.Lerp(LockedDestination,home,Mathf.Clamp01((Time.time-phaseStart)/(recoverySeconds*.82f))));return;}
        if(Phase!=WardenPhase.Swoop)return;
        Vector2 from=rb2d.position,to=Vector2.Lerp(LockedOrigin,LockedDestination,Mathf.Clamp01((Time.time-phaseStart)/swoopSeconds));
        rb2d.MovePosition(to);
        if(hero==null||HasDamagedThisSwoop)return;Vector2 p=hero.transform.position,delta=to-from;float t=delta.sqrMagnitude>.00001f?Mathf.Clamp01(Vector2.Dot(p-from,delta)/delta.sqrMagnitude):0;Vector2 nearest=from+delta*t;
        if(Vector2.Distance(nearest,p)<1f&&!Physics2D.Linecast(nearest,p,groundMask).collider)
        {int before=PlayerData.HP;PlayerData.RemoveHP(1);if(PlayerData.LastCombatHitShielded)HasDamagedThisSwoop=true;else if(PlayerData.HP<before){HasDamagedThisSwoop=true;hero.GetComponent<Rigidbody2D>()?.AddForce(new Vector2(Mathf.Sign(LockedDestination.x-LockedOrigin.x)*2.6f,2f),ForceMode2D.Impulse);}}
    }
    void DrawLine(Color color,float width)
    {
        if(warning==null){var o=new GameObject("Ribbon Warden locked swoop");o.transform.SetParent(transform,true);warning=o.AddComponent<LineRenderer>();warning.useWorldSpace=true;warning.positionCount=2;warning.sortingLayerName="Foreground";warning.sortingOrder=5;var shader=Shader.Find("Sprites/Default");if(shader!=null){warningMaterial=new Material(shader);warning.material=warningMaterial;}}
        warning.SetPosition(0,LockedOrigin);warning.SetPosition(1,LockedDestination);warning.startWidth=warning.endWidth=width;warning.startColor=warning.endColor=color;
    }
    void ClearLine(){if(warning!=null){warning.gameObject.SetActive(false);Destroy(warning.gameObject);warning=null;}if(warningMaterial!=null){Destroy(warningMaterial);warningMaterial=null;}}
}

