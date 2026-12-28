using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using UnityEngine.U2D.Animation;

/// <summary>Two original floating animals with distinct weighted skeletons:
/// the lantern ripples its fins, bulb and tentacles; the mail Warden draws
/// its kite wings and ribbons into the already-locked swoop. Visual only.</summary>
public sealed class FloatingCreatureMotion : MonoBehaviour
{
    private static Sprite lanternMesh,wardenMesh;
    private static readonly string[] LanternNames={"Bell","Left tendril","Central tendril","Right tendril","Rear fin","Upper fin","Glow bulb","Face"};
    private static readonly Vector2[] LanternJoints={new(.5f,.5f),new(.34f,.30f),new(.48f,.28f),new(.67f,.31f),new(.22f,.52f),new(.42f,.77f),new(.53f,.48f),new(.75f,.43f)};
    private static readonly string[] WardenNames={"Body","Near kite wing","Far kite wing","Upper ribbon","Lower ribbon","Goggle hood","Lower cloth"};
    private static readonly Vector2[] WardenJoints={new(.5f,.5f),new(.44f,.59f),new(.70f,.60f),new(.48f,.34f),new(.49f,.31f),new(.62f,.51f),new(.54f,.34f)};
    private Transform[] bones;private Vector3[] rest;private Vector2 size;
    private SpriteSkin skin;
    private SyrupworksSiltLantern lantern;private DropfieldsRibbonWarden warden;
    private int lastPhase=-1,lastHp;private float age,clock,struck;
    private static float S(float a,float b,float t)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
    private static Vector3 Local(Sprite s,Vector2 n)=>(Vector3)((Vector2.Scale(s.rect.size,n)-s.pivot)/s.pixelsPerUnit);
    private static Sprite Generate(Sprite source,bool bird)
    {
        var sprite=Sprite.Create(source.texture,source.rect,source.pivot/source.rect.size,source.pixelsPerUnit,0,SpriteMeshType.FullRect);sprite.name=source.name+" articulated";
        const int X=30,Y=26;
        int count=(X+1)*(Y+1);var points=new NativeArray<Vector3>(count,Allocator.Temp);var uv=new NativeArray<Vector2>(count,Allocator.Temp);var indices=new NativeArray<ushort>(X*Y*6,Allocator.Temp);var weights=new NativeArray<BoneWeight>(count,Allocator.Temp);
        var joints=bird?WardenJoints:LanternJoints;var names=bird?WardenNames:LanternNames;var bind=new NativeArray<Matrix4x4>(joints.Length,Allocator.Temp);
        try
        {
            var metadata=new SpriteBone[joints.Length];
            for(int i=0;i<joints.Length;i++)
            {
                var p=i==0?Vector3.zero:Local(source,joints[i]);metadata[i]=new SpriteBone{name=names[i],parentId=i==0?-1:0,position=p,rotation=Quaternion.identity,length=.3f};bind[i]=Matrix4x4.Translate(-p);
            }
            int t=0;
            for(int row=0;row<=Y;row++)for(int col=0;col<=X;col++)
            {
                float x=col/(float)X,y=row/(float)Y;int i=row*(X+1)+col;points[i]=Local(source,new Vector2(x,y));
                uv[i]=new((source.rect.x+x*source.rect.width)/source.texture.width,(source.rect.y+y*source.rect.height)/source.texture.height);
                if(col<X&&row<Y){int n=i+X+1;indices[t++]=(ushort)i;indices[t++]=(ushort)(i+1);indices[t++]=(ushort)(n+1);indices[t++]=(ushort)(n+1);indices[t++]=(ushort)n;indices[t++]=(ushort)i;}
                int bone;float w;
                if(bird)
                {
                    float left=(1-S(.35f,.51f,x))*S(.34f,.52f,y);
                    float right=S(.66f,.82f,x)*S(.40f,.60f,y);
                    float upperRibbon=(1-S(.36f,.53f,x))*(1-S(.26f,.42f,y))*S(.12f,.20f,y);
                    float lowerRibbon=(1-S(.37f,.54f,x))*(1-S(.11f,.24f,y));
                    float hood=S(.52f,.60f,x)*(1-S(.68f,.78f,x))*S(.40f,.52f,y)*(1-S(.68f,.82f,y))*.45f;
                    float cloth=S(.42f,.49f,x)*(1-S(.57f,.65f,x))*(1-S(.28f,.40f,y));
                    bone=1;w=left;if(right>w){w=right;bone=2;}if(upperRibbon>w){w=upperRibbon;bone=3;}if(lowerRibbon>w){w=lowerRibbon;bone=4;}if(hood>w){w=hood;bone=5;}if(cloth>w){w=cloth;bone=6;}
                }
                else
                {
                    float tentacle=1-S(.19f,.33f,y);
                    bone=x<.41f?1:x<.57f?2:3;w=tentacle;
                    float rear=(1-S(.12f,.35f,x))*S(.42f,.54f,y)*(1-S(.72f,.82f,y));
                    float upper=(1-S(.47f,.71f,x))*S(.67f,.86f,y);
                    float bulb=(1-S(.08f,.23f,Vector2.Distance(new Vector2(x,y),new Vector2(.54f,.48f))))*.72f;
                    float face=S(.69f,.84f,x)*S(.28f,.39f,y)*(1-S(.54f,.67f,y))*.45f;
                    if(rear>w){w=rear;bone=4;}if(upper>w){w=upper;bone=5;}if(bulb>w){w=bulb;bone=6;}if(face>w){w=face;bone=7;}
                }
                weights[i]=new BoneWeight{boneIndex0=bone,weight0=w,boneIndex1=0,weight1=1-w};
            }
            sprite.SetVertexCount(count);sprite.SetVertexAttribute(VertexAttribute.Position,points);sprite.SetVertexAttribute(VertexAttribute.TexCoord0,uv);sprite.SetIndices(indices);sprite.SetBones(metadata);sprite.SetBindPoses(bind);sprite.SetVertexAttribute(VertexAttribute.BlendWeight,weights);
        }
        finally{points.Dispose();uv.Dispose();indices.Dispose();weights.Dispose();bind.Dispose();}
        return sprite;
    }
    public static void Install(SyrupworksSiltLantern o,SpriteRenderer art)=>Install(o,null,art);
    public static void Install(DropfieldsRibbonWarden o,SpriteRenderer art)=>Install(null,o,art);
    private static void Install(SyrupworksSiltLantern l,DropfieldsRibbonWarden w,SpriteRenderer art)
    {
        if(art==null||art.sprite==null)return;
        bool bird=w!=null;var src=art.sprite;var mesh=bird?wardenMesh:lanternMesh;
        if(mesh==null){mesh=Generate(src,bird);if(bird)wardenMesh=mesh;else lanternMesh=mesh;}
        var motion=art.gameObject.AddComponent<FloatingCreatureMotion>();motion.lantern=l;motion.warden=w;motion.lastHp=bird?w.hp:l.hp;motion.size=src.rect.size/src.pixelsPerUnit;
        var joints=bird?WardenJoints:LanternJoints;var names=bird?WardenNames:LanternNames;motion.bones=new Transform[joints.Length];motion.rest=new Vector3[joints.Length];
        for(int i=0;i<joints.Length;i++)
        {
            var b=new GameObject(names[i]).transform;b.SetParent(i==0?art.transform:motion.bones[0],false);b.localPosition=i==0?Vector3.zero:Local(src,joints[i]);motion.bones[i]=b;motion.rest[i]=b.localPosition;
        }
        art.sprite=mesh;var skin=art.gameObject.AddComponent<SpriteSkin>();skin.autoRebind=false;skin.SetRootBone(motion.bones[0]);
        if(skin.SetBoneTransforms(motion.bones)!=SpriteSkinState.Ready){skin.enabled=false;art.sprite=src;motion.enabled=false;return;}
        motion.skin=skin;
    }
    private void LateUpdate()
    {
        if(!skin||Time.timeScale<=0)return;
        bool bird=warden!=null;int phase=bird?(int)warden.Phase:(int)lantern.Phase,hp=bird?warden.hp:lantern.hp;
        if(lastPhase!=phase){lastPhase=phase;clock=0;}clock+=Time.deltaTime;age+=Time.deltaTime;
        if(hp<lastHp)struck=1;lastHp=hp;struck=Mathf.MoveTowards(struck,0,Time.deltaTime*5.6f);
        if(bird)WardenPose(phase);else LanternPose(phase);
    }
    private void LanternPose(int phase)
    {
        float glow=phase==1?S(0,lantern.warningSeconds,clock):0;
        float ripple=phase==2?1-S(0,lantern.maxRadius,lantern.RippleRadius):0;
        float relax=phase==3?1-S(0,.8f,clock):0;
        for(int i=1;i<=3;i++)
        {
            float osc=Mathf.Sin(age*5f-i*.6f),outward=(i-2);
            bones[i].localRotation=Quaternion.Euler(0,0,11f*osc*(1-glow*.7f)-outward*glow*23f+outward*ripple*30f+relax*5f);
            bones[i].localPosition=rest[i]+new Vector3(size.x*outward*.025f*ripple,size.y*(.045f*glow-.03f*ripple+.009f*osc),0);
            bones[i].localScale=new Vector3(1,1-.18f*glow+.19f*ripple,1);
        }
        bones[4].localRotation=Quaternion.Euler(0,0,6f*Mathf.Sin(age*6f)+16f*glow-22f*ripple);
        bones[5].localRotation=Quaternion.Euler(0,0,9f*Mathf.Sin(age*5.8f-.5f)+15f*glow-19f*ripple);
        bones[6].localScale=new Vector3(1+.17f*glow+.11f*ripple,1+.18f*glow+.09f*ripple,1);
        bones[7].localRotation=Quaternion.Euler(0,0,3f*Mathf.Sin(age*2.4f)+struck*7f);
        bones[0].localRotation=Quaternion.Euler(0,0,2f*Mathf.Sin(age*2.3f)-3f*struck);
    }
    private void WardenPose(int phase)
    {
        float warn=phase==1?S(0,warden.warningSeconds,clock):0,swoop=phase==2?1:0,recover=phase==3?1-S(0,warden.recoverySeconds,clock):0;
        float flutter=Mathf.Sin(age*11f);
        bones[1].localRotation=Quaternion.Euler(0,0,6f*flutter*(1-swoop)-14f*warn+17f*swoop-8f*recover);
        bones[2].localRotation=Quaternion.Euler(0,0,-7f*Mathf.Sin(age*11f-.4f)*(1-swoop)+12f*warn-16f*swoop+7f*recover);
        bones[3].localRotation=Quaternion.Euler(0,0,8f*Mathf.Sin(age*12f-.7f)+warn*6f-swoop*22f+recover*10f);
        bones[4].localRotation=Quaternion.Euler(0,0,11f*Mathf.Sin(age*12f-1.3f)+warn*4f-swoop*29f+recover*16f);
        bones[6].localRotation=Quaternion.Euler(0,0,swoop*10f+4f*flutter);
        Vector2 d=warden.LockedDestination-warden.LockedOrigin;
        float angle=Mathf.Clamp(Mathf.Atan2(d.y,Mathf.Abs(d.x)+.05f)*Mathf.Rad2Deg,-33f,30f);
        bones[0].localRotation=Quaternion.Euler(0,0,angle*(warn*.28f+swoop+recover*.25f)-struck*4f);
        bones[5].localRotation=Quaternion.Euler(0,0,4f*warn+4f*struck);
    }
}

