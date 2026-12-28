using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using UnityEngine.U2D.Animation;

/// <summary>Uses original down/up Animator sprites. The visible inhalation,
/// bracing, shout and relaxation follow the existing real shout clock;
/// no wind or collision logic lives here.</summary>
public sealed class ShouterMotion : MonoBehaviour
{
    sealed class Rig {public SpriteRenderer art;public SpriteSkin skin;public Transform[] bones;public Vector3[] rest;public Vector2 dim;public Vector3 anchor;public float fit=1;}
    static readonly string[] Names={"Base","Chest","Sword arm","Free fist","Cape","Butter"};
    static readonly Vector2[] Down={new(.5f,.5f),new(.50f,.19f),new(.36f,.18f),new(.62f,.19f),new(.66f,.31f),new(.50f,.51f)};
    static readonly Vector2[] Up={new(.5f,.5f),new(.48f,.19f),new(.35f,.27f),new(.60f,.32f),new(.65f,.31f),new(.49f,.51f)};
    static readonly Dictionary<Sprite,Sprite> Meshes=new();
    Shouter owner;SpriteRenderer source;Rig down,up,active;int hp;float age,hit;
    public bool IsReady=>down!=null&&down.skin!=null&&down.skin.enabled;
    static float R(float a,float b,float v)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,v));
    static bool Raised(Sprite s)=>s!=null&&s.name.IndexOf("Shouter-Up",System.StringComparison.OrdinalIgnoreCase)>=0;
    static Vector3 Local(Sprite s,Vector2 p)=>(Vector3)((Vector2.Scale(s.rect.size,p)-s.pivot)/s.pixelsPerUnit);
    static Sprite Mesh(Sprite src,bool shouting)
    {
        if(Meshes.TryGetValue(src,out var existing)&&existing!=null)return existing;
        var mesh=Sprite.Create(src.texture,src.rect,src.pivot/src.rect.size,src.pixelsPerUnit,0,SpriteMeshType.FullRect);mesh.name=src.name+" breathing art";
        var joints=shouting?Up:Down;
        const int C=34,Rw=26;int count=(C+1)*(Rw+1);
        var pos=new NativeArray<Vector3>(count,Allocator.Temp);var uv=new NativeArray<Vector2>(count,Allocator.Temp);
        var indices=new NativeArray<ushort>(C*Rw*6,Allocator.Temp);var weights=new NativeArray<BoneWeight>(count,Allocator.Temp);
        var bind=new NativeArray<Matrix4x4>(Names.Length,Allocator.Temp);
        try
        {
            var metadata=new SpriteBone[Names.Length];
            for(int b=0;b<Names.Length;b++){var p=b==0?Vector3.zero:Local(src,joints[b]);metadata[b]=new SpriteBone{name=Names[b],parentId=b==0?-1:0,position=p,rotation=Quaternion.identity,length=.3f};bind[b]=Matrix4x4.Translate(-p);}
            int t=0;for(int row=0;row<=Rw;row++)for(int col=0;col<=C;col++)
            {
                int i=row*(C+1)+col;float x=col/(float)C,y=row/(float)Rw;
                pos[i]=Local(src,new Vector2(x,y));uv[i]=new((src.rect.x+x*src.rect.width)/src.texture.width,(src.rect.y+y*src.rect.height)/src.texture.height);
                if(col<C&&row<Rw){int k=i+C+1;indices[t++]=(ushort)i;indices[t++]=(ushort)(i+1);indices[t++]=(ushort)(k+1);indices[t++]=(ushort)(k+1);indices[t++]=(ushort)k;indices[t++]=(ushort)i;}
                float chest=R(.31f,.40f,x)*(1-R(.60f,.68f,x))*R(.13f,.24f,y);
                float sword=shouting?(1-R(.30f,.36f,x))*R(.19f,.27f,y):(1-R(.34f,.40f,x))*R(.04f,.10f,y)*(1-R(.20f,.30f,y));
                float fist=shouting?R(.57f,.62f,x)*(1-R(.66f,.72f,x))*R(.32f,.39f,y):R(.57f,.61f,x)*(1-R(.65f,.71f,x))*R(.08f,.14f,y)*(1-R(.23f,.29f,y));
                float cape=R(.65f,.74f,x)*R(.08f,.17f,y)*(1-R(.37f,.47f,y));
                float butter=R(.43f,.46f,x)*(1-R(.52f,.56f,x))*R(.47f,.52f,y);
                int b=1;float w=chest;if(sword>w){b=2;w=sword;}if(fist>w){b=3;w=fist;}if(cape>w){b=4;w=cape;}if(butter>w){b=5;w=butter;}
                weights[i]=new BoneWeight{boneIndex0=b,weight0=w,boneIndex1=0,weight1=1-w};
            }
            mesh.SetVertexCount(count);mesh.SetVertexAttribute(VertexAttribute.Position,pos);mesh.SetVertexAttribute(VertexAttribute.TexCoord0,uv);mesh.SetIndices(indices);mesh.SetBones(metadata);mesh.SetBindPoses(bind);mesh.SetVertexAttribute(VertexAttribute.BlendWeight,weights);
        }
        finally{pos.Dispose();uv.Dispose();indices.Dispose();weights.Dispose();bind.Dispose();}
        Meshes[src]=mesh;return mesh;
    }
    Rig Attach(Sprite sprite,bool shouting)
    {
        var obj=new GameObject(shouting?"Articulated shout":"Articulated breath");obj.transform.SetParent(source.transform,false);
        var render=obj.AddComponent<SpriteRenderer>();render.sprite=Mesh(sprite,shouting);render.sharedMaterial=source.sharedMaterial;render.color=source.color;render.sortingLayerID=source.sortingLayerID;render.sortingOrder=source.sortingOrder;
        obj.transform.localScale=new Vector3(source.flipX?-1:1,source.flipY?-1:1,1);
        var rig=new Rig{art=render,bones=new Transform[Names.Length],rest=new Vector3[Names.Length],dim=sprite.rect.size/sprite.pixelsPerUnit};
        var joints=shouting?Up:Down;
        rig.anchor=Local(sprite,new Vector2(shouting?.48f:.50f,.005f));
        if(shouting&&down!=null)rig.fit=down.dim.y/rig.dim.y;
        for(int i=0;i<Names.Length;i++){var b=new GameObject(Names[i]).transform;b.SetParent(i==0?obj.transform:rig.bones[0],false);b.localPosition=i==0?Vector3.zero:Local(sprite,joints[i]);rig.bones[i]=b;rig.rest[i]=b.localPosition;}
        var skin=obj.AddComponent<SpriteSkin>();skin.autoRebind=false;skin.SetRootBone(rig.bones[0]);if(skin.SetBoneTransforms(rig.bones)!=SpriteSkinState.Ready){Destroy(obj);return null;}rig.skin=skin;render.enabled=false;return rig;
    }
    public static void Install(Shouter owner)
    {
        var source=owner.GetComponent<SpriteRenderer>();if(source==null||source.sprite==null||Raised(source.sprite))return;
        var motion=owner.gameObject.AddComponent<ShouterMotion>();motion.owner=owner;motion.source=source;motion.hp=owner.hp;motion.down=motion.Attach(source.sprite,false);
        if(motion.down==null){motion.enabled=false;return;}source.enabled=false;motion.down.art.enabled=true;motion.active=motion.down;
    }
    void LateUpdate()
    {
        if(!IsReady||!source||!owner||Time.timeScale<=0)return;
        if(up==null&&Raised(source.sprite)){up=Attach(source.sprite,true);}
        var rig=owner.VisualShouting&&up!=null?up:down;
        if(active!=rig){down.art.enabled=rig==down;if(up!=null)up.art.enabled=rig==up;active=rig;}
        source.enabled=false;rig.art.enabled=true;rig.art.sharedMaterial=source.sharedMaterial;rig.art.color=source.color;
        float sx=source.flipX?-1:1,sy=source.flipY?-1:1;
        rig.art.transform.localScale=new Vector3(sx*rig.fit,sy*rig.fit,1);
        Vector3 correction=down.anchor-rig.anchor*rig.fit;rig.art.transform.localPosition=new Vector3(correction.x*sx,correction.y*sy,0);
        age+=Time.deltaTime;if(owner.hp<hp)hit=1;hp=owner.hp;hit=Mathf.MoveTowards(hit,0,Time.deltaTime*6);
        float prep=owner.VisualBreath,exhale=owner.VisualShouting?1-R(0,1,owner.VisualShoutProgress):0;
        float recover=owner.VisualShouting?0:owner.VisualRecovery;float flutter=Mathf.Sin(age*(owner.VisualShouting?18f:4f));
        rig.bones[1].localScale=new Vector3(1+.065f*prep+.035f*exhale-.045f*recover,1+.14f*prep+.04f*exhale-.06f*recover-.06f*hit,1);
        rig.bones[1].localRotation=Quaternion.Euler(0,0,3f*prep-3f*exhale+6f*hit);
        rig.bones[2].localRotation=Quaternion.Euler(0,0,16f*prep-6f*exhale+2f*flutter);
        rig.bones[3].localRotation=Quaternion.Euler(0,0,-19f*prep+7f*exhale);
        rig.bones[4].localRotation=Quaternion.Euler(0,0,5f*flutter+9f*prep-13f*exhale);
        rig.bones[4].localScale=new Vector3(1+.12f*exhale,1-.065f*exhale,1);
        rig.bones[5].localPosition=rig.rest[5]+new Vector3(0,rig.dim.y*(.012f*prep+.008f*flutter*exhale),0);
    }
    void OnDisable(){if(source!=null)source.enabled=true;if(down!=null)down.art.enabled=false;if(up!=null)up.art.enabled=false;}
}
