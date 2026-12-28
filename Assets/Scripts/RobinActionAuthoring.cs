#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public static class RobinActionAuthoring
{
    const string Source="Assets/Art/SoldierMan/png/red/char_red_1.png";
    const string Folder="Assets/Art/RobinAction";
    const string Clips="Assets/Animations/RobinAction";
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
    static void Blade(Vector2 hand,Vector2 tip)
    {
        var d=(tip-hand).normalized;var side=new Vector2(-d.y,d.x);
        Line(hand-d*2,hand+d*2,1.5f,Ink);Line(hand-d*1.5f,hand+d*1.4f,.7f,Gold);
        var guard=hand+d*2;Line(guard-side*3,guard+side*3,1.0f,Gold);
        Line(guard+d,tip,2f,Ink);Line(guard+d,tip-d,1.15f,Steel);Line(guard+d+side*.5f,tip-d*2+side*.5f,.55f,Light);
    }
    static void Cape(Vector2 neck,Vector2 end,Vector2 bottom)
    {
        for(int i=0;i<=10;i++){float t=i/10f;Line(Vector2.Lerp(neck,bottom,t),Vector2.Lerp(end,bottom,t),.75f,Ink);}
        for(int i=0;i<=8;i++){float t=i/8f;Line(Vector2.Lerp(neck+P(0,1),bottom-P(1,1),t),Vector2.Lerp(end+P(2,0),bottom-P(1,1),t),.6f,t<.32f?Bright:Red);}
    }
    static Texture2D Frame(int mode,int i,int count)
    {
        canvas=new Color32[N*N];float q=i/(float)(count-1),s=Mathf.Sin(q*Mathf.PI);
        if(mode==0||mode==1||mode==2) // dash, rising Second Wind and wall kick
        {
            bool rise=mode!=0;float bob=rise?-3*s:0;
            Vector2 hip=P(24,43+bob),neck=P(rise?31:35,35+bob),head=neck+P(2,-5);
            if(mode==2){hip=P(28,42-2*s);neck=P(31,35-2*s);head=neck+P(1,-5);}
            Cape(neck+P(-2,2),P(8+3*q,39+bob+2*s),hip+P(-3,4));
            Leg(hip,P(17+5*s,47+bob),P(11+9*q,51+bob-3*s),false);
            Leg(hip,P(26+5*s,47+bob),P(24-6*q,51+bob-5*s),true);
            Sleeve(neck,P(28,39+bob),P(22,42+bob),false);
            Tunic(hip,neck);Head(Mathf.RoundToInt(head.x),Mathf.RoundToInt(head.y));Sleeve(neck,P(37,39+bob),P(41+2*s,38+bob-3*s),true);
            RoundShield(P(35,40+bob),true);
            Line(hip+P(-1,2),hip+P(-10,5),1.2f,Ink);Line(hip+P(-1,2),hip+P(-10,5),.55f,Steel);
            if(mode==1){Line(P(17,49),P(10,53),.7f,C(0x84d9e0));Line(P(20,47),P(16,53),.5f,C(0xc4f3e6));}
        }
        else if(mode==3) // deliberate planted wall slide, feet and bracing hand
        {
            Vector2 neck=P(29,35+s),hip=P(26,44+s);
            Cape(neck+P(-2,2),P(13,41+2*s),hip+P(-2,4));
            Leg(hip,P(31,47+s),P(38,49+s),false);Leg(hip,P(28,48+s),P(34,52),true);
            Sleeve(neck,P(33,32+s),P(39,30+s),false);Tunic(hip,neck);Head(29,30+Mathf.RoundToInt(s));
            Sleeve(neck,P(34,39-s),P(40,36-s),true);RoundShield(P(24,42+s),true);
            Line(P(24,44),P(15,49),1.1f,Ink);Line(P(24,44),P(15,49),.55f,Steel);
        }
        else if(mode==4) // pull toward ledge; actual transform movement remains separate
        {
            Vector2 neck=P(28+5*s,34-2*s),hip=P(25+2*s,44-4*s);
            Cape(neck+P(-2,2),P(14,44+2*s),hip+P(-2,5));
            Leg(hip,P(28+8*s,47-7*s),P(23+13*s,51-8*s),false);
            Leg(hip,P(27+5*s,48-4*s),P(27+5*s,52-7*s),true);
            var hand=P(39-4*q,30+8*q);Sleeve(neck,P(34,33+2*q),hand,false);Tunic(hip,neck);
            Head(Mathf.RoundToInt(neck.x+1),Mathf.RoundToInt(neck.y-5));Sleeve(neck,P(35,37+q*3),P(40-4*q,34+7*q),true);RoundShield(P(24,41-2*s),true);
        }
        else // The existing upslash deals damage immediately: frame one is already raised.
        {
            Vector2 neck=P(28,35),hip=P(26,44);
            Leg(hip,P(23,48),P(20,51),false);Leg(hip,P(31,48),P(35,51),true);
            Cape(neck+P(-2,2),P(16,42+s),hip+P(-2,5));
            Sleeve(neck,P(22,41),P(19,44),false);Tunic(hip,neck);Head(28,30);RoundShield(P(24,42),false);
            Vector2 hand,tip;
            if(i<3){hand=P(33+2*i,22+i);tip=P(32+5*i,5+2*i);}
            else {float r=(i-2)/(float)(count-3);hand=P(35,26+15*r);tip=P(42-8*r,13+29*r);}
            Sleeve(neck+P(2,1),P(35,32-5*(1-q)),hand,true);Blade(hand,tip);
        }
        if(mode==3){var shifted=new Color32[N*N]; for(int y=0;y<N;y++)for(int x=8;x<N;x++)shifted[(x-8)+y*N]=canvas[x+y*N];canvas=shifted;}
        var tex=new Texture2D(N,N,TextureFormat.RGBA32,false);tex.SetPixels32(canvas);tex.Apply();return tex;
    }
    [MenuItem("Tools/Enemy Animation/Refine Robin Wall Slide Contact")]
    static void RefineWallSlide()
    {
        CampaignCheckpointAudit.Clean();original=new Texture2D(2,2,TextureFormat.RGBA32,false);
        if(!original.LoadImage(File.ReadAllBytes(Source)))throw new InvalidOperationException("Original face artwork unavailable");
        // Hands and boots now meet the real contact plane rather than clipping through it.
        var preview=new Texture2D(2,2);if(!preview.LoadImage(File.ReadAllBytes("Docs/RobinActionFrameSheet.png")))throw new InvalidOperationException("Preview missing");
        for(int i=0;i<4;i++){string path=Folder+"/WallSlide_"+i.ToString("D2")+".png";if(!File.Exists(path)||!File.Exists(path+".meta"))throw new InvalidOperationException("Missing original authored sprite");var tex=Frame(3,i,4);File.WriteAllBytes(path,tex.EncodeToPNG());preview.SetPixels32(i*N,2*N,N,N,tex.GetPixels32());UnityEngine.Object.DestroyImmediate(tex);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);}
        preview.Apply();File.WriteAllBytes("Docs/RobinActionFrameSheet.png",preview.EncodeToPNG());UnityEngine.Object.DestroyImmediate(preview);UnityEngine.Object.DestroyImmediate(original);
        Debug.Log("ROBIN WALL CONTACT REFINEMENT PASSED: four existing sprite GUIDs retained.");
    }
    [MenuItem("Tools/Enemy Animation/Author Robin Action Animations")]
    static void Author()
    {
        CampaignCheckpointAudit.Clean();
        var ctrl=AssetDatabase.LoadAssetAtPath<AnimatorController>(Controller);
        if(ctrl==null||ctrl.layers.Length!=1)throw new InvalidOperationException("Expected original Robin controller");
        var sm=ctrl.layers[0].stateMachine;var before=sm.states.Select(x=>x.state).ToArray();
        string[] names={"DashPose","SecondWindPose","WallKick","WallSlide","LedgeClimb","UpwardCut"};int[] counts={4,4,4,4,5,7};float[] rates={22,24,28,9,30,14};
        if(before.Length!=17||before.Any(s=>names.Contains(s.name))||Directory.Exists(Folder)||Directory.Exists(Clips))throw new InvalidOperationException("Original controller or new folders differ, no overwrite.");
        original=new Texture2D(2,2,TextureFormat.RGBA32,false);if(!original.LoadImage(File.ReadAllBytes(Source)))throw new InvalidOperationException("Original face artwork unavailable");
        Directory.CreateDirectory(Folder);Directory.CreateDirectory(Clips);
        var preview=new Texture2D(N*8,N*6,TextureFormat.RGBA32,false);preview.SetPixels32(new Color32[N*8*N*6]);var files=new List<string>();
        for(int m=0;m<names.Length;m++)for(int i=0;i<counts[m];i++)
        {var tex=Frame(m,i,counts[m]);string path=Folder+"/"+names[m]+"_"+i.ToString("D2")+".png";File.WriteAllBytes(path,tex.EncodeToPNG());files.Add(path);preview.SetPixels32(i*N,(5-m)*N,N,N,tex.GetPixels32());UnityEngine.Object.DestroyImmediate(tex);}
        preview.Apply();File.WriteAllBytes("Docs/RobinActionFrameSheet.png",preview.EncodeToPNG());UnityEngine.Object.DestroyImmediate(preview);UnityEngine.Object.DestroyImmediate(original);
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        foreach(string file in files)
        {
            var imp=(TextureImporter)AssetImporter.GetAtPath(file);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.spritePixelsPerUnit=16;var importSettings=new TextureImporterSettings();imp.ReadTextureSettings(importSettings);importSettings.spriteMeshType=SpriteMeshType.FullRect;imp.SetTextureSettings(importSettings);imp.spritePivot=new Vector2(.5f,.5f);imp.filterMode=FilterMode.Point;imp.mipmapEnabled=false;imp.alphaIsTransparency=true;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.SaveAndReimport();
        }
        for(int m=0;m<names.Length;m++)
        {
            var clip=new AnimationClip{name=names[m],frameRate=rates[m]};var key=new ObjectReferenceKeyframe[counts[m]+1];
            for(int i=0;i<=counts[m];i++){var s=AssetDatabase.LoadAssetAtPath<Sprite>(Folder+"/"+names[m]+"_"+(m==3?i%counts[m]:Mathf.Min(i,counts[m]-1)).ToString("D2")+".png");if(s==null)throw new InvalidOperationException("Missing generated frame");key[i]=new ObjectReferenceKeyframe{time=i/rates[m],value=s};}
            AnimationUtility.SetObjectReferenceCurve(clip,EditorCurveBinding.PPtrCurve("",typeof(SpriteRenderer),"m_Sprite"),key);
            var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=m==3;AnimationUtility.SetAnimationClipSettings(clip,settings);
            AssetDatabase.CreateAsset(clip,Clips+"/"+names[m]+".anim");var state=sm.AddState(names[m],new Vector3(850,100+m*65,0));state.motion=clip;state.speed=1;state.writeDefaultValues=true;
        }
        EditorUtility.SetDirty(ctrl);EditorUtility.SetDirty(sm);AssetDatabase.SaveAssets();
        if(sm.states.Length!=23||before.Any(s=>!sm.states.Any(x=>x.state==s)))throw new InvalidOperationException("Original motions not preserved");
        Debug.Log("ROBIN ACTION AUTHORING PASSED: "+files.Count+" new pixel frames, 6 native action states, all 17 prior states retained.");
    }
}
#endif