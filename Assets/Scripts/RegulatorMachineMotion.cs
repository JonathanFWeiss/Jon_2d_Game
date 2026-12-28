using UnityEngine;
using Unity.Collections;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using UnityEngine.U2D.Animation;

/// <summary>Original machine's arms, piston feet and pressure dial respond
/// only to the authoritative encounter stage. Art changes never drive steam,
/// armor, health, reward, or gate state.</summary>
public sealed class RegulatorMachineMotion : MonoBehaviour
{
    private static Sprite meshSprite,dialSprite,needleSprite;
    private static readonly string[] Names={"Boiler","Left shoulder","Right shoulder","Left piston","Right piston","Exhaust stack"};
    private static readonly Vector2[] Pivots={new(.5f,.5f),new(.205f,.63f),new(.795f,.63f),new(.30f,.30f),new(.70f,.30f),new(.67f,.76f)};
    private Transform[] bones;
    private Vector3[] rests;
    private SpriteRenderer gauge,needle,sourceArt;
    private SpriteSkin skin;
    private PressureRegulator owner;
    private PressureRegulator.EncounterStage prior;
    private float phaseTime,initialRemaining=1f,filtered;
    private Vector2 dim;
    private static float Ramp(float a,float b,float t)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
    private static Vector3 Local(Vector2 p,Vector2 size)=>new((p.x-.5f)*size.x,(p.y-.5f)*size.y,0);
    private static Sprite BuildMesh(Sprite original)
    {
        var s=Sprite.Create(original.texture,original.rect,original.pivot/original.rect.size,original.pixelsPerUnit,0,SpriteMeshType.FullRect);s.name="Pressure Regulator articulated";
        const int N=26,M=20;int count=(N+1)*(M+1);
        var verts=new NativeArray<Vector3>(count,Allocator.Temp);
        var uv=new NativeArray<Vector2>(count,Allocator.Temp);
        var idx=new NativeArray<ushort>(N*M*6,Allocator.Temp);
        var weights=new NativeArray<BoneWeight>(count,Allocator.Temp);
        var bind=new NativeArray<Matrix4x4>(Pivots.Length,Allocator.Temp);
        try
        {
            var size=original.rect.size/original.pixelsPerUnit;
            var spriteBones=new SpriteBone[Pivots.Length];
            for(int j=0;j<Pivots.Length;j++)
            {
                var p=j==0?Vector3.zero:Local(Pivots[j],size);
                spriteBones[j]=new SpriteBone{name=Names[j],parentId=j==0?-1:0,position=p,rotation=Quaternion.identity,length=.3f};
                bind[j]=Matrix4x4.Translate(-p);
            }
            int k=0;
            for(int row=0;row<=M;row++)for(int col=0;col<=N;col++)
            {
                float x=col/(float)N,y=row/(float)M;int j=row*(N+1)+col;
                verts[j]=Local(new Vector2(x,y),size);
                uv[j]=new((original.rect.x+x*original.rect.width)/original.texture.width,(original.rect.y+y*original.rect.height)/original.texture.height);
                if(col<N&&row<M){int n=j+N+1;idx[k++]=(ushort)j;idx[k++]=(ushort)(j+1);idx[k++]=(ushort)(n+1);idx[k++]=(ushort)(n+1);idx[k++]=(ushort)n;idx[k++]=(ushort)j;}
                float armLeft=(1-Ramp(.16f,.36f,x))*Ramp(.20f,.34f,y)*(1-Ramp(.75f,.87f,y));
                float armRight=Ramp(.64f,.84f,x)*Ramp(.20f,.34f,y)*(1-Ramp(.75f,.87f,y));
                float footLeft=(1-Ramp(.33f,.45f,x))*(1-Ramp(.15f,.34f,y))*Ramp(.13f,.22f,x);
                float footRight=Ramp(.55f,.67f,x)*(1-Ramp(.15f,.34f,y))*(1-Ramp(.78f,.88f,x));
                float exhaust=Ramp(.56f,.66f,x)*(1-Ramp(.74f,.79f,x))*Ramp(.74f,.9f,y);
                float w=armLeft;int b=1;
                if(armRight>w){w=armRight;b=2;}
                if(footLeft>w){w=footLeft;b=3;}
                if(footRight>w){w=footRight;b=4;}
                if(exhaust>w){w=exhaust;b=5;}
                weights[j]=new BoneWeight{boneIndex0=b,weight0=w,boneIndex1=0,weight1=1-w};
            }
            s.SetVertexCount(count);s.SetVertexAttribute(VertexAttribute.Position,verts);s.SetVertexAttribute(VertexAttribute.TexCoord0,uv);
            s.SetIndices(idx);s.SetBones(spriteBones);s.SetBindPoses(bind);s.SetVertexAttribute(VertexAttribute.BlendWeight,weights);
        }
        finally{verts.Dispose();uv.Dispose();idx.Dispose();weights.Dispose();bind.Dispose();}
        return s;
    }
    // A tiny original pixel-art gauge insert sits inside the existing bronze
    // bezel, not on a collision or hazard. Ticks are static, needle is independent.
    private static Sprite Dial()
    {
        if(dialSprite!=null)return dialSprite;
        const int n=20;
        var t=new Texture2D(n,n,TextureFormat.RGBA32,false){name="Regulator dial face",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        var pixels=new Color32[n*n];
        for(int y=0;y<n;y++)for(int x=0;x<n;x++)
        {
            float dx=x-9.5f,dy=y-9.5f,r=Mathf.Sqrt(dx*dx+dy*dy);
            if(r>9.4f)continue;
            Color32 c=r>8?new Color32(34,71,64,255):new Color32(28,103,102,255);
            float angle=Mathf.Atan2(dx,dy)*Mathf.Rad2Deg;
            if(r>6.6f&&r<8.4f&&Mathf.Abs(angle)<135&&Mathf.Abs(Mathf.DeltaAngle(angle,Mathf.Round(angle/30)*30))<6)
                c=new Color32(240,216,157,255);
            if(r>6.8f&&angle>95&&angle<135)c=new Color32(210,120,67,255);
            if(r<1.5f)c=new Color32(239,200,121,255);
            pixels[y*n+x]=c;
        }
        t.SetPixels32(pixels);t.Apply(false,true);
        dialSprite=Sprite.Create(t,new Rect(0,0,n,n),new Vector2(.5f,.5f),n,0,SpriteMeshType.FullRect);return dialSprite;
    }
    private static Sprite Needle()
    {
        if(needleSprite!=null)return needleSprite;
        var t=new Texture2D(3,10,TextureFormat.RGBA32,false){name="Regulator moving brass needle",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        var c=new Color32[30];
        for(int y=0;y<10;y++){c[y*3+1]=new Color32(255,223,142,255);if(y<4)c[y*3]=c[y*3+2]=new Color32(155,102,57,255);}
        t.SetPixels32(c);t.Apply(false,true);needleSprite=Sprite.Create(t,new Rect(0,0,3,10),new Vector2(.5f,.12f),10,0,SpriteMeshType.FullRect);return needleSprite;
    }
    public static void Install(PressureRegulator machine,SpriteRenderer art)
    {
        if(art==null||art.sprite==null)return;
        var original=art.sprite;
        var m=art.gameObject.AddComponent<RegulatorMachineMotion>();m.owner=machine;m.sourceArt=art;m.dim=original.rect.size/original.pixelsPerUnit;
        if(meshSprite==null)meshSprite=BuildMesh(original);
        m.bones=new Transform[Pivots.Length];m.rests=new Vector3[Pivots.Length];
        for(int i=0;i<Pivots.Length;i++)
        {
            var o=new GameObject(Names[i]).transform;o.SetParent(i==0?art.transform:m.bones[0],false);
            o.localPosition=i==0?Vector3.zero:Local(Pivots[i],m.dim);m.bones[i]=o;m.rests[i]=o.localPosition;
        }
        art.sprite=meshSprite;
        var s=art.gameObject.AddComponent<SpriteSkin>();s.autoRebind=false;s.SetRootBone(m.bones[0]);
        if(s.SetBoneTransforms(m.bones)!=SpriteSkinState.Ready){s.enabled=false;art.sprite=original;m.enabled=false;return;}
        m.skin=s;
        m.gauge=Child(art,"Pressure dial face",Dial(),1);
        m.gauge.transform.localPosition=Local(new Vector2(.5f,.616f),m.dim);
        float r=m.dim.x*(20f/236f);
        m.gauge.transform.localScale=new Vector3(r,r,1f);
        m.needle=Child(art,"Pressure dial needle",Needle(),2);
        m.needle.transform.localPosition=m.gauge.transform.localPosition;
        m.needle.transform.localScale=Vector3.one*(r*.47f);
    }
    private static SpriteRenderer Child(SpriteRenderer parent,string name,Sprite sprite,int order)
    {
        var o=new GameObject(name);o.transform.SetParent(parent.transform,false);
        var sr=o.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sharedMaterial=parent.sharedMaterial;sr.sortingLayerID=parent.sortingLayerID;sr.sortingOrder=parent.sortingOrder+order;return sr;
    }
    private void LateUpdate()
    {
        if(skin==null||owner==null||Time.timeScale<=0)return;
        var stage=owner.Stage;
        if(stage!=prior){prior=stage;phaseTime=0;initialRemaining=Mathf.Max(.01f,owner.VisualStageRemaining);}
        phaseTime+=Time.deltaTime;
        float progress=1-Mathf.Clamp01(owner.VisualStageRemaining/initialRemaining);
        float p=stage==PressureRegulator.EncounterStage.Warning?Ramp(0,1,progress):stage==PressureRegulator.EncounterStage.Steam?1f:stage==PressureRegulator.EncounterStage.Venting?1-Ramp(0,.50f,progress):.08f;
        filtered=Mathf.MoveTowards(filtered,p,Time.deltaTime*6f);
        float shake=stage==PressureRegulator.EncounterStage.Steam?Mathf.Sin(phaseTime*37f):Mathf.Sin(Time.time*3.1f)*.15f;
        float strength=owner.IsEnraged?1.25f:1f;
        bones[1].localRotation=Quaternion.Euler(0,0,(-filtered*11f+shake*1.5f)*strength);
        bones[2].localRotation=Quaternion.Euler(0,0,(filtered*11f-shake*1.5f)*strength);
        bones[1].localPosition=rests[1]+Vector3.up*(dim.y*.018f*filtered);
        bones[2].localPosition=rests[2]+Vector3.up*(dim.y*.018f*filtered);
        bones[3].localPosition=rests[3]+Vector3.up*(dim.y*.026f*filtered);
        bones[4].localPosition=rests[4]+Vector3.up*(dim.y*.026f*filtered);
        bones[5].localPosition=rests[5]+Vector3.up*(dim.y*(.024f*filtered+.009f*shake));
        bones[5].localScale=new Vector3(1,1+filtered*.08f,1);
        needle.transform.localRotation=Quaternion.Euler(0,0,Mathf.Lerp(125,-125,filtered)+shake*4f);
        // Match the original hit-flash material without touching the owner's flash cache.
        gauge.sharedMaterial=sourceArt.sharedMaterial;needle.sharedMaterial=sourceArt.sharedMaterial;
    }
}

