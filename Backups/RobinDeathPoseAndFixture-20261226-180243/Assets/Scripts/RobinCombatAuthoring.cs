#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

/// <summary>Refines timing of existing painted combat poses and adds native
/// contact-preserving pogo and ledge motion. Gameplay is never authored here.</summary>
public static class RobinCombatAuthoring
{
    const string Art="Assets/Art/RobinCombat",Clips="Assets/Animations/RobinCombat",Controller="Assets/Lace3.controller";
    const string PogoSource="Assets/Art/SoldierMan/png/red/char_red_1-Pogo.png",LedgeSource="Assets/Art/SoldierMan/png/red/char_red_1_wallcling.png";
    static readonly EditorCurveBinding Binding=EditorCurveBinding.PPtrCurve("",typeof(SpriteRenderer),"m_Sprite");
    static readonly string[] Names={"SwordFollow","PogoCut","HealFocus","HurtRecoil","DeathHold","LedgeHold"};
    static Sprite[] Existing(string n)
    {
        var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Animations/SoldierAnimations/"+n+".anim");
        if(clip==null)throw new InvalidOperationException("Missing original motion "+n);
        var sprites=AnimationUtility.GetObjectReferenceCurve(clip,Binding).Select(k=>k.value as Sprite).Where(s=>s!=null).Distinct().ToArray();
        if(sprites.Length==0)throw new InvalidOperationException("Missing original keyframes "+n);return sprites;
    }
    static Sprite At(Sprite[] s,int i)=>s[Mathf.Clamp(i,0,s.Length-1)];
    static Texture2D SourceTexture(string file){var raw=new Texture2D(2,2,TextureFormat.RGBA32,false);if(!raw.LoadImage(File.ReadAllBytes(file)))throw new InvalidOperationException("Missing original sprite sheet "+file);return raw;}
    static Texture2D Motion(Texture2D raw,bool ledge,int index,int n)
    {
        if(raw.width!=56||raw.height!=56)throw new InvalidOperationException("Original single pose dimensions changed");
        int w=56,h=56;var src=raw.GetPixels32();var dst=new Color32[src.Length];int bottom=h,top=0;
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)if(src[x+y*w].a>0){bottom=Mathf.Min(bottom,y);top=Mathf.Max(top,y);}
        if(top-bottom<12)throw new InvalidOperationException("Original painted pose too short");
        float f=index/(float)(n-1),wave=Mathf.Sin(f*Mathf.PI*2),s=Mathf.Sin(f*Mathf.PI);
        for(int y=0;y<h;y++)
        {
            // Ledge hands/hair and sword contact tip remain exactly fixed.
            // Only lower torso/legs sway when hanging; pogo upper mass follows
            // the downward sword, then settles without another strike.
            float weight=ledge?1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(bottom+5,bottom+20,y)):Mathf.SmoothStep(0,1,Mathf.InverseLerp(bottom+9,bottom+25,y));
            int shift=Mathf.RoundToInt(weight*(ledge?2*wave:2*s-1.6f*f));
            int sy=y;if(!ledge)sy=Mathf.Clamp(y+Mathf.RoundToInt(weight*s),0,h-1);
            for(int x=0;x<w;x++){int sx=x-shift;if(sx>=0&&sx<w)dst[x+y*w]=src[sx+sy*w];}
        }
        var tex=new Texture2D(w,h,TextureFormat.RGBA32,false);tex.SetPixels32(dst);tex.Apply();return tex;
    }
    [MenuItem("Tools/Enemy Animation/Author Robin Combat Transitions")]
    static void Author()
    {
        CampaignCheckpointAudit.Clean();var ctrl=AssetDatabase.LoadAssetAtPath<AnimatorController>(Controller);
        if(ctrl==null||ctrl.layers.Length!=1||Directory.Exists(Art)||Directory.Exists(Clips))throw new InvalidOperationException("Requires original pre-combat controller");
        var sm=ctrl.layers[0].stateMachine;var before=sm.states.Select(s=>s.state).ToArray();if(before.Length!=28||before.Any(s=>Names.Contains(s.name)))throw new InvalidOperationException("Expected 28 prior native states");
        var sword=Existing("Attack");var heal=Existing("Spellcast");var hurt=Existing("TakingDamage");var death=Existing("Death");
        if(sword.Length<4||heal.Length!=8||hurt.Length!=4||death.Length<10)throw new InvalidOperationException("Original combat clip content differs");
        var pogo=SourceTexture(PogoSource);var ledge=SourceTexture(LedgeSource);
        var textures=new List<Texture2D>();var paths=new List<string>();
        for(int j=0;j<2;j++){int count=j==0?6:5;for(int i=0;i<count;i++){textures.Add(Motion(j==0?pogo:ledge,j!=0,i,count));paths.Add(Art+"/"+(j==0?"PogoCut":"LedgeHold")+"_"+i.ToString("D2")+".png");}}
        UnityEngine.Object.DestroyImmediate(pogo);UnityEngine.Object.DestroyImmediate(ledge);
        Directory.CreateDirectory(Art);Directory.CreateDirectory(Clips);
        for(int i=0;i<paths.Count;i++){File.WriteAllBytes(paths[i],textures[i].EncodeToPNG());UnityEngine.Object.DestroyImmediate(textures[i]);}
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        foreach(string path in paths){var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.spritePixelsPerUnit=16;var settings=new TextureImporterSettings();imp.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;imp.SetTextureSettings(settings);imp.spritePivot=new Vector2(.5f,.5f);imp.filterMode=FilterMode.Point;imp.alphaIsTransparency=true;imp.mipmapEnabled=false;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.SaveAndReimport();}
        Sprite[] New(string name,int count)=>Enumerable.Range(0,count).Select(i=>AssetDatabase.LoadAssetAtPath<Sprite>(Art+"/"+name+"_"+i.ToString("D2")+".png")).ToArray();
        // The first sword image is the existing extended attack4 pose, matching
        // immediate actual damage. Recovery frames now get a real slot inside
        // the existing half-second, instead of being cut off by the selector.
        Sprite[][] frames={new[]{At(sword,1),At(sword,1),At(sword,1),At(sword,2),At(sword,2),At(sword,2),At(sword,3),At(sword,3),At(sword,3),At(sword,3)},New("PogoCut",6),heal,hurt,death,New("LedgeHold",5)};
        float[] rates={20,20,16,20,12,8};
        for(int m=0;m<Names.Length;m++)
        {
            int n=frames[m].Length;var clip=new AnimationClip{name=Names[m],frameRate=rates[m]};var keys=new ObjectReferenceKeyframe[n+1];bool loop=m==5;
            for(int i=0;i<=n;i++){var sprite=frames[m][loop?i%n:Mathf.Min(i,n-1)];if(sprite==null)throw new InvalidOperationException("Missing combat pose");keys[i]=new ObjectReferenceKeyframe{time=i/rates[m],value=sprite};}
            AnimationUtility.SetObjectReferenceCurve(clip,Binding,keys);var cfg=AnimationUtility.GetAnimationClipSettings(clip);cfg.loopTime=loop;AnimationUtility.SetAnimationClipSettings(clip,cfg);
            AssetDatabase.CreateAsset(clip,Clips+"/"+Names[m]+".anim");var state=sm.AddState(Names[m],new Vector3(1310,100+m*65,0));state.motion=clip;state.writeDefaultValues=true;
        }
        EditorUtility.SetDirty(ctrl);EditorUtility.SetDirty(sm);AssetDatabase.SaveAssets();if(sm.states.Length!=34||before.Any(s=>!sm.states.Any(a=>a.state==s)))throw new InvalidOperationException("Previous 28 native states lost");
        Debug.Log("ROBIN COMBAT AUTHORING PASSED: six native states, 11 new sprite frames, original attack/heal/hurt/death source poses retimed to existing action windows.");
    }
}
#endif