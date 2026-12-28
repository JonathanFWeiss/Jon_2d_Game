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
    float facing,start,verticalSpeed,verticalGravity;
    GameObject portalArt;Texture2D portalTexture;Sprite portalSprite;
    public void Begin(Draft3OpeningCinematic cinematic,JonCharacterController actor,Sprite art,Vector2 at,float direction)
    {
        owner=cinematic;hero=actor;facing=direction;start=Time.time;portal=at+new Vector2(1.7f*facing,1.2f);
        body=GetComponent<Rigidbody2D>();body.bodyType=RigidbodyType2D.Kinematic;body.gravityScale=0;transform.position=at;body.position=at;verticalSpeed=1.5f;verticalGravity=actor.GetComponent<Rigidbody2D>().gravityScale*Physics2D.gravity.y;Physics2D.SyncTransforms();
        circle=GetComponent<CircleCollider2D>();circle.isTrigger=true;circle.radius=.40f;
        var visual=new GameObject("Spiked iron ball art");visual.transform.SetParent(transform,false);
        var r=visual.AddComponent<SpriteRenderer>();r.sprite=art;r.sortingLayerName="Foreground";r.sortingOrder=25;
        float width=Mathf.Max(.01f,art.bounds.size.x);visual.transform.localScale=Vector3.one*(.72f/width);
        portalTexture=new Texture2D(64,16,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,name="Opening slit"};
        var pixels=new Color[64*16];
        for(int y=0;y<16;y++)for(int x=0;x<64;x++)
        {
            float dx=(x-31.5f)/31.5f,dy=(y-7.5f)/7.5f;
            float q=dx*dx+dy*dy;pixels[y*64+x]=q>1?Color.clear:q>.55f?new Color(.33f,.82f,1f):new Color(.03f,.12f,.3f);
        }
        portalTexture.SetPixels(pixels);portalTexture.Apply();
        portalSprite=Sprite.Create(portalTexture,new Rect(0,0,64,16),new Vector2(.5f,.5f),40);
        portalArt=new GameObject("Opening last blue portal");portalArt.transform.position=portal;
        var slit=portalArt.AddComponent<SpriteRenderer>();slit.sprite=portalSprite;slit.sortingLayerName="Foreground";slit.sortingOrder=22;
    }
    void FixedUpdate()
    {
        if(hero==null||owner==null){Destroy(gameObject);return;}
        float life=Time.time-start;
        if(hp<=0){body.MovePosition(Vector2.MoveTowards(body.position,portal,12*Time.fixedDeltaTime));if(Vector2.Distance(body.position,portal)<.10f)Destroy(gameObject);return;}
        if(life>1.4f){Destroy(gameObject);return;}
        // An actual descending, non-solid projectile. No player tracking.
        float dt=Time.fixedDeltaTime;body.MovePosition(body.position+new Vector2(-1.8f*facing*dt,verticalSpeed*dt+.5f*verticalGravity*dt*dt));verticalSpeed+=verticalGravity*dt;
    }
    void OnDestroy(){if(portalArt!=null)Destroy(portalArt);if(portalSprite!=null)Destroy(portalSprite);if(portalTexture!=null)Destroy(portalTexture);}
    public void TakeDamage(int amount)
    {
        if(hp<=0||amount<=0)return;hp=0;circle.enabled=false;owner.RecordDeflection();
    }
}

