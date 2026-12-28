using UnityEngine;

public class GroundPersuerEnemy : GroundWalkerEnemy
{
    [Tooltip("Optional maximum horizontal pursuit distance from the authored spawn. Zero leaves existing enemies unrestricted.")]
    [Min(0f)] public float pursuitLeash;
    private float pursuitHomeX;
    protected Transform playerTransform;
    protected float nextPlayerSearchTime = float.NegativeInfinity;

    protected override void Awake()
    {
        base.Awake();
        pursuitHomeX=rb2d.position.x;
        if(GetType()==typeof(GroundPersuerEnemy)){WarriorInspectorMotion.Install(this);CacheHitFlashRenderers();}

        ResolvePlayerTransform();
    }

    protected override void FixedUpdate()
    {
        if (isDead) return;

        FacePlayerIfBehind();
        base.FixedUpdate();
    }

    protected override void Move()
    {
        if(pursuitLeash<=0f){base.Move();return;}
        float left=pursuitHomeX-pursuitLeash,right=pursuitHomeX+pursuitLeash;
        float x=rb2d.position.x;
        if(x>right+.03f){rb2d.linearVelocity=new Vector2(-moveSpeed,rb2d.linearVelocity.y);return;}
        if(x<left-.03f){rb2d.linearVelocity=new Vector2(moveSpeed,rb2d.linearVelocity.y);return;}
        base.Move();
        // Clamp only the horizontal component so the creature never pursues
        // into an authored safe doorway apron. Do not teleport the body.
        float maxRight=Mathf.Max(0f,(right-x)/Time.fixedDeltaTime);
        float maxLeft=Mathf.Max(0f,(x-left)/Time.fixedDeltaTime);
        rb2d.linearVelocity=new Vector2(Mathf.Clamp(rb2d.linearVelocity.x,-maxLeft,maxRight),rb2d.linearVelocity.y);
    }

    protected virtual void ResolvePlayerTransform()
    {
        if (playerTransform != null)
            return;

        if (Time.time < nextPlayerSearchTime)
            return;

        nextPlayerSearchTime = Time.time + 0.5f;

        JonCharacterController jonCharacter = FindAnyObjectByType<JonCharacterController>();
        if (jonCharacter != null)
        {
            playerTransform = jonCharacter.transform;
            return;
        }

        Hero hero = FindAnyObjectByType<Hero>();
        if (hero != null)
        {
            playerTransform = hero.transform;
        }
    }

    protected virtual void FacePlayerIfBehind()
    {
        ResolvePlayerTransform();

        if (playerTransform == null)
            return;

        float directionToPlayer = playerTransform.position.x - transform.position.x;

        if (Mathf.Approximately(directionToPlayer, 0f))
            return;

        if (Mathf.Sign(directionToPlayer) != Mathf.Sign(facingDirection))
        {
            TurnAround();
        }
    }
}
