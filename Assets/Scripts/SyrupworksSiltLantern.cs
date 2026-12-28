using UnityEngine;

/// <summary>Settling-tank wildlife. A bright ring marks its maximum range, then an actual
/// expanding pressure ripple travels out; swim clear, shelter behind stone, or attack.</summary>
public sealed class SyrupworksSiltLantern:EnemyBase
{
    public enum LanternPhase{Drift,Glow,Ripple,Recover}
    public LanternPhase Phase{get;private set;}
    public float alertRange=4.8f,warningSeconds=1.2f,rippleSeconds=.9f,recoverySeconds=1.8f,maxRadius=4.5f;
    public float RippleRadius{get;private set;}
    private float timer;private Vector2 home,origin;private SpriteRenderer art;private Color normalColor;private Vector3 normalScale;
    private JonCharacterController hero;private LineRenderer ring;private Material ringMaterial;private RegionalAttackArt rippleArt;private bool hit;private int groundMask;
    protected override void Awake()
    {
        base.Awake();RegionalAttackArt.Warm(RegionalAttackArt.Kind.Ripple);rb2d.bodyType=RigidbodyType2D.Kinematic;rb2d.gravityScale=0;home=rb2d.position;groundMask=LayerMask.GetMask("Ground");contactDamage=0;
        art=GetComponentInChildren<SpriteRenderer>();if(art!=null){normalColor=art.color;normalScale=art.transform.localScale;}
        FloatingCreatureMotion.Install(this,art);
    }
    protected override void OnDisable(){ClearRing();base.OnDisable();}
    protected override void FixedUpdate(){if(!isDead){float y=Phase==LanternPhase.Recover?-.25f:Phase==LanternPhase.Drift?Mathf.Sin(Time.time*3f)*.12f:0;rb2d.MovePosition(home+Vector2.up*y);}}
    protected override void TryDamagePlayer(GameObject hitObject){}
    protected override void Update()
    {
        base.Update();if(isDead||PlayerData.HP<=0||Time.timeScale<=0)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null)return;
        float d=Vector2.Distance(home,hero.transform.position);
        switch(Phase)
        {
            case LanternPhase.Drift:
                Appearance(1,normalColor);if(d<alertRange&&hero.isSwimming){origin=home;hit=false;EnsureRing();Draw(maxRadius,new Color(1,.77f,.32f,.6f),.13f);Phase=LanternPhase.Glow;timer=Time.time+warningSeconds;}break;
            case LanternPhase.Glow:
                float p=1-Mathf.Clamp01((timer-Time.time)/warningSeconds);Appearance(1+.12f*p,Color.Lerp(normalColor,new Color(1f,.87f,.42f),p));
                if(Time.time>=timer){Phase=LanternPhase.Ripple;timer=Time.time+rippleSeconds;RippleRadius=.3f;}break;
            case LanternPhase.Ripple:
                float previous=RippleRadius;RippleRadius=Mathf.Lerp(.3f,maxRadius,1-Mathf.Clamp01((timer-Time.time)/rippleSeconds));Draw(RippleRadius,new Color(.97f,.60f,.14f,.95f),.24f);
                Vector2 heroPos=hero.transform.position;float distance=Vector2.Distance(origin,heroPos);
                if(!hit&&hero.isSwimming&&distance>=previous-.6f&&distance<=RippleRadius+.6f&&!Physics2D.Linecast(origin,heroPos,groundMask).collider)
                {int before=PlayerData.HP;PlayerData.RemoveHP(1);if(PlayerData.LastCombatHitShielded)hit=true;else if(PlayerData.HP<before){hit=true;hero.GetComponent<Rigidbody2D>()?.AddForce((heroPos-origin).normalized*2.8f,ForceMode2D.Impulse);}}
                if(Time.time>=timer){ClearRing();RippleRadius=0;Phase=LanternPhase.Recover;timer=Time.time+recoverySeconds;}break;
            case LanternPhase.Recover: Appearance(.87f,new Color(.68f,.85f,.83f));if(Time.time>=timer)Phase=LanternPhase.Drift;break;
        }
    }
    private void Appearance(float scale,Color c){if(art!=null){art.transform.localScale=normalScale*scale;art.color=c;}}
    private void EnsureRing()
    {
        if(ring!=null)return;var go=new GameObject("Silt lantern pressure ring");go.transform.SetParent(transform,true);
        ring=go.AddComponent<LineRenderer>();ring.useWorldSpace=true;ring.loop=true;ring.positionCount=48;ring.sortingLayerName="Foreground";ring.sortingOrder=5;
        var shader=Shader.Find("Sprites/Default");if(shader!=null){ringMaterial=new Material(shader);ring.material=ringMaterial;}
    }
    private void Draw(float radius,Color c,float width)
    {
        EnsureRing();ring.startWidth=ring.endWidth=width;ring.startColor=ring.endColor=c;
        if(Phase==LanternPhase.Ripple){if(rippleArt==null)rippleArt=RegionalAttackArt.Attach(ring.transform,RegionalAttackArt.Kind.Ripple,Vector3.one,Vector3.zero,6,18);rippleArt.transform.position=origin;rippleArt.transform.localScale=Vector3.one*(radius*2.18f);}
        for(int i=0;i<ring.positionCount;i++){float r=i*2*Mathf.PI/ring.positionCount;ring.SetPosition(i,new Vector3(origin.x+radius*Mathf.Cos(r),origin.y+radius*Mathf.Sin(r),0));}
    }
    private void ClearRing(){if(ring!=null){ring.gameObject.SetActive(false);Destroy(ring.gameObject);ring=null;}rippleArt=null;if(ringMaterial!=null){Destroy(ringMaterial);ringMaterial=null;}}
}

