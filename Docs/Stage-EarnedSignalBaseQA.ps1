$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$path='Assets/Scripts/EarnedOpeningContinuationQA.cs';$s=[IO.File]::ReadAllText((Resolve-Path $path))
if($s.Contains('signal-base')){throw 'Signal base continuation already installed.'}
$s=$s.Replace('    static void StartRoute(bool eastOnly,bool battle=false,bool crossroads=false,bool west=false,bool junction=false,bool lava=false,bool firststack=false,bool captain=false)','    [MenuItem("Tools/Adventure QA/Run Isolated Earned Signal Base")]'+"`n"+'    static void StartSignalBase()=>StartRoute(true,signalBase:true);'+"`n"+'    static void StartRoute(bool eastOnly,bool battle=false,bool crossroads=false,bool west=false,bool junction=false,bool lava=false,bool firststack=false,bool captain=false,bool signalBase=false)')
$s=$s.Replace('(captain?"Castle3":junction?"Castle2":"CastleStart")','(captain||signalBase?"Castle3":junction?"Castle2":"CastleStart")').Replace('(captain?new Vector2(-57.4f,2.74f):','(captain||signalBase?new Vector2(-57.4f,2.74f):')
$s=$s.Replace('&&!Has(d,PlayerData.DashPickupItemName)&&','&&(signalBase?Has(d,PlayerData.DashPickupItemName)&&d.completedGauntletKeys.Contains("castle3-first-stack")&&!d.visitedSceneNames.Contains("Castle4"):!Has(d,PlayerData.DashPickupItemName))&&')
$s=$s.Replace('Set("Mode",captain?"captain":','Set("Mode",signalBase?"signal-base":captain?"captain":')
$s=$s.Replace('Arrival(Get("Mode")=="captain"?"Castle3":','Arrival(Get("Mode")=="captain"||Get("Mode")=="signal-base"?"Castle3":')
$anchor='        if(Get("Mode")=="captain"){foreach(var w in EarnedCaptainDuel())yield return w;yield break;}'
if(!$s.Contains($anchor)){throw 'Actual earned dispatcher has changed.'}
$s=$s.Replace($anchor,'        if(Get("Mode")=="signal-base"){foreach(var w in EarnedSignalBase())yield return w;yield break;}'+"`n"+$anchor)
$method=@'
    static IEnumerable<double> EarnedSignalBase()
    {
        var hero=Hero();var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();
        Check(hero.isGrounded&&hero.CanWallJump&&hero.CanDash&&!hero.CanDoubleJump&&PlayerData.GetInventoryItemCount(PlayerData.DashPickupItemName)==1&&PlayerData.HasCompletedGauntlet(new[]{"castle3-first-stack"})&&BestiaryProgress.Defeated(BestiaryCatalog.StackId)==1&&gm.TryGetCurrentRespawnPosition(out var start)&&Vector2.Distance(start,new Vector2(-57.4f,2.74f))<.1f,"Genuinely earned Captain victory/Dash survives title reload, no Double Jump.");
        Check(UnityEngine.Object.FindAnyObjectByType<BossBase>()==null,"Completed Captain stays defeated.");
        foreach(var w in Walk(-19.56f,2.74f))yield return w;
        Keys(Key.E);yield return .25;Keys();foreach(var w in Arrival("Castle4"))yield return w;
        Check(Hero().CanDash&&!Hero().CanDoubleJump&&!Hero().isDead,"Actual E enters Signal Tower on earned Dash only.");
        foreach(var w in Walk(-74f,2.74f))yield return w;
        gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();Check(gm.TryGetCurrentRespawnPosition(out var rest)&&Mathf.Abs(rest.x+74)<.9f,"Actual Signal Tower west rest registered.");
        int before=PlayerData.HP;foreach(var w in Walk(-67.7f,2.74f))yield return w;
        Check(PlayerData.HP==before,"First curtain approach remains unhurt.");
        Keys(Key.D);InputSystem.Update();yield return .08;Keys(Key.D,Key.LeftShift);InputSystem.Update();yield return .42;Keys();InputSystem.Update();yield return .22;
        Check(Hero().transform.position.x>-66&&PlayerData.HP==before&&!Hero().isDead,"Actual earned Dash crosses first live curtain without damage.");
        foreach(var w in Walk(-56.5f,2.74f))yield return w;foreach(var w in Arc(-52.1f,4.74f,false))yield return w;foreach(var w in Walk(-50.7f,4.74f))yield return w;
        Check(PlayerData.HP==before,"Raised curtain approach uses a single jump without damage.");
        Keys(Key.D);InputSystem.Update();yield return .08;Keys(Key.D,Key.LeftShift);InputSystem.Update();yield return .42;Keys();InputSystem.Update();yield return .7;
        Check(Hero().transform.position.x>-49&&PlayerData.HP==before&&!Hero().isDead,"Actual earned Dash crosses raised live curtain without damage.");
        var p=Hero().transform.position;if(p.x<-43.3f){foreach(var w in Walk(-41.8f,2.74f))yield return w;}
        foreach(var w in Walk(-28f,2.74f))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("castle4-signal-cache-01")&&Hero().CanDash&&!Hero().CanDoubleJump,"Actual base route collects permanent cache with no unearned mobility.");
        foreach(var w in Capture("EarnedSignalBaseCache"))yield return w;
        Keys(Key.P);yield return .3;Keys();yield return .15;var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual Save & Quit available.");using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        double end=EditorApplication.timeSinceStartup+20;while(SceneManager.GetActiveScene().name!="MainMenu"){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual Signal base save/quit timeout");yield return .05;}
        yield return .35;var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&Has(disk,PlayerData.DashPickupItemName)&&!Has(disk,PlayerData.DoubleJumpPickupItemName)&&disk.checkpointRespawnSceneName=="Castle4"&&disk.visitedSceneNames.Contains("Castle4")&&disk.collectedCoinPickupIds.Contains("castle4-signal-cache-01"),"Actual saved Signal Tower progress retains unique earned Dash, no Double Jump and cache.");
    }
'@
$s=$s.Replace('    static IEnumerable<double> EarnedCaptainDuel()',$method+"`n"+'    static IEnumerable<double> EarnedCaptainDuel()')
if($s -notmatch 'StartSignalBase' -or $s -notmatch 'Actual earned Dash crosses raised live curtain'){throw 'Signal base staging anchors did not match.'}
[IO.File]::WriteAllText((Join-Path $PWD 'Docs/EarnedOpeningContinuationQA-SignalBase.cs.stage'),$s,[Text.UTF8Encoding]::new($false));'Staged actual-input continuation from previous earned Captain fixture to Signal Tower two live curtains/cache; not imported.'
