#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PlaytestFeedbackSmokeTest
{
    const string Result = "PLAYTEST FEEDBACK SMOKE TEST";
    static IEnumerator<double> run;
    static double next,deadline;

    public static bool ConfigureOriginalTexture()
    {
        const string path="Assets/Resources/ThematicEnemySheet.png";
        var importer=AssetImporter.GetAtPath(path) as TextureImporter;
        if(importer==null){Debug.LogError("Original wildlife texture is unavailable.");return false;}
        if(importer.textureType==TextureImporterType.Default&&importer.npotScale==TextureImporterNPOTScale.None&&
           importer.filterMode==FilterMode.Point&&importer.alphaIsTransparency&&
           importer.textureCompression==TextureImporterCompression.Uncompressed&&importer.maxTextureSize>=2048)return true;
        importer.textureType=TextureImporterType.Default;
        importer.npotScale=TextureImporterNPOTScale.None;
        importer.filterMode=FilterMode.Point;
        importer.alphaSource=TextureImporterAlphaSource.FromInput;
        importer.alphaIsTransparency=true;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.maxTextureSize=2048;
        importer.mipmapEnabled=false;
        importer.SaveAndReimport();
        return true;
    }
    [MenuItem("Tools/Opening Chapter/Smoke Test Uniform Coins and Offscreen Encounters")]
    static void Begin()
    {
        if (!EditorApplication.isPlaying || PlayerSaveSystem.HasActiveSlot || run!=null ||
            SceneManager.GetActiveScene().name!="CastleStart" ||
            string.IsNullOrEmpty(SessionState.GetString("BreakfastWar.QA.SaveRoot","")))
        {Debug.LogWarning("Use the isolated feedback regression.");return;}
        run=Trial().GetEnumerator();next=EditorApplication.timeSinceStartup+.5;deadline=next+35;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline||run==null)
                throw new InvalidOperationException("Fixture guard/deadline.");
            if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}
            Debug.Log(Result+" PASSED: actual scene coin visuals and both original prefabs, preserved physics and values, real east patrol activates outside rendered viewport.");
            Stop();EditorApplication.ExitPlaymode();
        }
        catch(Exception e){Debug.LogError(Result+" FAILED: "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    static void Check(bool ok,string text)
    {if(!ok)throw new InvalidOperationException(text);Debug.Log(Result+": "+text);}
    static IEnumerable<double> Trial()
    {
        var placed=UnityEngine.Object.FindObjectsByType<CoinPickup>(FindObjectsInactive.Exclude,FindObjectsSortMode.None);
        Check(placed.Length>0,"Actual authored pickups loaded: "+placed.Length);
        foreach(var coin in placed)
        {
            if(coin.PersistentPickupId=="castlestart-former-dash-cache-01")
                Check(coin.transform.Find("Uniform coin art")==null&&coin.GetComponent<SpriteRenderer>().enabled&&coin.coinValue==8,"Original treasure chest is not resized; still pays eight coins.");
            else CheckVisual(coin);
        }
        int before=PlayerData.Coins;
        foreach(string name in new[]{"Coin","Coin-Floating"})
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/"+name+".prefab");
            Check(prefab!=null,"Original "+name+" prefab exists.");
            var pc=prefab.GetComponent<CoinPickup>();
            var obj=UnityEngine.Object.Instantiate(prefab,new Vector3(-110,40,0),Quaternion.identity);
            var coin=obj.GetComponent<CoinPickup>();
            Check(coin.coinValue==pc.coinValue&&coin.pickupDelay==pc.pickupDelay&&
                coin.playerLayer==pc.playerLayer&&obj.transform.localScale==prefab.transform.localScale,
                name+" preserves root scale, value, delay and pickup layer.");
            var source=prefab.GetComponents<Collider2D>();var live=obj.GetComponents<Collider2D>();
            Check(source.Length==live.Length&&source.Zip(live,(a,b)=>a.GetType()==b.GetType()&&a.offset==b.offset&&a.isTrigger==b.isTrigger).All(x=>x),
                name+" preserves original collider types, offsets and trigger settings.");
            CheckVisual(coin);
            UnityEngine.Object.Destroy(obj);
        }
        Check(PlayerData.Coins==before,"Visual normalization does not grant currency.");
        foreach(var entry in new[]{("Beetle 1",BestiaryCatalog.BeetleId,"Crustback"),("Crow",BestiaryCatalog.CrowId,"Crumb Hound")})
        {
            var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/"+entry.Item1+".prefab");
            Check(source!=null,"Legacy source prefab remains intact: "+entry.Item1);
            var original=source.GetComponentInChildren<EnemyBase>(true);
            var obj=UnityEngine.Object.Instantiate(source,new Vector3(-110,40,0),Quaternion.identity);
            var enemy=obj.GetComponentInChildren<EnemyBase>(true);
            var visual=enemy.GetComponentsInChildren<SpriteRenderer>(true).SingleOrDefault(x=>x.enabled);
            var species=BestiaryCatalog.Resolve(enemy);
            Check(visual!=null&&visual.sprite!=null&&visual.sprite.name==entry.Item3&&
                BestiaryPortraits.Get(entry.Item2)==visual.sprite&&species.Id==entry.Item2&&species.Name==entry.Item3,
                entry.Item3+" has original live art, matching Bestiary portrait and stable species ID.");
            Check(enemy.hp==original.hp&&enemy.GetComponent<Collider2D>().GetType()==original.GetComponent<Collider2D>().GetType()&&enemy.GetComponent<Collider2D>().offset==original.GetComponent<Collider2D>().offset,
                entry.Item3+" preserves existing health and body collision.");
            UnityEngine.Object.Destroy(obj);
        }
        var zone=UnityEngine.Object.FindObjectsByType<EncounterActivationZone>(FindObjectsInactive.Exclude,FindObjectsSortMode.None)
            .Single(z=>z.name=="Eastern post-arena patrol approach");
        var so=new SerializedObject(zone);
        var enemies=so.FindProperty("encounterTargets");
        Check(enemies.arraySize==1,"Actual original eastern encounter target is singular.");
        var target=(GameObject)enemies.GetArrayElementAtIndex(0).objectReferenceValue;
        Check(target!=null&&!target.activeSelf,"Far actual patrol stays dormant at western arrival.");
        var camera=Camera.main;Check(camera!=null&&camera.orthographic,"Live gameplay camera is orthographic.");
        var brain=camera.GetComponent<CinemachineBrain>();
        if(brain!=null)brain.enabled=false;
        float half=camera.orthographicSize*camera.aspect;
        Vector3 t=target.transform.position;float cameraZ=camera.transform.position.z;
        camera.transform.position=new Vector3(t.x-half-EncounterActivationZone.CameraLeadDistance-3,t.y,cameraZ);
        yield return .2;
        Check(!target.activeSelf,"Enemy remains dormant beyond the prewarm band.");
        camera.transform.position=new Vector3(t.x-half-EncounterActivationZone.CameraLeadDistance+1,t.y,cameraZ);
        yield return .2;
        var at=camera.WorldToViewportPoint(target.transform.position);
        Check(target.activeSelf&&at.x>1f,"The actual patrol is active while still offscreen, viewport "+at+", never touched its approach trigger.");
        Check(zone.GetComponent<BoxCollider2D>().enabled==false,"Original activation is still latched once.");
        if(brain!=null)brain.enabled=true;
    }
    static void CheckVisual(CoinPickup coin)
    {
        var visual=coin.transform.Find("Uniform coin art");
        Check(visual!=null&&visual.GetComponent<SpriteRenderer>()!=null&&!coin.GetComponent<SpriteRenderer>().enabled,
            coin.name+" uses one visible standardized renderer.");
        var size=visual.GetComponent<SpriteRenderer>().bounds.size;
        Check(Mathf.Abs(Mathf.Max(size.x,size.y)-CoinPickup.VisualDiameter)<.02f,
            coin.name+" rendered world diameter "+size+".");
    }
    static void OnPlay(PlayModeStateChange state){if(state==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;run=null;}
}
#endif
