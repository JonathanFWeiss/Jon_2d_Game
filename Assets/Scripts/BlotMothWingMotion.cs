using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using UnityEngine.U2D.Animation;

/// <summary>Articulated, original parchment moth. Only the render child's
/// skeleton moves; ArchiveBlotMoth still owns every gameplay phase and clock.</summary>
public sealed class BlotMothWingMotion : MonoBehaviour
{
    private static Sprite cached;
    private static readonly string[] Names={"Body","Near parchment wing","Far parchment wing","Lower wing","Ink sac","Head"};
    private static readonly Vector2[] Joints={new(.5f,.5f),new(.632f,.42f),new(.665f,.43f),new(.585f,.395f),new(.57f,.29f),new(.68f,.38f)};
    private Transform[] parts;
    private Vector3[] rest;
    private ArchiveBlotMoth owner;
    private SpriteSkin skin;
    private Vector2 size;
    private ArchiveBlotMoth.MothPhase phase;
    private float clock,wingClock,hit;
    private int lastHp;
    private static float Ramp(float a,float b,float t)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
    private static Vector3 Local(Vector2 pos,Vector2 size)=>new((pos.x-.5f)*size.x,(pos.y-.5f)*size.y,0);

    private static Sprite Build(Sprite source)
    {
        var sprite=Sprite.Create(source.texture,source.rect,source.pivot/source.rect.size,source.pixelsPerUnit,0,SpriteMeshType.FullRect);
        sprite.name="Blot Moth articulated";
        const int cols=28,rows=24;
        int count=(cols+1)*(rows+1);
        var vertices=new NativeArray<Vector3>(count,Allocator.Temp);
        var uv=new NativeArray<Vector2>(count,Allocator.Temp);
        var weights=new NativeArray<BoneWeight>(count,Allocator.Temp);
        var indices=new NativeArray<ushort>(cols*rows*6,Allocator.Temp);
        var bind=new NativeArray<Matrix4x4>(Joints.Length,Allocator.Temp);
        try
        {
            var size=source.rect.size/source.pixelsPerUnit;
            var bones=new SpriteBone[Joints.Length];
            for(int i=0;i<Joints.Length;i++)
            {
                Vector3 p=i==0?Vector3.zero:Local(Joints[i],size);
                bones[i]=new SpriteBone{name=Names[i],parentId=i==0?-1:0,position=p,rotation=Quaternion.identity,length=.3f};
                bind[i]=Matrix4x4.Translate(-p);
            }
            int t=0;
            for(int row=0;row<=rows;row++)for(int col=0;col<=cols;col++)
            {
                float x=col/(float)cols,y=row/(float)rows;int i=row*(cols+1)+col;
                vertices[i]=Local(new Vector2(x,y),size);
                uv[i]=new((source.rect.x+x*source.rect.width)/source.texture.width,(source.rect.y+y*source.rect.height)/source.texture.height);
                if(col<cols&&row<rows)
                {
                    int next=i+cols+1;
                    indices[t++]=(ushort)i;indices[t++]=(ushort)(i+1);indices[t++]=(ushort)(next+1);
                    indices[t++]=(ushort)(next+1);indices[t++]=(ushort)next;indices[t++]=(ushort)i;
                }
                // Weight only the paper wings and sac beyond the painted joints.
                // Smooth transitions retain the stitched wing roots and face silhouette.
                float upperNear=(1-Ramp(.45f,.67f,x))*Ramp(.36f,.54f,y);
                float upperFar=Ramp(.65f,.80f,x)*Ramp(.42f,.65f,y);
                float lower=(1-Ramp(.41f,.60f,x))*(1-Ramp(.38f,.53f,y))*Ramp(.20f,.27f,y);
                float sac=(1-Ramp(.53f,.66f,x))*Ramp(.26f,.38f,x)*(1-Ramp(.18f,.34f,y));
                float head=Ramp(.66f,.77f,x)*Ramp(.20f,.30f,y)*(1-Ramp(.44f,.57f,y));
                float max=upperNear;int bone=1;
                if(upperFar>max){max=upperFar;bone=2;}
                if(lower>max){max=lower;bone=3;}
                if(sac>max){max=sac;bone=4;}
                if(head>max){max=head;bone=5;}
                weights[i]=new BoneWeight{boneIndex0=bone,weight0=max,boneIndex1=0,weight1=1-max};
            }
            sprite.SetVertexCount(count);sprite.SetVertexAttribute(VertexAttribute.Position,vertices);
            sprite.SetVertexAttribute(VertexAttribute.TexCoord0,uv);sprite.SetIndices(indices);
            sprite.SetBones(bones);sprite.SetBindPoses(bind);sprite.SetVertexAttribute(VertexAttribute.BlendWeight,weights);
        }
        finally{vertices.Dispose();uv.Dispose();weights.Dispose();indices.Dispose();bind.Dispose();}
        return sprite;
    }

