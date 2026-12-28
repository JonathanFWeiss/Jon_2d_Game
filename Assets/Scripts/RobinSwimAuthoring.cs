#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public static class RobinSwimAuthoring
{
    const string Source="Assets/Art/SoldierMan/png/red/char_red_1.png";
    const string Folder="Assets/Art/RobinSwim";
    const string Clips="Assets/Animations/RobinSwim";
    const string Controller="Assets/Lace3.controller";
    const int N=56;
    static Color32 C(uint v)=>new Color32((byte)(v>>16),(byte)(v>>8),(byte)v,255);
    static readonly Color32 Ink=C(0x07060e),Rust=C(0x5d2c28),Red=C(0x941e29),Bright=C(0xd93434),Skin=C(0xe69c69),Light=C(0xf6ca9f),Leather=C(0x532132),Boot=C(0x323c39),Steel=C(0x8b93af),Edge=C(0x4a5462),Shield=C(0x422433),Boss=C(0xbb7547),Gold=C(0xa08662);
    static Color32[] canvas;
    static Texture2D original;
    static void Pixel(int x,int y,Color32 c){if(x>=0&&x<N&&y>=0&&y<N)canvas[x+(N-1-y)*N]=c;}
    static void Disc(float x,float y,float rx,float ry,Color32 c)
    {for(int j=Mathf.FloorToInt(y-ry);j<=Mathf.CeilToInt(y+ry);j++)for(int i=Mathf.FloorToInt(x-rx);i<=Mathf.CeilToInt(x+rx);i++)if(Mathf.Pow((i-x)/rx,2)+Mathf.Pow((j-y)/ry,2)<=1)Pixel(i,j,c);}
    static void Line(Vector2 a,Vector2 b,float r,Color32 c)
    {int steps=Mathf.Max(1,Mathf.CeilToInt(Vector2.Distance(a,b)*2));for(int i=0;i<=steps;i++){var q=Vector2.Lerp(a,b,i/(float)steps);Disc(q.x,q.y,r,r,c);}}
    static Vector2 P(float x,float y)=>new Vector2(x,y);
    static void Sleeve(Vector2 a,Vector2 elbow,Vector2 hand,bool near)
    {Line(a,elbow,2.4f,Ink);Line(a,elbow,1.5f,near?Gold:Rust);Line(elbow,hand,1.9f,Ink);Line(elbow,hand,1.05f,near?Skin:Rust);Disc(hand.x,hand.y,1.8f,1.7f,Ink);Disc(hand.x,hand.y,1.1f,1.05f,near?Light:Skin);}
    static void Leg(Vector2 hip,Vector2 knee,Vector2 foot,bool near)
    {Line(hip,knee,2.6f,Ink);Line(hip,knee,1.6f,near?Rust:Leather);Line(knee,foot,2.0f,Ink);Line(knee,foot,1.2f,near?Boot:Edge);Vector2 toe=foot+new Vector2(-2,1);Line(foot,toe,1.75f,Ink);Line(foot,toe,.85f,near?Boot:Edge);}
    static void Tunic(Vector2 hip,Vector2 neck)
    {Line(hip,neck,5.2f,Ink);Line(hip,neck,4.15f,Red);Line(hip+P(0,-1),neck+P(0,-1),2.7f,Bright);Line(hip+P(-2,1),hip+P(3,1),1.7f,Leather);Pixel(Mathf.RoundToInt(hip.x+1),Mathf.RoundToInt(hip.y+1),Gold);}
    static void RoundShield(Vector2 q,bool compressed)
    {float r=compressed?3.5f:4.8f;Disc(q.x,q.y,r+1,5.5f,Ink);Disc(q.x,q.y,r,4.9f,Edge);Disc(q.x+.4f,q.y,r-1,3.9f,Shield);Disc(q.x-1,q.y-.6f,1.35f,1.8f,Boss);Pixel(Mathf.RoundToInt(q.x),Mathf.RoundToInt(q.y-4),Steel);}
    // Robin's recognizable existing face and hair remain the exact project
    // artwork. All swimming body poses, limbs and gear are newly authored.
    static void Head(int x,int y)
    {for(int sy=24;sy<=34;sy++)for(int sx=20;sx<=34;sx++){Color32 c=original.GetPixel(sx,original.height-1-sy);if(c.a>0)Pixel(x+sx-27,y+sy-30,c);}}
    static Texture2D Frame(int mode,int i,int count)
    {
        canvas=new Color32[N*N];float t=i*Mathf.PI*2/count;float s=Mathf.Sin(t),k=Mathf.Cos(t);int bob=Mathf.RoundToInt(s);
        if(mode==0||mode==2||mode==3||mode==4)
        {
            float tilt=mode==3?-5:mode==4?5:0;
            var hip=P(23,40+bob-tilt*.45f);var neck=P(mode==2?37:35,35+bob+tilt);var head=P(neck.x+3,neck.y-4);
            var farK=P(17,38+bob+Mathf.RoundToInt(3*k));var farF=P(10,39+bob+Mathf.RoundToInt(3*s));
            Leg(hip,farK,farF,false);
            var knee=P(17,42+bob+Mathf.RoundToInt(3*s));var foot=P(mode==2?8:11,43+bob-Mathf.RoundToInt(4*k));Leg(hip,knee,foot,true);
            // Streamlined back hand, then a broad front pull through water.
            Sleeve(neck,P(33+3*k,33+bob+tilt),P(40+3*s,31+bob+tilt),false);
            Tunic(hip,neck);Head(Mathf.RoundToInt(head.x),Mathf.RoundToInt(head.y));
            float reach=mode==2?4:6;
            var elbow=P(neck.x-1+Mathf.RoundToInt(reach*k),neck.y+4+Mathf.RoundToInt(2*s));
            var hand=P(neck.x+3+Mathf.RoundToInt((reach+1)*k),neck.y+6+Mathf.RoundToInt(3*s));
            Sleeve(neck+P(-1,2),elbow,hand,true);RoundShield(P(neck.x-3,neck.y+4),mode==2);
            // Sheathed blade and leather belt along the hip, not an attack.
            Line(hip+P(1,3),hip+P(-6,7),1.2f,Ink);Line(hip+P(1,3),hip+P(-6,7),.55f,Steel);
        }
        else
        {
            var hip=P(27,44+bob);var neck=P(28,36+bob);var elbow=P(21+Mathf.RoundToInt(2*s),39+bob);var hand=P(17+Mathf.RoundToInt(2*k),41+bob+Mathf.RoundToInt(2*s));
            Leg(hip,P(24-3*s,47+bob),P(23-3*k,51+bob),false);Leg(hip,P(31+3*k,46+bob),P(33+2*s,51+bob),true);
            Sleeve(neck,elbow,hand,false);Tunic(hip,neck);Head(28,30+bob);Sleeve(neck,P(34+2*k,39+bob),P(39+2*s,41+bob),true);RoundShield(P(31,42+bob),false);
        }
        var tex=new Texture2D(N,N,TextureFormat.RGBA32,false);tex.SetPixels32(canvas);tex.Apply();return tex;
    }
    [MenuItem("Tools/Enemy Animation/Author Robin Swim Animations")]
    static void Author()
    {
        CampaignCheckpointAudit.Clean();
        var ctrl=AssetDatabase.LoadAssetAtPath<AnimatorController>(Controller);
        if(ctrl==null||ctrl.layers.Length!=1)throw new InvalidOperationException("Expected original Robin controller");
        var sm=ctrl.layers[0].stateMachine;var before=sm.states.Select(x=>x.state).ToArray();
        string[] names={"SwimStroke","SwimTread","SwimSprint","SwimRise","SwimDive"};int[] counts={8,6,8,6,6};float[] rates={12,8,16,11,11};
        if(before.Length!=12||before.Any(s=>names.Contains(s.name))||Directory.Exists(Folder)||Directory.Exists(Clips))throw new InvalidOperationException("Original controller or new folders differ, no overwrite.");
        original=new Texture2D(2,2,TextureFormat.RGBA32,false);if(!original.LoadImage(File.ReadAllBytes(Source)))throw new InvalidOperationException("Original face artwork unavailable");
        Directory.CreateDirectory(Folder);Directory.CreateDirectory(Clips);
        var preview=new Texture2D(N*8,N*5,TextureFormat.RGBA32,false);preview.SetPixels32(new Color32[N*8*N*5]);var files=new List<string>();
        for(int m=0;m<names.Length;m++)for(int i=0;i<counts[m];i++)
        {var tex=Frame(m,i,counts[m]);string path=Folder+"/"+names[m]+"_"+i.ToString("D2")+".png";File.WriteAllBytes(path,tex.EncodeToPNG());files.Add(path);preview.SetPixels32(i*N,(4-m)*N,N,N,tex.GetPixels32());UnityEngine.Object.DestroyImmediate(tex);}
        preview.Apply();File.WriteAllBytes("Docs/RobinSwimFrameSheet.png",preview.EncodeToPNG());UnityEngine.Object.DestroyImmediate(preview);UnityEngine.Object.DestroyImmediate(original);
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        foreach(string file in files)
        {
            var imp=(TextureImporter)AssetImporter.GetAtPath(file);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.spritePixelsPerUnit=16;var importSettings=new TextureImporterSettings();imp.ReadTextureSettings(importSettings);importSettings.spriteMeshType=SpriteMeshType.FullRect;imp.SetTextureSettings(importSettings);imp.spritePivot=new Vector2(.5f,.5f);imp.filterMode=FilterMode.Point;imp.mipmapEnabled=false;imp.alphaIsTransparency=true;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.SaveAndReimport();
        }
        for(int m=0;m<names.Length;m++)
        {
            var clip=new AnimationClip{name=names[m],frameRate=rates[m]};var key=new ObjectReferenceKeyframe[counts[m]+1];
            for(int i=0;i<=counts[m];i++){var s=AssetDatabase.LoadAssetAtPath<Sprite>(Folder+"/"+names[m]+"_"+(i%counts[m]).ToString("D2")+".png");if(s==null)throw new InvalidOperationException("Missing generated frame");key[i]=new ObjectReferenceKeyframe{time=i/rates[m],value=s};}
            AnimationUtility.SetObjectReferenceCurve(clip,EditorCurveBinding.PPtrCurve("",typeof(SpriteRenderer),"m_Sprite"),key);
            var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=true;AnimationUtility.SetAnimationClipSettings(clip,settings);
            AssetDatabase.CreateAsset(clip,Clips+"/"+names[m]+".anim");var state=sm.AddState(names[m],new Vector3(610,100+m*65,0));state.motion=clip;state.speed=1;state.writeDefaultValues=true;
        }
        EditorUtility.SetDirty(ctrl);EditorUtility.SetDirty(sm);AssetDatabase.SaveAssets();
        if(sm.states.Length!=17||before.Any(s=>!sm.states.Any(x=>x.state==s)))throw new InvalidOperationException("Original motions not preserved");
        Debug.Log("ROBIN SWIM AUTHORING PASSED: "+files.Count+" new pixel frames, 5 native looping states, 12 original states retained.");
    }
}
#endif