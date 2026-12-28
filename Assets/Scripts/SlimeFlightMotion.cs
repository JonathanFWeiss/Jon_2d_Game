using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using UnityEngine.U2D.Animation;

/// <summary>Original painted slime and jetpack art animated in local render space;
/// the surface adhesion, velocity, flight state machine and hitboxes stay authoritative.</summary>
public sealed class SlimeFlightMotion : MonoBehaviour
{
    static readonly Dictionary<Sprite,Sprite> Meshes=new();
    static readonly string[] SlimeNames={"Body","Leading skirt","Crown","Trailing sheet","Surface skirt"};
    static readonly Vector2[] SlimeJoints={new(.5f,.5f),new(.20f,.15f),new(.34f,.24f),new(.61f,.30f),new(.46f,.12f)};
    static readonly string[] FlightNames={"Body","Near exhaust","Far exhaust","Cape","Near boot","Far boot"};
    static readonly Vector2[] FlightJoints={new(.5f,.5f),new(.086f,.35f),new(.64f,.27f),new(.74f,.61f),new(.28f,.25f),new(.46f,.25f)};
    SpriteRenderer source,art; SpriteSkin skin; EnemyBase owner; RocketPack flight; PancakeKingFlight king; PancakeKingFlight.EncounterStage lastKingState; float kingAge;
    Rigidbody2D body; Transform[] bones; Vector3[] rest; Vector2 dim;
    Vector2 previous; float distance,clock,hit,speed; int hp;
    public bool Active=>skin!=null&&skin.enabled;
    static float Ramp(float a,float b,float v)=>Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(a,b,v));
    static Vector3 Local(Sprite s,Vector2 p)=>(Vector3)((Vector2.Scale(s.rect.size,p)-s.pivot)/s.pixelsPerUnit);
    static Sprite Build(Sprite src,bool rocket)
    {
        var joints=rocket?FlightJoints:SlimeJoints;var names=rocket?FlightNames:SlimeNames;
        var mesh=Sprite.Create(src.texture,src.rect,src.pivot/src.rect.size,src.pixelsPerUnit,0,SpriteMeshType.FullRect);mesh.name=src.name+" live skin";
        const int C=32,R=22;int n=(C+1)*(R+1);
        var pos=new NativeArray<Vector3>(n,Allocator.Temp);var uv=new NativeArray<Vector2>(n,Allocator.Temp);
        var weight=new NativeArray<BoneWeight>(n,Allocator.Temp);var tris=new NativeArray<ushort>(C*R*6,Allocator.Temp);
        var bind=new NativeArray<Matrix4x4>(joints.Length,Allocator.Temp);
        try
        {
            var metadata=new SpriteBone[joints.Length];
            for(int i=0;i<joints.Length;i++)
            {
                var p=i==0?Vector3.zero:Local(src,joints[i]);
                metadata[i]=new SpriteBone{name=names[i],parentId=i==0?-1:0,position=p,rotation=Quaternion.identity,length=.2f};
                bind[i]=Matrix4x4.Translate(-p);
            }
            int t=0;for(int iy=0;iy<=R;iy++)for(int ix=0;ix<=C;ix++)
            {
                int i=iy*(C+1)+ix;float x=ix/(float)C,y=iy/(float)R;
                pos[i]=Local(src,new Vector2(x,y));uv[i]=new((src.rect.x+x*src.rect.width)/src.texture.width,(src.rect.y+y*src.rect.height)/src.texture.height);
                if(ix<C&&iy<R){int b=i+C+1;tris[t++]=(ushort)i;tris[t++]=(ushort)(i+1);tris[t++]=(ushort)(b+1);tris[t++]=(ushort)(b+1);tris[t++]=(ushort)b;tris[t++]=(ushort)i;}
                float a,bw,c,d,e=0;
                if(rocket)
                {
                    a=(1-Ramp(.145f,.20f,x))*(1-Ramp(.24f,.36f,y));
                    bw=Ramp(.55f,.60f,x)*(1-Ramp(.70f,.76f,x))*(1-Ramp(.23f,.29f,y));
                    c=Ramp(.73f,.82f,x)*Ramp(.15f,.30f,y)*(1-Ramp(.68f,.82f,y));
                    d=Ramp(.17f,.23f,x)*(1-Ramp(.32f,.37f,x))*(1-Ramp(.19f,.30f,y));
                    e=Ramp(.35f,.41f,x)*(1-Ramp(.49f,.56f,x))*(1-Ramp(.20f,.30f,y));
                }
                else
                {
                    // Preserve the ground-contact bottom edge. The wave travels
                    // through the leading skirt, body and trailing syrup taper.
                    a=(1-Ramp(.19f,.37f,x))*Ramp(0,.14f,y)*(1-Ramp(.36f,.55f,y));
                    bw=Ramp(.12f,.22f,x)*(1-Ramp(.49f,.62f,x))*Ramp(.18f,.38f,y);
                    c=Ramp(.48f,.74f,x)*Ramp(.035f,.18f,y);
                    d=Ramp(.22f,.38f,x)*(1-Ramp(.58f,.76f,x))*Ramp(.015f,.10f,y)*(1-Ramp(.22f,.37f,y));
                }
                int best=1;float w=a;if(bw>w){best=2;w=bw;}if(c>w){best=3;w=c;}if(d>w){best=4;w=d;}if(e>w){best=5;w=e;}
                weight[i]=new BoneWeight{boneIndex0=best,weight0=w,boneIndex1=0,weight1=1-w};
            }
            mesh.SetVertexCount(n);mesh.SetVertexAttribute(VertexAttribute.Position,pos);mesh.SetVertexAttribute(VertexAttribute.TexCoord0,uv);mesh.SetIndices(tris);
            mesh.SetBones(metadata);mesh.SetBindPoses(bind);mesh.SetVertexAttribute(VertexAttribute.BlendWeight,weight);
        }
        finally{pos.Dispose();uv.Dispose();weight.Dispose();tris.Dispose();bind.Dispose();}
        return mesh;
    }
    public static void Install(PancakeKingFlight e,SpriteRenderer art)=>InstallInternal(e,art,null,e);
    public static void Install(RocketPack e)=>InstallInternal(e,e.GetComponent<SpriteRenderer>(),e);
    public static void Install(StickyCrawlerEnemy e)
    {
        var render=e.GetComponentInChildren<SpriteRenderer>();
        if(render!=null&&render.sprite!=null&&render.sprite.name.IndexOf("syrup_slime",System.StringComparison.OrdinalIgnoreCase)>=0)InstallInternal(e,render,null);
    }
    static void InstallInternal(EnemyBase e,SpriteRenderer source,RocketPack rocket,PancakeKingFlight king=null)
    {
        if(source==null||source.sprite==null)return;
        var orig=source.sprite;bool rocketArt=rocket!=null||king!=null;
        if(!Meshes.TryGetValue(orig,out var mesh)||mesh==null){mesh=Build(orig,rocketArt);Meshes[orig]=mesh;}
        var motion=e.gameObject.AddComponent<SlimeFlightMotion>();motion.source=source;motion.owner=e;motion.flight=rocket;motion.king=king;
        motion.body=e.GetComponent<Rigidbody2D>();motion.hp=e.hp;motion.previous=e.transform.position;motion.dim=orig.rect.size/orig.pixelsPerUnit;
        var obj=new GameObject(rocketArt?"Articulated rocket art":"Articulated syrup art");obj.transform.SetParent(source.transform,false);
        motion.art=obj.AddComponent<SpriteRenderer>();motion.art.sprite=mesh;motion.art.sharedMaterial=source.sharedMaterial;motion.art.sortingLayerID=source.sortingLayerID;motion.art.sortingOrder=source.sortingOrder;motion.art.color=source.color;
        obj.transform.localScale=new Vector3(source.flipX?-1:1,source.flipY?-1:1,1);
        var joints=rocketArt?FlightJoints:SlimeJoints;var names=rocketArt?FlightNames:SlimeNames;
        motion.bones=new Transform[joints.Length];motion.rest=new Vector3[joints.Length];
        for(int i=0;i<joints.Length;i++)
        {
            var b=new GameObject(names[i]).transform;b.SetParent(i==0?obj.transform:motion.bones[0],false);
            b.localPosition=i==0?Vector3.zero:Local(orig,joints[i]);motion.bones[i]=b;motion.rest[i]=b.localPosition;
        }
        var skin=obj.AddComponent<SpriteSkin>();skin.autoRebind=false;skin.SetRootBone(motion.bones[0]);
        if(skin.SetBoneTransforms(motion.bones)!=SpriteSkinState.Ready){Destroy(obj);motion.enabled=false;return;}
        motion.skin=skin;source.enabled=false;
    }
    void LateUpdate()
    {
        if(!Active||!owner||Time.timeScale<=0)return;
        source.enabled=false;art.sharedMaterial=source.sharedMaterial;art.color=source.color;
        art.transform.localScale=new Vector3(source.flipX?-1:1,source.flipY?-1:1,1);
        var now=(Vector2)owner.transform.position;float dt=Mathf.Max(.001f,Time.deltaTime);
        float travel=Vector2.Distance(now,previous);previous=now;
        // Ignore transitions/reset jumps in distance-based surface motion.
        if(travel>2f)travel=0;
        speed=Mathf.Lerp(speed,travel/dt,Mathf.Clamp01(dt*14));distance+=travel;clock+=dt;
        if(owner.hp<hp)hit=1;hp=owner.hp;hit=Mathf.MoveTowards(hit,0,dt*6);
        if(king!=null)KingPose();else if(flight!=null)FlightPose();else SlimePose();
    }
    void SlimePose()
    {
        float pace=Mathf.Clamp01(speed/Mathf.Max(.1f,owner.moveSpeed)),cycle=distance*6.5f;
        float front=Mathf.Sin(cycle),crest=Mathf.Sin(cycle-1.3f),tail=Mathf.Sin(cycle-2.7f),idle=Mathf.Sin(clock*2.8f);
        bones[1].localPosition=rest[1]+new Vector3(dim.x*.07f*front*pace,dim.y*.034f*Mathf.Max(0,front)*pace,0);
        bones[1].localScale=new Vector3(1+.13f*front*pace,1-.08f*front*pace,1);
        bones[2].localPosition=rest[2]+new Vector3(dim.x*.035f*crest*pace,dim.y*(.045f*crest*pace+.012f*idle-.025f*hit),0);
        bones[2].localScale=new Vector3(1-.09f*crest*pace,1+.14f*crest*pace+.025f*idle-.13f*hit,1);
        bones[3].localPosition=rest[3]+new Vector3(dim.x*.075f*tail*pace,dim.y*.065f*Mathf.Max(0,tail)*pace,0);
        bones[3].localRotation=Quaternion.Euler(0,0,9f*tail*pace);
        bones[4].localScale=new Vector3(1+.09f*front*pace,1-.25f*hit,1);
    }
    void FlightPose()
    {
        float aim=flight.VisualAiming?Ramp(0,1,flight.VisualAimProgress):0f;
        float thrust=flight.VisualCharging?Mathf.Clamp01(body.linearVelocity.magnitude/Mathf.Max(.1f,flight.maxChargeSpeed)):0f;
        float load=Mathf.Clamp01(body.linearVelocity.magnitude/Mathf.Max(.1f,flight.maxChargeSpeed));
        float pulse=Mathf.Sin(clock*51),pulse2=Mathf.Sin(clock*43+1.3f);
        bones[1].localScale=new Vector3(1+.06f*pulse,1+.46f*thrust-.32f*aim+.12f*pulse,1);
        bones[2].localScale=new Vector3(1+.09f*pulse2,1+.48f*thrust-.30f*aim+.13f*pulse2,1);
        bones[1].localRotation=Quaternion.Euler(0,0,4f*pulse);bones[2].localRotation=Quaternion.Euler(0,0,4f*pulse2);
        bones[3].localRotation=Quaternion.Euler(0,0,-8f*load-12f*thrust+5f*Mathf.Sin(clock*8));
        bones[3].localScale=new Vector3(1+.11f*thrust,1-.10f*thrust,1);
        bones[4].localRotation=Quaternion.Euler(0,0,10f*aim-14f*thrust+3f*Mathf.Sin(clock*5)+6f*hit);
        bones[5].localRotation=Quaternion.Euler(0,0,-8f*aim+11f*thrust-3f*Mathf.Sin(clock*5)-6f*hit);
    }
    // The king reuses the original rocket harness painting, but its real
    // arena phases have unique flame/cape posture and grounding response.
    void KingPose()
    {
        var state=king.Stage;
        if(state!=lastKingState){lastKingState=state;kingAge=0;}kingAge+=Time.deltaTime;
        bool grounded=state==PancakeKingFlight.EncounterStage.Grounded,crash=state==PancakeKingFlight.EncounterStage.Crashing;
        float warning=state==PancakeKingFlight.EncounterStage.Warning?Ramp(0,.9f,kingAge):0;
        float burst=state==PancakeKingFlight.EncounterStage.Exhaust?1f:0f;
        float cold=grounded?1f:crash?Ramp(0,.4f,kingAge):0f;
        float pulse=Mathf.Sin(clock*43),pulse2=Mathf.Sin(clock*39+1.7f);
        float heat=(1+.52f*burst+.16f*warning)*(1-.94f*cold);
        bones[1].localScale=new Vector3(1+.08f*pulse*(1-cold),Mathf.Max(.04f,heat+.11f*pulse*(1-cold)),1);
        bones[2].localScale=new Vector3(1+.10f*pulse2*(1-cold),Mathf.Max(.04f,heat+.13f*pulse2*(1-cold)),1);
        bones[1].localRotation=Quaternion.Euler(0,0,5f*pulse*(1-cold));bones[2].localRotation=Quaternion.Euler(0,0,-5f*pulse2*(1-cold));
        bones[3].localRotation=Quaternion.Euler(0,0,-18f*burst+9f*warning+13f*cold+7f*Mathf.Sin(clock*7)*(1-cold));
        bones[3].localScale=new Vector3(1+.13f*burst,1-.1f*burst,1);
        bones[4].localRotation=Quaternion.Euler(0,0,13f*warning-19f*burst+16f*(crash?1f:0f)+3f*Mathf.Sin(clock*5)*(1-cold)+6f*hit);
        bones[5].localRotation=Quaternion.Euler(0,0,-12f*warning+16f*burst-12f*(crash?1f:0f)-4f*Mathf.Sin(clock*5)*(1-cold)-6f*hit);
        bones[0].localRotation=Quaternion.Euler(0,0,crash?Mathf.Sin(kingAge*21)*5f:grounded?-2.5f:0);
    }

    void OnDisable(){if(source!=null)source.enabled=true;if(art!=null)art.enabled=false;}
    void OnEnable(){if(Active&&art!=null)art.enabled=true;}
}
