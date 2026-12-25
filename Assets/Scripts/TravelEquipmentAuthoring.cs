#if UNITY_EDITOR
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static partial class CastleOpeningAuthoring
{
    [MenuItem("Tools/Travel/Author Equipment Merchants")]
    static void AuthorEquipmentMerchants()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string path="Assets/Art/TravelEquipment.png";
        var importer=AssetImporter.GetAtPath(path) as TextureImporter;if(importer==null){Debug.LogError("Equipment atlas missing");return;}
        importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Multiple;importer.maxTextureSize=4096;importer.spritePixelsPerUnit=100;importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.SaveAndReimport();
        importer=AssetImporter.GetAtPath(path) as TextureImporter;var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();var old=provider.GetSpriteRects();var slices=TravelEquipment.Offers.Select((o,i)=>new SpriteRect{name=o.Sprite,rect=new Rect(i*724,0,724,724),alignment=SpriteAlignment.Center,pivot=new Vector2(.5f,.5f),spriteID=old.FirstOrDefault(s=>s.name==o.Sprite)?.spriteID??GUID.Generate()}).ToArray();provider.SetSpriteRects(slices);provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(slices.Select(s=>new SpriteNameFileIdPair(s.name,s.spriteID)));provider.Apply();importer.SaveAndReimport();
        var sprites=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToDictionary(s=>s.name);var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        int authored=0;
        foreach(var offer in TravelEquipment.Offers)
        {
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/"+offer.Scene+".unity",OpenSceneMode.Single);var roots=scene.GetRootGameObjects();var found=roots.SelectMany(r=>r.GetComponentsInChildren<TravelEquipmentPost>(true)).ToArray();if(found.Length==1&&found[0].itemId==offer.Id)continue;if(found.Length!=0||!sprites.TryGetValue(offer.Sprite,out var sprite)||font==null||outline==null){Debug.LogError("Invalid equipment merchant or art in "+offer.Scene);return;}
            var ground=roots.Single(r=>r.name=="Ground").GetComponentInChildren<Tilemap>();var bounds=roots.Single(r=>r.name=="CameraBounds").GetComponent<PolygonCollider2D>();var floor=ground.GetTile(new Vector3Int(-64,0,0));int oldWall=offer.Scene=="Castle12"?-54:offer.Scene=="SyrupworksServiceTunnel"?-43:-55;int newWall=oldWall+12;var wall=ground.GetTile(new Vector3Int(oldWall,3,0));var tile=ground.GetSprite(new Vector3Int(-64,0,0));if(wall==null||floor==null||tile==null||roots.SelectMany(r=>r.GetComponentsInChildren<RoomTransition>(true)).Any(d=>d.gameObject.activeInHierarchy&&Vector2.Distance(d.transform.position,new Vector2(offer.X,2.74f))<4)){Debug.LogError("Equipment annex floor or door clearance invalid in "+offer.Scene);return;}
            Undo.RegisterCompleteObjectUndo(ground,"Extend quiet merchant annex");for(int y=1;y<=12;y++)ground.SetTile(new Vector3Int(oldWall,y,0),null);RailLedge(ground,floor,oldWall,newWall,0);RailLedge(ground,floor,oldWall,newWall,12);for(int y=1;y<=12;y++)ground.SetTile(new Vector3Int(newWall,y,0),wall);RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"Expand annex confiner");bounds.pathCount=1;bounds.SetPath(0,new[]{(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-3,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(newWall+1,-3,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(newWall+1,13,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,13,0))});
            var root=NewObject("Travel equipment annex",null,Vector3.zero);var vista=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/"+(offer.Scene=="Castle12"?"FreightDepotBackdrop":offer.Scene=="SyrupworksServiceTunnel"?"SyrupworksBackdrop":"YeastProofingBackdrop")+".png");if(vista!=null){CreateDropfieldVista(root.transform,vista,new Vector3(oldWall+6,5.8f,0),13,18,false);var sr=root.GetComponentsInChildren<SpriteRenderer>(true).FirstOrDefault();if(sr!=null)sr.color=new Color(.49f,.59f,.62f);}
            var jamb=NewObject("Merchant annex frame",root.transform,new Vector3(oldWall-.15f,6.5f,0));var frame=Undo.AddComponent<SpriteRenderer>(jamb);frame.sprite=tile;frame.drawMode=SpriteDrawMode.Tiled;frame.size=new Vector2(.9f,13);frame.sortingLayerName="Background";frame.sortingOrder=11;frame.color=new Color(.37f,.43f,.44f);
            var shelf=NewObject(offer.Name+" merchant shelf",root.transform,new Vector3(offer.X,2.74f,0));var post=Undo.AddComponent<TravelEquipmentPost>(shelf);post.itemId=offer.Id;post.radius=2.15f;
            var prop=NewObject("Original "+offer.Name+" stock",shelf.transform,new Vector3(offer.X,2.43f,0));var stock=Undo.AddComponent<SpriteRenderer>(prop);stock.sprite=sprite;stock.sortingLayerName="Ground Structure";stock.sortingOrder=1;prop.transform.localScale=Vector3.one*(3.05f/sprite.bounds.size.y);post.stock=stock;
            var counter=NewObject("Nonblocking equipment counter",shelf.transform,new Vector3(offer.X,1.23f,0));var counterArt=Undo.AddComponent<SpriteRenderer>(counter);counterArt.sprite=tile;counterArt.drawMode=SpriteDrawMode.Tiled;counterArt.size=new Vector2(4.2f,.45f);counterArt.sortingLayerName="Ground Structure";counterArt.sortingOrder=0;counterArt.color=new Color(.72f,.56f,.37f);
            post.statusLabel=CreateLabel(shelf.transform,"Equipment quote",new Vector3(offer.X,5.15f,0),offer.Name,font,outline,3.15f,11).GetComponent<TextMeshPro>();post.statusLabel.rectTransform.sizeDelta=new Vector2(11,3.6f);
            CreateLabel(root.transform,"Supply alcove title",new Vector3(offer.X,8.5f,0),"<color=#F6D89F><b>TRAVEL OUTFITTER</b></color>\n<size=76%>Optional gear • permanent ownership</size>",font,outline,3.8f,11);CreateWarmLight(root.transform,new Vector3(offer.X,4.8f,0),"Outfitter lantern");EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;authored++;
        }
        Debug.Log("TRAVEL EQUIPMENT AUTHORED: "+authored+" new safe annex shelves; three optional catalogued goods and original art.");
    }
}
#endif
