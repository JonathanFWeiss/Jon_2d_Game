using UnityEngine;

public static class CultureNurseryProgress
{
    public const string PassageItem="YeastNurseryRootPassage";
    public static readonly string[] MarkedBuds={"nursery-one","nursery-two","nursery-three"};
    public static string Flag(string id)=>"nursery-bud:"+id;
    public static int MarkedCount{get{int n=0;foreach(string id in MarkedBuds)if(PlayerData.HasTriggeredDiscoverableVisibility(Flag(id)))n++;return n;}}
}

/// <summary>Noncombat pogo surface. Only a genuine downward hit from above
/// charges the persistent marked-bud flag. Ordinary swords grant no damage,
/// energy, coins or Bestiary record. A depleted bud's collider is disabled.</summary>
[RequireComponent(typeof(Rigidbody2D),typeof(BoxCollider2D))]
public sealed class CultureSpringBud:MonoBehaviour
{
    public string stableId="";
    public bool marked,timed;
    public float rechargeSeconds=.72f,chargedSeconds=3.0f,closedSeconds=1.1f,phaseOffset;
    public int ActualHits{get;private set;}
    public bool MarkedHit=>marked&&PlayerData.HasTriggeredDiscoverableVisibility(CultureNurseryProgress.Flag(stableId));
    public float UntilTimedClose=>timed?Mathf.Max(0,chargedSeconds-Mathf.Repeat(Time.time+phaseOffset,chargedSeconds+closedSeconds)):999f;
    public bool Charged=>Time.time>=rechargeAt&&(!timed||UntilTimedClose>0);
    float rechargeAt;BoxCollider2D attackCollider;SpriteRenderer art;Vector3 normalScale;Color original;
    void Awake(){attackCollider=GetComponent<BoxCollider2D>();attackCollider.isTrigger=true;var rb=GetComponent<Rigidbody2D>();rb.bodyType=RigidbodyType2D.Kinematic;rb.gravityScale=0f;art=GetComponentInChildren<SpriteRenderer>();if(art!=null){normalScale=art.transform.localScale;original=art.color;}Present();}
    public bool TryPogo(Vector2 heroPosition)
    {
        if(!Charged||Time.timeScale<=0||PlayerData.HP<=0||heroPosition.y<transform.position.y+.4f)return false;
        rechargeAt=Time.time+rechargeSeconds;ActualHits++;
        if(marked&&!string.IsNullOrWhiteSpace(stableId))PlayerData.MarkDiscoverableVisibilityTriggered(CultureNurseryProgress.Flag(stableId));
        Present();return true;
    }
    void Update()=>Present();
    void Present()
    {
        bool active=Charged;if(attackCollider!=null)attackCollider.enabled=active;
        if(art==null)return;
        float compression=active?1f:.58f;art.transform.localScale=new Vector3(normalScale.x*(active?1f:1.10f),normalScale.y*compression,normalScale.z);
        var tint=active?(MarkedHit?new Color(.78f,1f,.78f):original):new Color(.40f,.43f,.47f,.78f);
        art.color=tint;
    }
}
