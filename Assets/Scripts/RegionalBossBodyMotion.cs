using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using UnityEngine.U2D.Animation;

/// <summary>Secondary art only, using the original boss's painted pixels and
/// its actual existing state. No gameplay timers, collision, health or input
/// are written by this renderer.</summary>
public sealed class RegionalBossBodyMotion : MonoBehaviour
{
    public enum Kind{Stacker,Keeper,Reclaimer,Redactor,Bellwright,Decanter,Brindle}
    static readonly string[][] Names={
        new[]{"Base","Fork piston","Pennant","Drive gear","Toast rack"},
        new[]{"Base","Left living arm","Right living arm","Culture core","Broken pottery crown"},
        new[]{"Base","Left claw","Right claw","Crank arm","Pressure dial"},
        new[]{"Base","Screw press","Paper feed","Platen jaw","Ink drip"},
        new[]{"Base","Bell crown gear","Left shoulder","Right shoulder","Clapper"},
        new[]{"Base","Left louver","Right louver","Pressure collar","Iris"},
        new[]{"Base","Watch arm","Officer hat","Coat hem","Landing boots"}
    };
    static readonly Vector2[][] Joints={
        new[]{new Vector2(.5f,.5f),new Vector2(.34f,.42f),new Vector2(.60f,.89f),new Vector2(.845f,.55f),new Vector2(.626f,.53f)},
        new[]{new Vector2(.5f,.5f),new Vector2(.31f,.58f),new Vector2(.73f,.55f),new Vector2(.54f,.32f),new Vector2(.52f,.70f)},
        new[]{new Vector2(.50f,.5f),new Vector2(.28f,.57f),new Vector2(.72f,.57f),new Vector2(.67f,.83f),new Vector2(.50f,.54f)},
        new[]{new Vector2(.50f,.50f),new Vector2(.54f,.79f),new Vector2(.23f,.70f),new Vector2(.56f,.45f),new Vector2(.74f,.39f)},
        new[]{new Vector2(.50f,.50f),new Vector2(.43f,.84f),new Vector2(.32f,.61f),new Vector2(.69f,.60f),new Vector2(.55f,.50f)},
        new[]{new Vector2(.50f,.50f),new Vector2(.27f,.70f),new Vector2(.74f,.70f),new Vector2(.50f,.79f),new Vector2(.50f,.38f)},
        new[]{new Vector2(.50f,.50f),new Vector2(.69f,.51f),new Vector2(.52f,.83f),new Vector2(.50f,.41f),new Vector2(.50f,.20f)}
    };
    static readonly Dictionary<(Sprite,Kind),Sprite> Meshes=new();
    EnemyBase owner;SpriteRenderer source,art;SpriteSkin skin;Transform[] bones;Vector3[] rest;
    Sprite last;Vector2 dim;float age,phaseAge,hit;int hp;string previous;
    public Kind BossKind{get;private set;}
    public SpriteSkin Skin=>skin;
    public bool Active=>skin!=null&&skin.enabled&&art!=null&&art.enabled;
    public string PhaseName=>owner is ArchiveStackerBoss a?a.Stage.ToString():owner is SourdoughKeeper b?b.Stage.ToString():owner is HarvestReclaimer c?c.Stage.ToString():owner is ArchiveRedactor d?d.Stage.ToString():owner is GarrisonBellwright e?e.Stage.ToString():owner is SyrupworksDecanter f?f.Stage.ToString():owner is BrindleDropCaptain g?g.Stage.ToString():"";
    public bool SecondPhase=>owner is ArchiveStackerBoss a?a.IsEnraged:owner is SourdoughKeeper b?b.IsEnraged:owner is HarvestReclaimer c?c.Enraged:owner is ArchiveRedactor d?d.Enraged:owner is GarrisonBellwright e?e.Enraged:owner is SyrupworksDecanter f?f.Enraged:owner is BrindleDropCaptain g&&g.Enraged;
    static float R(float a,float b,float x)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,x));
    static float Band(float x,float a,float b,float c,float d)=>R(a,b,x)*(1-R(c,d,x));
    static Vector3 L(Sprite s,Vector2 p)=>(Vector3)((Vector2.Scale(s.rect.size,p)-s.pivot)/s.pixelsPerUnit);
    static float Mask(Kind kind,int i,float x,float y)
    {
        switch(kind)
        {
            case Kind.Stacker:
                if(i==1)return (1-R(.29f,.43f,x))*Band(y,.20f,.29f,.48f,.61f);
                if(i==2)return Band(x,.58f,.63f,.75f,.82f)*R(.80f,.90f,y);
                if(i==3)return Band(x,.76f,.80f,.89f,.94f)*Band(y,.43f,.48f,.61f,.68f)*.85f;
                return Band(x,.52f,.56f,.68f,.73f)*Band(y,.29f,.34f,.67f,.75f)*.55f;
            case Kind.Keeper:
                if(i==1)return (1-R(.22f,.39f,x))*R(.02f,.12f,y)*(1-R(.65f,.78f,y));
                if(i==2)return R(.63f,.81f,x)*R(.02f,.12f,y)*(1-R(.64f,.78f,y));
                if(i==3)return Band(x,.40f,.47f,.62f,.70f)*Band(y,.15f,.22f,.43f,.51f);
                return Band(x,.28f,.40f,.69f,.78f)*R(.66f,.84f,y);
            case Kind.Redactor:
                if(i==1)return Band(x,.38f,.46f,.64f,.73f)*R(.69f,.83f,y);
                if(i==2)return (1-R(.23f,.37f,x))*Band(y,.48f,.59f,.79f,.88f);
                if(i==3)return Band(x,.29f,.39f,.69f,.82f)*Band(y,.26f,.36f,.49f,.59f);
                return Band(x,.66f,.72f,.83f,.91f)*Band(y,.15f,.24f,.42f,.49f);
            case Kind.Bellwright:
                if(i==1)return Band(x,.32f,.39f,.51f,.58f)*R(.72f,.82f,y);
                if(i==2)return (1-R(.26f,.40f,x))*Band(y,.37f,.46f,.71f,.79f);
                if(i==3)return R(.61f,.76f,x)*Band(y,.34f,.44f,.72f,.80f);
                return Band(x,.43f,.49f,.61f,.69f)*Band(y,.20f,.28f,.47f,.55f);
            case Kind.Decanter:
                if(i==1)return (1-R(.21f,.34f,x))*Band(y,.48f,.58f,.82f,.92f);
                if(i==2)return R(.66f,.80f,x)*Band(y,.47f,.58f,.82f,.93f);
                if(i==3)return Band(x,.33f,.41f,.60f,.70f)*R(.66f,.80f,y);
                return Band(x,.34f,.43f,.57f,.66f)*Band(y,.21f,.30f,.49f,.58f);
            case Kind.Brindle:
                if(i==1)return R(.65f,.80f,x)*Band(y,.34f,.43f,.64f,.73f);
                if(i==2)return Band(x,.22f,.35f,.69f,.84f)*R(.76f,.88f,y);
                if(i==3)return Band(x,.20f,.34f,.67f,.80f)*Band(y,.19f,.28f,.42f,.49f);
                return (1-R(.19f,.28f,y))*Band(x,.17f,.30f,.70f,.87f);
            default:
                if(i==1)return (1-R(.21f,.33f,x))*Band(y,.15f,.23f,.61f,.70f);
                if(i==2)return R(.67f,.79f,x)*Band(y,.15f,.23f,.61f,.70f);
                if(i==3)return Band(x,.65f,.71f,.86f,.92f)*R(.70f,.77f,y);
                return Band(x,.41f,.46f,.54f,.59f)*Band(y,.43f,.49f,.63f,.69f)*.6f;
        }
    }
    static Sprite Mesh(Sprite src,Kind kind)
    {
        var key=(src,kind);if(Meshes.TryGetValue(key,out var found)&&found!=null)return found;
        var names=Names[(int)kind];var joints=Joints[(int)kind];
        var mesh=Sprite.Create(src.texture,src.rect,src.pivot/src.rect.size,src.pixelsPerUnit,0,SpriteMeshType.FullRect);
        mesh.name=src.name+" original "+kind+" articulated body";
        const int C=34,H=26;int count=(C+1)*(H+1);
        var verts=new NativeArray<Vector3>(count,Allocator.Temp);var uvs=new NativeArray<Vector2>(count,Allocator.Temp);var weights=new NativeArray<BoneWeight>(count,Allocator.Temp);var tris=new NativeArray<ushort>(C*H*6,Allocator.Temp);var binds=new NativeArray<Matrix4x4>(names.Length,Allocator.Temp);
        try
        {
            var meta=new SpriteBone[names.Length];
            for(int i=0;i<names.Length;i++){var p=i==0?Vector3.zero:L(src,joints[i]);meta[i]=new SpriteBone{name=names[i],parentId=i==0?-1:0,position=p,rotation=Quaternion.identity,length=.3f};binds[i]=Matrix4x4.Translate(-p);}
            int k=0;
            for(int row=0;row<=H;row++)for(int col=0;col<=C;col++)
            {
                int i=row*(C+1)+col;float x=col/(float)C,y=row/(float)H;verts[i]=L(src,new Vector2(x,y));uvs[i]=new Vector2((src.rect.x+x*src.rect.width)/src.texture.width,(src.rect.y+y*src.rect.height)/src.texture.height);
                if(row<H&&col<C){int q=i+C+1;tris[k++]=(ushort)i;tris[k++]=(ushort)(i+1);tris[k++]=(ushort)(q+1);tris[k++]=(ushort)(q+1);tris[k++]=(ushort)q;tris[k++]=(ushort)i;}
                int bone=1;float w=0;for(int j=1;j<names.Length;j++){float a=Mask(kind,j,x,y);if(a>w){bone=j;w=a;}}
                weights[i]=new BoneWeight{boneIndex0=bone,weight0=w,boneIndex1=0,weight1=1-w};
            }
            mesh.SetVertexCount(count);mesh.SetVertexAttribute(VertexAttribute.Position,verts);mesh.SetVertexAttribute(VertexAttribute.TexCoord0,uvs);mesh.SetIndices(tris);mesh.SetBones(meta);mesh.SetBindPoses(binds);mesh.SetVertexAttribute(VertexAttribute.BlendWeight,weights);
        }
        finally{verts.Dispose();uvs.Dispose();weights.Dispose();tris.Dispose();binds.Dispose();}
        Meshes[key]=mesh;return mesh;
    }
    public static void Install(EnemyBase owner,SpriteRenderer sr,Kind kind)
    {
        if(sr==null||sr.sprite==null||owner.GetComponent<RegionalBossBodyMotion>()!=null)return;
        var m=owner.gameObject.AddComponent<RegionalBossBodyMotion>();m.owner=owner;m.source=sr;m.BossKind=kind;m.hp=owner.hp;
        var obj=new GameObject("Articulated original "+kind+" body");obj.transform.SetParent(sr.transform,false);
        m.art=obj.AddComponent<SpriteRenderer>();m.art.sharedMaterial=sr.sharedMaterial;m.art.sortingLayerID=sr.sortingLayerID;m.art.sortingOrder=sr.sortingOrder;m.art.color=sr.color;
        var names=Names[(int)kind];m.bones=new Transform[names.Length];m.rest=new Vector3[names.Length];
        for(int i=0;i<names.Length;i++){var b=new GameObject(names[i]).transform;b.SetParent(i==0?obj.transform:m.bones[0],false);m.bones[i]=b;}
        m.skin=obj.AddComponent<SpriteSkin>();m.skin.autoRebind=false;m.skin.SetRootBone(m.bones[0]);if(!m.Frame(sr.sprite)){Destroy(obj);m.enabled=false;return;}sr.enabled=false;
    }
    bool Frame(Sprite src)
    {
        if(src==null)return false;last=src;dim=src.rect.size/src.pixelsPerUnit;var joints=Joints[(int)BossKind];
        for(int i=0;i<bones.Length;i++){rest[i]=i==0?Vector3.zero:L(src,joints[i]);bones[i].localPosition=rest[i];}
        art.sprite=Mesh(src,BossKind);return skin.SetBoneTransforms(bones)==SpriteSkinState.Ready;
    }
    void Bone(int i,float x,float y,float angle=0,float sx=1,float sy=1)
    {bones[i].localPosition=rest[i]+new Vector3(x*dim.x,y*dim.y,0);bones[i].localRotation=Quaternion.Euler(0,0,angle);bones[i].localScale=new Vector3(sx,sy,1);}
    void LateUpdate()
    {
        if(!owner||source==null||skin==null||!skin.enabled||Time.timeScale<=0)return;
        if(source.sprite!=last&&!Frame(source.sprite)){source.enabled=true;art.enabled=false;enabled=false;return;}
        if(BossKind==Kind.Brindle&&PhaseName=="Locked"){source.enabled=false;art.enabled=false;previous="Locked";phaseAge=0;return;}
        source.enabled=false;art.enabled=true;art.sharedMaterial=source.sharedMaterial;art.color=source.color;art.transform.localScale=new Vector3(source.flipX?-1:1,source.flipY?-1:1,1);
        age+=Time.deltaTime;string stage=PhaseName;if(stage!=previous){previous=stage;phaseAge=0;}phaseAge+=Time.deltaTime;
        if(owner.hp<hp)hit=1;hp=owner.hp;hit=Mathf.MoveTowards(hit,0,Time.deltaTime*5);
        float strength=SecondPhase?1.13f:1f,pulse=Mathf.Sin(age*6)*.5f+.5f;
        if(BossKind==Kind.Stacker)
        {
            float wind=stage=="Warning"?R(0,.8f,phaseAge):0,live=stage=="Sweep"?1-R(.03f,.55f,phaseAge):0,reload=stage=="Reload"?R(0,.2f,phaseAge):0,open=stage=="Exposed"?R(0,.22f,phaseAge):0;
            Bone(1,(.038f*wind-.055f*live+.018f*reload)*strength, .012f*wind-.012f*open,-6*wind+4*live+5*open);
            Bone(2,0,.004f*pulse,Mathf.Sin(age*7)*9-7*wind+9*live,1+.025f*pulse,1);
            Bone(3,0,0,(reload*18*Mathf.Sin(age*10)+6*live+3*Mathf.Sin(age*4))*strength);
            Bone(4,0,.017f*reload*Mathf.Sin(age*9)-.016f*open-.009f*hit,0,1+.025f*open,1-.05f*open);
        }
        else if(BossKind==Kind.Keeper)
        {
            float coil=stage=="Coil"?R(0,1f,phaseAge):0,release=stage=="Spread"?1-R(0,.8f,phaseAge):0,open=stage=="Recover"?R(0,.22f,phaseAge):0;
            float extend=(-.012f*coil+.027f*release)*strength;
            Bone(1,-extend,.014f*coil-.015f*release,(-9*coil+11*release+4*open)*strength,1+.04f*release,1);
            Bone(2,extend,.014f*coil-.015f*release,(9*coil-11*release-4*open)*strength,1+.04f*release,1);
            Bone(3,0,.008f*Mathf.Sin(age*3)-.018f*open-.012f*hit,0,1+.06f*coil+.10f*release+.04f*pulse,1+.07f*coil+.08f*release-.07f*open);
            Bone(4,0,.015f*coil-.025f*open,Mathf.Sin(age*3)*2+4*coil-7*release,1+.025f*release,1);
        }
        else if(BossKind==Kind.Reclaimer)
        {
            float wind=stage=="Warning"?R(0,.75f,phaseAge):0,drop=stage=="Falling"?1-R(0,.6f,phaseAge):0,brake=stage=="BrakeWindow"?R(0,.2f,phaseAge):0,open=stage=="Exposed"?R(0,.22f,phaseAge):0;
            float claws=(15*wind-18*drop+6*brake-10*open)*strength;
            Bone(1,0,.012f*wind-.012f*drop,-claws+2*Mathf.Sin(age*4));
            Bone(2,0,.012f*wind-.012f*drop,claws-2*Mathf.Sin(age*4));
            Bone(3,0,.012f*brake,(22*wind-19*drop+9*brake*Mathf.Sin(age*12))*strength);
            Bone(4,0,-.007f*hit,3*Mathf.Sin(age*5)*wind+4*drop,1+.04f*open,1+.04f*open);
        }
        else if(BossKind==Kind.Redactor)
        {
            float low=stage=="LowWarning"?R(0,.9f,phaseAge):stage=="LowSweep"?1:0,high=stage=="HighWarning"?R(0,.9f,phaseAge):stage=="HighSweep"?1:0;
            float feed=stage=="Impressions"?R(0,.3f,phaseAge):0,open=stage=="Exposed"?R(0,.3f,phaseAge):0;
            Bone(1,0,(-.026f*low+.018f*high+.008f*feed*Mathf.Sin(age*10))*strength,5*Mathf.Sin(age*5)*(low+high+feed));
            Bone(2,-.015f*feed,.008f*pulse,9*feed*Mathf.Sin(age*9)+5*low-7*high,1+.025f*feed,1);
            Bone(3,0,(-.04f*low+.035f*high+.038f*open-.009f*hit)*strength,0,1,1-.03f*low);
            Bone(4,0,-.012f*(low+high)-.008f*pulse,4*Mathf.Sin(age*7)*(1+feed),1+.02f*open,1+.08f*(low+high));
        }
        else if(BossKind==Kind.Bellwright)
        {
            var bell=(GarrisonBellwright)owner;
            float wind=stage=="ArcWarning"?R(0,.9f,phaseAge):0,swing=stage=="ArcSwing"?Mathf.Sin((R(0,bell.swingSeconds,phaseAge)-.5f)*Mathf.PI):0;
            float tune=stage=="TuneWindow"?R(0,.25f,phaseAge):0,open=stage=="Exposed"?R(0,.3f,phaseAge):0,dir=bell.LockedDirection;
            float arc=(12*wind-22*swing)*dir*strength;
            Bone(1,0,.008f*wind,6*Mathf.Sin(age*6)+12*tune*Mathf.Sin(age*10));
            Bone(2,-.009f*open,.014f*wind-.012f*hit,-arc*.42f+4*tune*Mathf.Sin(age*9));
            Bone(3,.009f*open,.014f*wind-.012f*hit,-arc*.42f-4*tune*Mathf.Sin(age*9));
            Bone(4,.015f*swing*dir,0,arc+6*tune*Mathf.Sin(age*12)+1.5f*Mathf.Sin(age*3),1+.025f*open,1);
        }
        else if(BossKind==Kind.Decanter)
        {
            var vat=(SyrupworksDecanter)owner;
            float press=stage=="Warning"?R(0,1.4f,phaseAge):stage=="Sweep"?1:0,drain=stage=="Draining"?R(0,.8f,phaseAge):0,open=stage=="Exposed"?R(0,.3f,phaseAge):0;
            float aperture=(.015f*press-.023f*drain-.027f*open)*strength;
            Bone(1,aperture,.009f*press,9*press-13*drain-15*open);
            Bone(2,-aperture,.009f*press,-9*press+13*drain+15*open);
            Bone(3,0,(vat.RaisedSweep?.018f:-.011f)*press-.012f*drain,3*vat.LockedDirection*press,1+.025f*press,1);
            Bone(4,0,-.006f*hit,2*Mathf.Sin(age*5)*press,1-.13f*press+.08f*open,1-.13f*press+.08f*open+.03f*pulse);
        }
        else if(BossKind==Kind.Brindle)
        {
            float chalk=stage=="Chalk"?R(0,1f,phaseAge):0,drop=stage=="Dropping"?1:0,open=stage=="Exposed"?R(0,.20f,phaseAge):0,yielded=stage=="Yielded"?R(0,.4f,phaseAge):0;
            Bone(1,-.014f*chalk,.025f*chalk-.016f*open-.013f*yielded,(20*chalk-9*drop-12*open-8*yielded)*strength);
            Bone(2,0,-.015f*drop-.008f*yielded,4*chalk-7*drop+4*open-5*yielded);
            Bone(3,0,.024f*drop-.012f*open,10*drop*Mathf.Sin(age*9)+4*chalk*Mathf.Sin(age*5),1+.035f*drop,1-.06f*open);
            Bone(4,0,.02f*drop-.009f*open,-4*drop+3*open,1+.025f*open,1-.04f*drop);
        }
    }
    void OnDisable(){if(source!=null)source.enabled=!(BossKind==Kind.Brindle&&PhaseName=="Locked");if(art!=null)art.enabled=false;}
}
