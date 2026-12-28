using UnityEngine;

public static class YeastSporeHollowsProgress { public const string VentPermit="YeastSporeVentPermit"; }

/// <summary>Wild yeast creature: an obvious swell, a directional grounded lunge, then a long rest.
/// The attack never follows the player after its direction locks, and stops at ledges.</summary>
public sealed class YeastBellowsMite : EnemyBase
{
    public enum MitePhase { Rest, Inhale, Lunge, Recover }
    public MitePhase Phase{get;private set;}
    public float alertRange=5.4f,windupSeconds=.9f,lungeSpeed=7.3f,lungeSeconds=.52f,recoverSeconds=1.9f,patrolHalfWidth=3.6f;
    private float homeX,deadline,lockDirection;
    private SpriteRenderer art;
    private Vector3 normalScale;
    private Color normalColor;
    private JonCharacterController hero;
    private int groundMask;
    protected override void Awake()
    {
        base.Awake();rb2d.bodyType=RigidbodyType2D.Kinematic;rb2d.gravityScale=0;homeX=rb2d.position.x;groundMask=LayerMask.GetMask("Ground");
        art=GetComponentInChildren<SpriteRenderer>();if(art!=null){normalScale=art.transform.localScale;normalColor=art.color;}Phase=MitePhase.Rest;contactDamage=1;contactDamageCooldown=1.1f;
        RegionalCreatureMotion.Install(this,art);
    }
    protected override void Update()
    {
        base.Update();if(isDead||PlayerData.HP<=0||Time.timeScale<=0)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null)return;Vector2 d=hero.transform.position-transform.position;
        switch(Phase)
        {
            case MitePhase.Rest:
                Appearance(1f,1f,normalColor);
                if(Mathf.Abs(d.x)<=alertRange&&Mathf.Abs(d.y)<2f){lockDirection=d.x>=0?1:-1;facingDirection=lockDirection;UpdateSpriteDirection();Phase=MitePhase.Inhale;deadline=Time.time+windupSeconds;}break;
            case MitePhase.Inhale:
                float p=1-Mathf.Clamp01((deadline-Time.time)/Mathf.Max(.01f,windupSeconds));Appearance(1f+.13f*p,1f+.28f*p,Color.Lerp(normalColor,new Color(1f,.74f,.34f),p));
                if(Time.time>=deadline){Phase=MitePhase.Lunge;deadline=Time.time+lungeSeconds;}break;
            case MitePhase.Lunge:
                Appearance(1.18f,.83f,new Color(1f,.58f,.28f));if(Time.time>=deadline)BeginRecovery();break;
            case MitePhase.Recover:
                Appearance(.96f,.86f,new Color(.78f,.86f,.83f));if(Time.time>=deadline)Phase=MitePhase.Rest;break;
        }
    }
    protected override void FixedUpdate()
    {
        if(isDead||Phase!=MitePhase.Lunge)return;Vector2 pos=rb2d.position;float x=Mathf.Clamp(pos.x+lockDirection*lungeSpeed*Time.fixedDeltaTime,homeX-patrolHalfWidth,homeX+patrolHalfWidth);
        // Test floor and obstruction ahead of the existing body, not a teleport through geometry.
        var ahead=new Vector2(x+lockDirection*.95f,pos.y);if(Mathf.Abs(x-pos.x)<.01f||!Physics2D.Raycast(ahead,Vector2.down,2.1f,groundMask)||Physics2D.Raycast(pos,Vector2.right*lockDirection,1.2f,groundMask)){BeginRecovery();return;}
        rb2d.MovePosition(new Vector2(x,pos.y));
    }
    private void BeginRecovery(){Phase=MitePhase.Recover;deadline=Time.time+recoverSeconds;}
    private void Appearance(float x,float y,Color color){if(art==null)return;art.transform.localScale=new Vector3(normalScale.x*x,normalScale.y*y,normalScale.z);art.color=color;}
    protected override void TryDamagePlayer(GameObject hitObject){if(Phase==MitePhase.Lunge)base.TryDamagePlayer(hitObject);}
}

