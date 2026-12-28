using UnityEngine;

/// <summary>Original Breakfast War visual identities for the two legacy wildlife
/// classes. The existing rigidbody, colliders, AI, health and persistent species
/// identifiers remain authoritative; only the render hierarchy is replaced.</summary>
public sealed class ThematicWildlifeArt : MonoBehaviour
{
    private static Sprite crustback,crumbHound;
    private SpriteRenderer art;
    private Rigidbody2D body;
    private WildlifeMotionRig motion;
    private Vector3 baseScale,basePosition;
    private float phase;
    private bool isHound,anticipating;
    public bool HopAnticipation { set => anticipating=value; }
    public static Sprite Portrait(string id)
    {
        if(id!=BestiaryCatalog.BeetleId&&id!=BestiaryCatalog.CrowId)return null;
        if(crustback==null||crumbHound==null)
        {
            var texture=Resources.Load<Texture2D>("ThematicEnemySheet");
            if(texture==null)return null;
            // Rectangles measured on the original transparent 1199x1312 art.
            // Normalize coordinates if the importer scales the whole texture.
            crustback=Cut(texture,new Rect(72,686,1026,612),"Crustback");
            crumbHound=Cut(texture,new Rect(12,18,1108,508),"Crumb Hound");
        }
        return id==BestiaryCatalog.BeetleId?crustback:crumbHound;
    }
    private static Sprite Cut(Texture2D texture,Rect original,string name)
    {
        float sx=texture.width/1199f,sy=texture.height/1312f;
        var r=new Rect(original.x*sx,original.y*sy,original.width*sx,original.height*sy);
        var sprite=Sprite.Create(texture,r,new Vector2(.5f,.5f),100f,0,SpriteMeshType.FullRect);
        sprite.name=name;return sprite;
    }
    public static ThematicWildlifeArt Attach(EnemyBase enemy,bool hound)
    {
        var sprite=Portrait(hound?BestiaryCatalog.CrowId:BestiaryCatalog.BeetleId);
        var old=enemy.GetComponent<SpriteRenderer>();
        var collider=enemy.GetComponent<Collider2D>();
        if(sprite==null||old==null||collider==null)return null;
        // Fit the silhouette over the existing body; no physics is resized.
        Vector2 size,offset=collider.offset;
        if(collider is BoxCollider2D box)size=box.size;
        else if(collider is CapsuleCollider2D capsule)size=capsule.size;
        else if(collider is CircleCollider2D circle)size=Vector2.one*circle.radius*2f;
        else size=old.sprite!=null?(Vector2)old.sprite.bounds.size:Vector2.one*1.5f;
        var obj=new GameObject(hound?"Original Crumb Hound art":"Original Crustback art");
        obj.layer=enemy.gameObject.layer;
        obj.transform.SetParent(enemy.transform,false);
        obj.transform.localPosition=new Vector3(offset.x,offset.y,0f);
        var rect=sprite.bounds.size;
        obj.transform.localScale=new Vector3(size.x/rect.x,size.y/rect.y,1);
        var renderer=obj.AddComponent<SpriteRenderer>();
        renderer.sprite=sprite;renderer.sharedMaterial=old.sharedMaterial;
        renderer.sortingLayerID=old.sortingLayerID;renderer.sortingOrder=old.sortingOrder;
        // Legacy foot sprites and sprite-swap animator no longer depict the enemy.
        // Disable only renderers/animators on this instance, never the source assets.
        foreach(var a in enemy.GetComponentsInChildren<Animator>(true))a.enabled=false;
        foreach(var r in enemy.GetComponentsInChildren<SpriteRenderer>(true))if(r!=renderer)r.enabled=false;
        var controller=enemy.gameObject.AddComponent<ThematicWildlifeArt>();
        controller.art=renderer;controller.body=enemy.GetComponent<Rigidbody2D>();
        controller.baseScale=obj.transform.localScale;controller.basePosition=obj.transform.localPosition;
        controller.isHound=hound;
        controller.motion=WildlifeMotionRig.Install(renderer,enemy,hound);
        return controller;
    }
    private void LateUpdate()
    {
        if(art==null||body==null||Time.timeScale<=0)return;
        float speed=Mathf.Abs(body.linearVelocity.x);
        if(motion!=null)motion.Pose(Time.deltaTime,speed,body.linearVelocity.y,anticipating);
        phase+=Time.deltaTime*(isHound?11f:6f)*Mathf.Clamp01(speed/1.5f);
        float pulse=Mathf.Sin(phase)*Mathf.Clamp01(speed/1.5f)*.035f;
        float stretch=isHound?1f+pulse:1f-pulse*.5f;
        float height=isHound?1f-pulse:1f+pulse;
        if(isHound&&anticipating){height=.82f;stretch=1.09f;}
        else if(isHound&&body.linearVelocity.y>.65f){height=1.08f;stretch=.94f;}
        // A small bottom-anchored animation reads as motion without moving a
        // hitbox or floating above the original solid ground.
        art.transform.localScale=new Vector3(baseScale.x*stretch,baseScale.y*height,baseScale.z);
        float h=art.sprite.bounds.size.y*baseScale.y;
        art.transform.localPosition=basePosition+Vector3.up*((height-1f)*h*.5f);
    }
}

