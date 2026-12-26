#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

public static class HubResidentSpriteAuthoring
{
    const string Path="Assets/Art/HubResidentsBatch1.png";
    [MenuItem("Tools/Opening Chapter/Import Four Original Hub Residents")]
    static void Import()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)return;
        var imp=AssetImporter.GetAtPath(Path) as TextureImporter;if(imp==null){Debug.LogError("Missing original four-resident source sheet.");return;}
        imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Multiple;imp.spritePixelsPerUnit=100;imp.filterMode=FilterMode.Point;imp.mipmapEnabled=false;imp.alphaIsTransparency=true;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.SaveAndReimport();
        imp=AssetImporter.GetAtPath(Path) as TextureImporter;var f=new SpriteDataProviderFactories();f.Init();var provider=f.GetSpriteEditorDataProviderFromObject(imp);provider.InitSpriteEditorDataProvider();
        var old=provider.GetSpriteRects();string[] names={"DarnaMender","FennMillwright","RillValveAttendant","OmaOvenKeeper"};
        // Source sheet inspected at 1263x1246: all four silhouettes isolated with visible gutters.
        var rects=new[]{new Rect(0,623,631,623),new Rect(631,623,632,623),new Rect(0,0,631,623),new Rect(631,0,632,623)};
        var slices=names.Select((n,i)=>new SpriteRect{name=n,rect=rects[i],alignment=SpriteAlignment.Center,pivot=new Vector2(.5f,.5f),spriteID=old.FirstOrDefault(s=>s.name==n)?.spriteID??GUID.Generate()}).ToArray();
        provider.SetSpriteRects(slices);provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(slices.Select(s=>new SpriteNameFileIdPair(s.name,s.spriteID)));provider.Apply();imp.SaveAndReimport();
        var sprites=AssetDatabase.LoadAllAssetsAtPath(Path).OfType<Sprite>().ToArray();if(sprites.Length!=4||names.Any(n=>!sprites.Any(s=>s.name==n))){Debug.LogError("Original four resident slice import failed.");return;}
        Debug.Log("ORIGINAL FOUR HUB RESIDENTS IMPORT PASSED: "+string.Join(", ",sprites.Select(s=>$"{s.name} {s.rect.width}x{s.rect.height}")));
    }
}
#endif
