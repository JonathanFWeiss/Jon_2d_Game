using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using UnityEngine.U2D.Animation;

/// <summary>Render-only, species-specific skeletal motion over the original
/// wildlife painting. A shared skinned sprite per species retains its original
/// UVs, silhouette, material and portrait; each instance has independent bones.
/// No physics, combat clocks, or encounter/loot state is written here.</summary>
public sealed class WildlifeMotionRig : MonoBehaviour
{
    private static Sprite beetleSkin, houndSkin;
    private static readonly string[] Names = {"Body", "Hind near", "Hind far", "Fore near", "Fore far", "Tail or rear armor", "Head"};
    // Coordinates measured in the original sprite's crop, bottom-left origin.
    private static readonly Vector2[] BeetleJoints = {
        new(.5f,.5f), new(.17f,.245f), new(.33f,.20f), new(.54f,.30f),
        new(.85f,.21f), new(.22f,.57f), new(.79f,.36f)
    };
    private static readonly Vector2[] HoundJoints = {
        new(.5f,.5f), new(.29f,.47f), new(.37f,.43f), new(.61f,.47f),
        new(.73f,.42f), new(.23f,.52f), new(.77f,.49f)
    };
    private Transform[] bones;
    private Vector3[] rest;
    private SpriteSkin skin;
    private EnemyBase owner;
    private Collider2D contact;
    private int groundMask;
    private float gait, blend, breath, hit, land, crouch, air;
    private int lastHp;
    private bool hound, wasAirborne;
    private Vector2 size;

