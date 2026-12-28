using UnityEngine;

/// <summary>Airborne yeast creature; it folds its sail, locks one visible dive
/// destination, then settles briefly on a real floor before gliding home.</summary>
public sealed class YeastSailback:EnemyBase
{
    public enum SailbackPhase { Hover, Warning, Dive, Recovery, Return }
    public SailbackPhase Phase{get;private set;}
    public Vector2 LockedTarget{get;private set;}
    public float alertRange=7f,warningSeconds=1.05f,diveSpeed=12f,recoverySeconds=2.4f,returnSpeed=5f,patrolHalfWidth=3f;
    public int Dives{get;private set;}
    Vector2 home;float deadline;SpriteRenderer art;Vector3 baseScale;Color baseColor;JonCharacterController hero;int ground;
    LineRenderer aim;Material lineMat;
    protected override void Awake(){base.Awake();rb2d.bodyType=RigidbodyType2D.Kinematic;rb2d.gravityScale=0;home=rb2d.position;ground=LayerMask.GetMask("Ground");art=GetComponentInChildren<SpriteRenderer>();if(art!=null){baseScale=art.transform.localScale;baseColor=art.color;}RegionalArmorMotion.Install(this,art);CacheHitFlashRenderers();contactDamage=1;contactDamageCooldown=1.2f;Phase=SailbackPhase.Hover;}
    protected override void Update()
    {
        base.Update();if(isDead||PlayerData.HP<=0||Time.timeScale<=0)return;if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null)return;
        switch(Phase)
        {
            case SailbackPhase.Hover:
                Present(1,1,baseColor);Vector2 p=hero.transform.position;if(Mathf.Abs(p.x-home.x)<=alertRange&&p.y<home.y+.5f&&p.y>home.y-7.5f){float x=Mathf.Clamp(p.x,home.x-patrolHalfWidth,home.x+patrolHalfWidth);var floor=Physics2D.Raycast(new Vector2(x,home.y-.25f),Vector2.down,8,ground);if(!floor.collider)break;LockedTarget=new Vector2(x,Mathf.Min(home.y-.35f,floor.point.y+1.05f));if(Vector2.Distance(home,LockedTarget)<1.2f)break;facingDirection=x>=home.x?1:-1;UpdateSpriteDirection();ShowAim();Phase=SailbackPhase.Warning;deadline=Time.time+warningSeconds;}break;
            case SailbackPhase.Warning:
                Present(.82f,1.10f,new Color(1,.77f,.38f));if(Time.time>=deadline){Phase=SailbackPhase.Dive;Dives++;if(aim!=null)aim.startColor=aim.endColor=new Color(1,.68f,.27f,.25f);}break;
            case SailbackPhase.Dive:Present(.74f,1.15f,new Color(1,.65f,.27f));break;
            case SailbackPhase.Recovery:Present(1.12f,.69f,new Color(.72f,.86f,.67f));if(Time.time>=deadline)Phase=SailbackPhase.Return;break;
            case SailbackPhase.Return:Present(1,1,baseColor);break;
        }
    }
    protected override void FixedUpdate()
    {
        if(isDead||Time.timeScale<=0||PlayerData.HP<=0)return;
        if(Phase==SailbackPhase.Dive)
        {
            Vector2 pos=rb2d.position,next=Vector2.MoveTowards(pos,LockedTarget,diveSpeed*Time.fixedDeltaTime);
            if(Physics2D.Linecast(pos,next,ground).collider){Recover();return;}
            rb2d.MovePosition(next);if(Vector2.Distance(next,LockedTarget)<.035f){ // Keep the final approach physically dangerous until its contact frame.
                if(Vector2.Distance(pos,LockedTarget)<.04f)Recover();
            }
        }
        else if(Phase==SailbackPhase.Return){Vector2 next=Vector2.MoveTowards(rb2d.position,home,returnSpeed*Time.fixedDeltaTime);rb2d.MovePosition(next);if(Vector2.Distance(next,home)<.04f)Phase=SailbackPhase.Hover;}
    }
    void Recover(){ClearAim();Phase=SailbackPhase.Recovery;deadline=Time.time+recoverySeconds;}
    void ShowAim(){ClearAim();var o=new GameObject("Locked Sailback dive path");o.transform.SetParent(transform);aim=o.AddComponent<LineRenderer>();aim.useWorldSpace=true;aim.positionCount=2;aim.SetPosition(0,home);aim.SetPosition(1,LockedTarget);aim.startWidth=aim.endWidth=.12f;aim.startColor=aim.endColor=new Color(1,.78f,.28f,.77f);aim.sortingLayerName="Foreground";aim.sortingOrder=8;var shader=Shader.Find("Sprites/Default");if(shader!=null){lineMat=new Material(shader);aim.material=lineMat;}}
    void ClearAim(){if(aim!=null){aim.gameObject.SetActive(false);Destroy(aim.gameObject);}aim=null;if(lineMat!=null)Destroy(lineMat);lineMat=null;}
    void Present(float x,float y,Color color){if(art!=null){art.transform.localScale=new Vector3(baseScale.x*x,baseScale.y*y,baseScale.z);art.color=color;}}
    protected override void TryDamagePlayer(GameObject other){if(Phase==SailbackPhase.Dive)base.TryDamagePlayer(other);}
    protected override void OnDisable(){ClearAim();base.OnDisable();}
}
