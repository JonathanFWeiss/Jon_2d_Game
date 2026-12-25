#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class BestiaryPortraitAuthoring
{
    private const string AssetPath="Assets/Resources/BestiaryPortraits.asset";
    private static Sprite PrefabSprite(string path)
    {
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if(prefab==null)return null;
        var root=prefab.GetComponent<SpriteRenderer>();
        if(root!=null&&root.sprite!=null)return root.sprite;
        return prefab.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.sprite!=null).OrderByDescending(r=>r.sprite.rect.width*r.sprite.rect.height).FirstOrDefault()?.sprite;
    }
    [MenuItem("Tools/Bestiary/Build Portrait Atlas")]
    private static void Build()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode){Debug.LogWarning("Run portrait authoring in Edit Mode.");return;}
        var p=new[]
        {
            (BestiaryCatalog.BeetleId,PrefabSprite("Assets/Prefabs/Enemies/Beetle 1.prefab")),
            (BestiaryCatalog.CrowId,PrefabSprite("Assets/Prefabs/Enemies/Crow.prefab")),
            (BestiaryCatalog.WarriorId,PrefabSprite("Assets/Prefabs/Enemies/PancakeWarrior.prefab")),
            (BestiaryCatalog.ThrowerId,PrefabSprite("Assets/Prefabs/Enemies/Pancake Thrower.prefab")),
            (BestiaryCatalog.ShouterId,PrefabSprite("Assets/Prefabs/Enemies/PancakeShouter.prefab")),
            (BestiaryCatalog.JetpackId,PrefabSprite("Assets/Prefabs/Enemies/Jetpack Pancake .prefab")),
            (BestiaryCatalog.SlimeId,PrefabSprite("Assets/Prefabs/Syrup Slime.prefab")),
            (BestiaryCatalog.StackId,PrefabSprite("Assets/Prefabs/Enemies/StackWarrior.prefab")),
            (BestiaryCatalog.RegulatorId,AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/PressureRegulator.png")),
            (BestiaryCatalog.KingId,AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Enemies/RocketPack/Pancake Jetpack.png").OfType<Sprite>().FirstOrDefault()),
            (BestiaryCatalog.InspectorId,AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/PressureRegulator.png")),
            (BestiaryCatalog.ArchiveStackerId,AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/ArchiveStacker.png")),
            (BestiaryCatalog.BellowsMiteId,AssetDatabase.LoadAllAssetsAtPath("Assets/Art/YeastBellowsMite.png").OfType<Sprite>().FirstOrDefault()),
            (BestiaryCatalog.SourdoughKeeperId,AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/SourdoughKeeper.png")),
            (BestiaryCatalog.CisternSkaterId,AssetDatabase.LoadAllAssetsAtPath("Assets/Art/GarrisonCisternSkater.png").OfType<Sprite>().FirstOrDefault()),
            (BestiaryCatalog.BlotMothId,AssetDatabase.LoadAllAssetsAtPath("Assets/Art/ArchiveBlotMoth.png").OfType<Sprite>().FirstOrDefault()),
            (BestiaryCatalog.SiltLanternId,AssetDatabase.LoadAllAssetsAtPath("Assets/Art/SyrupworksSiltLantern.png").OfType<Sprite>().FirstOrDefault()),
            (BestiaryCatalog.RibbonWardenId,AssetDatabase.LoadAllAssetsAtPath("Assets/Art/DropfieldsRibbonWarden.png").OfType<Sprite>().FirstOrDefault()),
            (BestiaryCatalog.ReclaimerId,AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/HarvestReclaimer.png")),
            (BestiaryCatalog.SluiceShellId,AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/CastleSluiceShell.png")),
            (BestiaryCatalog.RedactorId,AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/ArchiveRedactor.png")),
            (BestiaryCatalog.BelfryTickerId,AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/GarrisonBelfryTicker.png")),
            (BestiaryCatalog.BellwrightId,AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/GarrisonBellwright.png")),
            (BestiaryCatalog.SailbackId,AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/YeastSailback.png")),
            (BestiaryCatalog.DecanterId,AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/SyrupworksDecanter.png")),
            (BestiaryCatalog.BrindleRoofId,AssetDatabase.LoadAllAssetsAtPath("Assets/Art/LateStoryCharacters.png").OfType<Sprite>().SingleOrDefault(s=>s.name=="CaptainBrindle"))
        };
        if(p.Any(e=>e.Item2==null)){Debug.LogError("BESTIARY PORTRAITS MISSING: "+string.Join(", ",p.Where(e=>e.Item2==null).Select(e=>e.Item1)));return;}
        var atlas=AssetDatabase.LoadAssetAtPath<BestiaryPortraits>(AssetPath);
        if(atlas==null){atlas=ScriptableObject.CreateInstance<BestiaryPortraits>();AssetDatabase.CreateAsset(atlas,AssetPath);}
        atlas.portraits=p.Select(x=>new BestiaryPortraits.Portrait{speciesId=x.Item1,sprite=x.Item2}).ToArray();
        EditorUtility.SetDirty(atlas);AssetDatabase.SaveAssets();
        Debug.Log("BESTIARY PORTRAIT ATLAS PASSED: "+p.Length+" authored species, existing sprite references.");
    }
}
#endif
