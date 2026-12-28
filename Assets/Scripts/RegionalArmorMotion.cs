using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using UnityEngine.U2D.Animation;

/// <summary>Render-only original paintings of the shielded scavenger, alarm
/// creature and fermentation sail glider. Their real phases, warning paths,
/// shove, clapper and dive still run entirely in the original actors.</summary>
public sealed class RegionalArmorMotion : MonoBehaviour
{
    static readonly string[][] Names={
        new[]{"Base","Bronze valve shield","Rear foot","Middle foot","Front foot","Eye stalks","Chimney","Moss"},
        new[]{"Base","Bell body","Winding rope","Pennant","Rear leg","Near leg","Front leg","Hanging clapper"},
        new[]{"Base","Leading sail","Center sail","Trailing sail","Near tendril","Far tendril","Spore bulb","Head"}
    };
    static readonly Vector2[][] Joints={
        new[]{new Vector2(.5f,.5f),new(.69f,.45f),new(.185f,.23f),new(.36f,.23f),new(.82f,.25f),new(.63f,.72f),new(.30f,.74f),new(.21f,.55f)},
        new[]{new Vector2(.5f,.5f),new(.53f,.31f),new(.31f,.49f),new(.65f,.80f),new(.24f,.36f),new(.40f,.31f),new(.73f,.28f),new(.53f,.31f)},
        new[]{new Vector2(.5f,.5f),new(.30f,.51f),new(.50f,.54f),new(.62f,.51f),new(.266f,.25f),new(.50f,.25f),new(.39f,.24f),new(.19f,.34f)}
    };
    static readonly Dictionary<Sprite,Sprite> Meshes=new();
    SpriteRenderer source,art;SpriteSkin skin;EnemyBase owner;
    CastleSluiceShell shell;GarrisonBelfryTicker ticker;YeastSailback sail;
    Transform[] bones;Vector3[] rest;Vector2 dim;int kind,last=-1,hp;float age,phaseAge,hit;
    public bool Active=>skin!=null&&skin.enabled;
    static float R(float a,float b,float v)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,v));
    static Vector3 L(Sprite s,Vector2 p)=>(Vector3)((Vector2.Scale(s.rect.size,p)-s.pivot)/s.pixelsPerUnit);
    static Sprite Build(Sprite src,int k)
    {
        var m=Sprite.Create(src.texture,src.rect,src.pivot/src.rect.size,src.pixelsPerUnit,0,SpriteMeshType.FullRect);m.name=src.name+" articulated phase art";
        const int C=34,H=24;int count=(C+1)*(H+1);
        var pos=new NativeArray<Vector3>(count,Allocator.Temp);var uv=new NativeArray<Vector2>(count,Allocator.Temp);
        var indices=new NativeArray<ushort>(C*H*6,Allocator.Temp);var weights=new NativeArray<BoneWeight>(count,Allocator.Temp);
        var bind=new NativeArray<Matrix4x4>(8,Allocator.Temp);
        try
        {
            var meta=new SpriteBone[8];
            for(int b=0;b<8;b++){var p=b==0?Vector3.zero:L(src,Joints[k][b]);meta[b]=new SpriteBone{name=Names[k][b],parentId=b==0?-1:0,position=p,rotation=Quaternion.identity,length=.3f};bind[b]=Matrix4x4.Translate(-p);}
            var w=new float[8];int t=0;
            for(int row=0;row<=H;row++)for(int col=0;col<=C;col++)
            {
                int i=row*(C+1)+col;float x=col/(float)C,y=row/(float)H;
                pos[i]=L(src,new Vector2(x,y));uv[i]=new((src.rect.x+x*src.rect.width)/src.texture.width,(src.rect.y+y*src.rect.height)/src.texture.height);
                if(col<C&&row<H){int q=i+C+1;indices[t++]=(ushort)i;indices[t++]=(ushort)(i+1);indices[t++]=(ushort)(q+1);indices[t++]=(ushort)(q+1);indices[t++]=(ushort)q;indices[t++]=(ushort)i;}
                if(k==0)
                {
                    float armor=1-R(.82f,1.06f,Mathf.Sqrt(Mathf.Pow((x-.69f)/.23f,2)+Mathf.Pow((y-.44f)/.34f,2)));
                    float leg=1-R(.18f,.30f,y);
                    w[1]=armor;w[2]=(1-R(.19f,.27f,x))*leg;w[3]=R(.23f,.31f,x)*(1-R(.39f,.48f,x))*leg;w[4]=R(.77f,.82f,x)*leg;
                    w[5]=R(.54f,.59f,x)*(1-R(.70f,.76f,x))*R(.68f,.76f,y);w[6]=R(.16f,.22f,x)*(1-R(.38f,.45f,x))*R(.65f,.76f,y);w[7]=(1-R(.17f,.27f,x))*R(.38f,.57f,y)*(1-R(.65f,.75f,y))*.65f;
                }
                else if(k==1)
                {
                    w[1]=R(.29f,.39f,x)*(1-R(.67f,.75f,x))*R(.27f,.38f,y);
                    w[2]=(1-R(.29f,.37f,x))*R(.42f,.54f,y);
                    w[3]=R(.59f,.63f,x)*(1-R(.69f,.74f,x))*R(.58f,.68f,y);
                    float leg=1-R(.23f,.40f,y);w[4]=(1-R(.25f,.35f,x))*leg;w[5]=R(.26f,.34f,x)*(1-R(.44f,.50f,x))*leg;w[6]=R(.64f,.73f,x)*leg;w[7]=R(.46f,.50f,x)*(1-R(.56f,.60f,x))*R(.18f,.24f,y)*(1-R(.31f,.37f,y));
                }
                else
                {
                    float membrane=R(.44f,.60f,y);
                    w[1]=(1-R(.30f,.43f,x))*membrane;w[2]=R(.27f,.40f,x)*(1-R(.54f,.65f,x))*membrane;w[3]=R(.50f,.64f,x)*R(.40f,.55f,y);
                    float tendril=1-R(.23f,.33f,y);
                    w[4]=R(.16f,.22f,x)*(1-R(.32f,.38f,x))*tendril;w[5]=R(.43f,.49f,x)*(1-R(.56f,.64f,x))*tendril;
                    w[6]=R(.28f,.34f,x)*(1-R(.45f,.50f,x))*R(.10f,.16f,y)*(1-R(.25f,.33f,y));w[7]=(1-R(.19f,.30f,x))*R(.27f,.34f,y)*(1-R(.46f,.53f,y));
                }
                int b1=1,b2=2;float a=0,bv=0;for(int b=1;b<8;b++){if(w[b]>a){bv=a;b2=b1;a=w[b];b1=b;}else if(w[b]>bv){bv=w[b];b2=b;}}
                float mix=Mathf.Min(1f,a+bv);float weightA=a+bv>0?a/(a+bv)*mix:0f;
                weights[i]=new BoneWeight{boneIndex0=b1,weight0=weightA,boneIndex1=b2,weight1=mix-weightA,boneIndex2=0,weight2=1-mix};
            }
            m.SetVertexCount(count);m.SetVertexAttribute(VertexAttribute.Position,pos);m.SetVertexAttribute(VertexAttribute.TexCoord0,uv);m.SetIndices(indices);m.SetBones(meta);m.SetBindPoses(bind);m.SetVertexAttribute(VertexAttribute.BlendWeight,weights);
        }
        finally{pos.Dispose();uv.Dispose();indices.Dispose();weights.Dispose();bind.Dispose();}
        return m;
    }
    public static void Install(CastleSluiceShell e,SpriteRenderer art)=>Attach(e,art,0);
    public static void Install(GarrisonBelfryTicker e,SpriteRenderer art)=>Attach(e,art,1);
    public static void Install(YeastSailback e,SpriteRenderer art)=>Attach(e,art,2);
    static void Attach(EnemyBase e,SpriteRenderer src,int k)
    {
        if(src==null||src.sprite==null)return;var original=src.sprite;
        if(!Meshes.TryGetValue(original,out var mesh)||mesh==null){mesh=Build(original,k);Meshes[original]=mesh;}
        var motion=e.gameObject.AddComponent<RegionalArmorMotion>();motion.owner=e;motion.shell=e as CastleSluiceShell;motion.ticker=e as GarrisonBelfryTicker;motion.sail=e as YeastSailback;motion.kind=k;motion.source=src;motion.hp=e.hp;motion.dim=original.rect.size/original.pixelsPerUnit;
        var child=new GameObject("Articulated regional creature");child.transform.SetParent(src.transform,false);
        var render=child.AddComponent<SpriteRenderer>();render.sprite=mesh;render.sharedMaterial=src.sharedMaterial;render.sortingLayerID=src.sortingLayerID;render.sortingOrder=src.sortingOrder;render.color=src.color;
        motion.art=render;motion.bones=new Transform[8];motion.rest=new Vector3[8];
        for(int i=0;i<8;i++){var b=new GameObject(Names[k][i]).transform;b.SetParent(i==0?child.transform:motion.bones[0],false);b.localPosition=i==0?Vector3.zero:L(original,Joints[k][i]);motion.bones[i]=b;motion.rest[i]=b.localPosition;}
        child.transform.localScale=new Vector3(src.flipX?-1:1,src.flipY?-1:1,1);
        var skin=child.AddComponent<SpriteSkin>();skin.autoRebind=false;skin.SetRootBone(motion.bones[0]);if(skin.SetBoneTransforms(motion.bones)!=SpriteSkinState.Ready){Destroy(child);motion.enabled=false;return;}
        motion.skin=skin;src.enabled=false;
    }
    void LateUpdate()
    {
        if(!Active||!owner||Time.timeScale<=0)return;source.enabled=false;art.enabled=true;art.sharedMaterial=source.sharedMaterial;art.color=source.color;art.transform.localScale=new Vector3(source.flipX?-1:1,source.flipY?-1:1,1);
        int state=kind==0?(int)shell.Phase:kind==1?(int)ticker.Phase:(int)sail.Phase;
        if(state!=last){phaseAge=0;last=state;}phaseAge+=Time.deltaTime;age+=Time.deltaTime;if(owner.hp<hp)hit=1;hp=owner.hp;hit=Mathf.MoveTowards(hit,0,Time.deltaTime*6);
        if(kind==0)Shell(state);else if(kind==1)Ticker(state);else Sail(state);
    }
    void Rotate(int i,float deg)=>bones[i].localRotation=Quaternion.Euler(0,0,deg);
    void Shell(int s)
    {
        float brace=s==1?R(0,shell.warningSeconds,phaseAge):0,shove=s==2?1:0,exposed=s==3?1-R(shell.recoverySeconds*.55f,shell.recoverySeconds,phaseAge):0;
        float steps=Mathf.Sin(age*23f),breathe=Mathf.Sin(age*3.2f);
        Rotate(1,-6f*brace+4f*shove-10f*exposed+3f*hit);
        bones[1].localPosition=rest[1]+new Vector3(dim.x*(.025f*brace+.035f*shove-.026f*exposed),0,0);
        for(int i=2;i<=4;i++){float side=i==3?-1:1;Rotate(i,side*12f*brace+side*steps*22f*shove-side*9f*exposed);bones[i].localPosition=rest[i]+new Vector3(dim.x*side*(.018f*brace+.024f*steps*shove),dim.y*.03f*Mathf.Max(0,side*steps)*shove,0);}
        bones[5].localPosition=rest[5]+new Vector3(dim.x*.012f*breathe,dim.y*(-.07f*brace-.09f*shove+.022f*exposed),0);
        bones[5].localScale=new Vector3(1,1-.28f*brace-.40f*shove,1);
        Rotate(6,3f*breathe+5f*brace-7f*shove);Rotate(7,5f*breathe-13f*shove);
    }
    void Ticker(int s)
    {
        float coil=s==1?R(0,ticker.warningSeconds,phaseAge):0,swing=s==2?Mathf.Sin(Mathf.PI*Mathf.Clamp01(phaseAge/ticker.swingSeconds)):0,recover=s==3?1-R(0,.7f,phaseAge):0;
        float ringing=Mathf.Sin(age*31f)*recover;
        Rotate(1,-4f*coil+7f*swing+3f*ringing+hit*3f);
        Rotate(2,22f*coil-28f*swing+9f*ringing+3f*Mathf.Sin(age*3.8f));
        bones[2].localScale=new Vector3(1-.15f*coil+.11f*swing,1+.10f*coil,1);
        Rotate(3,-9f*coil+17f*swing+5f*ringing+4f*Mathf.Sin(age*6));
        for(int i=4;i<=6;i++){float side=i==6?-1:1;Rotate(i,side*(12f*coil-11f*swing+8f*recover));bones[i].localPosition=rest[i]+new Vector3(dim.x*side*.018f*coil,dim.y*.018f*recover,0);}
        Rotate(7,-24f*coil+42f*swing+12f*ringing);
    }
    void Sail(int s)
    {
        float fold=s==1?R(0,sail.warningSeconds,phaseAge):0,dive=s==2?1:0,resting=s==3?1-R(0,.8f,phaseAge):0,returning=s==4?1:0,flutter=Mathf.Sin(age*(returning>0?9f:5f));
        for(int i=1;i<=3;i++)
        {
            float amount=fold*.58f+dive*.88f;
            Rotate(i,(16f+7f*i)*amount-resting*9f+5f*Mathf.Sin(age*5.5f+i*.7f)*(1-dive));
            bones[i].localScale=new Vector3(1-.14f*amount,1-.32f*amount+.08f*flutter*returning+.09f*resting,1);
        }
        Rotate(4,12f*flutter-23f*dive+14f*fold);Rotate(5,-9f*flutter-21f*dive+12f*fold);
        bones[4].localPosition=rest[4]+Vector3.up*dim.y*(.05f*dive+.035f*fold);bones[5].localPosition=rest[5]+Vector3.up*dim.y*(.05f*dive+.035f*fold);
        bones[6].localScale=new Vector3(1+.07f*flutter,1+.08f*flutter-.08f*dive,1);
        Rotate(7,-5f*fold+7f*dive+6f*hit);
    }
    void OnDisable(){if(source!=null)source.enabled=true;if(art!=null)art.enabled=false;}
}
