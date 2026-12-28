using UnityEngine;

public static class GarrisonCisternProgress { public const string SluicePassage="GarrisonCisternPassage"; }

/// <summary>Surface wildlife leaps along a fixed parabolic arc. A brief visible
/// tuck gives the swimmer time to dive, or a player on the shore time to jump.</summary>
public sealed class GarrisonCisternSkater:EnemyBase
{
    public enum SkaterPhase { Float, Tuck, Leap, Recover }
    public SkaterPhase Phase{get;private set;}
    public float alertRange=6.2f,windup=.95f,leapTime=.90f,leapHeight=2.9f,recovery=1.85f,patrolHalfWidth=5f;
    public float LockedLandingX{get;private set;}
    private float homeX,homeY,fromX,timer,direction;
    private SpriteRenderer art;private Vector3 baseScale;private Color baseColor;
    private JonCharacterController hero;
    protected override void Awake()
    {
        base.Awake();rb2d.bodyType=RigidbodyType2D.Kinematic;rb2d.gravityScale=0;homeX=rb2d.position.x;homeY=rb2d.position.y;
        art=GetComponentInChildren<SpriteRenderer>();if(art!=null){baseScale=art.transform.localScale;baseColor=art.color;}
        Phase=SkaterPhase.Float;contactDamage=1;contactDamageCooldown=1.1f;contactPushbackImpulse=new Vector2(3.4f,2.0f);
        RegionalCreatureMotion.Install(this,art);
    }
    protected override void Update()
    {
        base.Update();if(isDead||PlayerData.HP<=0||Time.timeScale<=0)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null)return;
        Vector2 d=hero.transform.position-transform.position;
        switch(Phase)
        {
            case SkaterPhase.Float:
                Appearance(1,1,baseColor);
                if(Mathf.Abs(d.x)<=alertRange&&Mathf.Abs(d.y)<3f)
                {
                    direction=d.x>=0?1:-1;fromX=rb2d.position.x;LockedLandingX=Mathf.Clamp(fromX+direction*Mathf.Clamp(Mathf.Abs(d.x),2,5),homeX-patrolHalfWidth,homeX+patrolHalfWidth);
                    if(Mathf.Abs(LockedLandingX-fromX)<.7f){LockedLandingX=Mathf.Clamp(fromX-direction*3,homeX-patrolHalfWidth,homeX+patrolHalfWidth);direction=Mathf.Sign(LockedLandingX-fromX);}
                    if(art!=null)art.flipX=direction<0;Phase=SkaterPhase.Tuck;timer=Time.time+windup;
                }
                break;
            case SkaterPhase.Tuck:
                float p=1-Mathf.Clamp01((timer-Time.time)/Mathf.Max(.01f,windup));Appearance(1+.15f*p,1-.26f*p,Color.Lerp(baseColor,new Color(1f,.73f,.32f),p));
                if(Time.time>=timer){Phase=SkaterPhase.Leap;timer=Time.time+leapTime;}break;
            case SkaterPhase.Leap: Appearance(.96f,1.08f,new Color(1,.82f,.48f));break;
            case SkaterPhase.Recover:
                Appearance(1.06f,.89f,new Color(.75f,.91f,.9f));if(Time.time>=timer)Phase=SkaterPhase.Float;break;
        }
    }
    protected override void FixedUpdate()
    {
        if(isDead||Phase!=SkaterPhase.Leap)return;
        float p=1-Mathf.Clamp01((timer-Time.time)/Mathf.Max(.01f,leapTime));
        rb2d.MovePosition(new Vector2(Mathf.Lerp(fromX,LockedLandingX,p),homeY+Mathf.Sin(Mathf.PI*p)*leapHeight));
        if(p>=1f){Phase=SkaterPhase.Recover;timer=Time.time+recovery;}
    }
    private void Appearance(float x,float y,Color c){if(art==null)return;art.transform.localScale=new Vector3(baseScale.x*x,baseScale.y*y,baseScale.z);art.color=c;}
    protected override void TryDamagePlayer(GameObject hitObject){if(Phase==SkaterPhase.Leap)base.TryDamagePlayer(hitObject);}
}

