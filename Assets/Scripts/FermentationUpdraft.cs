using UnityEngine;

public static class YeastChimneyProgress
{
    public const string VentItem="YeastChimneysEastVent", PassageItem="YeastChimneysReturn";
}

/// <summary>A visible column of warm fermentation air. It changes only
/// airborne vertical velocity, not position, jumps, dash or other abilities.
/// Open shafts must have actual unobstructed geometry and reachable side exits.</summary>
[DefaultExecutionOrder(80)]
public sealed class FermentationUpdraft : MonoBehaviour
{
    public float width=6.4f,bottom=1.3f,top=29f,riseSpeed=11f,acceleration=85f;
    public string requiredItem="";
    public bool Active=>string.IsNullOrEmpty(requiredItem)||PlayerData.HasInventoryItem(requiredItem);
    public int AppliedFrames{get;private set;}
    public bool Contains(Vector2 p)=>Mathf.Abs(p.x-transform.position.x)<width*.5f&&p.y>bottom&&p.y<top;
    JonCharacterController hero;
    SpriteRenderer[] motes;
    static Sprite pixel;
    void Awake()
    {
        if(pixel==null)pixel=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f),Texture2D.whiteTexture.width);
        int count=Mathf.Clamp(Mathf.CeilToInt((top-bottom)*1.2f),15,60);motes=new SpriteRenderer[count];
        for(int i=0;i<count;i++)
        {
            var mote=new GameObject("Visible warm spore");mote.transform.SetParent(transform,false);mote.transform.localScale=new Vector3(.16f+(i%3)*.055f,.28f+(i%4)*.06f,1);
            var sr=mote.AddComponent<SpriteRenderer>();sr.sprite=pixel;sr.sortingLayerName="Foreground";sr.sortingOrder=-8;motes[i]=sr;
        }
    }
    void FixedUpdate()
    {
        if(!Active||Time.timeScale<=0||PlayerData.HP<=0)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null||hero.isSwimming||hero.isGrounded||hero.IsDashing||hero.isGettingHit)return;
        var rb=hero.GetComponent<Rigidbody2D>();if(rb==null||rb.gravityScale<=0||!Contains(rb.position))return;
        Vector2 v=rb.linearVelocity;v.y=Mathf.MoveTowards(v.y,Mathf.Max(v.y,riseSpeed),acceleration*Time.fixedDeltaTime);rb.linearVelocity=v;AppliedFrames++;
    }
    void Update()
    {
        if(motes==null)return;float length=Mathf.Max(1,top-bottom),time=Time.time*(Active?riseSpeed*.75f:0);
        for(int i=0;i<motes.Length;i++)
        {
            var sr=motes[i];sr.enabled=Active;if(!Active)continue;
            float phase=Mathf.Repeat(i*length/motes.Length+time,length),x=transform.position.x+Mathf.Sin(i*2.399f+time*.12f)*(width*.43f);
            sr.transform.position=new Vector3(x,bottom+phase,0);float fade=Mathf.Clamp01(Mathf.Min(phase,length-phase)/2f);sr.color=new Color(.90f,.82f,.43f,.36f*fade);
        }
    }
    void OnDrawGizmosSelected(){Gizmos.color=new Color(.9f,.83f,.37f,.5f);Gizmos.DrawWireCube(new Vector3(transform.position.x,(bottom+top)*.5f,0),new Vector3(width,top-bottom,.1f));}
}
