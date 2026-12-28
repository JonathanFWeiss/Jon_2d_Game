#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>Actual normal-speed timer, actual controller healing input and
/// original projectile collision. Inventory grants are explicit disposable
/// effect fixtures; genuine trophy drops are separately tested by three bosses.</summary>
[InitializeOnLoad] public static class BossTrophyEffectQA
{
    const string P="BreakfastWar.BossTrophyEffectQA.",K="BreakfastWar.QA.SaveRoot";
    static IEnumerator<double> run;static double next,deadline;static Gamepad pad;
    static string Get(string k)=>SessionState.GetString(P+k,"");static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static BossTrophyEffectQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Play;}
    [MenuItem("Tools/Player Data/Test Boss Trophy Effects (Isolated Play Mode)")]
    static void Start()
    {
        CampaignCheckpointAudit.Clean();string root=Path.Combine(Path.GetTempPath(),"BreakfastWar-BossTrophyEffects-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        Set("Root",root);Set("Prior",SceneManager.GetActiveScene().path);Set("Stage","entry");Set("Log","");Set("File","Docs/BossTrophyEffectsQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".md");
        SessionState.SetString(K,root);EditorSceneManager.OpenScene("Assets/Scenes/Castle6.unity");EditorApplication.EnterPlaymode();
    }
    static void Check(bool ok,string label){if(!ok)throw new InvalidOperationException(label);Set("Log",Get("Log")+label+"\n");Debug.Log("BOSS TROPHY EFFECTS: "+label);}
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static void Tick()
    {
        if(Get("Stage")==""||Get("Stage")=="exit"||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root")||SessionState.GetString(K,"")!=Get("Root"))throw new InvalidOperationException("Disposable save-root guard");
            if(Get("Stage")=="entry"){run=Run().GetEnumerator();next=EditorApplication.timeSinceStartup+.8;deadline=next+150;Set("Stage","run");}
            if(EditorApplication.timeSinceStartup<next)return;
            if(EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Effect test deadline");
            if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}
            Exit("PASSED");
        }
        catch(Exception e){Exit("FAILED: "+e+" HP="+PlayerData.HP+" energy="+PlayerData.Energy+" heart time="+BossRewardUpgrades.HealingProgress+" energy time="+BossRewardUpgrades.EnergyProgress);}
    }
    static void StopDevice(){if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);pad=null;Time.timeScale=1;}
    static void Exit(string o){Set("Outcome",o);Set("Stage","exit");run=null;StopDevice();EditorApplication.ExitPlaymode();}
    static void Play(PlayModeStateChange s)
    {
        if(Get("Stage")=="")return;
        if(s==PlayModeStateChange.ExitingPlayMode&&Get("Stage")!="exit"){Set("Outcome","FAILED: interrupted");Set("Stage","exit");StopDevice();}
        if(s!=PlayModeStateChange.EnteredEditMode||Get("Stage")!="exit")return;
        File.WriteAllText(Get("File"),"# Boss trophy live effect witness\n\n"+Get("Outcome")+"\n\n"+Get("Log"));
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");string prior=Get("Prior");Set("Stage","");
        if(Get("Outcome")=="PASSED")Debug.Log("BOSS TROPHY EFFECTS PASSED "+Get("File"));else Debug.LogError("BOSS TROPHY EFFECTS "+Get("Outcome")+" "+Get("File"));
        EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior);};
    }
    static IEnumerable<double> Until(Func<bool> f,double sec,string label)
    {double end=EditorApplication.timeSinceStartup+sec;while(!f()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(label+" timed out");yield return .016;}}
    static void Place(Vector3 p){var h=Hero();var b=h.GetComponent<Rigidbody2D>();h.transform.position=p;b.position=p;b.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static IEnumerable<double> BeginSpell()
    {
        var a=InputSystem.actions.FindAction("Spell");a.Disable();a.Enable();
        InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.LeftShoulder));InputSystem.Update();
        foreach(var w in Until(()=>Hero().IsHealingSpellCasting,2,"Actual controller cast start"))yield return w;
        InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();
    }
    static GameObject LaunchContact()
    {
        var h=Hero();var body=h.GetComponent<Collider2D>();var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Syrup Ball.prefab");
        if(prefab==null)throw new InvalidOperationException("Original projectile missing");
        // Original projectile damage controller in a controlled, actual overlap.
        // Trigger avoids extra physics bounce unrelated to shield knockback.
        var go=UnityEngine.Object.Instantiate(prefab,body.bounds.center,Quaternion.identity);go.name="Actual syrup projectile shield fixture";
        foreach(var e in go.GetComponentsInChildren<EnemyBase>(true))if(!(e is SyrupBallProjectile))e.enabled=false;
        var rb=go.GetComponent<Rigidbody2D>();rb.bodyType=RigidbodyType2D.Dynamic;rb.gravityScale=0;rb.linearVelocity=Vector2.zero;
        foreach(var c in go.GetComponentsInChildren<Collider2D>(true)){c.enabled=true;c.isTrigger=true;}
        var damage=go.GetComponent<SyrupBallProjectile>();if(damage==null)damage=go.AddComponent<SyrupBallProjectile>();damage.enabled=true;
        damage.Initialize(Array.Empty<Collider2D>(),LayerMask.GetMask("Player"),1,new Vector2(5,4),2,Vector2.zero);Physics2D.SyncTransforms();return go;
    }
    static IEnumerable<double> Run()
    {
        pad=InputSystem.AddDevice<Gamepad>("Boss trophy controller");
        PlayerData.Reset();GameMaster.ApplyCheckpointSaveData(null);Place(new Vector3(-65,2.74f));yield return .5;
        Check(Hero().isGrounded&&PlayerData.HP==3,"Quiet hub safe, standard starting health and no trophy effects.");
        PlayerData.RemoveEnvironmentalHP(1);yield return 1.2;
        Check(PlayerData.HP==2&&BossRewardUpgrades.HealingProgress==0&&BossRewardUpgrades.EnergyProgress==0,"No passive progress without actual inventory; fixture injury costs a heart.");
        foreach(var r in BossRewardUpgrades.Rewards)Check(PlayerData.TryGrantUniqueInventoryItem(r.Item),"Disposable effect fixture equips "+r.Name);
        PlayerData.AddEnergy(19);float expected=BossRewardUpgrades.EnergyInterval;
        foreach(var w in Until(()=>BossRewardUpgrades.EnergyProgress>=expected-.5f,14,"Active real energy timer"))yield return w;
        Check(PlayerData.Energy==19&&PlayerData.HP==2,"No premature energy or heart restoration at "+BossRewardUpgrades.EnergyProgress.ToString("F2")+" seconds.");
        foreach(var w in Until(()=>PlayerData.Energy==20,2,"Real 12-second energy tick"))yield return w;
        Check(PlayerData.Energy==PlayerData.MaxEnergy&&BossRewardUpgrades.EnergyProgress==0,"Exactly one energy accrued, capped at full.");
        // Damage resets the entire healing interval even though already partway.
        float old=BossRewardUpgrades.HealingProgress;PlayerData.RemoveEnvironmentalHP(1);
        Check(old>10&&PlayerData.HP==1&&BossRewardUpgrades.HealingProgress==0,"Actual damage resets prior unhit healing progress.");
        yield return 1;float paused=BossRewardUpgrades.HealingProgress;Time.timeScale=0;yield return 2;Check(Mathf.Abs(BossRewardUpgrades.HealingProgress-paused)<.05f&&PlayerData.HP==1,"Paused gameplay cannot advance health or energy clock.");Time.timeScale=1;
        foreach(var w in Until(()=>BossRewardUpgrades.HealingProgress>=BossRewardUpgrades.HeartInterval-.4f,35,"Real uninterrupted 30s heart timing"))yield return w;
        Check(PlayerData.HP==1,"No heart before full 30 seconds damage-free.");
        foreach(var w in Until(()=>PlayerData.HP==2,2,"Real passive heart tick"))yield return w;
        Check(PlayerData.HP==2&&PlayerData.Energy==20,"Exactly one heart restored, not a full heal; energy stays capped.");
        foreach(var w in Until(()=>PlayerData.HP==3,34,"Second actual passive interval"))yield return w;
        Check(PlayerData.HP==PlayerData.MaxHP&&BossRewardUpgrades.HealingProgress==0,"Second uninterrupted interval heals one more heart; never over-cap.");
        // Actual controller sends Spell and real projectile contact consumes the
        // single ward. A second distinct projectile still deals real damage.
        PlayerData.RemoveEnvironmentalHP(1);yield return 1.2;int hp=PlayerData.HP;int energy=PlayerData.Energy;
        foreach(var w in BeginSpell())yield return w;
        Check(BossRewardUpgrades.WardArmed&&Hero().IsHealingSpellCasting&&energy==20,"Actual healing cast arms the earned one-hit Guard Bell.");
        var ball=LaunchContact();Check(ball.GetComponent<ProjectileFlightArt>()!=null&&ball.GetComponent<ProjectileFlightArt>().Syrup,"Actual syrup projectile has the themed flight skin.");foreach(var w in Until(()=>!BossRewardUpgrades.WardArmed,.25,"First real projectile consumes ward"))yield return w;
        Check(UnityEngine.Object.FindObjectsByType<RegionalAttackArt>().Any(a=>a.AttackKind==RegionalAttackArt.Kind.SyrupDrop),"Actual original projectile contact produces syrup splash art.");Check(PlayerData.HP==hp&&!Hero().isGettingHit&&Hero().IsHealingSpellCasting,"First real projectile blocked damage and knockback; cast continues.");
        var other=LaunchContact();foreach(var w in Until(()=>PlayerData.HP<hp,.25,"Distinct second real projectile deals damage"))yield return w;
        Check(PlayerData.HP==hp-1&&!BossRewardUpgrades.WardArmed,"Exactly one hit was prevented; the second did real damage.");
        foreach(var w in Until(()=>!Hero().IsHealingSpellCasting,1.2,"Original healing completes"))yield return w;
        yield return .1;Check(PlayerData.HP==PlayerData.MaxHP&&PlayerData.Energy==energy-5&&!BossRewardUpgrades.WardArmed,"Original healing completes, spends its original energy once and removes shield.");
        yield return 1.25;PlayerData.RemoveEnvironmentalHP(1);yield return 1.2;
        foreach(var w in BeginSpell())yield return w;Check(BossRewardUpgrades.WardArmed,"New cast can arm one new ward.");
        hp=PlayerData.HP;PlayerData.RemoveEnvironmentalHP(1);Check(PlayerData.HP==hp-1&&BossRewardUpgrades.WardArmed,"Environmental fall damage still hurts; combat ward cannot negate hazard recovery.");
        foreach(var w in Until(()=>!Hero().IsHealingSpellCasting,1.2,"Second original cast finishes"))yield return w;
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);
        Check(BossRewardUpgrades.Rewards.All(r=>PlayerData.GetInventoryItemCount(r.Item)==1)&&BossRewardUpgrades.HealingProgress==0&&BossRewardUpgrades.EnergyProgress==0&&!BossRewardUpgrades.WardArmed,"All three unique items persist through actual save serialization; clocks and cast ward are not banked.");
    }
}
#endif
