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
    private SpriteRenderer warning,dropArt;private GameObject blot;private bool hit;private float dropStart;
    private JonCharacterController hero;private int groundMask;private static Sprite pixel,inkDrop;
    protected override void Awake()
    {
        base.Awake();rb2d.bodyType=RigidbodyType2D.Kinematic;rb2d.gravityScale=0;homeX=rb2d.position.x;homeY=rb2d.position.y;
        art=GetComponentInChildren<SpriteRenderer>();if(art!=null){baseScale=art.transform.localScale;baseColor=art.color;}groundMask=LayerMask.GetMask("Ground");contactDamage=0;Phase=MothPhase.Hover;
        BlotMothWingMotion.Install(this,art);RegionalAttackArt.Warm(RegionalAttackArt.Kind.InkSplash);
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
        var flight=new GameObject("Ink drop flight pose");flight.transform.SetParent(blot.transform,false);dropArt=flight.AddComponent<SpriteRenderer>();dropStart=Time.time;dropArt.sprite=InkDrop();dropArt.sortingLayerName="Foreground";dropArt.sortingOrder=4;
        hit=false;Phase=MothPhase.Drop;Appearance(1.12f,.9f,new Color(.90f,.60f,.96f));
    }
    private void UpdateDrop()
    {
        if(blot==null){Recover();return;}Vector3 p=blot.transform.position;float fromY=p.y;float distance=dropSpeed*Time.deltaTime;
        var obstacle=Physics2D.Raycast(p,Vector2.down,distance+.30f,groundMask);
        p.y=obstacle.collider!=null?obstacle.point.y+.24f:p.y-distance;blot.transform.position=p;var h=hero.transform.position;
        if(dropArt!=null){float wave=Mathf.Sin((Time.time-dropStart)*22);dropArt.transform.localRotation=Quaternion.Euler(0,0,6*wave);dropArt.transform.localScale=new Vector3(.92f+.08f*wave,1.08f-.06f*wave,1);}
        if(!hit&&Mathf.Abs(h.x-LockedX)<.88f&&h.y<=fromY+1.0f&&h.y>=p.y-1.0f)
        {
            int before=PlayerData.HP;PlayerData.RemoveHP(1);if(PlayerData.LastCombatHitShielded)hit=true;else if(PlayerData.HP<before){hit=true;hero.GetComponent<Rigidbody2D>()?.AddForce(new Vector2(h.x<LockedX?-2:2,1.6f),ForceMode2D.Impulse);}
        }
        if(obstacle.collider!=null||hit){RegionalAttackArt.InkImpact(obstacle.collider!=null?(Vector3)obstacle.point:p);Recover();}else if(p.y<bottomY)Recover();
    }
    private void Recover(){Clear();Phase=MothPhase.Recover;deadline=Time.time+recoverySeconds;}
    private void Clear(){if(warning!=null){warning.gameObject.SetActive(false);Destroy(warning.gameObject);warning=null;}if(blot!=null){blot.SetActive(false);Destroy(blot);blot=null;dropArt=null;}}
    private void Appearance(float x,float y,Color color){if(art==null)return;art.transform.localScale=new Vector3(baseScale.x*x,baseScale.y*y,baseScale.z);art.color=color;}
    private static Sprite Pixel(){if(pixel==null)pixel=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f),Texture2D.whiteTexture.width);return pixel;}
    // Original low-resolution falling ink silhouette; the locked column, hit test,
    // speed and warning remain unchanged. Bright contour reads on dark and light rooms.
    private static Sprite InkDrop()
    {
        if(inkDrop!=null)return inkDrop;
        const int w=20,h=32;var texture=new Texture2D(w,h,TextureFormat.RGBA32,false);
        texture.name="Original Blot Moth ink drop";texture.filterMode=FilterMode.Point;texture.wrapMode=TextureWrapMode.Clamp;
        var colors=new Color32[w*h];
        int[] half={0,2,4,6,7,8,8,8,8,8,8,7,7,7,6,6,5,5,5,4,4,3,3,3,2,2,2,1,1,1,0,0};
        var rim=new Color32(173,118,240,255);var dark=new Color32(56,32,99,255);var body=new Color32(110,61,179,255);var bright=new Color32(79,221,226,255);var glint=new Color32(220,187,255,255);
        for(int y=1;y<h-1;y++)for(int x=0;x<w;x++)
        {
            int dx=Mathf.Abs(x-9);if(dx>half[y]||half[y]==0)continue;
            bool edge=dx>=half[y]||dx>half[y-1]||dx>half[y+1];
            colors[x+y*w]=edge?rim:(y<7&&dx<5?bright:x>9&&dx>=half[y]-2?dark:(x<=7&&y>=8&&y<=16&&dx<half[y]-1?glint:body));
        }
        texture.SetPixels32(colors);texture.Apply(false,true);
        inkDrop=Sprite.Create(texture,new Rect(0,0,w,h),new Vector2(.5f,.5f),24f);inkDrop.name="Original Blot Moth ink drop";return inkDrop;
    }
}

