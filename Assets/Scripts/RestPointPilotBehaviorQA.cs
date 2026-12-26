#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UIElements;


/// Focused isolated fixture: physical trigger entry, saved checkpoint, death
/// and reload. Explicit fixture positioning/injury; not an earned route.
[InitializeOnLoad]
public static class RestPointPilotBehaviorQA
{
    const string P="BreakfastWar.RestPilotQA.",K="BreakfastWar.QA.SaveRoot",Prefix="BreakfastWar-RestPilotQA-";
    static IEnumerator<double> run; static double next,deadline;
    static readonly string[] scenes={"CastleStart","Castle4","Castle9","SyrupworksRailhead","SyrupworksPressureLock"};
    static readonly Vector2[] kept={new Vector2(54.2f,5.74f),new Vector2(-74,2.35f),new Vector2(-74,2.35f),new Vector2(-74,2.35f),new Vector2(-74,2.35f)};
    static readonly Vector2[] converted={new Vector2(3.15f,10.368f),new Vector2(-21.3f,16.35f),new Vector2(18.6f,18.35f),new Vector2(7.5f,2.35f),new Vector2(-25.5f,20.35f)};
    static string Get(string key)=>SessionState.GetString(P+key,"");
    static void Set(string key,string value)=>SessionState.SetString(P+key,value);
    static RestPointPilotBehaviorQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    [MenuItem("Tools/Room Design/Test Approved Five Room Rest Pilot")]
    static void Begin()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Requires clean isolated Edit Mode.");
        var root=Path.Combine(Path.GetTempPath(),Prefix+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        Set("Root",root);Set("Prior",SceneManager.GetActiveScene().path);Set("Result","");Set("Log","");Set("Stage","enter");
        SessionState.SetString(K,root);EditorSceneManager.OpenScene("Assets/Scenes/CastleStart.unity");EditorApplication.EnterPlaymode();
    }
    static void Guard()
    {
        string root=Get("Root");
        if(root==""||!Path.GetFileName(root).StartsWith(Prefix)||!string.Equals(Path.GetDirectoryName(root).TrimEnd(Path.DirectorySeparatorChar),Path.GetTempPath().TrimEnd(Path.DirectorySeparatorChar),StringComparison.OrdinalIgnoreCase)||!string.Equals(PlayerSaveSystem.SaveDirectoryPath,root,StringComparison.OrdinalIgnoreCase)||SessionState.GetString(K,"")!=root||PlayerSaveSystem.ActiveSlotNumber>1)
            throw new InvalidOperationException("Isolated save guard failed.");
    }
    static void Check(bool ok,string why){if(!ok)throw new InvalidOperationException(why);}
    static void Log(string line){Debug.Log("REST PILOT QA: "+line);Set("Log",Get("Log")+line+"\n");}
    static void Tick()
    {
        var stage=Get("Stage");if(stage==""||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        if(stage=="exit"){if(!EditorApplication.isPlayingOrWillChangePlaymode)Finish();return;}
        if(!EditorApplication.isPlaying)return;
        try
        {
            Guard();
            if(stage=="enter"){run=Trials().GetEnumerator();next=EditorApplication.timeSinceStartup+.8;deadline=next+240;Set("Stage","run");}
            if(EditorApplication.timeSinceStartup<next)return;
            Check(run!=null&&EditorApplication.timeSinceStartup<deadline,"Pilot fixture deadline");
            if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}
            Set("Result","PASSED");Exit();
        }
        catch(Exception e){Set("Result","FAILED: "+e);Exit();}
    }
    static void Exit(){Set("Stage","exit");run=null;if(EditorApplication.isPlayingOrWillChangePlaymode)EditorApplication.ExitPlaymode();}
    static void OnPlay(PlayModeStateChange s){if(Get("Stage")=="" )return;if(s==PlayModeStateChange.ExitingPlayMode&&Get("Stage")!="exit"){Set("Result","FAILED: unexpected exit");Set("Stage","exit");}if(s==PlayModeStateChange.EnteredEditMode&&Get("Stage")=="exit")Finish();}
    static void Finish()
    {
        var root=Get("Root");var prior=Get("Prior");var result=Get("Result");var log=Get("Log");
        if(SessionState.GetString(K,"")==root)SessionState.SetString(K,"");
        Set("Stage","");Set("Root","");
        var report="Docs/QA-RestPointPilot-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".md";
        File.WriteAllText(report,"# Isolated five-room REST pilot behavior\n\n"+result+"\n\nFixture-only player placement and injury; enemy activation/deactivation only in disposable Play Mode, no authored scenes altered. Physical trigger entry after fixture placement, autosave, actual death, retry and save reload. Ordinary keyboard approach is separately verified by earned route replay. Not an earned combat route.\n\n"+log);
        if(result=="PASSED")Debug.Log("REST PILOT BEHAVIOR PASSED: "+report);else Debug.LogError("REST PILOT BEHAVIOR "+result+" "+report);
        EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty&&!string.IsNullOrEmpty(prior))EditorSceneManager.OpenScene(prior);};
    }
    static T[] All<T>() where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static Vector3 Anchor(Checkpoint c)=>c.FixedRespawnAnchor!=null?c.FixedRespawnAnchor.position:c.transform.position;
    static Checkpoint At(Vector2 p)=>All<Checkpoint>().Single(c=>Vector2.Distance(Anchor(c),p)<.16f);
    static void Isolate(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    static void Place(Vector3 p){var h=Hero();var b=h.GetComponent<Rigidbody2D>();h.transform.position=p;b.position=p;b.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static IEnumerable<double> Loaded(string scene)
    {
        double end=EditorApplication.timeSinceStartup+15;
        while(SceneManager.GetActiveScene().name!=scene||Hero()==null){Check(EditorApplication.timeSinceStartup<end,"Scene load timed out: "+scene);yield return .05;}
        Isolate();yield return .25;
    }
    static IEnumerable<double> Trials()
    {
        for(int i=0;i<scenes.Length;i++)for(int j=0;j<2;j++)
        {
            Guard();bool rest=j==0;var scene=scenes[i];var location=rest?kept[i]:converted[i];var other=rest?converted[i]:kept[i];
            PlayerSaveSystem.ClearActiveSlot();PlayerData.Reset();SceneManager.LoadScene(scene);yield return .3;
            foreach(var w in Loaded(scene))yield return w;
            var c=At(location);var otherC=At(other);var visual=c.GetComponent<CheckpointBeaconVisual>();var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();
            Check(c.RestoresHealth==rest&&visual.Ready&&visual.IsRest==rest&&visual.VisibleRole.StartsWith(rest?"REST":"RECOVERY"),scene+" role incorrect");
            Place(Anchor(otherC));yield return .35;gm.TrySetCheckpointRespawnPosition(Anchor(otherC),0);PlayerData.RestoreFullHP();yield return 1.15;
            Check(PlayerData.HP==PlayerData.MaxHP,"Fixture injury setup "+scene);PlayerData.RemoveHP(1);yield return 1.15;
            Check(PlayerData.HP==PlayerData.MaxHP-1,scene+" injured setup");
            Check(PlayerSaveSystem.TrySaveToSlot(1),"Fixture slot save failed");
            var hero=Hero();var trigger=c.GetComponent<Collider2D>();var hb=hero.GetComponent<Collider2D>();
            // Position on the adjacent stable authored ledge, outside actual physics bounds.
            // Then a fixture placement crosses the actual physics boundary; no callback is invoked directly.
            float side=(!rest&&i==2)?-1:1;
            float standY=c.FixedRespawnAnchor!=null?location.y:location.y+.39f;
            var start=new Vector3(trigger.bounds.center.x+side*(trigger.bounds.extents.x+hb.bounds.extents.x+.2f),standY,0);
            Place(start);Check(!trigger.bounds.Intersects(hb.bounds),scene+" fixture must begin outside collider");yield return .18;
            Check(hero.isGrounded&&!visual.IsCurrentCheckpoint&&PlayerData.HP==PlayerData.MaxHP-1,scene+" expected grounded injured non-activated fixture "+hero.transform.position);
            Log(scene+" fixture begins outside actual trigger at "+hero.transform.position+"; entering collider through physics.");
            Place(new Vector3(trigger.bounds.center.x,standY,0));yield return .20;
            Check(visual.IsCurrentCheckpoint&&visual.VisibleRole.Contains("ACTIVE"),scene+" actual collider entry did not activate; hero="+Hero().transform.position+" target="+location);
            Check(PlayerData.HP==PlayerData.MaxHP-(rest?0:1),scene+" healed incorrectly: "+PlayerData.HP);
            var label=gm.uiDocument?.rootVisualElement?.Q<Label>("CheckpointMessage");
            Check(label!=null&&label.text==(rest?"Rest checkpoint":"Checkpoint!"),scene+" wrong checkpoint toast");
            Guard();var d=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(PlayerSaveSystem.GetSlotPath(1)));var saved=d.checkpointRespawnPosition;
            Check(d.hp==PlayerData.HP&&d.hasCheckpointRespawnPosition&&d.checkpointRespawnSceneName==scene&&(c.FixedRespawnAnchor!=null?Vector2.Distance(saved,location)<.17f:Mathf.Abs(saved.x-trigger.bounds.center.x)<=trigger.bounds.extents.x+hb.bounds.extents.x+.2f&&Mathf.Abs(saved.y-standY)<.35f),scene+" actual autosave mismatch");
            Log(scene+" "+(rest?"REST":"RECOVERY")+" activated: "+(PlayerData.MaxHP-1)+" -> "+PlayerData.HP+" HP, correct toast and actual autosave at "+saved);
            yield return 1.2;PlayerData.RemoveHP(PlayerData.MaxHP+1);Check(PlayerData.HP==0,scene+" real death not triggered");
            yield return 4.8;foreach(var w in Loaded(scene))yield return w;
            Check(PlayerData.HP==PlayerData.MaxHP&&Hero().isGrounded&&Vector2.Distance(Hero().transform.position,saved)<1.2f,scene+" death retry was not same anchor; "+Hero().transform.position);
            Check(At(location).GetComponent<CheckpointBeaconVisual>().IsCurrentCheckpoint,scene+" active marker missing after death");
            Guard();Check(PlayerSaveSystem.TryLoadFromSlot(1,scene,out string destination)&&destination==scene,scene+" isolated slot reload failed");SceneManager.LoadScene(destination);
            yield return .3;foreach(var w in Loaded(scene))yield return w;
            Check(PlayerData.HP==PlayerData.MaxHP&&Hero().isGrounded&&Vector2.Distance(Hero().transform.position,saved)<1.2f&&At(location).GetComponent<CheckpointBeaconVisual>().IsCurrentCheckpoint,scene+" reload failed at anchor");
            Log(scene+" "+(rest?"REST":"RECOVERY")+" actual death/retry and saved-slot reload preserved anchor and role.");
        }
    }
}
#endif

