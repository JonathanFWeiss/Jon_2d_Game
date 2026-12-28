using UnityEngine;

/// The last scripted projectile accepts the ordinary real sword overlap, but
/// does not count as a defeated enemy, award energy, or harm fresh players.
[RequireComponent(typeof(Rigidbody2D),typeof(CircleCollider2D))]
public sealed class Draft3OpeningBall : MonoBehaviour
{
    public int hp {get;private set;}=1;
    Draft3OpeningCinematic owner;
    JonCharacterController hero;
    Rigidbody2D body;
    CircleCollider2D circle;
    Vector2 portal;
    float facing,start;
    public void Begin(Draft3OpeningCinematic cinematic,JonCharacterController actor,Sprite art,Vector2 at,float direction)
    {
        owner=cinematic;hero=actor;facing=direction;start=Time.time;portal=at+new Vector2(1.7f*facing,1.2f);
        body=GetComponent<Rigidbody2D>();body.bodyType=RigidbodyType2D.Kinematic;body.gravityScale=0;body.position=at;
        circle=GetComponent<CircleCollider2D>();circle.isTrigger=true;circle.radius=.33f;
        var visual=new GameObject("Spiked iron ball art");visual.transform.SetParent(transform,false);
        var r=visual.AddComponent<SpriteRenderer>();r.sprite=art;r.sortingOrder=25;
        float width=Mathf.Max(.01f,art.bounds.size.x);visual.transform.localScale=Vector3.one*(.72f/width);
    }
    void FixedUpdate()
    {
        if(hero==null||owner==null){Destroy(gameObject);return;}
        float life=Time.time-start;
        if(hp<=0){body.MovePosition(Vector2.MoveTowards(body.position,portal,12*Time.fixedDeltaTime));if(Vector2.Distance(body.position,portal)<.10f)Destroy(gameObject);return;}
        if(life>1.4f){Destroy(gameObject);return;}
        // An actual descending, non-solid projectile. No player tracking.
        body.MovePosition(body.position+new Vector2(-1.8f*facing,-3.3f)*Time.fixedDeltaTime);
    }
    public void TakeDamage(int amount)
    {
        if(hp<=0||amount<=0)return;hp=0;circle.enabled=false;owner.RecordDeflection();
    }
}

