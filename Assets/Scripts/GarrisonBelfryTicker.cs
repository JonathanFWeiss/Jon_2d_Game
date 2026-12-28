using UnityEngine;

/// <summary>A stationary living alarm bell. Its moving clapper follows a visibly
/// committed arc, with a harmless set-up and recover period. It never tracks a
/// moving player during a swing or deals damage via the stationary body.</summary>
public sealed class GarrisonBelfryTicker : EnemyBase
{
    public enum TickerPhase{Idle,Warn,Swing,Recover}
    public TickerPhase Phase{get;private set;}
    public int LockedDirection{get;private set;}
    public bool ClapperDamaged{get;private set;}
    public Vector2 LockedOrigin{get;private set;}
    public Vector2 ClapperPosition{get;private set;}
    public float alertRange=5.6f,warningSeconds=1.22f,swingSeconds=.72f,recoverSeconds=2.8f;
    Vector2 home,previous;float stageStart;int ground;JonCharacterController hero;SpriteRenderer art;Color normal;Vector3 idleScale;
    GameObject effects,ball;LineRenderer path,cord;Material material;static Sprite pixel;
    protected override void Awake(){base.Awake();rb2d.bodyType=RigidbodyType2D.Kinematic;rb2d.gravityScale=0;home=rb2d.position;contactDamage=0;ground=LayerMask.GetMask("Ground");art=GetComponentInChildren<SpriteRenderer>();if(art!=null){idleScale=art.transform.localScale;normal=art.color;}RegionalArmorMotion.Install(this,art);CacheHitFlashRenderers();}
    protected override void FixedUpdate(){}
    protected override void TryDamagePlayer(GameObject hit){}
    protected override void OnDisable(){Clear();base.OnDisable();}
    public override void TakeDamage(int amount){if(amount<=0||isDead||Phase==TickerPhase.Swing)return;base.TakeDamage(amount);}
    protected override void Update()
    {
        base.Update();if(isDead||PlayerData.HP<=0||Time.timeScale<=0)return;if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null)return;
        float t=Time.time-stageStart;
        if(Phase==TickerPhase.Idle)
        {
            if(art!=null){art.color=normal;art.transform.localScale=idleScale;}
            Vector2 target=hero.transform.position;if(Vector2.Distance(home,target)>alertRange||Mathf.Abs(target.y-home.y)>2.4f||Physics2D.Linecast(home,target,ground).collider)return;
            LockedOrigin=home;LockedDirection=target.x<home.x?-1:1;ClapperDamaged=false;Phase=TickerPhase.Warn;stageStart=Time.time;if(art!=null)art.flipX=LockedDirection<0;MakeWarning();
        }
        else if(Phase==TickerPhase.Warn)
        {
            if(art!=null){art.color=Color.Lerp(normal,new Color(1,.77f,.37f),Mathf.Clamp01(t/warningSeconds));art.transform.localScale=new Vector3(idleScale.x*(1+.055f*Mathf.Sin(t*26)),idleScale.y*.96f,idleScale.z);}
            if(t>=warningSeconds){Phase=TickerPhase.Swing;stageStart=Time.time;StartClapper();}
        }
        else if(Phase==TickerPhase.Swing)
        {
            float progress=Mathf.Clamp01(t/swingSeconds);ClapperPosition=Arc(progress);if(ball!=null){ball.transform.position=ClapperPosition;AlignClapper();}cord?.SetPosition(0,LockedOrigin+Vector2.up*.70f);cord?.SetPosition(1,ClapperPosition);
            if(!ClapperDamaged)
            {
                Vector2 p=hero.transform.position,d=ClapperPosition-previous;float along=d.sqrMagnitude>.00001f?Mathf.Clamp01(Vector2.Dot(p-previous,d)/d.sqrMagnitude):0;Vector2 nearest=previous+d*along;
                if(Vector2.Distance(p,nearest)<1.12f&&!Physics2D.Linecast(nearest,p,ground).collider){int before=PlayerData.HP;PlayerData.RemoveHP(1);if(PlayerData.LastCombatHitShielded)ClapperDamaged=true;else if(PlayerData.HP<before){ClapperDamaged=true;hero.GetComponent<Rigidbody2D>()?.AddForce(new Vector2(LockedDirection*2.1f,1.9f),ForceMode2D.Impulse);}}
            }
            previous=ClapperPosition;
            if(progress>=1){Clear();Phase=TickerPhase.Recover;stageStart=Time.time;if(art!=null){art.color=new Color(.68f,.89f,.79f);art.transform.localScale=new Vector3(idleScale.x*1.03f,idleScale.y*.85f,idleScale.z);}}
        }
        else if(Phase==TickerPhase.Recover&&t>=recoverSeconds){Phase=TickerPhase.Idle;stageStart=Time.time;}
    }
    Vector2 Arc(float progress)=>LockedOrigin+new Vector2(LockedDirection*(.65f+3.05f*Mathf.Sin(progress*Mathf.PI*.5f)),1.13f*Mathf.Cos(progress*Mathf.PI)-.05f);
    LineRenderer Line(string name,float width,Color color)
    {var obj=new GameObject(name);obj.transform.SetParent(effects.transform,false);var l=obj.AddComponent<LineRenderer>();l.useWorldSpace=true;l.sortingLayerName="Foreground";l.sortingOrder=6;l.startWidth=l.endWidth=width;l.startColor=l.endColor=color;if(material==null){var shader=Shader.Find("Sprites/Default");if(shader!=null)material=new Material(shader);}if(material!=null)l.material=material;return l;}
    void MakeWarning(){Clear();effects=new GameObject("Ticker committed clapper arc");effects.transform.SetParent(transform,true);path=Line("Visible arc warning",.13f,new Color(1,.70f,.21f,.82f));path.positionCount=17;for(int i=0;i<17;i++)path.SetPosition(i,Arc(i/16f));}
    void StartClapper()
    {
        if(path!=null){path.startColor=path.endColor=new Color(1,.68f,.21f,.23f);}cord=Line("Clapper cord",.10f,new Color(.89f,.64f,.31f));cord.positionCount=2;ClapperPosition=previous=Arc(0);
        if(pixel==null)pixel=ClapperArt();
        ball=new GameObject("Moving clapper");ball.transform.SetParent(effects.transform,true);ball.transform.position=ClapperPosition;ball.transform.localScale=Vector3.one*.90f;AlignClapper();var sr=ball.AddComponent<SpriteRenderer>();sr.sprite=pixel;sr.color=Color.white;sr.sortingLayerName="Foreground";sr.sortingOrder=8;
    }
    void AlignClapper()
    {
        // The bronze cap points along the real cord, without moving the
        // sweep position or altering the existing distance damage check.
        Vector2 towardPivot=LockedOrigin+Vector2.up*.70f-ClapperPosition;
        if(ball!=null&&towardPivot.sqrMagnitude>.001f)ball.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(towardPivot.y,towardPivot.x)*Mathf.Rad2Deg-90);
    }
    // Original miniature copper clapper, confined to the existing visual
    // object. The committed arc, sweep radius and hit timing are unchanged.
    static Sprite ClapperArt()
    {
        const int n=28;var texture=new Texture2D(n,n,TextureFormat.RGBA32,false){name="Original bronze alarm clapper",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        var pixels=new Color32[n*n];
        for(int y=0;y<n;y++)for(int x=0;x<n;x++)
        {
            float dx=x-13.5f,dy=y-12.5f,r=Mathf.Sqrt(dx*dx+dy*dy);
            if(r>12.3f&&!(Mathf.Abs(dx)<4.2f&&y>=22&&y<=26))continue;
            Color32 c;
            if(y>=22&&Mathf.Abs(dx)<4.2f)c=new Color32(145,90,34,255);
            else if(r>11.0f)c=new Color32(96,54,26,255);
            else if(r>9.4f)c=new Color32(241,178,65,255);
            else
            {
                float light=Mathf.Clamp01(.57f+(-dx+dy)*.035f);
                c=Color.Lerp(new Color32(125,66,24,255),new Color32(248,185,72,255),light);
                if(Mathf.Abs(dy+2)<1.3f)c=Color.Lerp(c,new Color32(255,222,139,255),.40f);
                if(dx<-2&&dx>-7&&dy>3&&dy<7)c=new Color32(255,216,125,255);
            }
            pixels[y*n+x]=c;
        }
        texture.SetPixels32(pixels);texture.Apply(false,true);
        var sprite=Sprite.Create(texture,new Rect(0,0,n,n),new Vector2(.5f,.5f),n);sprite.name="Original bronze alarm clapper";return sprite;
    }

    void Clear(){if(effects!=null){effects.SetActive(false);Destroy(effects);}effects=ball=null;path=cord=null;if(material!=null){Destroy(material);material=null;}}
}
