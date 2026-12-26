#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using TMPro;

/// <summary>Preserves all existing lower-concourse content and authors one
/// optional, climbable waiting gallery. No new enemy, gate or reward.</summary>
public static class NeutralStationHubAuthoring
{
    const string Room="Assets/Scenes/Castle12.unity", Art="Assets/Art/TessStationClerk.png", Root="Neutral Station waiting gallery";
    const string Track="tess-station-clerk";
    [MenuItem("Tools/Opening Chapter/Author Neutral Station Waiting Gallery")]
    static void Author()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty)return;
        var importer=AssetImporter.GetAtPath(Art) as TextureImporter;
        if(importer==null){Debug.LogError("Missing original ticket clerk sprite.");return;}
        if(importer.textureType!=TextureImporterType.Sprite||importer.spriteImportMode!=SpriteImportMode.Single){importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.spritePixelsPerUnit=100;importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();}
        var npcSprite=AssetDatabase.LoadAssetAtPath<Sprite>(Art);
        var body=AssetDatabase.LoadAssetAtPath<Tile>("Assets/Art/SiegeTerrain/AshlarBody.asset")?.sprite;
        var edge=AssetDatabase.LoadAssetAtPath<Tile>("Assets/Art/SiegeTerrain/SilverTop.asset")?.sprite;
        if(npcSprite==null||body==null||edge==null){Debug.LogError("Missing original station art.");return;}
        var previous=SceneManager.GetActiveScene().path;var backup=Path.Combine("Backups","NeutralStationHub-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);File.Copy(Room,Path.Combine(backup,"Castle12.unity"),false);
        Scene s=EditorSceneManager.OpenScene(Room,OpenSceneMode.Single);
        try
        {
            if(s.GetRootGameObjects().Any(o=>o.name==Root))throw new InvalidOperationException("Waiting gallery already authored.");
            T[] All<T>()where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
            var doors=All<RoomTransition>();if(doors.Count(d=>d.gameObject.activeInHierarchy)!=3||All<EnemyBase>().Any(e=>e.gameObject.activeInHierarchy)||All<EnemyGauntletRoom>().Any(e=>e.gameObject.activeInHierarchy))throw new InvalidOperationException("Room role changed; re-evaluate hub design.");
            var enclosure=All<RoomBoundaryEnclosure>().Single();
            var previousMarkers=doors.Cast<Component>().Concat(All<RoomEntryPoint>()).Concat(All<Checkpoint>()).ToDictionary(c=>c, c=>EditorJsonUtility.ToJson(c));
            var ground=All<Tilemap>().First(t=>t.GetComponent<TilemapCollider2D>()!=null);string physical=EditorJsonUtility.ToJson(ground);
            var root=new GameObject(Root);SceneManager.MoveGameObjectToScene(root,s);
            Material mat=ground.GetComponent<TilemapRenderer>().sharedMaterial;
            var deckSpecs=new[]{(-45.5f,-43f,2.6f),(-42.9f,-40.5f,4.6f),(-40.4f,-35.6f,6.8f),(-35.5f,-33.25f,4.6f),(-33.2f,-30.5f,2.6f)};
            foreach(var d in deckSpecs)
            {
                var width=d.Item2-d.Item1;float x=(d.Item1+d.Item2)*.5f,y=d.Item3;
                if(!enclosure.ContainsPlayablePosition(new Vector2(x,y+2.6f),.25f))throw new InvalidOperationException("Deck would clip outer enclosure.");
                var slab=New(root.transform,"Hub deck | "+x,new Vector2(x,y-.26f));slab.layer=LayerMask.NameToLayer("Ground");
                var collider=slab.AddComponent<BoxCollider2D>();collider.size=new Vector2(width,.52f);
                SpriteAt(slab.transform,"Ashlar body",new Vector2(x,y-.35f),body,new Vector2(width,.35f),mat,Color.white,0,true);
                SpriteAt(slab.transform,"Silver walking edge",new Vector2(x,y-.11f),edge,new Vector2(width,.22f),mat,Color.white,1,true);
                // Low contrast, strictly visual supports bring the levels into the station architecture.
                SpriteAt(root.transform,"Gallery support",new Vector2(x,(y+1f)/2f),body,new Vector2(.27f,Mathf.Max(.5f,y-1.02f)),mat,new Color(.55f,.58f,.60f),-3,true);
            }
            var npc=New(root.transform,"Tess, station ticket clerk",new Vector2(-38f,7.95f));
            var renderer=npc.AddComponent<SpriteRenderer>();renderer.sprite=npcSprite;renderer.sortingLayerName="NPCs";renderer.sortingOrder=3;
            npc.transform.localScale=Vector3.one*(2.15f/npcSprite.bounds.size.y);
            var conversation=npc.AddComponent<PersistentConversation>();var serialized=new SerializedObject(conversation);serialized.FindProperty("conversationId").stringValue=Track;serialized.FindProperty("interactionRadius").floatValue=2.1f;serialized.FindProperty("autoStartWhenNear").boolValue=false;serialized.ApplyModifiedPropertiesWithoutUndo();
            var sample=All<TextMeshPro>().FirstOrDefault(x=>x.font!=null);if(sample!=null)
            {
                Label(root.transform,"Waiting gallery sign",new Vector2(-38,10.85f),"<color=#F3C77A>WAITING GALLERY</color>",sample,5.7f,3.3f);
                Label(root.transform,"Ticket clerk name",new Vector2(-38,9.65f),"TESS · TICKET CLERK",sample,5.5f,2.8f);
            }
            // Small timber bench and waiting luggage are visual props, never collision.
            Color wood=new Color(.47f,.38f,.29f),brass=new Color(.86f,.69f,.42f);
            SpriteAt(root.transform,"Bench seat",new Vector2(-36.5f,7.18f),body,new Vector2(1.4f,.15f),mat,wood,0,false);
            foreach(float x in new[]{-37.05f,-35.95f})SpriteAt(root.transform,"Bench legs",new Vector2(x,6.97f),body,new Vector2(.12f,.34f),mat,wood,0,false);
            SpriteAt(root.transform,"Leather luggage",new Vector2(-40f,7.12f),body,new Vector2(.7f,.50f),mat,wood,0,false);
            SpriteAt(root.transform,"Luggage clasp",new Vector2(-40f,7.12f),body,new Vector2(.12f,.17f),mat,brass,1,false);
            Physics2D.SyncTransforms();
            if(previousMarkers.Any(k=>EditorJsonUtility.ToJson(k.Key)!=k.Value)||physical!=EditorJsonUtility.ToJson(ground)||All<RoomTransition>().Length!=doors.Length)throw new InvalidOperationException("Existing station collision or markers changed.");
            var boxes=root.GetComponentsInChildren<BoxCollider2D>();if(boxes.Length!=5||boxes.Any(c=>c.isTrigger||c.attachedRigidbody!=null))throw new InvalidOperationException("Unexpected waiting gallery physics.");
            EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))throw new IOException("Could not save gallery.");
            Debug.Log("NEUTRAL STATION WAITING GALLERY AUTHORED: five solid terraces, original NPC, optional conversation and visual-only seating/luggage; all previous doors/rest/entry and tile data unchanged. "+backup);
        }
        catch(Exception e){Debug.LogError("NEUTRAL STATION WAITING GALLERY FAILED: "+e);var edited=s.GetRootGameObjects().SingleOrDefault(x=>x.name==Root);if(edited!=null)UnityEngine.Object.DestroyImmediate(edited);}
        finally{if(!string.IsNullOrWhiteSpace(previous)&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(previous,OpenSceneMode.Single);}
    }
    [MenuItem("Tools/Opening Chapter/Polish Neutral Station Clerk Sprite")]
    static void PolishSprite()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.GetActiveScene().isDirty)return;
        var importer=AssetImporter.GetAtPath(Art) as TextureImporter;if(importer==null)return;
        importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.spritePixelsPerUnit=100;importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Art);if(sprite==null||sprite.rect.width<900||sprite.rect.height<900){Debug.LogError("Ticket clerk sprite is not the full original transparent source.");return;}
        string previous=SceneManager.GetActiveScene().path;var backup=Path.Combine("Backups","NeutralClerkSprite-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);File.Copy(Room,Path.Combine(backup,"Castle12.unity"),false);
        var scene=EditorSceneManager.OpenScene(Room,OpenSceneMode.Single);var npc=scene.GetRootGameObjects().Single(x=>x.name==Root).transform.Find("Tess, station ticket clerk");
        var sr=npc.GetComponent<SpriteRenderer>();sr.sprite=sprite;npc.localScale=Vector3.one*(2.15f/sprite.bounds.size.y);npc.position=new Vector3(-38,7.72f,0);
        // The old dispatch sign initially overlapped the new upper deck.
        // Keep the board's actual transform, trigger radius and data untouched;
        // lower only its independent presentation label onto the concourse.
        var board=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<FieldDispatchBoard>(true)).Single();
        if(board.statusLabel!=null){var rect=board.statusLabel.rectTransform;rect.anchoredPosition=new Vector2(rect.anchoredPosition.x,2.55f);board.statusLabel.fontSize=Mathf.Min(board.statusLabel.fontSize,3.0f);EditorUtility.SetDirty(rect);}
        // The old end wall reaches x=-30.2 in live play, so the initial
        // 1.5-unit space beyond the last stair was too narrow to drop through.
        // Pull the stair back to leave a real exit landing that fits the hero.
        var gallery=npc.parent;var east=gallery.Find("Hub deck | -31.85");if(east!=null)
        {
            var c=east.GetComponent<BoxCollider2D>();c.size=new Vector2(1.55f,c.size.y);east.position=new Vector3(-32.425f,east.position.y,0);
            foreach(var art in east.GetComponentsInChildren<SpriteRenderer>())art.size=new Vector2(1.55f,art.size.y);
            var brace=gallery.GetComponentsInChildren<SpriteRenderer>().FirstOrDefault(x=>x.name=="Gallery support"&&Mathf.Abs(x.transform.position.x+31.85f)<.1f);if(brace!=null)brace.transform.position=new Vector3(-32.425f,brace.transform.position.y,0);
        }
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        Debug.Log($"NEUTRAL CLERK FULL ORIGINAL ART PASSED: {sprite.rect.width}x{sprite.rect.height} single sprite; original room physics unchanged, new east stair narrowed for safe descent.");if(!string.IsNullOrEmpty(previous))EditorSceneManager.OpenScene(previous,OpenSceneMode.Single);
    }
    static GameObject New(Transform parent,string name,Vector2 p){var o=new GameObject(name);o.transform.SetParent(parent,false);o.transform.position=p;return o;}
    static void SpriteAt(Transform parent,string name,Vector2 p,Sprite sprite,Vector2 size,Material mat,Color tint,int order,bool tiled)
    {
        var o=New(parent,name,p);var sr=o.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sharedMaterial=mat;sr.color=tint;sr.sortingLayerName="Ground Structure";sr.sortingOrder=order;
        if(tiled){sr.drawMode=SpriteDrawMode.Tiled;sr.size=size;}else o.transform.localScale=new Vector3(size.x/sprite.bounds.size.x,size.y/sprite.bounds.size.y,1);
    }
    static void Label(Transform parent,string name,Vector2 p,string text,TextMeshPro sample,float width,float size)
    {
        var o=New(parent,name,p);var t=o.AddComponent<TextMeshPro>();t.font=sample.font;t.fontSharedMaterial=sample.fontSharedMaterial;t.text=text;t.fontSize=size;t.alignment=TextAlignmentOptions.Center;t.rectTransform.sizeDelta=new Vector2(width,1f);t.color=new Color32(230,229,223,255);
        var r=o.GetComponent<MeshRenderer>();r.sortingLayerName="Foreground";r.sortingOrder=2;
    }
}
#endif
