#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

public static class RemainingHubResidentSpriteAuthoring
{

    [MenuItem("Tools/Opening Chapter/Import Eight Remaining Hub Residents")]
    static void Import(){ImportSheet("Assets/Art/HubResidentsBatch2.png",new[]{"SedgeStitcher","HollisLookout","NibClerk","RollinPorter"},1254,1254);ImportSheet("Assets/Art/HubResidentsBatch3.png",new[]{"TallyClerk","MnemeKeeper","ParchReader","VeraVolunteer"},1218,1292);}
    static void ImportSheet(string Path,string[] names,int width,int height)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)return;
        var imp=AssetImporter.GetAtPath(Path) as TextureImporter;if(imp==null){Debug.LogError("Missing original four-resident source sheet.");return;}
        imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Multiple;imp.spritePixelsPerUnit=100;imp.filterMode=FilterMode.Point;imp.mipmapEnabled=false;imp.alphaIsTransparency=true;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.SaveAndReimport();
        imp=AssetImporter.GetAtPath(Path) as TextureImporter;var f=new SpriteDataProviderFactories();f.Init();var provider=f.GetSpriteEditorDataProviderFromObject(imp);provider.InitSpriteEditorDataProvider();
        var old=provider.GetSpriteRects();var rects=new[]{new Rect(0,height/2,width/2,height/2),new Rect(width/2,height/2,width/2,height/2),new Rect(0,0,width/2,height/2),new Rect(width/2,0,width/2,height/2)};
        var slices=names.Select((n,i)=>new SpriteRect{name=n,rect=rects[i],alignment=SpriteAlignment.Center,pivot=new Vector2(.5f,.5f),spriteID=old.FirstOrDefault(s=>s.name==n)?.spriteID??GUID.Generate()}).ToArray();
        provider.SetSpriteRects(slices);provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(slices.Select(s=>new SpriteNameFileIdPair(s.name,s.spriteID)));provider.Apply();imp.SaveAndReimport();
        var sprites=AssetDatabase.LoadAllAssetsAtPath(Path).OfType<Sprite>().ToArray();if(sprites.Length!=4||names.Any(n=>!sprites.Any(s=>s.name==n))){Debug.LogError("Original four resident slice import failed.");return;}
        Debug.Log("ORIGINAL REMAINING HUB RESIDENT SHEET IMPORT PASSED: "+string.Join(", ",sprites.Select(s=>$"{s.name} {s.rect.width}x{s.rect.height}")));
    }
}
#endif
