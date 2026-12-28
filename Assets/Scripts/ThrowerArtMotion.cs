using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using UnityEngine.U2D.Animation;

/// <summary>Articulates the existing two original Thrower Animator poses.
/// The Animator remains the authoritative source of the sprite assets; the
/// actual held ball and actual projectile release remain authoritative for
/// the visible preparation, release and recovery. No root transforms change.</summary>
public sealed class ThrowerArtMotion : MonoBehaviour
{
    private sealed class Rig
    {
        public SpriteRenderer renderer;
        public SpriteSkin skin;
        public Transform[] bones;
        public Vector3[] rest;
        public Vector2 dim;
        public Vector3 frontHand,backHand,torso;
        public bool release;
    }
    private static readonly Dictionary<Sprite,Sprite> Skins=new();
    private static readonly string[] Names={"Body","Near glove","Far glove","Cape","Head"};
    private static readonly Vector2[] IdleJoints={new(.5f,.5f),new(.345f,.335f),new(.69f,.385f),new(.725f,.52f),new(.53f,.60f)};
    private static readonly Vector2[] OutJoints={new(.5f,.5f),new(.255f,.50f),new(.66f,.39f),new(.73f,.51f),new(.50f,.60f)};
    private SpriteRenderer source;
    private Thrower owner;
    private Rig idle,release,active;
    private float age,hit;
    private int previousHp;
    private static float Ramp(float a,float b,float x)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,x));
    private static Vector3 Local(Sprite sprite,Vector2 n)=>(Vector3)((Vector2.Scale(sprite.rect.size,n)-sprite.pivot)/sprite.pixelsPerUnit);
    private static bool ReleaseSprite(Sprite s)=>s!=null&&s.name.IndexOf("arms down",System.StringComparison.OrdinalIgnoreCase)<0&&s.name.IndexOf("Thrower",System.StringComparison.OrdinalIgnoreCase)>=0;

    private static Sprite Build(Sprite src,bool fired)
    {
        var skin=Sprite.Create(src.texture,src.rect,src.pivot/src.rect.size,src.pixelsPerUnit,0,SpriteMeshType.FullRect);
        skin.name=src.name+" articulated";
        const int C=30,R=22;int count=(C+1)*(R+1);
        var vertices=new NativeArray<Vector3>(count,Allocator.Temp);
        var uv=new NativeArray<Vector2>(count,Allocator.Temp);
        var tris=new NativeArray<ushort>(C*R*6,Allocator.Temp);
        var weights=new NativeArray<BoneWeight>(count,Allocator.Temp);
        var binds=new NativeArray<Matrix4x4>(Names.Length,Allocator.Temp);
        try
        {
            var joints=fired?OutJoints:IdleJoints;
            var metadata=new SpriteBone[Names.Length];
            for(int i=0;i<Names.Length;i++)
            {
                Vector3 p=i==0?Vector3.zero:Local(src,joints[i]);metadata[i]=new SpriteBone{name=Names[i],parentId=i==0?-1:0,position=p,rotation=Quaternion.identity,length=.3f};binds[i]=Matrix4x4.Translate(-p);
            }
            int t=0;
            for(int y=0;y<=R;y++)for(int x=0;x<=C;x++)
            {
                float u=x/(float)C,v=y/(float)R;int i=y*(C+1)+x;
                vertices[i]=Local(src,new Vector2(u,v));
                uv[i]=new((src.rect.x+u*src.rect.width)/src.texture.width,(src.rect.y+v*src.rect.height)/src.texture.height);
                if(x<C&&y<R){int n=i+C+1;tris[t++]=(ushort)i;tris[t++]=(ushort)(i+1);tris[t++]=(ushort)(n+1);tris[t++]=(ushort)(n+1);tris[t++]=(ushort)n;tris[t++]=(ushort)i;}
                // Keep the pancake face and boots stiff; deform only gloves,
                // the neighboring sleeve, and the free portion of the cape.
                float near=fired?(1-Ramp(.18f,.30f,u))*Ramp(.34f,.43f,v)*(1-Ramp(.54f,.66f,v)):
                    (1-Ramp(.37f,.45f,u))*Ramp(.13f,.19f,v)*(1-Ramp(.28f,.38f,v));
                float far=Ramp(.61f,.68f,u)*(1-Ramp(.74f,.80f,u))*Ramp(.13f,.20f,v)*(1-Ramp(.33f,.44f,v));
                float cape=Ramp(.70f,.85f,u)*Ramp(.17f,.26f,v)*(1-Ramp(.58f,.72f,v));
                float head=Ramp(.32f,.43f,u)*(1-Ramp(.60f,.70f,u))*Ramp(.57f,.72f,v)*.25f;
                float w=near;int b=1;if(far>w){w=far;b=2;}if(cape>w){w=cape;b=3;}if(head>w){w=head;b=4;}
                weights[i]=new BoneWeight{boneIndex0=b,weight0=w,boneIndex1=0,weight1=1-w};
            }
            skin.SetVertexCount(count);skin.SetVertexAttribute(VertexAttribute.Position,vertices);skin.SetVertexAttribute(VertexAttribute.TexCoord0,uv);skin.SetIndices(tris);
            skin.SetBones(metadata);skin.SetBindPoses(binds);skin.SetVertexAttribute(VertexAttribute.BlendWeight,weights);
        }
        finally{vertices.Dispose();uv.Dispose();tris.Dispose();weights.Dispose();binds.Dispose();}
        return skin;
    }
    private Rig Make(Sprite src,bool fired)
    {
        if(src==null)return null;
        if(!Skins.TryGetValue(src,out var mesh)||mesh==null){mesh=Build(src,fired);Skins[src]=mesh;}
        var obj=new GameObject(fired?"Articulated throw release":"Articulated throw ready");obj.transform.SetParent(source.transform,false);
        var renderer=obj.AddComponent<SpriteRenderer>();renderer.enabled=false;renderer.sprite=mesh;renderer.sharedMaterial=source.sharedMaterial;renderer.sortingLayerID=source.sortingLayerID;renderer.sortingOrder=source.sortingOrder;renderer.color=source.color;
        var r=new Rig{renderer=renderer,release=fired,dim=src.rect.size/src.pixelsPerUnit,bones=new Transform[Names.Length],rest=new Vector3[Names.Length],
            torso=Local(src,fired?new Vector2(.485f,.52f):new Vector2(.526f,.52f)),
            frontHand=Local(src,fired?new Vector2(.10f,.51f):new Vector2(.335f,.195f)),
            backHand=Local(src,fired?new Vector2(.67f,.26f):new Vector2(.70f,.20f))};
        var joints=fired?OutJoints:IdleJoints;
        for(int i=0;i<Names.Length;i++)
        {
            var b=new GameObject(Names[i]).transform;b.SetParent(i==0?obj.transform:r.bones[0],false);
            b.localPosition=i==0?Vector3.zero:Local(src,joints[i]);r.bones[i]=b;r.rest[i]=b.localPosition;
        }
        var skin=obj.AddComponent<SpriteSkin>();skin.autoRebind=false;skin.SetRootBone(r.bones[0]);
        if(skin.SetBoneTransforms(r.bones)!=SpriteSkinState.Ready){Destroy(obj);return null;}
        r.skin=skin;renderer.enabled=false;return r;
    }
    public static void Install(Thrower enemy)
    {
        var original=enemy.GetComponent<SpriteRenderer>();
        if(original==null||original.sprite==null||ReleaseSprite(original.sprite))return;
        var art=enemy.gameObject.AddComponent<ThrowerArtMotion>();art.owner=enemy;art.source=original;art.previousHp=enemy.hp;
        art.idle=art.Make(original.sprite,false);if(art.idle==null){art.enabled=false;return;}
        original.enabled=false;art.idle.renderer.enabled=true;
    }
    private void LateUpdate()
    {
        if(!source||!owner||idle==null||Time.timeScale<=0)return;
        // The legacy Animator still binds the root renderer's sprite even
        // while its rendered image is represented by the visual-only child.
        if(release==null&&ReleaseSprite(source.sprite))
        {
            try { release=Make(source.sprite,true); }
            catch(System.Exception err){Debug.LogWarning("Thrower release art fallback: "+err.Message,owner);idle.renderer.enabled=false;source.enabled=true;enabled=false;return;}
        }
        float wind=owner.VisualWindupProgress,releaseAge=owner.VisualReleaseAge;
        bool fired=release!=null&&releaseAge>=0&&releaseAge<.24f;
        var rig=fired?release:idle;
        if(active!=rig)
        {
            idle.renderer.enabled=rig==idle;if(release!=null)release.renderer.enabled=rig==release;active=rig;
        }
        source.enabled=false;
        var render=rig.renderer;render.sharedMaterial=source.sharedMaterial;render.color=source.color;
        // Mirror the render child, never the root, and align torso on pose swap.
        float flip=source.flipX?-1:1,fy=source.flipY?-1:1;
        render.transform.localScale=new Vector3(flip,fy,1);
        Vector3 delta=idle.torso-rig.torso;render.transform.localPosition=new Vector3(delta.x*flip,delta.y*fy,0);
        age+=Time.deltaTime;
        if(owner.hp<previousHp)hit=1;previousHp=owner.hp;hit=Mathf.MoveTowards(hit,0,Time.deltaTime*6);
        float prep=wind<0?0:Ramp(0,1,wind);
        float recoil=releaseAge<.42f?Mathf.Exp(-releaseAge*8):0;
        float breeze=Mathf.Sin(age*5.2f);
        rig.bones[0].localPosition=new Vector3(rig.dim.x*.018f*(prep-recoil),rig.dim.y*(.005f*Mathf.Sin(age*2.5f)-.027f*prep+.018f*recoil),0);
        rig.bones[0].localRotation=Quaternion.Euler(0,0,(prep*3-recoil*5+hit*3)*flip);
        for(int j=1;j<=2;j++){rig.bones[j].localPosition=rig.rest[j];rig.bones[j].localRotation=Quaternion.identity;rig.bones[j].localScale=Vector3.one;}
        if(wind>=0&&!fired)
        {
            Vector3 held=render.transform.InverseTransformPoint(owner.transform.TransformPoint(owner.VisualHeldBallLocal));
            int hand=held.x<rig.rest[0].x?1:2;
            var natural=(Vector2)((hand==1?rig.frontHand:rig.backHand)-rig.rest[hand]);
            var desired=(Vector2)(held-rig.rest[hand]);
            float angle=Mathf.Clamp(Vector2.SignedAngle(natural,desired),-140,140);
            rig.bones[hand].localRotation=Quaternion.Euler(0,0,Mathf.Lerp(0,angle,prep));
            rig.bones[hand].localScale=new Vector3(1,1+.24f*prep,1);
            rig.bones[hand].localPosition=rig.rest[hand]+(Vector3)(desired.normalized*rig.dim.y*.065f*prep);
        }
        else if(fired)rig.bones[1].localRotation=Quaternion.Euler(0,0,7f*recoil);
        rig.bones[3].localRotation=Quaternion.Euler(0,0,4f*breeze-9f*prep+15f*recoil);
        rig.bones[4].localRotation=Quaternion.Euler(0,0,2f*prep-4f*hit);
    }
    private void OnDisable(){if(source!=null)source.enabled=true;}
}

