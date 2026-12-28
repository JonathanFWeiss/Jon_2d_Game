using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using UnityEngine.U2D.Animation;

/// <summary>Only the authored First Stack Captain variant is affected. Its
/// original hand-authored walk/attack clips contain no gameplay animation
/// events. Sample their frames according to the actual combat window,
/// with separate helmet plume and weighted body follow-through.</summary>
public sealed class FirstStackCaptainMotion : MonoBehaviour
{
    static readonly string[] Names={"Base","Helmet plume","Upper stack","Rear boot","Front boot"};
    static readonly Vector2[] Joints={new(.5f,.5f),new(.36f,.77f),new(.43f,.51f),new(.25f,.29f),new(.53f,.29f)};
    static readonly Dictionary<Sprite,Sprite> Meshes=new();
    static readonly int Stand=Animator.StringToHash("Base Layer.StackWarriorStand"),Walk=Animator.StringToHash("Base Layer.StackWarriorWalk"),Attack=Animator.StringToHash("Base Layer.StackWarriorAttack");
    BossBase boss;FirstStackCaptainRules rules;Rigidbody2D body;Animator anim;
    SpriteRenderer source,art;SpriteSkin skin;Sprite lastSprite;
    Transform[] bones;Vector3[] rest;Vector2 dim;float age,distance,hit,originalSpeed;int hp,lastHash=-1,lastFrame=-1;
    public bool Active=>skin!=null&&skin.enabled;
    public int VisualFrame=>lastFrame;
    public string VisualClip=>lastHash==Attack?"Attack":lastHash==Walk?"Walk":"Stand";
    static float R(float a,float b,float v)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,v));
    static Vector3 L(Sprite s,Vector2 p)=>(Vector3)((Vector2.Scale(s.rect.size,p)-s.pivot)/s.pixelsPerUnit);
    static Sprite Mesh(Sprite src)
    {
        if(Meshes.TryGetValue(src,out var old)&&old!=null)return old;
        var m=Sprite.Create(src.texture,src.rect,src.pivot/src.rect.size,src.pixelsPerUnit,0,SpriteMeshType.FullRect);m.name=src.name+" captain secondary art";
        const int C=24,H=20;int count=(C+1)*(H+1);var verts=new NativeArray<Vector3>(count,Allocator.Temp);var uv=new NativeArray<Vector2>(count,Allocator.Temp);var weights=new NativeArray<BoneWeight>(count,Allocator.Temp);var tris=new NativeArray<ushort>(C*H*6,Allocator.Temp);var binds=new NativeArray<Matrix4x4>(Names.Length,Allocator.Temp);
        try
        {
            var meta=new SpriteBone[Names.Length];for(int i=0;i<Names.Length;i++){var p=i==0?Vector3.zero:L(src,Joints[i]);meta[i]=new SpriteBone{name=Names[i],parentId=i==0?-1:0,position=p,rotation=Quaternion.identity,length=.3f};binds[i]=Matrix4x4.Translate(-p);}
            int k=0;for(int row=0;row<=H;row++)for(int col=0;col<=C;col++)
            {
                int i=row*(C+1)+col;float x=col/(float)C,y=row/(float)H;verts[i]=L(src,new Vector2(x,y));uv[i]=new((src.rect.x+x*src.rect.width)/src.texture.width,(src.rect.y+y*src.rect.height)/src.texture.height);
                if(row<H&&col<C){int q=i+C+1;tris[k++]=(ushort)i;tris[k++]=(ushort)(i+1);tris[k++]=(ushort)(q+1);tris[k++]=(ushort)(q+1);tris[k++]=(ushort)q;tris[k++]=(ushort)i;}
                float crest=R(.10f,.20f,x)*(1-R(.40f,.53f,x))*R(.63f,.76f,y);
                float body=R(.14f,.22f,x)*(1-R(.49f,.60f,x))*R(.36f,.49f,y)*(1-R(.67f,.78f,y))*.55f;
                float rear=R(.11f,.17f,x)*(1-R(.29f,.38f,x))*(1-R(.27f,.36f,y));float front=R(.42f,.49f,x)*(1-R(.58f,.65f,x))*(1-R(.27f,.36f,y));
                int b=1;float w=crest;if(body>w){w=body;b=2;}if(rear>w){w=rear;b=3;}if(front>w){w=front;b=4;}
                weights[i]=new BoneWeight{boneIndex0=b,weight0=w,boneIndex1=0,weight1=1-w};
            }
            m.SetVertexCount(count);m.SetVertexAttribute(VertexAttribute.Position,verts);m.SetVertexAttribute(VertexAttribute.TexCoord0,uv);m.SetIndices(tris);m.SetBones(meta);m.SetBindPoses(binds);m.SetVertexAttribute(VertexAttribute.BlendWeight,weights);
        }
        finally{verts.Dispose();uv.Dispose();weights.Dispose();tris.Dispose();binds.Dispose();}
        Meshes[src]=m;return m;
    }
    public static void Install(BossBase boss,FirstStackCaptainRules rules)
    {
        var a=boss.GetComponent<Animator>();var sr=boss.GetComponent<SpriteRenderer>();
        if(a==null||sr==null||sr.sprite==null||!a.HasState(0,Stand)||!a.HasState(0,Walk)||!a.HasState(0,Attack))return;
        var m=boss.gameObject.AddComponent<FirstStackCaptainMotion>();m.boss=boss;m.rules=rules;m.anim=a;m.source=sr;m.body=boss.GetComponent<Rigidbody2D>();m.hp=boss.hp;m.originalSpeed=a.speed;
        var obj=new GameObject("Articulated First Stack art");obj.transform.SetParent(sr.transform,false);
        m.art=obj.AddComponent<SpriteRenderer>();m.art.sharedMaterial=sr.sharedMaterial;m.art.sortingLayerID=sr.sortingLayerID;m.art.sortingOrder=sr.sortingOrder;m.art.color=sr.color;
        m.bones=new Transform[Names.Length];m.rest=new Vector3[Names.Length];
        for(int i=0;i<Names.Length;i++){var b=new GameObject(Names[i]).transform;b.SetParent(i==0?obj.transform:m.bones[0],false);m.bones[i]=b;}
        m.skin=obj.AddComponent<SpriteSkin>();m.skin.autoRebind=false;m.skin.SetRootBone(m.bones[0]);
        if(!m.Frame(sr.sprite)){Destroy(obj);m.enabled=false;return;}sr.enabled=false;
    }
    bool Frame(Sprite src)
    {
        if(src==null)return false;lastSprite=src;dim=src.rect.size/src.pixelsPerUnit;
        for(int i=0;i<Names.Length;i++){rest[i]=i==0?Vector3.zero:L(src,Joints[i]);bones[i].localPosition=rest[i];}
        art.sprite=Mesh(src);return skin.SetBoneTransforms(bones)==SpriteSkinState.Ready;
    }
    void LateUpdate()
    {
        if(!Active||!boss||Time.timeScale<=0)return;
        age+=Time.deltaTime;distance+=Mathf.Abs(body.linearVelocity.x)*Time.deltaTime;
        if(boss.hp<hp)hit=1;hp=boss.hp;hit=Mathf.MoveTowards(hit,0,Time.deltaTime*6);
        var phase=boss.CurrentState;float elapsed=boss.CurrentStateElapsed;
        bool swing=phase==BossBase.BossBehaviorState.Attack,live=swing&&rules.ContactWindowLive;
        bool charge=phase==BossBase.BossBehaviorState.GroundCharge,jump=phase==BossBase.BossBehaviorState.JumpAttack,resting=phase==BossBase.BossBehaviorState.Recovery;
        int hash=Stand,frame=0;
        if(swing)
        {
            hash=Attack;
            // Actual .55s wound-up guard opens the real attack collider.
            // The first seven original art frames raise the weapon; active
            // frames eight through fourteen release and follow through.
            frame=live?8+Mathf.FloorToInt(6*R(0,.42f,elapsed-rules.VisualSwingWindup)):Mathf.Min(7,Mathf.FloorToInt(8*Mathf.Clamp01(elapsed/Mathf.Max(.01f,rules.VisualSwingWindup))));
        }
        else if(charge){hash=Walk;frame=Mathf.FloorToInt(distance*5f)%25;}
        else if(jump){hash=Walk;frame=body.linearVelocity.y>1?2:body.linearVelocity.y<-1?7:4;}
        // Original root Animator only binds sprites. Prevent automatic
        // visual drift; it cannot drive attack physics or phase timing.
        anim.speed=0;
        if(hash!=lastHash||frame!=lastFrame)
        {
            anim.Play(hash,0,hash==Stand?0:(frame+.15f)/25f);anim.Update(0);lastHash=hash;lastFrame=frame;
        }
        if(source.sprite!=lastSprite&&!Frame(source.sprite)){source.enabled=true;art.enabled=false;enabled=false;return;}
        art.sharedMaterial=source.sharedMaterial;art.color=source.color;source.enabled=false;art.enabled=true;art.transform.localScale=new Vector3(source.flipX?-1:1,source.flipY?-1:1,1);
        float wind=swing&&!live?R(0,rules.VisualSwingWindup,elapsed):0,follow=live?1-R(0,.42f,elapsed-rules.VisualSwingWindup):0;
        float recovery=resting?1-R(0,.75f,elapsed):0;
        float stride=charge?Mathf.Sin(distance*5.5f):0,strength=boss.CurrentPhaseIndex==1?1.15f:1f;
        bones[1].localRotation=Quaternion.Euler(0,0,(6f*Mathf.Sin(age*5)-15f*wind+22f*follow-19f*(charge?1:0)+9f*stride)*strength);
        bones[1].localScale=new Vector3(1+.08f*(charge?1:0),1-.08f*follow,1);
        bones[2].localPosition=rest[2]+Vector3.up*dim.y*(.012f*Mathf.Sin(age*3)+.03f*wind-.032f*recovery-.025f*hit);
        bones[2].localScale=new Vector3(1+.05f*recovery,1+.06f*wind-.1f*recovery,1);
        bones[3].localRotation=Quaternion.Euler(0,0,7f*stride-8f*recovery);
        bones[4].localRotation=Quaternion.Euler(0,0,-7f*stride+8f*recovery);
    }
    void OnDisable(){if(source!=null)source.enabled=true;if(art!=null)art.enabled=false;if(anim!=null)anim.speed=originalSpeed;}
}
