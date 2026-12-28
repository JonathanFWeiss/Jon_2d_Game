#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad] public static class CampaignCheckpointRuntimeQA
{
    const string P="BreakfastWar.CampaignCheckpointRuntimeQA.",K="BreakfastWar.QA.SaveRoot";
    [Serializable] sealed class Plan{public Room[] rooms;}
    [Serializable] sealed class Room{public string scene,path,keep,keepName;public Vector3 target;public CampaignCheckpointAudit.Marker[] before;public string[] remove;}
    static IEnumerator<double> run;static double next,deadline;static Keyboard kb;static Gamepad pad;
    static string Get(string k)=>SessionState.GetString(P+k,"");
    static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static CampaignCheckpointRuntimeQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Play;}
    [MenuItem("Tools/Adventure QA/Run Campaign Checkpoint Cap and Retry Witness")]
    static void Start()=>StartInternal(false);
    [MenuItem("Tools/Player Data/Test Enemy Damage Reset (Isolated Play Mode)")]
    static void Focus()=>StartInternal(true);
    static void StartInternal(bool focus)
    {
        CampaignCheckpointAudit.Clean();if(!File.Exists("Assets/Resources/CampaignCheckpointPruningMigrations.json"))throw new InvalidOperationException("Pruning not yet authored");
        var root=Path.Combine(Path.GetTempPath(),"BreakfastWar-CheckpointCapQA-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        Set("Focus",focus?"true":"false");Set("Root",root);Set("Prior",SceneManager.GetActiveScene().path);Set("Report", "");Set("Stage","entry");Set("Name","Docs/CampaignCheckpointRuntimeQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".md");
        SessionState.SetString(K,root);EditorSceneManager.OpenScene("Assets/Scenes/CastleStart.unity");EditorApplication.EnterPlaymode();
    }
    static void Guard()
    {
        if(Get("Root")==""||!string.Equals(PlayerSaveSystem.SaveDirectoryPath,Get("Root"),StringComparison.OrdinalIgnoreCase)||SessionState.GetString(K,"")!=Get("Root")||PlayerSaveSystem.ActiveSlotNumber>1)throw new InvalidOperationException("Disposable save-root guard failed");
    }
    static void Log(string s){Set("Report",Get("Report")+s+"\n");Debug.Log("CHECKPOINT CAP QA: "+s);}
    static void Require(bool v,string label){if(!v)throw new InvalidOperationException(label);}
    static void Tick()
    {
        if(Get("Stage")==""||Get("Stage")=="exit"||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        try
        {
            Guard();
            if(Get("Stage")=="entry"){run=Run().GetEnumerator();next=EditorApplication.timeSinceStartup+.7;deadline=next+650;Set("Stage","run");}
            if(EditorApplication.timeSinceStartup<next)return;
            Require(EditorApplication.timeSinceStartup<deadline,"Test deadline reached");
            if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}
            Exit("PASSED");
        }
        catch(Exception e){Exit("FAILED: "+e+" / hero "+Hero()?.transform.position);}
    }
    static void Exit(string outcome){Set("Outcome",outcome);Set("Stage","exit");run=null;ReleaseDevices();EditorApplication.ExitPlaymode();}
    static void ReleaseDevices(){if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;}
    static void Play(PlayModeStateChange s)
    {
        if(Get("Stage")=="")return;
        if(s==PlayModeStateChange.ExitingPlayMode&&Get("Stage")!="exit"){Set("Outcome","FAILED: interrupted");Set("Stage","exit");ReleaseDevices();}
        if(s!=PlayModeStateChange.EnteredEditMode||Get("Stage")!="exit")return;
        File.WriteAllText(Get("Name"),"# Runtime checkpoint cap and enemy reset witness\n\n"+Get("Outcome")+"\n\n"+Get("Report"));
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");string prior=Get("Prior");Set("Stage","");
        if(Get("Outcome")=="PASSED")Debug.Log("CAMPAIGN CHECKPOINT RUNTIME QA PASSED "+Get("Name"));else Debug.LogError("CAMPAIGN CHECKPOINT RUNTIME QA "+Get("Outcome")+" "+Get("Name"));
        EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior);};
    }
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static void Place(Vector3 p){var h=Hero();var b=h.GetComponent<Rigidbody2D>();h.transform.position=p;b.position=p;b.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static IEnumerable<double> Until(Func<bool> c,double timeout,string label){double end=EditorApplication.timeSinceStartup+timeout;while(!c()){Require(EditorApplication.timeSinceStartup<end,label+" timed out");yield return .05;}}
    static Vector3 Standing(Room r){var m=r.before.Single(x=>x.id==r.keep);return m.fixedAnchor?m.anchor:new Vector3(m.anchor.x,m.anchor.y+.39f,m.anchor.z);}
    static void Isolate(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    static PlayerSaveData CheckpointData(){var d=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(d);return d;}
    static Checkpoint[] Active()=>All<Checkpoint>().Where(c=>c.isActiveAndEnabled&&c.GetComponent<Collider2D>()?.enabled==true).ToArray();
    static IEnumerable<double> Load(Room r,bool preserve=false)
    {
        Guard();PlayerSaveSystem.ClearActiveSlot();
        if(!preserve){PlayerData.Reset();GameMaster.ApplyCheckpointSaveData(null);}
        if(!string.IsNullOrEmpty(r.keep)&&!preserve){PlayerData.TryGrantUniqueInventoryItem(PlayerData.WallJumpPickupItemName);GameMaster.ApplyCheckpointSaveData(new PlayerSaveData{hasCheckpointRespawnPosition=true,checkpointRespawnSceneName=r.scene,checkpointRespawnPosition=Standing(r)});}
        Time.timeScale=1;int old=SceneManager.GetActiveScene().handle;SceneManager.LoadScene(r.scene);
        foreach(var w in Until(()=>SceneManager.GetActiveScene().name==r.scene&&SceneManager.GetActiveScene().handle!=old&&Hero()!=null,12,"Load "+r.scene))yield return w;
        yield return .8;
    }
    static IEnumerable<double> Run()
    {
        var plan=JsonUtility.FromJson<Plan>(File.ReadAllText("Docs/CampaignCheckpointPruningPlan.json"));
        Require(plan.rooms.Length==70,"Reviewed 70-room plan required");
        if(Get("Focus")=="true"){foreach(var w in EnemyReset(plan))yield return w;yield break;}
        int misses=0,total=0;
        foreach(var r in plan.rooms)
        {
            foreach(var w in Load(r))yield return w;
            var active=Active();int expect=string.IsNullOrEmpty(r.keep)?0:1;
            bool cap=active.Length==expect&&(expect==0||active[0].name==r.keepName);
            if(!cap){Log("FAIL "+r.scene+": live checkpoint count "+active.Length+" expected "+expect);misses++;continue;}
            if(expect==0){Log("PASS "+r.scene+": zero active checkpoints");continue;}
            total+=active.Length;
            // No enemies disabled for this stationary actual spawn observation.
            Vector3 target=Standing(r);yield return 2.2;
            var h=Hero();bool good=h!=null&&h.isGrounded&&PlayerData.HP==PlayerData.MaxHP&&Vector2.Distance(h.transform.position,target)<1.4f;
            var d=CheckpointData();good&=d.hasCheckpointRespawnPosition&&d.checkpointRespawnSceneName==r.scene&&Vector2.Distance(d.checkpointRespawnPosition,target)<1.4f;
            if(!good){Log("FAIL "+r.scene+": live arrival "+h?.transform.position+" wanted "+target+", HP="+PlayerData.HP+", grounded="+h?.isGrounded+", saved="+d.checkpointRespawnPosition);misses++;}
            else Log("PASS "+r.scene+": one real "+(active[0].RestoresHealth?"REST":"RECOVERY")+"; stationary with active encounters, full health at "+h.transform.position);
        }
        Log("Runtime cap and actual checkpoint arrivals: "+(70-misses)+"/70 rooms, "+total+" retained checkpoint triggers.");
        // Explicit sample fixture placements and fatal damage, using normal
        // trigger/save/reload paths. No authored geometry edits or true saves.
        foreach(string name in new[]{"CastleStart","Castle2","Castle4","SyrupworksDecantingGallery"})
        {
            var r=plan.rooms.Single(x=>x.scene==name);foreach(var w in Load(r))yield return w;Isolate();
            var kept=Active().Single();var former=r.before.First(m=>m.id!=r.keep);var c=All<Checkpoint>().Single(x=>x.name==former.name&&Vector3.Distance(CampaignCheckpointAudit.Anchor(x),former.anchor)<.05f);
            Require(!c.gameObject.activeInHierarchy&&c.GetComponent<CheckpointBeaconVisual>()==null,name+" old marker still initialized");
            // Exit the active trigger, then injure and enter the old retired
            // location. The original checkpoint data must remain unchanged.
            var anchor=CheckpointData();Require(anchor.hasCheckpointRespawnPosition&&anchor.checkpointRespawnSceneName==name,name+" retained anchor unavailable");
            Require(PlayerSaveSystem.TrySaveToSlot(1),"Disposable fixture save failed");var file=PlayerSaveSystem.GetSlotPath(1);var before=File.ReadAllText(file);
            var p=former.fixedAnchor?former.anchor:former.anchor+Vector3.up*.39f;Place(p);yield return .4;PlayerData.RestoreFullHP();yield return 1.12;
            PlayerData.RemoveHP(1);yield return 1.12;
            Require(PlayerData.HP==PlayerData.MaxHP-1&&CheckpointData().checkpointRespawnPosition==anchor.checkpointRespawnPosition&&File.ReadAllText(file)==before,name+" old marker healed, moved anchor, or saved");
            Log("PASS "+name+": former "+former.name+" neither heals nor saves; retained anchor unchanged.");
            int handle=SceneManager.GetActiveScene().handle;PlayerData.RemoveHP(PlayerData.MaxHP+1);Require(PlayerData.HP==0,name+" fatal fixture did not trigger actual death");
            foreach(var w in Until(()=>SceneManager.GetActiveScene().handle!=handle&&SceneManager.GetActiveScene().name==name&&Hero()!=null&&!Hero().isDead&&PlayerData.HP==PlayerData.MaxHP,15,name+" actual checkpoint retry"))yield return w;
            yield return 1.6;
            Require(Hero().isGrounded&&PlayerData.HP==PlayerData.MaxHP&&Vector2.Distance(Hero().transform.position,anchor.checkpointRespawnPosition)<1.4f,name+" actual retry failed at sole anchor");
            Log("PASS "+name+": true death/reload returns to sole checkpoint; no intermediate save or restore.");
        }
        Require(misses==0,"One or more retained checkpoints require correction; see explicit room-level report.");
        foreach(var w in EnemyReset(plan))yield return w;
    }
    static IEnumerable<double> EnemyReset(Plan plan)
    {
        // Witness a real partly damaged creature on a same-room reload.
        var chimney=plan.rooms.Single(x=>x.scene=="YeastFermentationChimneys");foreach(var w in Load(chimney))yield return w;
        kb=InputSystem.AddDevice<Keyboard>("Checkpoint QA keyboard");pad=InputSystem.AddDevice<Gamepad>("Checkpoint QA controller");
        var sail=All<YeastSailback>().Single(e=>e.name=="Arrival Sailback");foreach(var z in All<EncounterActivationZone>())if(!z.name.Contains("Arrival Sailback"))z.gameObject.SetActive(false);
        int full=sail.hp;Require(full>1,"Sailback must have partial damage capacity");int initialInstance=sail.GetInstanceID();
        Place(new Vector3(-83.8f,2.74f));foreach(var w in Until(()=>!sail.isActiveAndEnabled||sail.Phase==YeastSailback.SailbackPhase.Hover,8,"Natural neutral cycle"))yield return w;
        Place(new Vector3(-73.5f,4.74f));foreach(var w in Until(()=>sail.isActiveAndEnabled&&sail.Phase==YeastSailback.SailbackPhase.Warning,5,"Real Sailback warning"))yield return w;
        foreach(var w in Until(()=>sail.Phase==YeastSailback.SailbackPhase.Recovery,5,"Actual dive recovers"))yield return w;
        Place(new Vector3(sail.transform.position.x+2.5f,4.74f));InputSystem.QueueStateEvent(kb,new KeyboardState(Key.A));yield return .12;InputSystem.QueueStateEvent(kb,new KeyboardState());
        var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();yield return .24;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .65;
        Require(sail!=null&&sail.hp==full-1,"Actual sword did not partially damage live Sailback");
        Log("PASS genuine sword damages living Sailback from "+full+" to "+sail.hp+" HP, not killed.");
        Place(new Vector3(-83.8f,2.74f,0));yield return .35;int beforeHandle=SceneManager.GetActiveScene().handle;PlayerData.RemoveEnvironmentalHP(PlayerData.HP); // fixture-only fatal damage uses normal death pipeline, bypasses prior hit cooldown
        Require(PlayerData.HP==0,"Real death event not raised");
        foreach(var w in Until(()=>SceneManager.GetActiveScene().handle!=beforeHandle&&SceneManager.GetActiveScene().name==chimney.scene&&Hero()!=null&&!Hero().isDead,15,"Actual death reloads Chimneys"))yield return w;
        yield return 1;
        var reloaded=All<YeastSailback>().Single(e=>e.name=="Arrival Sailback");
        Require(reloaded.GetInstanceID()!=initialInstance&&reloaded.hp==full&&PlayerData.HP==PlayerData.MaxHP&&Vector2.Distance(Hero().transform.position,Standing(chimney))<1.4f,"Surviving enemy did not reset to full authored HP");
        Log("PASS actual death reload creates original full-health Sailback ("+reloaded.hp+") and restores Robin at sole room checkpoint; no permanent defeat credited.");
        Require(BestiaryProgress.Defeated(BestiaryCatalog.SailbackId)==0,"No false defeat for partial damage.");
        // New genuine scene object is full-health; partial damage it through
        // its normal enemy damage method, then set a separate earlier actual
        // room checkpoint as the documented test fixture. A real death must
        // reload that other room, and actual E re-entry must restore full HP.
        Place(new Vector3(-73.5f,4.74f));foreach(var w in Until(()=>reloaded.isActiveAndEnabled&&reloaded.Phase==YeastSailback.SailbackPhase.Recovery,8,"Actual second encounter recovers"))yield return w;
        reloaded.TakeDamage(1);Require(reloaded.hp==full-1,"Cross-room partial damage fixture failed");
        var oven=plan.rooms.Single(x=>x.scene=="YeastRestOven");GameMaster.ApplyCheckpointSaveData(new PlayerSaveData{hasCheckpointRespawnPosition=true,checkpointRespawnSceneName=oven.scene,checkpointRespawnPosition=Standing(oven)});
        Place(new Vector3(-83.8f,2.74f,0));yield return .2;PlayerData.RemoveEnvironmentalHP(PlayerData.HP);
        foreach(var w in Until(()=>SceneManager.GetActiveScene().name==oven.scene&&Hero()!=null&&!Hero().isDead&&PlayerData.HP==PlayerData.MaxHP,15,"Actual cross-room death returns to Rest Oven"))yield return w;
        yield return .8;Require(Vector2.Distance(Hero().transform.position,Standing(oven))<1.4f,"Cross-room retry at wrong anchor");
        PlayerData.TryGrantUniqueInventoryItem(YeastSporeHollowsProgress.VentPermit);Place(new Vector3(-34.5f,2.74f,0));yield return .45;InputSystem.QueueStateEvent(kb,new KeyboardState(Key.E));yield return .22;InputSystem.QueueStateEvent(kb,new KeyboardState());
        foreach(var w in Until(()=>SceneManager.GetActiveScene().name==chimney.scene&&Hero()!=null&&!RoomTransition.IsRoomTransitionInProgress,8,"Actual E re-entry after earlier-room death"))yield return w;
        var restored=All<YeastSailback>().Single(e=>e.name=="Arrival Sailback");Require(restored.hp==full&&BestiaryProgress.Defeated(BestiaryCatalog.SailbackId)==0,"Cross-room encounter retained damage or false defeat");
        Log("PASS death from a different room genuinely returns to earlier Rest Oven; actual E door reentry restores full enemy HP, no false defeat.");
    }
}
#endif