    public static void Install(ArchiveBlotMoth moth,SpriteRenderer renderer)
    {
        if(renderer==null||renderer.sprite==null)return;
        Sprite source=renderer.sprite;
        var motion=renderer.gameObject.AddComponent<BlotMothWingMotion>();
        motion.owner=moth;motion.size=source.rect.size/source.pixelsPerUnit;motion.lastHp=moth.hp;
        if(cached==null)cached=Build(source);
        motion.parts=new Transform[Joints.Length];motion.rest=new Vector3[Joints.Length];
        for(int i=0;i<Joints.Length;i++)
        {
            Transform part=new GameObject(Names[i]).transform;
            part.SetParent(i==0?renderer.transform:motion.parts[0],false);
            part.localPosition=i==0?Vector3.zero:Local(Joints[i],motion.size);
            motion.parts[i]=part;motion.rest[i]=part.localPosition;
        }
        renderer.sprite=cached;
        var skin=renderer.gameObject.AddComponent<SpriteSkin>();
        skin.autoRebind=false;skin.SetRootBone(motion.parts[0]);
        if(skin.SetBoneTransforms(motion.parts)!=SpriteSkinState.Ready)
        {
            skin.enabled=false;renderer.sprite=source;motion.enabled=false;
            Debug.LogWarning("Blot Moth motion fell back to original sprite",moth);return;
        }
        motion.skin=skin;
    }

    private void LateUpdate()
    {
        if(!skin||!owner||Time.timeScale<=0)return;
        if(phase!=owner.Phase){phase=owner.Phase;clock=0;}
        clock+=Time.deltaTime;
        if(owner.hp<lastHp)hit=1;
        lastHp=owner.hp;hit=Mathf.MoveTowards(hit,0,Time.deltaTime*5f);
        float speed=phase==ArchiveBlotMoth.MothPhase.Mark?3.2f:phase==ArchiveBlotMoth.MothPhase.Drop?1.4f:phase==ArchiveBlotMoth.MothPhase.Recover?2.3f:4.3f;
        wingClock+=Time.deltaTime*speed*Mathf.PI*2f;
        float beat=Mathf.Sin(wingClock);
        float mark=phase==ArchiveBlotMoth.MothPhase.Mark?Ramp(0,owner.warningSeconds,clock):0;
        float drop=phase==ArchiveBlotMoth.MothPhase.Drop?Mathf.Exp(-clock*4.8f):0;
        float recover=phase==ArchiveBlotMoth.MothPhase.Recover?1-Ramp(0,.7f,clock):0;
        float amplitude=1-mark*.75f-drop*.45f;
        parts[1].localRotation=Quaternion.Euler(0,0,18f*beat*amplitude-17f*mark+20f*drop+8f*recover);
        parts[2].localRotation=Quaternion.Euler(0,0,-14f*Mathf.Sin(wingClock-.36f)*amplitude+14f*mark-15f*drop-5f*recover);
        parts[3].localRotation=Quaternion.Euler(0,0,10f*Mathf.Sin(wingClock-.7f)*amplitude+8f*mark+12f*drop);
        parts[1].localScale=new Vector3(1-.16f*mark+.065f*beat*amplitude,1,1);
        parts[2].localScale=new Vector3(1-.12f*mark-.09f*beat*amplitude,1,1);
        parts[4].localScale=new Vector3(1+.16f*mark-.15f*drop,1+.14f*mark-.17f*drop,1);
        parts[4].localPosition=rest[4]+Vector3.down*(size.y*(.026f*mark+.045f*drop));
        parts[5].localRotation=Quaternion.Euler(0,0,-8f*mark+11f*drop+5f*hit);
        parts[0].localRotation=Quaternion.Euler(0,0,2f*beat*amplitude-5f*drop-4f*hit);
    }
}