    public bool Active => skin != null && skin.enabled;
    private static float Smooth(float lo,float hi,float x) => Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(lo,hi,x));
    private static Vector3 Local(Vector2 normalized, Vector2 dimensions) =>
        new Vector3((normalized.x-.5f)*dimensions.x,(normalized.y-.5f)*dimensions.y,0);

    private static Sprite MakeSkin(Sprite source,bool dog)
    {
        var result=Sprite.Create(source.texture,source.rect,new Vector2(.5f,.5f),source.pixelsPerUnit,0,SpriteMeshType.FullRect);
        result.name=dog?"Crumb Hound rigged":"Crustback rigged";
        const int cols=28,rows=20;
        int count=(cols+1)*(rows+1);
        var vertices=new Vector2[count];
        var indices=new ushort[cols*rows*6];
        int t=0;
        for(int y=0;y<=rows;y++)for(int x=0;x<=cols;x++)
        {
            int i=y*(cols+1)+x;
            vertices[i]=new Vector2(source.rect.width*x/cols,source.rect.height*y/rows);
            if(x<cols&&y<rows)
            {
                int next=i+cols+1;
                indices[t++]=(ushort)i;indices[t++]=(ushort)(i+1);indices[t++]=(ushort)(next+1);
                indices[t++]=(ushort)(next+1);indices[t++]=(ushort)next;indices[t++]=(ushort)i;
            }
        }
        var positions=new NativeArray<Vector3>(count,Allocator.Temp);
        var uv=new NativeArray<Vector2>(count,Allocator.Temp);
        var triangles=new NativeArray<ushort>(indices,Allocator.Temp);
        try
        {
            for(int i=0;i<count;i++)
            {
                positions[i]=(vertices[i]-source.pivot)/source.pixelsPerUnit;
                uv[i]=new Vector2((source.rect.x+vertices[i].x)/source.texture.width,(source.rect.y+vertices[i].y)/source.texture.height);
            }
            result.SetVertexCount(count);
            result.SetVertexAttribute(VertexAttribute.Position,positions);
            result.SetVertexAttribute(VertexAttribute.TexCoord0,uv);
            result.SetIndices(triangles);
        } finally {positions.Dispose();uv.Dispose();triangles.Dispose();}
        var joints=dog?HoundJoints:BeetleJoints;
        Vector2 dim=source.rect.size/source.pixelsPerUnit;
        var bind=new NativeArray<Matrix4x4>(joints.Length,Allocator.Temp);
        var weights=new NativeArray<BoneWeight>(count,Allocator.Temp);
        try
        {
            var spriteBones=new SpriteBone[joints.Length];
            for(int i=0;i<joints.Length;i++)
            {
                Vector3 pivot=i==0?Vector3.zero:Local(joints[i],dim);
                spriteBones[i]=new SpriteBone{name=Names[i],parentId=i==0?-1:0,position=pivot,rotation=Quaternion.identity,length=0.2f};
                bind[i]=Matrix4x4.Translate(-pivot);
            }
            var points=result.vertices;
            for(int i=0;i<points.Length;i++)
            {
                float x=points[i].x/dim.x+.5f,y=points[i].y/dim.y+.5f;
                // Smooth weights limited to the limbs below their attachment.
                // The broad upper body stays rigid rather than wobbling like jelly.
                float limb=1f-Smooth(dog?.23f:.14f,dog?.48f:.31f,y);
                int nearest=1,second=2;
                float least=10,other=10;
                float[] feet=dog?DogFeet:BeetleFeet;
                for(int f=0;f<4;f++)
                {
                    float d=Mathf.Abs(x-feet[f]);
                    if(d<least){other=least;second=nearest;least=d;nearest=f+1;}
                    else if(d<other){other=d;second=f+1;}
                }
                float share=other/(least+other);
                float tail=dog?(1f-Smooth(.16f,.30f,x))*Smooth(.30f,.46f,y):0f;
                float head=Smooth(dog?.70f:.63f,dog?.86f:.86f,x)*Smooth(.23f,.42f,y)*(1f-Smooth(.67f,.85f,y));
                if(tail>limb&&tail>head)
                    weights[i]=new BoneWeight{boneIndex0=5,weight0=tail,boneIndex1=0,weight1=1-tail};
                else if(head>limb)
                    weights[i]=new BoneWeight{boneIndex0=6,weight0=head,boneIndex1=0,weight1=1-head};
                else
                    weights[i]=new BoneWeight{boneIndex0=0,weight0=1-limb,boneIndex1=nearest,weight1=limb*share,boneIndex2=second,weight2=limb*(1-share)};
            }
            result.SetBones(spriteBones);
            result.SetBindPoses(bind);
            result.SetVertexAttribute(VertexAttribute.BlendWeight,weights);
        }
        finally { bind.Dispose(); weights.Dispose(); }
        return result;
    }

    private static readonly float[] DogFeet={.14f,.34f,.63f,.88f};
    private static readonly float[] BeetleFeet={.16f,.33f,.54f,.85f};

    public static WildlifeMotionRig Install(SpriteRenderer renderer,EnemyBase enemy,bool dog)
    {
        var original=renderer.sprite;
        if(original==null)return null;
        var rig=renderer.gameObject.AddComponent<WildlifeMotionRig>();
        rig.hound=dog;rig.owner=enemy;rig.lastHp=enemy.hp;rig.contact=enemy.GetComponent<Collider2D>();rig.groundMask=LayerMask.GetMask("Ground");
        rig.size=original.rect.size/original.pixelsPerUnit;
        var skinSprite=dog?houndSkin:beetleSkin;
        if(skinSprite==null)
        {
            skinSprite=MakeSkin(original,dog);
            if(dog)houndSkin=skinSprite;else beetleSkin=skinSprite;
        }
        var joints=dog?HoundJoints:BeetleJoints;
        rig.bones=new Transform[joints.Length];rig.rest=new Vector3[joints.Length];
        for(int i=0;i<joints.Length;i++)
        {
            var b=new GameObject(Names[i]).transform;
            b.SetParent(i==0?renderer.transform:rig.bones[0],false);
            b.localPosition=i==0?Vector3.zero:Local(joints[i],rig.size);
            rig.bones[i]=b;rig.rest[i]=b.localPosition;
        }
        renderer.sprite=skinSprite;
        var s=renderer.gameObject.AddComponent<SpriteSkin>();
        s.autoRebind=false;s.SetRootBone(rig.bones[0]);
        var state=s.SetBoneTransforms(rig.bones);
        if(state!=SpriteSkinState.Ready)
        {
            Debug.LogWarning("Wildlife rig fell back to original sprite: "+state,enemy);
            s.enabled=false;renderer.sprite=original;return rig;
        }
        rig.skin=s;return rig;
    }

    public void Pose(float dt,float speed,float vertical,bool anticipating)
    {
        if(!Active||dt<=0)return;
        bool airborne=contact!=null?!contact.IsTouchingLayers(groundMask):Mathf.Abs(vertical)>.55f;
        if(wasAirborne&&!airborne&&vertical<=.1f)land=1;
        wasAirborne=airborne;
        if(owner.hp<lastHp)hit=1;
        lastHp=owner.hp;
        hit=Mathf.MoveTowards(hit,0,dt*5.2f);
        land=Mathf.MoveTowards(land,0,dt*6.5f);
        blend=Mathf.MoveTowards(blend,Mathf.Clamp01(speed/Mathf.Max(.8f,owner.moveSpeed)),dt*5f);
        crouch=Mathf.MoveTowards(crouch,anticipating?1:0,dt*12);
        air=Mathf.MoveTowards(air,airborne?1:0,dt*11);
        gait+=dt*(hound?3.6f:2.1f)*Mathf.PI*2*Mathf.Lerp(.3f,1f,blend);
        breath+=dt*2.2f;
        float stance=blend*(1-crouch)*(1-air);
        // Diagonal pairs oppose one another; brief lifted swing, planted return.
        for(int i=1;i<=4;i++)
        {
            float phase=gait+((i==1||i==4)?0:Mathf.PI);
            float stride=Mathf.Sin(phase);
            float lift=Mathf.Max(0,Mathf.Cos(phase));
            float sign=i<=2?-1:1;
            float swing=(hound?24f:17f)*stride*stance;
            float flight=hound?sign*(vertical>0?18f:-8f)*air:0;
            bones[i].localRotation=Quaternion.Euler(0,0,swing+flight+sign*crouch*14f);
            bones[i].localPosition=rest[i]+new Vector3(size.x*(stride*(hound?.026f:.023f)*stance+sign*crouch*.018f),
                size.y*(lift*(hound?.055f:.036f)*stance+crouch*.015f+air*(hound?.045f:.008f)),0);
        }
        float bob=Mathf.Abs(Mathf.Sin(gait))*.014f*stance + Mathf.Sin(breath)*.008f*(1-blend);
        bones[0].localPosition=Vector3.up*(size.y*(bob-crouch*.042f-land*.035f));
        bones[0].localRotation=Quaternion.Euler(0,0,(hound?3f:1.8f)*Mathf.Sin(gait*.5f)*stance-hit*4f);
        bones[5].localRotation=Quaternion.Euler(0,0,hound?(Mathf.Sin(gait-.8f)*11f*blend+Mathf.Sin(breath)*3f+air*9f-crouch*9f):0);
        bones[6].localRotation=Quaternion.Euler(0,0,Mathf.Sin(breath)*1.5f-crouch*7f+air*3f+hit*6f);
        bones[6].localPosition=rest[6]+Vector3.left*(size.x*.025f*hit);
    }
}





