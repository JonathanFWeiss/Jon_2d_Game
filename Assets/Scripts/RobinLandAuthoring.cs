#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

/// <summary>Native sprite-only connective poses, made from Robin's exact
/// original painted pixels. Source clips and sprite GUIDs remain intact.</summary>
public static class RobinLandAuthoring
{
    const string Source="Assets/Art/SoldierMan/png/red/char_red_1.png",WalkSource="Assets/Art/SoldierMan/png/red/char_red_2.png";
    const string Folder="Assets/Art/RobinLand",Clips="Assets/Animations/RobinLand",Controller="Assets/Lace3.controller";
    static readonly string[] Names={"LandBrace","StrideStart","StrideBrake","TurnPlant","IdleLook"};
    static readonly float[] Rate={25,24,25,24,8};
    static readonly EditorCurveBinding SpriteBinding=EditorCurveBinding.PPtrCurve("",typeof(SpriteRenderer),"m_Sprite");
    static Texture2D raw,rawWalk;
    static Sprite[] Original(string name)
    {
        var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Animations/SoldierAnimations/"+name+".anim");
        if(clip==null)throw new InvalidOperationException("Original source clip missing: "+name);
        var frames=AnimationUtility.GetObjectReferenceCurve(clip,SpriteBinding).Select(k=>k.value as Sprite).Where(s=>s!=null).ToArray();
        if(frames.Length==0||frames.Any(s=>AssetDatabase.GetAssetPath(s)!=Source&&AssetDatabase.GetAssetPath(s)!=WalkSource))throw new InvalidOperationException("Unexpected original sprite source: "+name);
        return frames;
    }
    struct Pose
    {
        public Sprite source;public float compression,lean,head;
        public Pose(Sprite s,float c=0,float l=0,float h=0){source=s;compression=c;lean=l;head=h;}
    }
    static Pose P(Sprite s,float c=0,float l=0,float h=0)=>new Pose(s,c,l,h);
    static Sprite At(Sprite[] s,int i)=>s[Mathf.Clamp(i,0,s.Length-1)];
    static Texture2D Render(Pose p)
    {
        var rect=p.source.rect;int w=Mathf.RoundToInt(rect.width),h=Mathf.RoundToInt(rect.height);
        if(w!=56||h!=56)throw new InvalidOperationException("Unexpected original frame extent "+rect);
        var sheet=AssetDatabase.GetAssetPath(p.source)==WalkSource?rawWalk:raw;Color[] pixels=sheet.GetPixels(Mathf.RoundToInt(rect.x),Mathf.RoundToInt(rect.y),w,h);
        int foot=h,top=0;for(int y=0;y<h;y++)for(int x=0;x<w;x++)if(pixels[x+y*w].a>.01f){foot=Mathf.Min(foot,y);top=Mathf.Max(top,y);}
        if(top-foot<17)throw new InvalidOperationException("Original standing pose too short");
        // Feet stay fixed. Knees and torso fold while the head translates as
        // a single mass; no scaling of the face, weapon, collider or root.
        var result=new Color[w*h];int[] sourceRow=new int[h];float[] rowError=new float[h];
        for(int y=0;y<h;y++){sourceRow[y]=-1;rowError[y]=float.MaxValue;}
        for(int y=foot;y<=top;y++)
        {
            float t=Mathf.InverseLerp(foot+3,foot+20,y),drop=p.compression*Mathf.SmoothStep(0,1,t);
            float dest=y-drop;
            // nearest-neighbour row lookup fills all rows without introducing
            // blurred pixels or changing the original palette.
            for(int j=Mathf.Max(0,Mathf.FloorToInt(dest)-1);j<=Mathf.Min(h-1,Mathf.CeilToInt(dest)+1);j++)
            {float d=Mathf.Abs(dest-j);if(d<rowError[j]&&d<.78f){rowError[j]=d;sourceRow[j]=y;}}
        }
        for(int y=0;y<h;y++)
        {
            int sy=sourceRow[y];if(sy<0)continue;
            // Distinct upper body follow-through; keep feet planted and head
            // (including hair) coherent. Existing painted gear stays intact.
            float t=Mathf.SmoothStep(0,1,Mathf.InverseLerp(foot+3,foot+22,sy));
            float head=Mathf.SmoothStep(0,1,Mathf.InverseLerp(foot+18,foot+25,sy));
            int shift=Mathf.RoundToInt(p.lean*t+p.head*head);
            for(int x=0;x<w;x++){int sx=x-shift;if(sx>=0&&sx<w)result[x+y*w]=pixels[sx+sy*w];}
        }
        var texture=new Texture2D(w,h,TextureFormat.RGBA32,false);texture.SetPixels(result);texture.Apply();return texture;
    }
    [MenuItem("Tools/Enemy Animation/Author Robin Land Transitions")]
    static void Author()
    {
        CampaignCheckpointAudit.Clean();var ctrl=AssetDatabase.LoadAssetAtPath<AnimatorController>(Controller);
        if(ctrl==null||ctrl.layers.Length!=1||Directory.Exists(Folder)||Directory.Exists(Clips))throw new InvalidOperationException("Requires original pre-land controller and no new folders");
        var sm=ctrl.layers[0].stateMachine;var before=sm.states.Select(s=>s.state).ToArray();
        if(before.Length!=23||before.Any(s=>Names.Contains(s.name)))throw new InvalidOperationException("23 existing states required");
        var idle=Original("idle");var walk=Original("Walk");var run=Original("Run");var fall=Original("JumpFall");
        // Actual authored gait and falling silhouettes remain the anchors.
        // The connective frames use matched foot pivots and deliberate leaning.
        Pose[][] poses={
            new[]{P(At(fall,fall.Length-1),0),P(At(idle,0),4,1),P(At(idle,1),3,-1),P(At(idle,2),1,0),P(At(idle,0))},
            new[]{P(At(idle,0),1,2),P(At(walk,0),1,3),P(At(run,1),0,2),P(At(run,0))},
            new[]{P(At(run,3),1,2),P(At(walk,2),2,1),P(At(idle,0),3,2),P(At(idle,1),1,0),P(At(idle,0))},
            new[]{P(At(idle,0),2,-2),P(At(walk,1),2,-1),P(At(run,2),1,1),P(At(run,0))},
            new[]{P(At(idle,0)),P(At(idle,1),0,0,-1),P(At(idle,2),0,-1,-1),P(At(idle,3),0,-1,0),P(At(idle,4),0,0,1),P(At(idle,5),0,0,1),P(At(idle,1),0,0,0),P(At(idle,0))}
        };
        raw=new Texture2D(2,2,TextureFormat.RGBA32,false);rawWalk=new Texture2D(2,2,TextureFormat.RGBA32,false);if(!raw.LoadImage(File.ReadAllBytes(Source))||!rawWalk.LoadImage(File.ReadAllBytes(WalkSource)))throw new InvalidOperationException("Original painted sheets missing");
        Directory.CreateDirectory(Folder);Directory.CreateDirectory(Clips);
        const int N=56;var preview=new Texture2D(N*8,N*5,TextureFormat.RGBA32,false);preview.SetPixels32(new Color32[N*8*N*5]);var paths=new List<string>();
        for(int m=0;m<Names.Length;m++)for(int i=0;i<poses[m].Length;i++)
        {
            var tex=Render(poses[m][i]);string path=Folder+"/"+Names[m]+"_"+i.ToString("D2")+".png";
            File.WriteAllBytes(path,tex.EncodeToPNG());paths.Add(path);preview.SetPixels32(i*N,(4-m)*N,N,N,tex.GetPixels32());UnityEngine.Object.DestroyImmediate(tex);
        }
        preview.Apply();File.WriteAllBytes("Docs/RobinLandFrameSheet.png",preview.EncodeToPNG());UnityEngine.Object.DestroyImmediate(preview);UnityEngine.Object.DestroyImmediate(raw);UnityEngine.Object.DestroyImmediate(rawWalk);
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        foreach(string path in paths)
        {
            var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.spritePixelsPerUnit=16;
            var settings=new TextureImporterSettings();imp.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;imp.SetTextureSettings(settings);imp.spritePivot=new Vector2(.5f,.5f);
            imp.filterMode=FilterMode.Point;imp.mipmapEnabled=false;imp.alphaIsTransparency=true;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.SaveAndReimport();
        }
        for(int m=0;m<Names.Length;m++)
        {
            int n=poses[m].Length;var clip=new AnimationClip{name=Names[m],frameRate=Rate[m]};var keys=new ObjectReferenceKeyframe[n+1];
            for(int i=0;i<=n;i++){var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Folder+"/"+Names[m]+"_"+Mathf.Min(i,n-1).ToString("D2")+".png");if(sprite==null)throw new InvalidOperationException("Missing new frame");keys[i]=new ObjectReferenceKeyframe{time=i/Rate[m],value=sprite};}
            AnimationUtility.SetObjectReferenceCurve(clip,SpriteBinding,keys);var cfg=AnimationUtility.GetAnimationClipSettings(clip);cfg.loopTime=false;AnimationUtility.SetAnimationClipSettings(clip,cfg);
            AssetDatabase.CreateAsset(clip,Clips+"/"+Names[m]+".anim");var state=sm.AddState(Names[m],new Vector3(1080,100+m*65,0));state.motion=clip;state.writeDefaultValues=true;
        }
        EditorUtility.SetDirty(ctrl);EditorUtility.SetDirty(sm);AssetDatabase.SaveAssets();
        if(sm.states.Length!=28||before.Any(s=>!sm.states.Any(x=>x.state==s)))throw new InvalidOperationException("Original 23 motions not retained");
        Debug.Log("ROBIN LAND AUTHORING PASSED: "+paths.Count+" native connective frames, five new states, all original 23 states preserved.");
    }
}
#endif