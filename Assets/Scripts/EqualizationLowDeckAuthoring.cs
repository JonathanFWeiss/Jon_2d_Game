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
    [MenuItem("Tools/Adventure QA/Polish Equalization Low West Entry")]
    static void PolishEqualizationLowWestEntry()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/SyrupworksEqualizationHall.unity",OpenSceneMode.Single);
        var root=scene.GetRootGameObjects().Single(x=>x.name=="Syrupworks - Equalization Hall");
        var chamber=root.GetComponentInChildren<SyrupEqualizationChamber>(true);if(chamber==null||chamber.westLowDeck==null||chamber.eastLowDeck==null)throw new InvalidOperationException("Author both low decks first.");
        var g=scene.GetRootGameObjects().Single(x=>x.name=="Ground").GetComponentsInChildren<Tilemap>(true).Single(x=>x.GetComponent<TilemapCollider2D>()!=null);
        // The actual low-west test stopped at x=-43.20 against the single
        // surviving outer shelf column. Clear that shaft entrance completely.
        Undo.RegisterCompleteObjectUndo(g,"Clear observed western low deck approach");
        foreach(int y in new[]{-2,2,6,10})g.SetTile(new Vector3Int(-43,y,0),null);
        RefreshSyrupCollision(g);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("EQUALIZATION LOW WEST ENTRY POLISHED: observed remaining single-cell outer shelf obstruction removed from low deck approach.");
    }
    [MenuItem("Tools/Adventure QA/Polish Equalization Low Tank Recovery")]
    static void AuthorEqualizationLowTankRecovery()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/SyrupworksEqualizationHall.unity",OpenSceneMode.Single);
        var root=scene.GetRootGameObjects().Single(x=>x.name=="Syrupworks - Equalization Hall");
        var g=scene.GetRootGameObjects().Single(x=>x.name=="Ground").GetComponentsInChildren<Tilemap>(true).Single(x=>x.GetComponent<TilemapCollider2D>()!=null);
        var chamber=root.GetComponentInChildren<SyrupEqualizationChamber>(true);
        if(chamber==null||chamber.westLowDeck!=null||chamber.eastLowDeck!=null)throw new InvalidOperationException("Missing or already authored low-deck chamber.");
        var art=AssetDatabase.LoadAssetAtPath<Tile>("Assets/Art/SyrupworksTerrain/CopperTop.asset");
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(art==null||art.sprite==null||font==null||outline==null)throw new InvalidOperationException("Original copper deck presentation missing.");
        if(!g.HasTile(new Vector3Int(-38,13,0))||!g.HasTile(new Vector3Int(-9,13,0))||!g.HasTile(new Vector3Int(-42,16,0))||g.HasTile(new Vector3Int(-41,12,0)))throw new InvalidOperationException("Unexpected initial water-lane terrain; no edits made.");
        Undo.RegisterCompleteObjectUndo(g,"Clear only two interior service shafts");
        foreach(int y in new[]{-2,2,6,10}){for(int x=-43;x<=-39;x++)g.SetTile(new Vector3Int(x,y,0),null);for(int x=-7;x<=-4;x++)g.SetTile(new Vector3Int(x,y,0),null);}
        for(int x=-42;x<=-40;x++)g.SetTile(new Vector3Int(x,16,0),null);
        RefreshSyrupCollision(g);
        NewLiftWorksMover(root.transform,art.sprite,g.gameObject.layer,"Equalization low west service deck",new Vector2(-40.8f,-3.5f),new Vector2(-40.8f,13.5f),2.5f);
        NewLiftWorksMover(root.transform,art.sprite,g.gameObject.layer,"Equalization low east service deck",new Vector2(-5.8f,-3.5f),new Vector2(-5.8f,13.5f),2.5f);
        var west=root.GetComponentsInChildren<MovingPlatform2D>(true).Single(x=>x.name=="Equalization low west service deck");var east=root.GetComponentsInChildren<MovingPlatform2D>(true).Single(x=>x.name=="Equalization low east service deck");
        foreach(var deck in new[]{west,east}){deck.GetComponent<BoxCollider2D>().size=new Vector2(2.4f,1);deck.GetComponent<SpriteRenderer>().size=new Vector2(2.4f,1);}
        Undo.RecordObject(chamber,"Assign low-water physical recovery decks");chamber.westLowDeck=west;chamber.eastLowDeck=east;
        // Initial east tank is low; runtime recomputes on any saved revisit.
        west.gameObject.SetActive(false);east.gameObject.SetActive(true);
        CreateLabel(root.transform,"West service deck sign",new Vector3(-45.5f,4.5f,0),"<color=#F3C77A>LOW WATER SERVICE DECK</color>\n<size=76%>Board when the pool is drained.</size>",font,outline,2.6f,10);
        CreateLabel(root.transform,"East service deck sign",new Vector3(-3.5f,4.5f,0),"<color=#F3C77A>LOW WATER SERVICE DECK</color>\n<size=76%>Board when the pool is drained.</size>",font,outline,2.6f,10);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("EQUALIZATION LOW TANK RECOVERY AUTHORED: two optional physical passenger decks with clear shafts and original copper sprites. High water swim lanes unchanged.");
    }
}
#endif
