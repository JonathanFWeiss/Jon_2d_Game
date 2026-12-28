using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using UnityEngine.U2D.Animation;

/// <summary>Render-only anatomy for the yeast bellows and the aquatic
/// cistern skater. Their authoritative combat phases remain the sole clocks
/// for lunges and leaps; this component only poses the original paintings.</summary>
public sealed class RegionalCreatureMotion : MonoBehaviour
{
    private static Sprite miteMesh,skaterMesh;
    private static readonly string[] MiteNames={"Body","Rear foot","Middle rear foot","Middle front foot","Front foot","Rear bellows","Center bellows","Near antenna","Far antenna","Head"};
    private static readonly Vector2[] MiteJoints={new(.5f,.5f),new(.15f,.23f),new(.37f,.21f),new(.60f,.23f),new(.78f,.20f),new(.25f,.57f),new(.48f,.57f),new(.71f,.56f),new(.82f,.52f),new(.75f,.32f)};
    private static readonly float[] MiteFeet={.10f,.35f,.60f,.79f};
    private static readonly string[] SkaterNames={"Body","Far rear leg","Near rear leg","Near middle leg","Far middle leg","Near foreleg","Far foreleg","Head"};
    private static readonly Vector2[] SkaterJoints={new(.5f,.5f),new(.22f,.43f),new(.30f,.41f),new(.38f,.35f),new(.51f,.39f),new(.61f,.38f),new(.67f,.43f),new(.62f,.53f)};
    private static readonly float[] SkaterFeet={.015f,.13f,.235f,.59f,.85f,.98f};
    private Transform[] bones;
    private Vector3[] rest;
    private Vector2 dim;
    private SpriteSkin skin;
    private YeastBellowsMite mite;
    private GarrisonCisternSkater skater;
    private int prior=-1,hp,legCount;
    private float age,clock,hit;
    public bool IsActive=>skin!=null&&skin.enabled;
    private static float Ramp(float a,float b,float x)=>Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(a,b,x));
    private static Vector3 Local(Sprite s,Vector2 p)=>(Vector3)((Vector2.Scale(s.rect.size,p)-s.pivot)/s.pixelsPerUnit);

    private static Sprite Build(Sprite src,bool crab)
    {
        var result=Sprite.Create(src.texture,src.rect,src.pivot/src.rect.size,src.pixelsPerUnit,0,SpriteMeshType.FullRect);result.name=src.name+" articulated creature";
        const int C=32,R=22;int count=(C+1)*(R+1);
        var joints=crab?SkaterJoints:MiteJoints;var names=crab?SkaterNames:MiteNames;var feet=crab?SkaterFeet:MiteFeet;
        var vertices=new NativeArray<Vector3>(count,Allocator.Temp);
        var uv=new NativeArray<Vector2>(count,Allocator.Temp);
        var indices=new NativeArray<ushort>(C*R*6,Allocator.Temp);
        var weights=new NativeArray<BoneWeight>(count,Allocator.Temp);
        var bind=new NativeArray<Matrix4x4>(joints.Length,Allocator.Temp);
        try
        {
            var metadata=new SpriteBone[joints.Length];
            for(int b=0;b<joints.Length;b++)
            {
                Vector3 p=b==0?Vector3.zero:Local(src,joints[b]);
                metadata[b]=new SpriteBone{name=names[b],parentId=b==0?-1:0,position=p,rotation=Quaternion.identity,length=.3f};
                bind[b]=Matrix4x4.Translate(-p);
            }
            int t=0;for(int row=0;row<=R;row++)for(int col=0;col<=C;col++)
            {
                float x=col/(float)C,y=row/(float)R;int i=row*(C+1)+col;
                vertices[i]=Local(src,new Vector2(x,y));uv[i]=new((src.rect.x+x*src.rect.width)/src.texture.width,(src.rect.y+y*src.rect.height)/src.texture.height);
                if(col<C&&row<R){int n=i+C+1;indices[t++]=(ushort)i;indices[t++]=(ushort)(i+1);indices[t++]=(ushort)(n+1);indices[t++]=(ushort)(n+1);indices[t++]=(ushort)n;indices[t++]=(ushort)i;}
                float leg=1-Ramp(crab?.22f:.10f,crab?.42f:.27f,y);
                int first=1,second=2;float d1=10,d2=10;
                for(int f=0;f<feet.Length;f++)
                {
                    float d=Mathf.Abs(x-feet[f]);if(d<d1){d2=d1;second=first;d1=d;first=f+1;}else if(d<d2){d2=d;second=f+1;}
                }
                int special=0;float w=0;
                if(crab){w=Ramp(.55f,.71f,x)*Ramp(.37f,.49f,y)*(1-Ramp(.65f,.82f,y));special=7;}
                else
                {
                    float rear=(1-Ramp(.33f,.51f,x))*Ramp(.28f,.47f,y);
                    float middle=Ramp(.25f,.43f,x)*(1-Ramp(.55f,.70f,x))*Ramp(.28f,.48f,y);
                    float feelers=Ramp(.66f,.76f,x)*Ramp(.47f,.60f,y);
                    float head=Ramp(.62f,.77f,x)*Ramp(.22f,.35f,y)*(1-Ramp(.48f,.58f,y));
                    w=rear;special=5;if(middle>w){w=middle;special=6;}if(feelers>w){w=feelers;special=x<.82f?7:8;}if(head>w){w=head;special=9;}
                }
                if(w>leg)weights[i]=new BoneWeight{boneIndex0=special,weight0=w,boneIndex1=0,weight1=1-w};
                else
                {
                    float blend=d2/(d1+d2);weights[i]=new BoneWeight{boneIndex0=0,weight0=1-leg,boneIndex1=first,weight1=leg*blend,boneIndex2=second,weight2=leg*(1-blend)};
                }
            }
            result.SetVertexCount(count);result.SetVertexAttribute(VertexAttribute.Position,vertices);result.SetVertexAttribute(VertexAttribute.TexCoord0,uv);result.SetIndices(indices);
            result.SetBones(metadata);result.SetBindPoses(bind);result.SetVertexAttribute(VertexAttribute.BlendWeight,weights);
        }
        finally{vertices.Dispose();uv.Dispose();indices.Dispose();weights.Dispose();bind.Dispose();}
        return result;
    }
    public static void Install(YeastBellowsMite enemy,SpriteRenderer art)=>InstallInternal(enemy,null,art);
    public static void Install(GarrisonCisternSkater enemy,SpriteRenderer art)=>InstallInternal(null,enemy,art);
    private static void InstallInternal(YeastBellowsMite m,GarrisonCisternSkater c,SpriteRenderer art)
    {
        if(art==null||art.sprite==null)return;
        bool crab=c!=null;Sprite original=art.sprite;
        var motion=art.gameObject.AddComponent<RegionalCreatureMotion>();motion.mite=m;motion.skater=c;motion.hp=crab?c.hp:m.hp;motion.dim=original.rect.size/original.pixelsPerUnit;
        var joints=crab?SkaterJoints:MiteJoints;var names=crab?SkaterNames:MiteNames;motion.legCount=crab?6:4;
        var mesh=crab?skaterMesh:miteMesh;if(mesh==null){mesh=Build(original,crab);if(crab)skaterMesh=mesh;else miteMesh=mesh;}
        motion.bones=new Transform[joints.Length];motion.rest=new Vector3[joints.Length];
        for(int i=0;i<joints.Length;i++)
        {
            var b=new GameObject(names[i]).transform;b.SetParent(i==0?art.transform:motion.bones[0],false);b.localPosition=i==0?Vector3.zero:Local(original,joints[i]);
            motion.bones[i]=b;motion.rest[i]=b.localPosition;
        }
        art.sprite=mesh;var skin=art.gameObject.AddComponent<SpriteSkin>();skin.autoRebind=false;skin.SetRootBone(motion.bones[0]);
        if(skin.SetBoneTransforms(motion.bones)!=SpriteSkinState.Ready){skin.enabled=false;art.sprite=original;motion.enabled=false;Debug.LogWarning("Regional creature rig retained original sprite");return;}
        motion.skin=skin;
    }

    private void LateUpdate()
    {
        if(!IsActive||Time.timeScale<=0)return;
        bool crab=skater!=null;int state=crab?(int)skater.Phase:(int)mite.Phase,intHp=crab?skater.hp:mite.hp;
        if(state!=prior){prior=state;clock=0;}clock+=Time.deltaTime;age+=Time.deltaTime;
        if(intHp<hp)hit=1;hp=intHp;hit=Mathf.MoveTowards(hit,0,Time.deltaTime*5.5f);
        if(crab)SkaterPose(state);else MitePose(state);
    }
    private void MitePose(int state)
    {
        float breathe=Mathf.Sin(age*3f),inhale=state==1?Ramp(0,mite.windupSeconds,clock):0,thrust=state==2?1:0,resting=state==3?1-Ramp(0,.75f,clock):0;
        float cycle=age*19f;
        for(int i=1;i<=4;i++)
        {
            float side=i<=2?-1:1,stroke=Mathf.Sin(cycle+(i%2==0?Mathf.PI:0));
            bones[i].localRotation=Quaternion.Euler(0,0,side*inhale*13f+stroke*thrust*23f+side*resting*6f);
            bones[i].localPosition=rest[i]+new Vector3(dim.x*(side*.017f*inhale+stroke*.024f*thrust),dim.y*Mathf.Max(0,stroke)*.032f*thrust,0);
        }
        bones[5].localPosition=rest[5]+Vector3.left*(dim.x*(inhale*.036f-thrust*.025f));
        bones[5].localScale=new Vector3(1+.18f*inhale-.11f*thrust,1+.075f*inhale+.018f*breathe,1);
        bones[6].localPosition=rest[6]+Vector3.left*(dim.x*inhale*.018f);
        bones[6].localScale=new Vector3(1+.13f*inhale-.09f*thrust,1+.09f*inhale,1);
        bones[7].localRotation=Quaternion.Euler(0,0,8f*breathe+21f*inhale-34f*thrust+13f*resting);
        bones[8].localRotation=Quaternion.Euler(0,0,7f*Mathf.Sin(age*3f-.5f)+17f*inhale-28f*thrust+12f*resting);
        bones[9].localRotation=Quaternion.Euler(0,0,-8f*inhale+5f*thrust+5f*hit);
        bones[0].localRotation=Quaternion.Euler(0,0,2f*thrust-hit*4f);
    }
    private void SkaterPose(int state)
    {
        float tuck=state==1?Ramp(0,skater.windup,clock):0;
        float flight=state==2?Mathf.Sin(Mathf.PI*Mathf.Clamp01(clock/skater.leapTime)):0;
        float recoil=state==3?1-Ramp(0,.65f,clock):0;
        float pulse=Mathf.Sin(age*6.5f),idle=state==0?1f:0;
        for(int i=1;i<=6;i++)
        {
            float side=i<=3?1:-1,scull=Mathf.Sin(age*6.5f+i*.85f);
            bones[i].localRotation=Quaternion.Euler(0,0,side*(28f*tuck-17f*flight+14f*recoil)+5.5f*scull*idle);
            bones[i].localPosition=rest[i]+new Vector3(dim.x*side*.022f*tuck,dim.y*(.07f*tuck+.025f*flight+.028f*recoil+Mathf.Max(0,scull)*.013f*idle),0);
        }
        bones[7].localRotation=Quaternion.Euler(0,0,-11f*tuck+7f*flight+hit*7f);
        bones[0].localRotation=Quaternion.Euler(0,0,3f*pulse*idle-5f*tuck+6f*flight-3f*recoil-hit*4f);
    }
}

