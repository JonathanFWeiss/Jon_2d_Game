#if UNITY_EDITOR
using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static class Draft3CivilAuthoring
{
    [MenuItem("Tools/Adventure QA/Author Draft 3 Civil Interval")]
    static void Author()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Start in clean Edit Mode.");
        var before=SceneManager.GetActiveScene();
        var roof=SceneManager.GetSceneByName("GarrisonEastMillRoof");bool openRoof=!roof.isLoaded;
        var road=SceneManager.GetSceneByName("GarrisonWhiteCartRoad");bool openRoad=!road.isLoaded;
        if(openRoof)roof=EditorSceneManager.OpenScene("Assets/Scenes/GarrisonEastMillRoof.unity",OpenSceneMode.Additive);
        if(openRoad)road=EditorSceneManager.OpenScene("Assets/Scenes/GarrisonWhiteCartRoad.unity",OpenSceneMode.Additive);
        try
        {
            if(road.GetRootGameObjects().Any(x=>x.name=="Draft 3 civil interval"))throw new InvalidOperationException("Scene already staged.");
            var boss=roof.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<BrindleDropCaptain>(true)).Single();
            var g=road.GetRootGameObjects().Single(x=>x.name=="Ground").GetComponentsInChildren<Tilemap>(true).Single(x=>x.GetComponent<TilemapCollider2D>()!=null);
            var tile=g.GetSprite(new Vector3Int(-76,0,0));if(tile==null)tile=g.GetSprite(new Vector3Int(-64,0,0));
            var cartSprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/CleanPlateCart.png");
            var winchSprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");
            var guardPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");
            var guardSprite=guardPrefab?.GetComponentsInChildren<SpriteRenderer>(true).FirstOrDefault(s=>s.sprite!=null)?.sprite;
            if(tile==null||cartSprite==null||winchSprite==null||boss.art.sprite==null||guardSprite==null)throw new InvalidOperationException("Civil interval original artwork missing.");
            var root=new GameObject("Draft 3 civil interval");SceneManager.MoveGameObjectToScene(root,road);
            GameObject Obj(string name,Transform parent,Vector3 position){var o=new GameObject(name);SceneManager.MoveGameObjectToScene(o,road);o.transform.SetParent(parent,false);o.transform.position=position;return o;}
            GameObject Art(string n,Transform parent,Vector3 p,Sprite sprite,float h,Color color,int order=4)
            {
                var o=Obj(n,parent,p);var art=o.AddComponent<SpriteRenderer>();art.sprite=sprite;art.color=color;art.sortingLayerName="NPCs";art.sortingOrder=order;
                o.transform.localScale=Vector3.one*(h/sprite.bounds.size.y);return o;
            }
            var stage=root.AddComponent<Draft3CivilInterval>();
            var cast=Art("Brindle at the pipe",root.transform,new Vector3(-72.5f,2.75f,0),boss.art.sprite,2.7f,Color.white);
            var convo=cast.AddComponent<PersistentConversation>();var so=new SerializedObject(convo);so.FindProperty("conversationId").stringValue=Draft3CivilInterval.Track;so.FindProperty("interactionRadius").floatValue=2.4f;so.ApplyModifiedPropertiesWithoutUndo();stage.cast=cast;
            stage.guard=Art("Guard beyond bars",root.transform,new Vector3(-69.9f,2.55f,0),guardSprite,2.2f,new Color(.68f,.72f,.77f));
            stage.cart=Art("Passing white cart",root.transform,new Vector3(-78.2f,1.9f,0),cartSprite,1.65f,Color.white,6);
            var grate=Obj("Real iron grate pivot",root.transform,new Vector3(-76.5f,1.06f,0));grate.layer=g.gameObject.layer;stage.grate=grate.transform;
            for(int i=0;i<5;i++)
            {
                var a=Art("Iron grate bar "+i,grate.transform,grate.transform.position+new Vector3((i-2)*.14f,2.15f,0),tile,4.3f,new Color(.35f,.44f,.49f),3);
                a.transform.localScale=new Vector3(.095f/tile.bounds.size.x,4.3f/tile.bounds.size.y,1);
            }
            for(int i=0;i<3;i++)
            {
                var a=Art("Riveted crossmember "+i,grate.transform,grate.transform.position+new Vector3(0,.25f+i*1.8f,0),tile,.14f,new Color(.65f,.49f,.29f),4);
                a.transform.localScale=new Vector3(.92f/tile.bounds.size.x,.14f/tile.bounds.size.y,1);
            }
            var box=grate.AddComponent<BoxCollider2D>();box.offset=new Vector2(0,2.15f);box.size=new Vector2(.55f,4.3f);box.enabled=false;stage.grateCollider=box;
            var h=Art("Millhand hinge pin",root.transform,new Vector3(-74.85f,2.35f,0),winchSprite,1.2f,new Color(.99f,.82f,.56f));stage.hinge=h.transform;
            var label=Obj("Source scene hinge prompt",root.transform,new Vector3(-74.6f,5.7f,0)).AddComponent<TextMeshPro>();label.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");label.fontSize=2.7f;label.alignment=TextAlignmentOptions.Center;label.rectTransform.sizeDelta=new Vector2(12,4);label.sortingLayerID=SortingLayer.NameToID("NPCs");label.sortingOrder=10;stage.status=label;
            GameObject Paper(string n,Vector3 p,Color color)
            {
                var o=Art(n,root.transform,p,tile,.42f,color,8);o.transform.localScale=new Vector3(.65f/tile.bounds.size.x,.42f/tile.bounds.size.y,1);return o;
            }
            stage.warrant=Paper("Julian warrant in Brindle's hand",new Vector3(-72f,3.2f,0),new Color(.94f,.86f,.68f));
            stage.receipt=Paper("Guard's replacement receipt",new Vector3(-71.05f,2.92f,0),new Color(.91f,.88f,.8f));
            var portal=Obj("Portal under the guard",root.transform,new Vector3(-69.9f,1.16f,0));stage.portal=portal;
            var line=portal.AddComponent<LineRenderer>();line.useWorldSpace=false;line.loop=true;line.positionCount=32;line.startWidth=line.endWidth=.07f;line.sharedMaterial=AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");line.startColor=line.endColor=new Color(.34f,.88f,1f);line.sortingLayerName="NPCs";line.sortingOrder=9;
            for(int i=0;i<32;i++){float t=2*Mathf.PI*i/32;line.SetPosition(i,new Vector3(Mathf.Cos(t)*1.35f,Mathf.Sin(t)*.35f,0));}
            // Only strict new saves enable the component/props; legacy art and
            // navigation are unchanged. Keep props inactive until the controller wakes.
            stage.guard.SetActive(false);stage.cart.SetActive(false);stage.warrant.SetActive(false);stage.receipt.SetActive(false);stage.portal.SetActive(false);
            EditorSceneManager.MarkSceneDirty(road);if(!EditorSceneManager.SaveScene(road))throw new InvalidOperationException("Could not save civil interval.");
            Debug.Log("DRAFT 3 CIVIL INTERVAL AUTHORED: original actors, passing cart, physical lowering grate and hinge, warrant/receipt, portal cue; no enemy or checkpoint edits.");
        }
        finally
        {
            if(before.IsValid()&&before.isLoaded)SceneManager.SetActiveScene(before);
            if(openRoad&&!road.isDirty)EditorSceneManager.CloseScene(road,true);
            if(openRoof&&!roof.isDirty)EditorSceneManager.CloseScene(roof,true);
        }
    }
}
#endif
