using UnityEngine;

/// <summary>A flying archive pest broadcasts a fixed vertical ink warning.
/// A visible blot then falls along the locked column and stops on solid
/// surfaces. Moving away or sheltering beneath a ledge is a real dodge.</summary>
public sealed class ArchiveBlotMoth:EnemyBase
{
    public enum MothPhase { Hover, Mark, Drop, Recover }
    public MothPhase Phase{get;private set;}
    public float alertRange=6.3f,warningSeconds=1.05f,dropSpeed=8.6f,recoverySeconds=1.85f;
    public float LockedX{get;private set;}
    private float homeX,homeY,deadline,topY,bottomY;
    private SpriteRenderer art;private Vector3 baseScale;private Color baseColor;
    private SpriteRenderer warning;private GameObject blot;private bool hit;
    private JonCharacterController hero;private int groundMask;private static Sprite pixel;
    protected override void Awake()
    {
        base.Awake();rb2d.bodyType=RigidbodyType2D.Kinematic;rb2d.gravityScale=0;homeX=rb2d.position.x;homeY=rb2d.position.y;
        art=GetComponentInChildren<SpriteRenderer>();if(art!=null){baseScale=art.transform.localScale;baseColor=art.color;}groundMask=LayerMask.GetMask("Ground");contactDamage=0;Phase=MothPhase.Hover;
    }
    protected override void FixedUpdate()
    {
        if(isDead)return;float offset=Phase==MothPhase.Recover?-.35f:Mathf.Sin(Time.time*4f)*.13f;
        rb2d.MovePosition(new Vector2(homeX,homeY+offset));
    }
    protected override void TryDamagePlayer(GameObject hitObject){}
    protected override void OnDisable(){Clear();base.OnDisable();}
    protected override void Update()
    {
        base.Update();if(isDead||PlayerData.HP<=0||Time.timeScale<=0)return;if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null)return;
        Vector2 d=hero.transform.position-transform.position;
        switch(Phase)
        {
            case MothPhase.Hover:
                Appearance(1,1,baseColor);
                if(Mathf.Abs(d.x)<alertRange&&Mathf.Abs(d.y)<3.6f){if(art!=null)art.flipX=d.x<0;BeginMark();}break;
            case MothPhase.Mark:
                float p=1-Mathf.Clamp01((deadline-Time.time)/Mathf.Max(.01f,warningSeconds));Appearance(1-.10f*p,1+.14f*p,Color.Lerp(baseColor,new Color(1f,.76f,.43f),p));
                if(Time.time>=deadline)BeginDrop();break;
            case MothPhase.Drop:UpdateDrop();break;
            case MothPhase.Recover:
                Appearance(.89f,.89f,new Color(.70f,.85f,1f));if(Time.time>=deadline)Phase=MothPhase.Hover;break;
        }
    }
    private void BeginMark()
    {
        Clear();LockedX=Mathf.Clamp(hero.transform.position.x,homeX-5.0f,homeX+5.0f);topY=hero.transform.position.y+5.5f;bottomY=hero.transform.position.y-2f;
        // A narrow translucent line and bright outline appear before the falling blot.
        var o=new GameObject("Blot moth locked vertical ink mark");o.transform.SetParent(transform,true);o.transform.position=new Vector3(LockedX,(topY+bottomY)*.5f,0);
        warning=o.AddComponent<SpriteRenderer>();warning.sprite=Pixel();warning.color=new Color(.92f,.70f,.30f,.25f);warning.sortingLayerName="Foreground";warning.sortingOrder=3;o.transform.localScale=new Vector3(1.35f/pixel.bounds.size.x,(topY-bottomY)/pixel.bounds.size.y,1);
        Phase=MothPhase.Mark;deadline=Time.time+warningSeconds;
    }
    private void BeginDrop()
    {
        if(warning!=null){warning.gameObject.SetActive(false);Destroy(warning.gameObject);warning=null;}
        blot=new GameObject("Falling ink blot");blot.transform.SetParent(transform,true);blot.transform.position=new Vector3(LockedX,topY,0);
        Bar(blot,Vector3.zero,new Vector2(.74f,1.12f),new Color(.48f,.30f,.83f,.99f));
        Bar(blot,new Vector3(0,-.40f,0),new Vector2(.42f,.54f),new Color(.34f,.92f,.94f,.99f));
        Bar(blot,new Vector3(0,.45f,0),new Vector2(.32f,.48f),new Color(.86f,.63f,1f,.92f));
        hit=false;Phase=MothPhase.Drop;Appearance(1.12f,.9f,new Color(.90f,.60f,.96f));
    }
    private void UpdateDrop()
    {
        if(blot==null){Recover();return;}Vector3 p=blot.transform.position;float fromY=p.y;float distance=dropSpeed*Time.deltaTime;
        var obstacle=Physics2D.Raycast(p,Vector2.down,distance+.30f,groundMask);
        p.y=obstacle.collider!=null?obstacle.point.y+.24f:p.y-distance;blot.transform.position=p;var h=hero.transform.position;
        if(!hit&&Mathf.Abs(h.x-LockedX)<.88f&&h.y<=fromY+1.0f&&h.y>=p.y-1.0f)
        {
            int before=PlayerData.HP;PlayerData.RemoveHP(1);if(PlayerData.HP<before){hit=true;hero.GetComponent<Rigidbody2D>()?.AddForce(new Vector2(h.x<LockedX?-2:2,1.6f),ForceMode2D.Impulse);}
        }
        if(obstacle.collider!=null||p.y<bottomY||hit)Recover();
    }
    private void Recover(){Clear();Phase=MothPhase.Recover;deadline=Time.time+recoverySeconds;}
    private void Clear(){if(warning!=null){warning.gameObject.SetActive(false);Destroy(warning.gameObject);warning=null;}if(blot!=null){blot.SetActive(false);Destroy(blot);blot=null;}}
    private void Appearance(float x,float y,Color color){if(art==null)return;art.transform.localScale=new Vector3(baseScale.x*x,baseScale.y*y,baseScale.z);art.color=color;}
    private static Sprite Pixel(){if(pixel==null)pixel=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f),Texture2D.whiteTexture.width);return pixel;}
    private static void Bar(GameObject parent,Vector3 pos,Vector2 size,Color c){var o=new GameObject("Ink pixel");o.transform.SetParent(parent.transform,false);o.transform.localPosition=pos;o.transform.localScale=new Vector3(size.x/Pixel().bounds.size.x,size.y/Pixel().bounds.size.y,1);var sr=o.AddComponent<SpriteRenderer>();sr.sprite=Pixel();sr.color=c;sr.sortingLayerName="Foreground";sr.sortingOrder=4;}
}
