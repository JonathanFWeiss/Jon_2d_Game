using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using UnityEngine.U2D.Animation;

/// <summary>Preserves the NPC's original frame Animator and attack state;
/// only the render child and visual playback speed are changed. Inspections
/// use a small moving iris in their original painted gauge bezel.</summary>
public sealed class WarriorInspectorMotion : MonoBehaviour
{
    static readonly string[] WarriorNames={"Base","Cape","Sword arm","Shield","Head"};
    static readonly Vector2[] WarriorJoints={new(.5f,.5f),new(.66f,.61f),new(.23f,.39f),new(.71f,.39f),new(.48f,.59f)};
    static readonly string[] InspectNames={"Base","Left scanner arm","Right scanner arm","Left piston","Right piston","Exhaust"};
    static readonly Vector2[] InspectJoints={new(.5f,.5f),new(.205f,.63f),new(.795f,.63f),new(.30f,.30f),new(.70f,.30f),new(.67f,.76f)};
    static readonly Dictionary<Sprite,Sprite> Meshes=new();
    static Sprite irisSprite,plateSprite;
    EnemyBase owner;GroundPersuerEnemy warrior;InspectionAutomaton inspector;Animator anim;Rigidbody2D body;
    SpriteRenderer source,art,iris,plateL,plateR;SpriteSkin skin;
    Sprite lastSprite;Transform[] bones;Vector3[] rest;Vector2 dim;Vector3 irisCenter;float irisSize;
    float age,hit,phaseTime,originalSpeed,smoothedSpeed;int hp,prior=-1;bool settled;
    public bool Active=>skin!=null&&skin.enabled;
    static float R(float a,float b,float v)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,v));
    static Vector3 L(Sprite s,Vector2 p)=>(Vector3)((Vector2.Scale(s.rect.size,p)-s.pivot)/s.pixelsPerUnit);
    static Sprite Mesh(Sprite src,bool inspect)
    {
        if(Meshes.TryGetValue(src,out var found)&&found!=null)return found;
        var joints=inspect?InspectJoints:WarriorJoints;var names=inspect?InspectNames:WarriorNames;
        var m=Sprite.Create(src.texture,src.rect,src.pivot/src.rect.size,src.pixelsPerUnit,0,SpriteMeshType.FullRect);m.name=src.name+" secondary motion";
        int C=inspect?26:20,H=inspect?20:20,count=(C+1)*(H+1);
        var verts=new NativeArray<Vector3>(count,Allocator.Temp);var uvs=new NativeArray<Vector2>(count,Allocator.Temp);
        var weights=new NativeArray<BoneWeight>(count,Allocator.Temp);var tris=new NativeArray<ushort>(C*H*6,Allocator.Temp);var bind=new NativeArray<Matrix4x4>(joints.Length,Allocator.Temp);
        try
        {
            var meta=new SpriteBone[joints.Length];for(int i=0;i<joints.Length;i++){var p=i==0?Vector3.zero:L(src,joints[i]);meta[i]=new SpriteBone{name=names[i],parentId=i==0?-1:0,position=p,rotation=Quaternion.identity,length=.3f};bind[i]=Matrix4x4.Translate(-p);}
            int t=0;for(int row=0;row<=H;row++)for(int col=0;col<=C;col++)
            {
                int i=row*(C+1)+col;float x=col/(float)C,y=row/(float)H;
                verts[i]=L(src,new Vector2(x,y));uvs[i]=new((src.rect.x+x*src.rect.width)/src.texture.width,(src.rect.y+y*src.rect.height)/src.texture.height);
                if(col<C&&row<H){int b=i+C+1;tris[t++]=(ushort)i;tris[t++]=(ushort)(i+1);tris[t++]=(ushort)(b+1);tris[t++]=(ushort)(b+1);tris[t++]=(ushort)b;tris[t++]=(ushort)i;}
                float a,bw,c,d,e=0;
                if(inspect)
                {
                    a=(1-R(.16f,.36f,x))*R(.20f,.34f,y)*(1-R(.75f,.87f,y));bw=R(.64f,.84f,x)*R(.20f,.34f,y)*(1-R(.75f,.87f,y));
                    c=(1-R(.33f,.45f,x))*(1-R(.15f,.34f,y))*R(.13f,.22f,x);d=R(.55f,.67f,x)*(1-R(.15f,.34f,y))*(1-R(.78f,.88f,x));
                    e=R(.56f,.66f,x)*(1-R(.74f,.79f,x))*R(.74f,.9f,y);
                }
                else
                {
                    a=R(.70f,.86f,x)*R(.42f,.54f,y)*(1-R(.69f,.82f,y));
                    bw=(1-R(.19f,.27f,x))*R(.38f,.47f,y);
                    c=R(.54f,.65f,x)*(1-R(.83f,.89f,x))*R(.27f,.36f,y)*(1-R(.49f,.59f,y));
                    d=R(.28f,.35f,x)*(1-R(.57f,.67f,x))*R(.47f,.59f,y)*.38f;
                }
                int b1=1;float w=a;if(bw>w){w=bw;b1=2;}if(c>w){w=c;b1=3;}if(d>w){w=d;b1=4;}if(e>w){w=e;b1=5;}
                weights[i]=new BoneWeight{boneIndex0=b1,weight0=w,boneIndex1=0,weight1=1-w};
            }
            m.SetVertexCount(count);m.SetVertexAttribute(VertexAttribute.Position,verts);m.SetVertexAttribute(VertexAttribute.TexCoord0,uvs);m.SetIndices(tris);m.SetBones(meta);m.SetBindPoses(bind);m.SetVertexAttribute(VertexAttribute.BlendWeight,weights);
        }
        finally{verts.Dispose();uvs.Dispose();weights.Dispose();tris.Dispose();bind.Dispose();}
        Meshes[src]=m;return m;
    }
    static Sprite Iris()
    {
        if(irisSprite!=null)return irisSprite;
        const int n=28;var t=new Texture2D(n,n,TextureFormat.RGBA32,false){name="Original inspection aperture",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        var pixels=new Color32[n*n];for(int y=0;y<n;y++)for(int x=0;x<n;x++)
        {
            float dx=x-13.5f,dy=y-13.5f,r=Mathf.Sqrt(dx*dx+dy*dy);if(r>13)continue;
            Color32 c=r>11?new(42,54,54,255):r>9.5f?new(205,154,81,255):new(29,51,57,255);
            if(r<8.5f)c=new Color32((byte)(70+6*Mathf.Max(0,8-r)),(byte)(138+8*Mathf.Max(0,8-r)),(byte)(146+7*Mathf.Max(0,8-r)),255);
            if(r<3)c=new Color32(245,252,214,255);if(r>11&&Mathf.Abs(dx)<1.1f)c=new Color32(246,204,139,255);pixels[y*n+x]=c;
        }
        t.SetPixels32(pixels);t.Apply(false,true);irisSprite=Sprite.Create(t,new Rect(0,0,n,n),new Vector2(.5f,.5f),n);return irisSprite;
    }
    static Sprite Plate()
    {
        if(plateSprite!=null)return plateSprite;
        const int w=13,h=24;var t=new Texture2D(w,h,TextureFormat.RGBA32,false){name="Original sliding optical shutter",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        var px=new Color32[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++)
        {
            float dy=(y-(h-1)*.5f)/((h-1)*.5f),dx=(x-(w-1)*.5f)/((w-1)*.5f);if(dx*dx*.62f+dy*dy>1)continue;
            px[y*w+x]=x<2||x>w-3?new Color32(183,132,70,255):y<2||y>h-3?new Color32(94,64,43,255):new Color32(39,56,55,255);
        }
        t.SetPixels32(px);t.Apply(false,true);plateSprite=Sprite.Create(t,new Rect(0,0,w,h),new Vector2(.5f,.5f),h);return plateSprite;
    }
    public static void Install(GroundPersuerEnemy e)
    {
        var sr=e.GetComponent<SpriteRenderer>();var a=e.GetComponent<Animator>();
        if(e.GetType()!=typeof(GroundPersuerEnemy)||a==null||sr==null||sr.sprite==null||sr.sprite.name.IndexOf("Pancake",System.StringComparison.OrdinalIgnoreCase)<0)return;
        Attach(e,sr,e,a,null);
    }
    public static void Install(InspectionAutomaton e,SpriteRenderer sr){if(sr!=null&&sr.sprite!=null)Attach(e,sr,null,null,e);}
    static void Attach(EnemyBase e,SpriteRenderer src,GroundPersuerEnemy warrior,Animator animator,InspectionAutomaton inspector)
    {
        var m=e.gameObject.AddComponent<WarriorInspectorMotion>();m.owner=e;m.source=src;m.warrior=warrior;m.anim=animator;m.inspector=inspector;m.body=e.GetComponent<Rigidbody2D>();m.hp=e.hp;m.originalSpeed=animator==null?1:animator.speed;
        var child=new GameObject(inspector!=null?"Articulated inspector":"Articulated warrior");child.transform.SetParent(src.transform,false);
        var render=child.AddComponent<SpriteRenderer>();render.sharedMaterial=src.sharedMaterial;render.sortingLayerID=src.sortingLayerID;render.sortingOrder=src.sortingOrder;render.color=src.color;m.art=render;
        var joints=inspector!=null?InspectJoints:WarriorJoints;var names=inspector!=null?InspectNames:WarriorNames;
        m.bones=new Transform[joints.Length];m.rest=new Vector3[joints.Length];
        for(int i=0;i<joints.Length;i++){var b=new GameObject(names[i]).transform;b.SetParent(i==0?child.transform:m.bones[0],false);m.bones[i]=b;}
        m.skin=child.AddComponent<SpriteSkin>();m.skin.autoRebind=false;m.skin.SetRootBone(m.bones[0]);
        if(!m.Frame(src.sprite)){Destroy(child);m.enabled=false;return;}src.enabled=false;
        if(inspector!=null)
        {
            m.irisCenter=L(src.sprite,new Vector2(.5f,.616f));m.irisSize=m.dim.x*.086f;
            m.iris=m.Layer("Inspector glowing aperture",Iris(),1);m.plateL=m.Layer("Left optical shutter",Plate(),2);m.plateR=m.Layer("Right optical shutter",Plate(),2);
        }
    }
    SpriteRenderer Layer(string name,Sprite sprite,int order)
    {
        var obj=new GameObject(name);obj.transform.SetParent(art.transform,false);var sr=obj.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sharedMaterial=source.sharedMaterial;sr.sortingLayerID=source.sortingLayerID;sr.sortingOrder=source.sortingOrder+order;return sr;
    }
    bool Frame(Sprite original)
    {
        if(original==null)return false;lastSprite=original;dim=original.rect.size/original.pixelsPerUnit;
        var joints=inspector!=null?InspectJoints:WarriorJoints;
        for(int i=0;i<joints.Length;i++){rest[i]=i==0?Vector3.zero:L(original,joints[i]);bones[i].localPosition=rest[i];}
        art.sprite=Mesh(original,inspector!=null);
        return skin.SetBoneTransforms(bones)==SpriteSkinState.Ready;
    }
    void LateUpdate()
    {
        if(!Active||!owner||Time.timeScale<=0)return;
        if(source.sprite!=lastSprite&&!Frame(source.sprite)){source.enabled=true;art.enabled=false;enabled=false;return;}
        source.enabled=false;art.enabled=true;art.sharedMaterial=source.sharedMaterial;art.color=source.color;art.transform.localScale=new Vector3(source.flipX?-1:1,source.flipY?-1:1,1);
        age+=Time.deltaTime;if(owner.hp<hp)hit=1;hp=owner.hp;hit=Mathf.MoveTowards(hit,0,Time.deltaTime*6);
        if(inspector!=null)Inspect();else Walk();
    }
    void Walk()
    {
        float actual=Mathf.Abs(body.linearVelocity.x);smoothedSpeed=Mathf.Lerp(smoothedSpeed,actual,Time.deltaTime*12);
        float pace=Mathf.Clamp(smoothedSpeed/Mathf.Max(.5f,warrior.moveSpeed),0f,1.65f);
        bool still=smoothedSpeed<.10f||Mathf.Abs(body.linearVelocity.y)>2.5f;
        if(still&&!settled)
        {
            var info=anim.GetCurrentAnimatorStateInfo(0);if(info.fullPathHash!=0)anim.Play(info.fullPathHash,0,0f);settled=true;
        }
        if(!still)settled=false;
        anim.speed=still?0f:originalSpeed*Mathf.Clamp(pace,.35f,1.6f);
        float step=anim.GetCurrentAnimatorStateInfo(0).normalizedTime*2f*Mathf.PI;
        bones[1].localRotation=Quaternion.Euler(0,0,5f*Mathf.Sin(age*5.2f)-8f*pace+6f*Mathf.Sin(step)*pace);
        bones[1].localScale=new Vector3(1+.07f*pace,1-.055f*pace,1);
        bones[2].localRotation=Quaternion.Euler(0,0,4f*Mathf.Sin(step+.6f)*pace+7f*hit);
        bones[3].localRotation=Quaternion.Euler(0,0,-3f*Mathf.Sin(step+.6f)*pace-8f*hit);
        bones[4].localPosition=rest[4]+Vector3.up*dim.y*(.007f*Mathf.Sin(age*3.3f)-.015f*hit);
    }
    void Inspect()
    {
        int state=(int)inspector.Stage;if(state!=prior){prior=state;phaseTime=0;}phaseTime+=Time.deltaTime;
        float wind=state==1?R(0,1f,phaseTime):0,pulse=state==2?1:0,opened=state==3?R(0,.18f,phaseTime):0,shake=Mathf.Sin(age*34f)*pulse;
        float arm=wind*.75f+pulse;
        bones[1].localRotation=Quaternion.Euler(0,0,-14f*arm+18f*opened+2f*shake);
        bones[2].localRotation=Quaternion.Euler(0,0,14f*arm-18f*opened-2f*shake);
        bones[3].localPosition=rest[3]+Vector3.up*dim.y*(.02f*arm);
        bones[4].localPosition=rest[4]+Vector3.up*dim.y*(.02f*arm);
        bones[5].localScale=new Vector3(1,1+.10f*wind+.14f*pulse,1);
        iris.transform.localPosition=irisCenter;iris.transform.localScale=Vector3.one*(irisSize*(1+.06f*wind+.10f*pulse));
        iris.color=state==1?Color.Lerp(new Color(.8f,.7f,.3f),Color.white,.5f+.5f*Mathf.Sin(age*16)):state==2?new Color(1,.48f,.22f):state==3?new Color(.62f,1f,.84f):new Color(.64f,.83f,.88f);
        float gap=irisSize*(.14f+.12f*wind+.07f*pulse+.32f*opened);
        plateL.transform.localPosition=irisCenter+Vector3.left*gap;plateR.transform.localPosition=irisCenter+Vector3.right*gap;
        plateL.transform.localScale=plateR.transform.localScale=new Vector3(irisSize*.73f,irisSize*.82f,1);
        plateL.transform.localRotation=Quaternion.Euler(0,0,12f*opened);plateR.transform.localRotation=Quaternion.Euler(0,0,-12f*opened);
        plateL.enabled=plateR.enabled=opened<.98f;iris.sharedMaterial=source.sharedMaterial;plateL.sharedMaterial=source.sharedMaterial;plateR.sharedMaterial=source.sharedMaterial;
    }
    void OnDisable(){if(source!=null)source.enabled=true;if(art!=null)art.enabled=false;if(anim!=null)anim.speed=originalSpeed;}
}
