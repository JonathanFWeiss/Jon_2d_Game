#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
public static class Draft3OpeningAuthoring
{
    [MenuItem("Tools/Draft 3 Opening/Apply Original River Staging")]
    static void River()
    {
        const string path="Assets/Resources/Draft3OpeningCinematic.prefab";
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)throw new InvalidOperationException("Opening art requires Edit Mode.");
        var original=AssetDatabase.LoadAssetAtPath<GameObject>(path);
        var water=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/CastleAqueductBackdrop.png").OfType<Sprite>().FirstOrDefault();
        if(original==null||water==null)throw new InvalidOperationException("Missing original opening prefab or river art.");
        var root=PrefabUtility.LoadPrefabContents(path);
        try{root.GetComponent<Draft3OpeningCinematic>().river=water;PrefabUtility.SaveAsPrefabAsset(root,path);AssetDatabase.SaveAssets();Debug.Log("DRAFT3 OPENING RIVER STAGING PASSED: original river art reference saved.");}
        finally{PrefabUtility.UnloadPrefabContents(root);}
    }
    [MenuItem("Tools/Opening Chapter/Author Draft 3 Opening Cinematic")]
    static void Author()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)throw new InvalidOperationException("Opening art requires Edit Mode.");
        const string path="Assets/Resources/Draft3OpeningCinematic.prefab";
        if(AssetDatabase.LoadAssetAtPath<GameObject>(path)!=null)throw new InvalidOperationException("Existing opening prefab must be preserved; not overwriting.");
        Sprite SpriteAt(string name,string key=null)
        {
            var list=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/"+name).OfType<Sprite>().ToArray();
            var s=key==null?list.FirstOrDefault():list.SingleOrDefault(x=>x.name==key);
            if(s==null)throw new InvalidOperationException("No exact sprite: "+name+" "+key);
            return s;
        }
        var g=new GameObject("Draft 3 Opening Cinematic");
        try
        {
            var c=g.AddComponent<Draft3OpeningCinematic>();
            c.bridge=SpriteAt("AgnesBridge.png");c.pip=SpriteAt("PipArcher.png");
            c.robin=SpriteAt("RobinLand/IdleLook_00.png");c.robinLift=SpriteAt("RobinLand/TurnPlant_01.png");
            c.captain=SpriteAt("LateStoryCharacters.png","CaptainBrindle");
            c.thrower=SpriteAt("Enemies/Thrower/Pancake_thrower arms down.png");
            c.ball=SpriteAt("Enemies/Thrower/Pancake_Throwers spike ball.png");
            c.backdrop=SpriteAt("SiegeLegacyBackdrop.png");c.gate=AssetDatabase.LoadAllAssetsAtPath("Assets/Resources/CastleDoorway.png").OfType<Sprite>().FirstOrDefault();
            if(PrefabUtility.SaveAsPrefabAsset(g,path)==null)throw new InvalidOperationException("Could not persist intro resource.");
            AssetDatabase.SaveAssets();Debug.Log("DRAFT3 OPENING ART AUTHOR PASSED: original sprite references in Resources prefab.");
        }
        finally{UnityEngine.Object.DestroyImmediate(g);}
    }
}
#endif

