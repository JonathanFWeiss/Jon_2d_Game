#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Capture actual authored boss scenes in disposable Play Mode
/// fixtures. Camera is temporarily framed for readable photos of the live
/// encounter; no source scene, prefab, combat logic, or real save is edited.</summary>
[InitializeOnLoad]
public static class BossScreenshotGallery
{
    const string P="BreakfastWar.BossPhoto.",K="BreakfastWar.QA.SaveRoot";
    static readonly string[] Names={"01-Stack-Warrior","02-Pressure-Regulator","03-Pancake-King","04-The-Stacker","05-Sourdough-Keeper","06-The-Reclaimer","07-The-Redactor","08-The-Bellwright","09-The-Decanter","10-Captain-Brindle"};
    static readonly string[] Scenes={"Castle3","SyrupworksPumpHall","DropfieldRoyalDispatch","ArchiveSpecialCollections","YeastStarterVault","HarvestRejectFoundry","ArchiveSealedBindery","GarrisonBellFoundry","SyrupworksDecantingGallery","GarrisonEastMillRoof"};
    static readonly Type[] Types={typeof(BossBase),typeof(PressureRegulator),typeof(PancakeKingFlight),typeof(ArchiveStackerBoss),typeof(SourdoughKeeper),typeof(HarvestReclaimer),typeof(ArchiveRedactor),typeof(GarrisonBellwright),typeof(SyrupworksDecanter),typeof(BrindleDropCaptain)};
    static IEnumerator<double> run;static double next,deadline;
    static string Get(string k)=>SessionState.GetString(P+k,"");
    static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static int Index=>SessionState.GetInt(P+"Index",0);
    static BossScreenshotGallery(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Play;}
    [MenuItem("Tools/Enemy Animation/Capture all ten live boss screenshots")]
    static void Start()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Requires clean isolated Edit Mode");
        Set("Original",SceneManager.GetActiveScene().path);Set("Folder","Docs/BossScreenshotGallery-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(Get("Folder"));Set("Summary","");StartCase(0);
    }
    static void StartCase(int i)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().isDirty||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Cannot begin next boss photo");
        var root=Path.Combine(Path.GetTempPath(),"BreakfastWar-BossPhoto-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        SessionState.SetInt(P+"Index",i);Set("Root",root);Set("Stage","entry");Set("Outcome","");Set("Details","");SessionState.SetString(K,root);
        EditorSceneManager.OpenScene("Assets/Scenes/"+Scenes[i]+".unity");EditorApplication.EnterPlaymode();
    }
    static void Tick()
    {
        if(Get("Stage")==""||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root")||SessionState.GetString(K,"")!=Get("Root"))throw new InvalidOperationException("Photo fixture save isolation lost");
            if(Get("Stage")=="entry"){run=TakePhoto(Index).GetEnumerator();next=EditorApplication.timeSinceStartup+1.4;deadline=next+35;Set("Stage","run");}
            if(EditorApplication.timeSinceStartup<next)return;
            if(EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Photo deadline");
            if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Exit("CAPTURED");
        }
        catch(Exception e){Exit("FAILED: "+e.Message);}
    }
    static void Exit(string outcome){Time.timeScale=1;Set("Outcome",outcome);Set("Stage","exit");run=null;EditorApplication.ExitPlaymode();}
    static void Play(PlayModeStateChange s)
    {
        if(Get("Stage")=="")return;
        if(s==PlayModeStateChange.ExitingPlayMode&&Get("Stage")!="exit"){Set("Outcome","INTERRUPTED");Set("Stage","exit");}
        if(s!=PlayModeStateChange.EnteredEditMode||Get("Stage")!="exit")return;
        int i=Index;string status=Get("Outcome");string line=Names[i]+": "+status+" | "+Get("Details");
        string summary=Get("Summary")+line+"\n";Set("Summary",summary);File.WriteAllText(Get("Folder")+"/gallery.md","# Actual Play Mode photographs of the ten authored boss encounters\n\n"+summary);
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");Set("Stage","");
        if(status=="CAPTURED")Debug.Log("BOSS PHOTO "+line);else Debug.LogError("BOSS PHOTO "+line);
        if(i<Names.Length-1&&status!="INTERRUPTED")EditorApplication.delayCall+=()=>StartCase(i+1);
        else {string original=Get("Original");EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(original);};}
    }
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static EnemyBase Boss(int i)=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<EnemyBase>(true)).FirstOrDefault(e=>e!=null&&e.GetType()==Types[i]);
    static void Place(Vector2 position)
    {
        var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=position;rb.position=position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();
    }
    static IEnumerable<double> Until(Func<bool> f,double sec,string label)
    {
        double end=EditorApplication.timeSinceStartup+sec;
        while(!f()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(label+" timed out");yield return .04;}
    }
    static string Phase(EnemyBase b)
    {
        if(b is BossBase x)return x.CurrentState.ToString();
        if(b is PressureRegulator r)return r.Stage.ToString();
        if(b is PancakeKingFlight k)return k.Stage.ToString();
        if(b is ArchiveStackerBoss a)return a.Stage.ToString();
        if(b is SourdoughKeeper s)return s.Stage.ToString();
        if(b is HarvestReclaimer h)return h.Stage.ToString();
        if(b is ArchiveRedactor d)return d.Stage.ToString();
        if(b is GarrisonBellwright w)return w.Stage.ToString();
        if(b is SyrupworksDecanter c)return c.Stage.ToString();
        return ((BrindleDropCaptain)b).Stage.ToString();
    }
    static bool RealArt(SpriteRenderer r)
    {
        if(r==null||!r.enabled||r.sprite==null||!r.gameObject.activeInHierarchy)return false;
        string n=r.name.ToLowerInvariant();
        return !(n.Contains("warning")||n.Contains("lane")||n.Contains("marker")||n.Contains("beam")||n.Contains("front")||n.Contains("pulse")||n.Contains("arc")||n.Contains("needle")||n.Contains("dial")||n.Contains("ring")||n.Contains("ribbon")||n.Contains("platform")||n.Contains("lamp"));
    }
    static Bounds BodyArt(EnemyBase b)
    {
        var render=b.GetComponentsInChildren<SpriteRenderer>(false).Where(RealArt).OrderByDescending(r=>r.bounds.size.x*r.bounds.size.y).FirstOrDefault();
        if(render==null)throw new InvalidOperationException("No visible boss body art in "+b.name);
        return render.bounds;
    }
    static IEnumerable<double> TakePhoto(int i)
    {
        foreach(var w in Until(()=>Hero()!=null&&!RoomTransition.IsRoomTransitionInProgress,5,"Actual room ready"))yield return w;
        foreach(var z in UnityEngine.Object.FindObjectsByType<EncounterActivationZone>())z.gameObject.SetActive(false);
        foreach(var e in UnityEngine.Object.FindObjectsByType<EnemyBase>())if(e.GetType()!=Types[i])e.gameObject.SetActive(false);
        if(i==0)
        {
            Place(new Vector2(-40,3));foreach(var w in Until(()=>Boss(i)!=null&&Boss(i).gameObject.activeInHierarchy,6,"Actual First Stack gauntlet spawns its boss"))yield return w;
        }
        var boss=Boss(i);if(boss==null||!boss.gameObject.activeInHierarchy)throw new InvalidOperationException("Authored boss missing or inactive in "+Scenes[i]);
        if(i==3)PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);
        if(i==9)PlayerData.MarkDiscoverableVisibilityTriggered(BrindleDropCaptain.IntroFlag);
        var h=Hero();float px=boss.transform.position.x-5.0f;
        if(i==0)px=Mathf.Clamp(px,-57f,-22f);
        if(i==2)px=-54.0f;
        if(i==9)px=-30.5f;
        Place(new Vector2(px,2.74f));
        if(i==9)
        {
            foreach(var w in Until(()=>((BrindleDropCaptain)boss).Stage==BrindleDropCaptain.DuelStage.Locked,5,"Captain's actual chalk mark locks"))yield return w;
            Place(new Vector2(-38,2.74f));foreach(var w in Until(()=>((BrindleDropCaptain)boss).Stage==BrindleDropCaptain.DuelStage.Exposed,5,"Captain's actual drop completes"))yield return w;
        }
        else yield return .42;
        if(h==null||h.isDead||PlayerData.HP<=0)throw new InvalidOperationException("The live photo fixture died before capture");
        var cam=Camera.main;if(cam==null||!cam.orthographic)throw new InvalidOperationException("Actual orthographic game camera unavailable");
        // Temporary photo framing only; existing foreground/background, all
        // boss art, stage, HUD, hero and geometry are the real game.
        foreach(var behaviour in cam.GetComponents<Behaviour>())if(behaviour.GetType().Name=="CinemachineBrain")behaviour.enabled=false;
        var b=BodyArt(boss);var heroRender=h.GetComponentsInChildren<SpriteRenderer>().FirstOrDefault(r=>r.enabled&&r.sprite!=null);Bounds together=b;if(heroRender!=null)together.Encapsulate(heroRender.bounds);else together.Encapsulate(h.transform.position);
        var center=together.center;cam.transform.position=new Vector3(center.x,center.y,cam.transform.position.z);
        cam.orthographicSize=Mathf.Max(5.9f,together.size.y*.5f+1.7f,together.size.x/(2f*Mathf.Max(1f,cam.aspect))+1.8f);
        // Freeze only the disposable photo fixture so the asynchronous
        // screenshot sees the verified live pose and camera, not the exit.
        Time.timeScale=0;
        yield return .22;
        var screen=cam.WorldToViewportPoint(BodyArt(boss).center);
        if(screen.x<.06f||screen.x>.94f||screen.y<.06f||screen.y>.94f)throw new InvalidOperationException("Boss center outside framed view");
        string file=Get("Folder")+"/"+Names[i]+".png";ScreenCapture.CaptureScreenshot(file);
        foreach(var w in Until(()=>File.Exists(file)&&new FileInfo(file).Length>20000,6,"Actual PNG screenshot saved"))yield return w;
        yield return .18;Set("Details",Scenes[i]+" | "+boss.name+" | "+Phase(boss)+" | HP "+boss.hp+" | actual game view");
        Time.timeScale=1;
    }
}
#endif
