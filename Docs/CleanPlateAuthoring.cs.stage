#if UNITY_EDITOR
using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static partial class CastleOpeningAuthoring
{
    [MenuItem("Tools/Adventure QA/Author Clean Plate and Second Wage")]
    static void AuthorCleanPlate()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        Sprite Import(string path)
        {
            var i=AssetImporter.GetAtPath(path) as TextureImporter;if(i==null)return null;
            i.textureType=TextureImporterType.Sprite;i.spriteImportMode=SpriteImportMode.Single;i.spritePixelsPerUnit=100;i.maxTextureSize=2048;i.filterMode=FilterMode.Point;i.textureCompression=TextureImporterCompression.Uncompressed;i.mipmapEnabled=false;i.alphaIsTransparency=true;i.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        var collector=Import("Assets/Art/CleanPlateCollector.png");var cart=Import("Assets/Art/CleanPlateCart.png");var ring=Import("Assets/Art/CleanPlateRing.png");
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        var coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        if(collector==null||cart==null||ring==null||font==null||outline==null||coin==null||ConversationCatalog.Get("quiet-acre-collector")==null||ConversationCatalog.Get("king-contract")?.beats.Any(b=>b.id=="the-second-wage")!=true){Debug.LogError("Clean Plate original assets or source dialogue missing.");return;}
        GameObject Visual(string name,Transform parent,Vector3 pos,Sprite sprite,float height,int order)
        {
            var o=NewObject(name,parent,pos);var sr=Undo.AddComponent<SpriteRenderer>(o);sr.sprite=sprite;sr.sortingLayerName="Ground Structure";sr.sortingOrder=order;o.transform.localScale=Vector3.one*(height/sprite.bounds.size.y);return o;
        }
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/GarrisonQuietAcre.unity",OpenSceneMode.Single);
        var hub=scene.GetRootGameObjects().Single(x=>x.name=="Garrison - Quiet Acre");
        var ground=scene.GetRootGameObjects().Single(x=>x.name=="Ground").GetComponentsInChildren<Tilemap>(true).Single(x=>x.GetComponent<TilemapCollider2D>()!=null);
        if(hub.transform.Find("A clean plate later visit")==null)
        {
            if(Enumerable.Range(-66,8).Any(x=>!ground.HasTile(new Vector3Int(x,0,0))||ground.HasTile(new Vector3Int(x,1,0))||ground.HasTile(new Vector3Int(x,2,0)))){Debug.LogError("Quiet Acre collector shelf clearance changed; refuse to place props.");return;}
            var story=NewObject("A clean plate later visit",hub.transform,Vector3.zero);
            var actor=NewObject("Anonymous Collector",story.transform,new Vector3(-64.7f,2.3f,0));
            Visual("Original white-coated Collector",actor.transform,actor.transform.position,collector,2.6f,4);
            var npc=Undo.AddComponent<PersistentConversation>(actor);var setup=new SerializedObject(npc);setup.FindProperty("conversationId").stringValue="quiet-acre-collector";setup.FindProperty("interactionRadius").floatValue=2.6f;setup.ApplyModifiedProperties();
            CreateLabel(actor.transform,"Collector name",new Vector3(-64.7f,4.15f,0),"<color=#F3C77A>COLLECTOR</color>",font,outline,3.0f,8);
            var cartArt=Visual("Covered cart",story.transform,new Vector3(-61.7f,2.4f,0),cart,2.25f,3);cartArt.transform.localRotation=Quaternion.Euler(0,0,-22);
            var ringRoot=NewObject("Exposed brass pull ring",story.transform,new Vector3(-65.1f,1.45f,0));
            Visual("Original brass hatch ring",ringRoot.transform,ringRoot.transform.position,ring,.95f,4);
            CreateLabel(ringRoot.transform,"Exposed ring label",new Vector3(-65.1f,3.2f,0),"<color=#F3C77A>BRASS PULL RING</color>",font,outline,2.45f,7);
            var state=Undo.AddComponent<CleanPlateScene>(story);state.collectorActor=actor;state.cart=cartArt;state.ring=ringRoot;state.conversation=npc;
            actor.SetActive(false);cartArt.SetActive(false);ringRoot.SetActive(false);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        scene=EditorSceneManager.OpenScene("Assets/Scenes/Castle6.unity",OpenSceneMode.Single);hub=scene.GetRootGameObjects().Single(x=>x.name=="Donut Garrison - Safe Haven");
        if(hub.transform.Find("King second wage reward")==null)
        {
            var king=hub.transform.Find("King of Donuts employer");if(king==null||king.GetComponent<PersistentConversation>()==null)throw new InvalidOperationException("Existing original employer missing.");
            var reward=NewObject("King second wage reward",hub.transform,Vector3.zero);
            ArchiveCache(reward.transform,coin,"Seven crowns from the King",KingSecondWageReveal.PickupId,new Vector3(-38.0f,2.74f,0),7);
            var pickup=reward.transform.Find("Seven crowns from the King").gameObject;var reveal=Undo.AddComponent<KingSecondWageReveal>(reward);reveal.coin=pickup;pickup.SetActive(false);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        EditorSceneManager.OpenScene("Assets/Scenes/GarrisonQuietAcre.unity",OpenSceneMode.Single);
        Debug.Log("CLEAN PLATE AND SECOND WAGE AUTHORED: original conditional Collector/cart/ring, King revisit and unique seven-crown reward. No physical room changes except the new reward trigger.");
    }
}
#endif
