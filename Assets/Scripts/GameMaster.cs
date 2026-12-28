using System.Collections;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public partial class GameMaster : MonoBehaviour
{
    private const string DeathMessageText = "Try Again!";
    private const string DeathMessageLabelName = "DeathMessage";
    private const string DefaultBeginningSceneName = SceneMapDataLoader.DefaultStartSceneName;
    private const string MainMenuSceneName = "MainMenu";
    private const string PauseMenuText = "Paused";
    private const string PauseMenuRootName = "PauseMenu";
    private const string PauseMenuLabelName = "PauseMenuLabel";
    private const string PauseMenuSaveAndQuitButtonName = "PauseMenuSaveAndQuitButton";
    private const string PauseMenuSaveAndQuitText = "Save & quit";
    private const string PauseMenuResumeButtonName = "PauseMenuResumeButton";
    private const string PauseMenuSaveStatusName = "PauseMenuSaveStatus";
    private const string MapActionName = "Menu";
    private const string CrossfadeObjectName = "Crossfade";
    private const string CrossfadeAnimationName = "CrossfadeInAndOut";
    private const string HeartIconsRootName = "HeartIcons";
    private const string EnergyBarRootName = "EnergyBar";
    private const string EnergyBarBackgroundName = "EnergyBarBackground";
    private const string EnergyBarFillName = "EnergyBarFill";
    private const float HeartIconSpacing = 1f;
    private const int LowEnergyThreshold = 4;
    private const float EnergyBarWidth = 3.2f;
    private const float EnergyBarHeight = 0.22f;
    private const float EnergyBarPadding = 0.05f;
    private const float EnergyBarVerticalGap = 0.18f;

    private static readonly Color EnergyBarBackgroundColor = new Color(0f, 0f, 0f, 0.72f);
    private static readonly Color LowEnergyColor = new Color(0.62f, 0.22f, 1f, 1f);
    private static readonly Color PartialEnergyColor = new Color(0.12f, 0.55f, 1f, 1f);
    private static readonly Color FullEnergyColor = new Color(0.22f, 0.9f, 0.32f, 1f);
    private static Sprite energyBarSprite;

    private static readonly BindingFlags PlayerStateBindingFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static readonly string[] PlayerInputActionNames =
    {
        "Move",
        "Jump",
        "Dash",
        "Attack",
        "JumpCut",
        "Pogo",
        "UpSlash",
        "Spell",
        "Interact"
    };
    private static readonly string[] JonCharacterInputRequestFieldNames =
    {
        "jumpRequested",
        "dashRequested",
        "attackRequested",
        "jumpcutRequested",
        "pogoRequested",
        "upSlashRequested"
    };

    [Header("Respawn")]
    [Tooltip("Player object to respawn. If left empty, GameMaster will try to find one.")]
    public Transform playerTransform;

    [Tooltip("Optional respawn point. If left empty, the player's starting position is used.")]
    public Transform respawnPoint;

    [Min(0f)]
    [Tooltip("How long to wait after death before respawning the player.")]
    public float deathRespawnDelay = 3f;

    [SerializeField]
    [Tooltip("Scene to load after dying before any checkpoint has been activated.")]
    private string beginningSceneName = DefaultBeginningSceneName;

    [Header("UI")]
    [Tooltip("UI Toolkit document that contains the Counters label.")]
    public UIDocument uiDocument;

    [Tooltip("Name of the label used to show player counters.")]
    public string countersLabelName = "Counters";

    [Tooltip("Prefab instantiated to show player HP in the upper-left corner of the screen.")]
    public GameObject heartIconPrefab;

    private readonly RoomDoorwayPrompt doorwayPrompt = new RoomDoorwayPrompt();
    private Label uiCountersText;
    private readonly List<GameObject> heartIcons = new List<GameObject>();
    private int lastDisplayedCoins = int.MinValue;
    private int lastDisplayedEnergy = int.MinValue;
    private int lastDisplayedHp = int.MinValue;
    private bool warnedMissingUiDocument;
    private bool warnedMissingCountersLabel;
    private bool warnedMissingPlayer;
    private bool warnedMissingHeartIconPrefab;
    private bool warnedMissingMainCamera;
    private bool warnedMissingCrossfadeAnimator;
    private bool isRespawningPlayer;
    private bool isPaused;
    private bool isSceneMapVisible;
    private bool isJournalVisible;
    private bool isSavingAndQuittingToMainMenu;
    private float timeScaleBeforePause = 1f;
    private float timeScaleBeforeMap = 1f;
    private static Vector3 checkpointRespawnPosition;
    private static string checkpointRespawnSceneName;
    private static bool hasCheckpointRespawnPosition;
    private static Vector3 pendingSceneRespawnPosition;
    private static string pendingSceneRespawnName;
    private static bool hasPendingSceneRespawnPosition;
    private static bool pendingSceneRespawnRestoresStats;
    private Vector3 fallbackRespawnPosition;
    private bool hasFallbackRespawnPosition;
    private Transform heartIconsRoot;
    private Transform energyBarRoot;
    private SpriteRenderer energyBarBackgroundRenderer;
    private SpriteRenderer energyBarFillRenderer;
    private InputAction pauseAction;
    private InputAction bestiaryToggleAction,bestiaryBrowseAction;
    private readonly BestiaryOverlay bestiary=new BestiaryOverlay();
    private float nextBestiaryObservation;
    private InputAction mapAction;
    private InputAction journalAction;
    private InputAction mapRegionAction;
    private InputAction mapDetailAction;
    private bool isRoomDetailVisible;
    private string selectedMapRegion;
    private int selectedJournalPage;
    public Animator transitionAnim;

    private void Awake()
    {
        PlayerData.MarkSceneVisited(SceneManager.GetActiveScene().name);
        ResolvePlayer();
        CacheFallbackRespawnPosition();
        ApplyPendingSceneRespawn();
        ResolveUiDocument();
        CacheUiReferences();
        RefreshCounters(forceRefresh: true);
        Application.targetFrameRate = 60;
        BossRewardDrop.Install(this);
        Draft3OpeningCinematic.Install(this);
        Draft3BattlementPip.Install();
        Draft3PipLocations.Install();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRespawnSceneStateOnPlayModeStart()
    {
        checkpointRespawnPosition = Vector3.zero;
        checkpointRespawnSceneName = null;
        hasCheckpointRespawnPosition = false;
        ClearPendingSceneRespawn();
    }

    private void OnEnable()
    {
        ResetPauseStateForPlayModeStart();
        SubscribePauseAction();
        SubscribeBestiaryActions();
        SubscribeMapAction();
        SubscribeJournalAction();
        SubscribeMapRegionAction();
        SubscribeMapDetailAction();
        SubscribeFreightActions();
    }

    private void OnDisable()
    {
        UnsubscribeFreightActions();
        UnsubscribePauseAction();
        UnsubscribeBestiaryActions();
        bestiary.Hide();
        UnsubscribeMapAction();
        UnsubscribeJournalAction();
        UnsubscribeMapRegionAction();
        UnsubscribeMapDetailAction();
        doorwayPrompt.Hide();
        HideSceneMap();

        if (isPaused)
        {
            SetPaused(false);
        }

        if (isRespawningPlayer)
        {
            SetPlayerInputEnabled(true);
            isRespawningPlayer = false;
        }
    }

    private void ResetPauseStateForPlayModeStart()
    {
        if (!Application.isPlaying)
            return;

        isPaused = false;
        isSceneMapVisible = false;
        isJournalVisible = false;
        isRespawningPlayer = false;
        isSavingAndQuittingToMainMenu = false;
        timeScaleBeforePause = 1f;
        timeScaleBeforeMap = 1f;
        PlayerData.RestoreDefaultPauseState();

        ResolvePlayer();
        ResolveUiDocument();
        HidePauseMenu();
        SceneMapOverlay.Hide(uiDocument);
        StoryJournalOverlay.Hide(uiDocument);
        SetPlayerInputEnabled(true);
    }

    private void Update()
    {
        if(freightToggle==null||!freightToggle.enabled)SubscribeFreightActions();
        if(FreightVisible&&PlayerData.HP<=0)CloseFreightTransit();
        if (pauseAction == null || pauseAction.bindings.Count == 0 || !pauseAction.enabled)
            SubscribePauseAction();

        if (mapAction == null || mapAction.bindings.Count == 0 || !mapAction.enabled)
            SubscribeMapAction();
        if (journalAction == null || journalAction.bindings.Count == 0 || !journalAction.enabled)
            SubscribeJournalAction();
        if(mapRegionAction==null||mapRegionAction.bindings.Count==0||!mapRegionAction.enabled)
            SubscribeMapRegionAction();
        if(mapDetailAction==null||mapDetailAction.bindings.Count==0||!mapDetailAction.enabled||(isSceneMapVisible&&mapDetailAction.controls.Count==0&&(Keyboard.current!=null||Gamepad.current!=null)))SubscribeMapDetailAction();

        ResolvePlayer();
        if(playerTransform!=null&&!isPaused&&!isSceneMapVisible&&!FreightVisible&&!isRespawningPlayer&&PlayerData.HP>0)BossRewardUpgrades.Tick(Time.deltaTime);

        if (!isRespawningPlayer && PlayerData.HP <= 0)
        {
            SetPlayerDeathAnimationState(true);
            StartCoroutine(RespawnPlayerAfterDelay());
        }

        if (uiCountersText == null)
        {
            ResolveUiDocument();
            CacheUiReferences();
        }

        RefreshCounters();
        if(bestiaryToggleAction==null||!bestiaryToggleAction.enabled)SubscribeBestiaryActions();
        if(!isPaused&&!isSceneMapVisible&&!FreightVisible&&!isRespawningPlayer&&Time.unscaledTime>=nextBestiaryObservation)
        {
            nextBestiaryObservation=Time.unscaledTime+.4f;
            BestiaryProgress.ObserveNearby(playerTransform);
            if(playerTransform!=null)RoomMapProgress.Observe(SceneManager.GetActiveScene().name,playerTransform.position);
        }
        doorwayPrompt.Refresh(uiDocument, playerTransform, isPaused || isSceneMapVisible || FreightVisible || isRespawningPlayer || PlayerData.HP <= 0);
    }

    private void SubscribeBestiaryActions()
    {
        if(bestiaryToggleAction==null)
        {
            bestiaryToggleAction=new InputAction("PauseBestiary",InputActionType.Button);
            bestiaryToggleAction.AddBinding("<Keyboard>/b");
            bestiaryToggleAction.AddBinding("<Gamepad>/buttonNorth");
            bestiaryToggleAction.AddBinding("<Gamepad>/buttonEast");
            bestiaryToggleAction.performed+=ToggleBestiary;
            bestiaryBrowseAction=new InputAction("BestiaryBrowse",InputActionType.Button);
            bestiaryBrowseAction.AddBinding("<Keyboard>/upArrow");
            bestiaryBrowseAction.AddBinding("<Keyboard>/downArrow");
            bestiaryBrowseAction.AddBinding("<Gamepad>/dpad/up");
            bestiaryBrowseAction.AddBinding("<Gamepad>/dpad/down");
            bestiaryBrowseAction.performed+=BrowseBestiary;
        }
        bestiaryToggleAction.Enable();bestiaryBrowseAction.Enable();
    }
    private void UnsubscribeBestiaryActions()
    {
        if(bestiaryToggleAction!=null){bestiaryToggleAction.performed-=ToggleBestiary;bestiaryToggleAction.Dispose();bestiaryToggleAction=null;}
        if(bestiaryBrowseAction!=null){bestiaryBrowseAction.performed-=BrowseBestiary;bestiaryBrowseAction.Dispose();bestiaryBrowseAction=null;}
    }
    private void ToggleBestiary(InputAction.CallbackContext context)
    {
        if(!isPaused||isSavingAndQuittingToMainMenu)return;
        if(bestiary.Visible)CloseBestiary();else if(context.control.name!="buttonEast")OpenBestiary();
    }
    private void BrowseBestiary(InputAction.CallbackContext context)
    {
        if(!isPaused||!bestiary.Visible)return;
        string button=context.control.name;
        bestiary.Navigate(button.IndexOf("up",System.StringComparison.OrdinalIgnoreCase)>=0?-1:1);
    }
    private void OpenBestiary()
    {
        if(!isPaused||isSavingAndQuittingToMainMenu)return;
        ResolveUiDocument();
        HidePauseMenu();
        if(!bestiary.Show(uiDocument,CloseBestiary))ShowPauseMenu();
    }
    private void CloseBestiary()
    {
        bestiary.Hide();
        if(isPaused)ShowPauseMenu();
    }

    private void SubscribePauseAction()
    {
        // Pause must stay available while the gameplay actions are disabled.
        if (pauseAction == null || pauseAction.bindings.Count == 0)
        {
            pauseAction?.Dispose();
            pauseAction = new InputAction("Pause", InputActionType.Button);
            pauseAction.AddBinding("<Keyboard>/p");
            pauseAction.AddBinding("<Keyboard>/escape");
            pauseAction.AddBinding("<Gamepad>/start");
            pauseAction.performed += OnPausePerformed;
        }
        if (!pauseAction.enabled)
            pauseAction.Enable();
    }

    private void UnsubscribePauseAction()
    {
        if (pauseAction == null)
            return;
        pauseAction.performed -= OnPausePerformed;
        pauseAction.Disable();
        pauseAction.Dispose();
        pauseAction = null;
    }

    private void SubscribeMapAction()
    {
        // Independent of the gameplay action map, which is disabled when the
        // map is open. Both keyboard and controller can always close it.
        if (mapAction == null || mapAction.bindings.Count == 0)
        {
            mapAction?.Dispose();
            mapAction = new InputAction(MapActionName, InputActionType.Button);
            mapAction.AddBinding("<Keyboard>/m");
            mapAction.AddBinding("<Gamepad>/select");
            mapAction.performed += OnMapPerformed;
        }
        if (!mapAction.enabled)
            mapAction.Enable();
    }

    private void UnsubscribeMapAction()
    {
        if (mapAction == null)
            return;

        mapAction.performed -= OnMapPerformed;
        mapAction.Disable();
        mapAction.Dispose();
        mapAction = null;
    }

    private void SubscribeMapDetailAction()
    {
        if(mapDetailAction==null||mapDetailAction.bindings.Count==0||(mapDetailAction.controls.Count==0&&(Keyboard.current!=null||Gamepad.current!=null)))
        {
            mapDetailAction?.Dispose();
            mapDetailAction=new InputAction("MapDetail",InputActionType.Button);
            mapDetailAction.AddBinding("<Keyboard>/i");mapDetailAction.AddBinding("<Gamepad>/rightStickPress");
            mapDetailAction.performed+=OnMapDetailPerformed;
        }
        if(!mapDetailAction.enabled)mapDetailAction.Enable();
    }
    private void UnsubscribeMapDetailAction()
    {
        if(mapDetailAction==null)return;
        mapDetailAction.performed-=OnMapDetailPerformed;mapDetailAction.Dispose();mapDetailAction=null;
    }
    private Vector2? MapHeroPosition()=>playerTransform!=null?(Vector2?)playerTransform.position:null;
    private void OnMapDetailPerformed(InputAction.CallbackContext context)
    {
        Debug.Log($"Map detail input: {context.control.path}, visible={isSceneMapVisible}, journal={isJournalVisible}");
        if(!isSceneMapVisible||isJournalVisible||uiDocument==null||RoomMapAtlas.Get(SceneManager.GetActiveScene().name)==null)return;
        isRoomDetailVisible=!isRoomDetailVisible;
        SceneMapOverlay.Show(uiDocument,SceneMapDataLoader.Load(),SceneManager.GetActiveScene().name,selectedMapRegion,isRoomDetailVisible,MapHeroPosition());
    }
    private void SubscribeMapRegionAction()
    {
        if(mapRegionAction==null||mapRegionAction.bindings.Count==0)
        {
            mapRegionAction?.Dispose();
            mapRegionAction=new InputAction("MapRegion",InputActionType.Button);
            mapRegionAction.AddBinding("<Keyboard>/tab");
            mapRegionAction.AddBinding("<Gamepad>/leftShoulder");
            mapRegionAction.performed+=OnMapRegionPerformed;
        }
        if(!mapRegionAction.enabled)mapRegionAction.Enable();
    }

    private void UnsubscribeMapRegionAction()
    {
        if(mapRegionAction==null)return;
        mapRegionAction.performed-=OnMapRegionPerformed;
        mapRegionAction.Dispose();
        mapRegionAction=null;
    }

    private void OnMapRegionPerformed(InputAction.CallbackContext context)
    {
        if(!isSceneMapVisible||uiDocument==null)return;
        if(isJournalVisible)
        {
            selectedJournalPage=(selectedJournalPage+1)%StoryJournalOverlay.PageCount;
            StoryJournalOverlay.Show(uiDocument,selectedJournalPage);
            return;
        }
        SceneMapGraph graph=SceneMapDataLoader.Load();
        if(WorldRegionCatalog.AvailableRegions(graph).Count<2)return;
        isRoomDetailVisible=false;selectedMapRegion=WorldRegionCatalog.NextRegion(graph,selectedMapRegion);
        Debug.Log("Map region selected: "+selectedMapRegion);
        SceneMapOverlay.Show(uiDocument,graph,SceneManager.GetActiveScene().name,selectedMapRegion,false,MapHeroPosition());
    }
    private void SubscribeJournalAction()
    {
        if (journalAction == null || journalAction.bindings.Count == 0)
        {
            journalAction?.Dispose();
            journalAction = new InputAction("FieldJournal", InputActionType.Button);
            journalAction.AddBinding("<Keyboard>/j");
            journalAction.AddBinding("<Gamepad>/rightShoulder");
            journalAction.performed += OnJournalPerformed;
        }
        if (!journalAction.enabled) journalAction.Enable();
    }

    private void UnsubscribeJournalAction()
    {
        if (journalAction == null) return;
        journalAction.performed -= OnJournalPerformed;
        journalAction.Disable();
        journalAction.Dispose();
        journalAction = null;
    }

    private void OnJournalPerformed(InputAction.CallbackContext context)
    {
        if(Draft3OpeningCinematic.InputLocked)return;
        if(isPaused||FreightVisible)return;
        if (isSceneMapVisible)
        {
            bool wasJournal = isJournalVisible;
            HideSceneMap();
            if (wasJournal) return;
        }
        if (isRespawningPlayer || PlayerData.HP <= 0) return;
        ResolveUiDocument();
        selectedJournalPage=0;
        if (!StoryJournalOverlay.Show(uiDocument,selectedJournalPage)) return;
        isSceneMapVisible = true;
        isJournalVisible = true;
        timeScaleBeforeMap = Time.timeScale > 0f ? Time.timeScale : 1f;
        Time.timeScale = 0;
        SetPlayerInputEnabled(false);
    }

    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        if(Draft3OpeningCinematic.InputLocked)return;
        if(FreightVisible){CloseFreightTransit();return;}
        if(bestiary.Visible){CloseBestiary();return;}
        Debug.Log(
            $"Pause pressed. isPaused={isPaused}, isRespawningPlayer={isRespawningPlayer}, HP={PlayerData.HP}, timeScale={Time.timeScale}, actionEnabled={(pauseAction != null && pauseAction.enabled)}"
        );

        if (isSceneMapVisible)
        {
            HideSceneMap();
            return;
        }

        if (isRespawningPlayer || PlayerData.HP <= 0)
            return;

        SetPaused(!isPaused);
        Debug.Log($"GameMaster {(isPaused ? "paused" : "unpaused")} the game in response to Pause action.");
    }

    private void OnMapPerformed(InputAction.CallbackContext context)
    {
        if(Draft3OpeningCinematic.InputLocked)return;
        if(isPaused||FreightVisible)return;
        if (isSceneMapVisible)
        {
            bool wasJournal = isJournalVisible;
            HideSceneMap();
            if (!wasJournal) return;
        }

        if (isRespawningPlayer || PlayerData.HP <= 0)
            return;

        ShowSceneMap();
    }

    private void SetPaused(bool shouldPause)
    {
        if (isPaused == shouldPause)
            return;

        isPaused = shouldPause;

        if (isPaused)
        {
            timeScaleBeforePause = Time.timeScale > 0f ? Time.timeScale : 1f;
            Time.timeScale = 0f;
            SetPlayerInputEnabled(false);
            HideSceneMap();
            ShowPauseMenu();
            return;
        }

        Time.timeScale = timeScaleBeforePause > 0f ? timeScaleBeforePause : 1f;
        HidePauseMenu();

        if (!isRespawningPlayer)
        {
            SetPlayerInputEnabled(true);
        }
    }

    private void ShowSceneMap()
    {
        ResolveUiDocument();
        if (uiDocument == null)
            return;

        SceneMapGraph mapGraph = SceneMapDataLoader.Load();
        selectedMapRegion=WorldRegionCatalog.RegionFor(SceneManager.GetActiveScene().name);
        isRoomDetailVisible=false;
        if(playerTransform!=null)RoomMapProgress.Observe(SceneManager.GetActiveScene().name,playerTransform.position);
        if (!SceneMapOverlay.Show(uiDocument, mapGraph, SceneManager.GetActiveScene().name, selectedMapRegion,false,MapHeroPosition()))
            return;

        isSceneMapVisible = true;
        isJournalVisible = false;
        timeScaleBeforeMap = Time.timeScale > 0f ? Time.timeScale : 1f;
        Time.timeScale = 0f;
        SetPlayerInputEnabled(false);
    }

    private void HideSceneMap()
    {
        SceneMapOverlay.Hide(uiDocument);
        StoryJournalOverlay.Hide(uiDocument);
        isJournalVisible = false;
        isRoomDetailVisible=false;

        if (!isSceneMapVisible)
            return;

        isSceneMapVisible = false;

        if (!isPaused && !isRespawningPlayer)
        {
            Time.timeScale = timeScaleBeforeMap > 0f ? timeScaleBeforeMap : 1f;
            SetPlayerInputEnabled(true);
        }
    }

    private void ResolveUiDocument()
    {
        if (uiDocument != null)
            return;

        uiDocument = FindAnyObjectByType<UIDocument>();

        if (uiDocument == null && !warnedMissingUiDocument)
        {
            warnedMissingUiDocument = true;
            Debug.LogWarning("GameMaster could not find a UIDocument. Assign one in the Inspector.");
        }
    }

    private void ResolvePlayer()
    {
        if (playerTransform != null)
            return;

        JonCharacterController jonCharacter = FindAnyObjectByType<JonCharacterController>();
        if (jonCharacter != null)
        {
            playerTransform = jonCharacter.transform;
            CacheFallbackRespawnPosition();
            return;
        }

        Hero hero = FindAnyObjectByType<Hero>();
        if (hero != null)
        {
            playerTransform = hero.transform;
            CacheFallbackRespawnPosition();
            return;
        }

        if (!warnedMissingPlayer)
        {
            warnedMissingPlayer = true;
            Debug.LogWarning("GameMaster could not find a player to respawn. Assign one in the Inspector.");
        }
    }

    private void CacheFallbackRespawnPosition()
    {
        if (playerTransform == null || hasFallbackRespawnPosition)
            return;

        fallbackRespawnPosition = playerTransform.position;
        hasFallbackRespawnPosition = true;
    }

    public bool TryGetCurrentRespawnPosition(out Vector3 respawnPosition)
    {
        if (hasCheckpointRespawnPosition && IsCheckpointInActiveScene())
        {
            respawnPosition = checkpointRespawnPosition;
            return true;
        }

        if (respawnPoint != null)
        {
            respawnPosition = respawnPoint.position;
            return true;
        }

        if (hasFallbackRespawnPosition)
        {
            respawnPosition = fallbackRespawnPosition;
            return true;
        }

        ResolvePlayer();

        if (playerTransform != null)
        {
            respawnPosition = playerTransform.position;
            return true;
        }

        respawnPosition = Vector3.zero;
        return false;
    }

    public void SetFallbackRespawnPosition(Vector3 newRespawnPosition)
    {
        fallbackRespawnPosition = newRespawnPosition;
        hasFallbackRespawnPosition = true;
    }

    public bool TrySetCheckpointRespawnPosition(Vector3 newRespawnPosition, float minimumDistance = 0f)
    {
        if (minimumDistance > 0f &&
            TryGetCurrentRespawnPosition(out Vector3 currentRespawnPosition) &&
            (currentRespawnPosition - newRespawnPosition).sqrMagnitude <= minimumDistance * minimumDistance)
        {
            return false;
        }

        checkpointRespawnPosition = newRespawnPosition;
        checkpointRespawnSceneName = SceneManager.GetActiveScene().name;
        hasCheckpointRespawnPosition = true;
        return true;
    }

    public static void WriteCheckpointSaveData(PlayerSaveData saveData)
    {
        if (saveData == null)
            return;

        if (!hasCheckpointRespawnPosition || string.IsNullOrWhiteSpace(checkpointRespawnSceneName))
            return;

        saveData.hasCheckpointRespawnPosition = true;
        saveData.checkpointRespawnSceneName = checkpointRespawnSceneName;
        saveData.checkpointRespawnPosition = checkpointRespawnPosition;
    }

    public static void ApplyCheckpointSaveData(PlayerSaveData saveData)
    {
        if (saveData == null ||
            !saveData.hasCheckpointRespawnPosition ||
            string.IsNullOrWhiteSpace(saveData.checkpointRespawnSceneName))
        {
            checkpointRespawnPosition = Vector3.zero;
            checkpointRespawnSceneName = null;
            hasCheckpointRespawnPosition = false;
            ClearPendingSceneRespawn();
            return;
        }

        checkpointRespawnSceneName = saveData.checkpointRespawnSceneName.Trim();
        checkpointRespawnPosition = saveData.checkpointRespawnPosition;
        // Preserve the exact older junction checkpoint, but restore it on the safe west lip
        // of the same original lava slot instead of inside the lava collider.
        if(checkpointRespawnSceneName=="Castle2"&&Vector3.Distance(checkpointRespawnPosition,new Vector3(-45.4f,8.74f,0))<.06f)
            checkpointRespawnPosition=new Vector3(-49.1f,10.74f,0);
        // Older Quiet Acre QA saves may contain the two original trench
        // anchors directly inside the beetle patrols. Recover at the new
        // protected approach bank without awarding or skipping a fight.
        if(checkpointRespawnSceneName=="GarrisonQuietAcre")
        {
            if(Vector3.Distance(checkpointRespawnPosition,new Vector3(-52.5f,-.26f,0))<.06f)checkpointRespawnPosition=new Vector3(-58.5f,2.74f,0);
            else if(Vector3.Distance(checkpointRespawnPosition,new Vector3(-8f,-.26f,0))<.06f)checkpointRespawnPosition=new Vector3(-15.4f,2.74f,0);
        }
        checkpointRespawnPosition = CheckpointAnchorMigrationTable.Resolve(checkpointRespawnSceneName, checkpointRespawnPosition);
        if(CampaignCheckpointPruningMigration.TryResolve(checkpointRespawnSceneName,checkpointRespawnPosition,out var retained))
        {
            // The opening's sole retained rest is beyond the Wall Jump lesson.
            // Legacy early saves lacking that earned movement must begin on the
            // original approach, not be advanced across the lesson on reload.
            if(checkpointRespawnSceneName=="CastleStart"&&!PlayerData.HasInventoryItem(PlayerData.WallJumpPickupItemName))
            {
                ApplyCheckpointSaveData(null);
                return;
            }
            checkpointRespawnPosition=retained;
        }
        hasCheckpointRespawnPosition = true;
        QueuePendingSceneRespawn(checkpointRespawnSceneName, checkpointRespawnPosition, restoreStatsAfterApply: false);
    }

    private void ApplyPendingSceneRespawn()
    {
        if (!hasPendingSceneRespawnPosition || !IsPendingRespawnForActiveScene())
            return;

        ResolvePlayer();
        if (playerTransform == null)
            return;

        playerTransform.position = pendingSceneRespawnPosition;
        ResetPlayerVelocity(playerTransform);
        SetPlayerDeathAnimationState(false);
        ResetPlayerIsStateFlags();
        if (pendingSceneRespawnRestoresStats)
        {
            ResetPlayerStatsAfterDeath();
        }

        ClearPendingSceneRespawn();
    }

    private static bool IsCheckpointInActiveScene()
    {
        if (string.IsNullOrWhiteSpace(checkpointRespawnSceneName))
            return true;

        return string.Equals(
            checkpointRespawnSceneName,
            SceneManager.GetActiveScene().name,
            StringComparison.Ordinal
        );
    }

    private static bool IsPendingRespawnForActiveScene()
    {
        if (string.IsNullOrWhiteSpace(pendingSceneRespawnName))
            return false;

        return string.Equals(
            pendingSceneRespawnName,
            SceneManager.GetActiveScene().name,
            StringComparison.Ordinal
        );
    }

    private static void QueuePendingSceneRespawn(
        string sceneName,
        Vector3 respawnPosition,
        bool restoreStatsAfterApply = true)
    {
        pendingSceneRespawnName = sceneName;
        pendingSceneRespawnPosition = respawnPosition;
        hasPendingSceneRespawnPosition = true;
        pendingSceneRespawnRestoresStats = restoreStatsAfterApply;
    }

    private static void ClearPendingSceneRespawn()
    {
        pendingSceneRespawnPosition = Vector3.zero;
        pendingSceneRespawnName = null;
        hasPendingSceneRespawnPosition = false;
        pendingSceneRespawnRestoresStats = false;
    }

    private void CacheUiReferences()
    {
        if (uiDocument == null)
            return;

        uiCountersText = uiDocument.rootVisualElement.Q<Label>(countersLabelName);

        if (uiCountersText == null && !warnedMissingCountersLabel)
        {
            warnedMissingCountersLabel = true;
            Debug.LogWarning(
                $"GameMaster could not find a Label named '{countersLabelName}' in {uiDocument.name}."
            );
        }
    }

    private void RefreshCounters(bool forceRefresh = false)
    {
        RefreshPlayerHud();

        if (uiCountersText == null)
            return;

        if (!forceRefresh &&
            PlayerData.Coins == lastDisplayedCoins &&
            PlayerData.Energy == lastDisplayedEnergy &&
            PlayerData.HP == lastDisplayedHp)
        {
            return;
        }

        lastDisplayedCoins = PlayerData.Coins;
        lastDisplayedEnergy = PlayerData.Energy;
        lastDisplayedHp = PlayerData.HP;

        uiCountersText.text = $"Coins: {PlayerData.Coins} Energy: {PlayerData.Energy} HP: {PlayerData.HP}";
        uiCountersText.style.display = DisplayStyle.Flex;
    }

    private static void ResetPlayerStatsAfterDeath()
    {
        PlayerData.ResetEnergy();
        PlayerData.RestoreFullHP();
    }

    private void RefreshPlayerHud()
    {
        Camera activeCamera = Camera.main;
        if (activeCamera == null)
        {
            if (!warnedMissingMainCamera)
            {
                warnedMissingMainCamera = true;
                Debug.LogWarning("GameMaster could not find a Main Camera to position the player HUD.");
            }

            return;
        }

        RefreshHeartIcons(activeCamera);
        RefreshEnergyBar(activeCamera);
    }

    private void RefreshHeartIcons(Camera activeCamera)
    {
        if (heartIconPrefab == null)
        {
            if (!warnedMissingHeartIconPrefab)
            {
                warnedMissingHeartIconPrefab = true;
                Debug.LogWarning("GameMaster could not find the HeartIcon prefab. Assign one in the Inspector.");
            }

            return;
        }

        EnsureHeartIconsRoot();
        PruneMissingHeartIcons();
        EnsureHeartIconCount(Mathf.Max(PlayerData.HP, 0));
        LayoutHeartIcons(activeCamera);
    }

    private void RefreshEnergyBar(Camera activeCamera)
    {
        EnsureEnergyBarRoot();
        UpdateEnergyBarSorting();
        LayoutEnergyBar(activeCamera);
        UpdateEnergyBarFill();
    }

    private void EnsureHeartIconsRoot()
    {
        if (heartIconsRoot != null)
            return;

        Transform existingRoot = transform.Find(HeartIconsRootName);
        if (existingRoot != null)
        {
            heartIconsRoot = existingRoot;
            return;
        }

        GameObject heartIconsRootObject = new GameObject(HeartIconsRootName);
        heartIconsRoot = heartIconsRootObject.transform;
        heartIconsRoot.SetParent(transform);
        heartIconsRoot.localPosition = Vector3.zero;
        heartIconsRoot.localRotation = Quaternion.identity;
        heartIconsRoot.localScale = Vector3.one;
    }

    private void PruneMissingHeartIcons()
    {
        for (int i = heartIcons.Count - 1; i >= 0; i--)
        {
            if (heartIcons[i] == null)
            {
                heartIcons.RemoveAt(i);
            }
        }
    }

    private void EnsureHeartIconCount(int targetHeartCount)
    {
        while (heartIcons.Count < targetHeartCount)
        {
            GameObject heartIcon = Instantiate(heartIconPrefab, heartIconsRoot);
            heartIcons.Add(heartIcon);
        }

        while (heartIcons.Count > targetHeartCount)
        {
            int lastHeartIndex = heartIcons.Count - 1;
            GameObject heartIcon = heartIcons[lastHeartIndex];
            heartIcons.RemoveAt(lastHeartIndex);

            if (heartIcon == null)
                continue;

            if (Application.isPlaying)
            {
                Destroy(heartIcon);
            }
            else
            {
                DestroyImmediate(heartIcon);
            }
        }
    }

    private void LayoutHeartIcons(Camera activeCamera)
    {
        GetHeartLayoutMetrics(activeCamera, out Vector3 firstHeartPosition, out _);

        for (int i = 0; i < heartIcons.Count; i++)
        {
            GameObject heartIcon = heartIcons[i];
            if (heartIcon == null)
                continue;

            heartIcon.transform.position = firstHeartPosition + (Vector3.right * (i * HeartIconSpacing));
        }
    }

    private void EnsureEnergyBarRoot()
    {
        if (energyBarRoot == null)
        {
            Transform existingRoot = transform.Find(EnergyBarRootName);
            if (existingRoot != null)
            {
                energyBarRoot = existingRoot;
            }
            else
            {
                GameObject energyBarRootObject = new GameObject(EnergyBarRootName);
                energyBarRoot = energyBarRootObject.transform;
                energyBarRoot.SetParent(transform);
                energyBarRoot.localPosition = Vector3.zero;
                energyBarRoot.localRotation = Quaternion.identity;
                energyBarRoot.localScale = Vector3.one;
            }
        }

        energyBarBackgroundRenderer = EnsureEnergyBarRenderer(
            energyBarBackgroundRenderer,
            EnergyBarBackgroundName,
            EnergyBarBackgroundColor
        );
        energyBarFillRenderer = EnsureEnergyBarRenderer(
            energyBarFillRenderer,
            EnergyBarFillName,
            GetEnergyBarColor(PlayerData.Energy)
        );
    }

    private SpriteRenderer EnsureEnergyBarRenderer(SpriteRenderer renderer, string childName, Color color)
    {
        if (renderer != null)
        {
            renderer.sprite = GetEnergyBarSprite();
            renderer.color = color;
            return renderer;
        }

        Transform existingChild = energyBarRoot.Find(childName);
        GameObject childObject = existingChild != null
            ? existingChild.gameObject
            : new GameObject(childName);

        if (existingChild == null)
        {
            childObject.transform.SetParent(energyBarRoot);
            childObject.transform.localRotation = Quaternion.identity;
        }

        childObject.layer = heartIconPrefab != null ? heartIconPrefab.layer : gameObject.layer;
        renderer = childObject.GetComponent<SpriteRenderer>();
        if (renderer == null)
        {
            renderer = childObject.AddComponent<SpriteRenderer>();
        }

        renderer.sprite = GetEnergyBarSprite();
        renderer.color = color;
        return renderer;
    }

    private void UpdateEnergyBarSorting()
    {
        SpriteRenderer referenceRenderer = GetHeartSortingReferenceRenderer();

        int sortingLayerId = referenceRenderer != null ? referenceRenderer.sortingLayerID : 0;
        int sortingOrder = referenceRenderer != null ? referenceRenderer.sortingOrder : 0;

        if (energyBarBackgroundRenderer != null)
        {
            energyBarBackgroundRenderer.sortingLayerID = sortingLayerId;
            energyBarBackgroundRenderer.sortingOrder = sortingOrder;
        }

        if (energyBarFillRenderer != null)
        {
            energyBarFillRenderer.sortingLayerID = sortingLayerId;
            energyBarFillRenderer.sortingOrder = sortingOrder + 1;
        }
    }

    private SpriteRenderer GetHeartSortingReferenceRenderer()
    {
        for (int i = 0; i < heartIcons.Count; i++)
        {
            if (heartIcons[i] == null)
                continue;

            SpriteRenderer renderer = heartIcons[i].GetComponent<SpriteRenderer>();
            if (renderer != null)
                return renderer;
        }

        return heartIconPrefab != null ? heartIconPrefab.GetComponent<SpriteRenderer>() : null;
    }

    private void LayoutEnergyBar(Camera activeCamera)
    {
        if (energyBarBackgroundRenderer == null || energyBarFillRenderer == null)
            return;

        GetHeartLayoutMetrics(activeCamera, out Vector3 firstHeartPosition, out Vector2 heartExtents);

        float barLeftEdge = firstHeartPosition.x - heartExtents.x;
        float barCenterY = firstHeartPosition.y - heartExtents.y - EnergyBarVerticalGap - (EnergyBarHeight * 0.5f);
        float fillPercent = Mathf.Clamp01(PlayerData.Energy / (float)PlayerData.MaxEnergy);
        float fillWidth = EnergyBarWidth * fillPercent;

        Transform backgroundTransform = energyBarBackgroundRenderer.transform;
        backgroundTransform.position = new Vector3(barLeftEdge + (EnergyBarWidth * 0.5f), barCenterY, 0f);
        backgroundTransform.localRotation = Quaternion.identity;
        backgroundTransform.localScale = new Vector3(
            EnergyBarWidth + (EnergyBarPadding * 2f),
            EnergyBarHeight + (EnergyBarPadding * 2f),
            1f
        );

        Transform fillTransform = energyBarFillRenderer.transform;
        fillTransform.position = new Vector3(barLeftEdge + (fillWidth * 0.5f), barCenterY, 0f);
        fillTransform.localRotation = Quaternion.identity;
        fillTransform.localScale = new Vector3(fillWidth, EnergyBarHeight, 1f);
    }

    private void UpdateEnergyBarFill()
    {
        if (energyBarFillRenderer == null)
            return;

        energyBarFillRenderer.color = GetEnergyBarColor(PlayerData.Energy);
    }

    private void GetHeartLayoutMetrics(Camera activeCamera, out Vector3 firstHeartPosition, out Vector2 heartExtents)
    {
        float worldDepth = Mathf.Abs(activeCamera.transform.position.z);
        Vector3 upperLeftCorner = activeCamera.ViewportToWorldPoint(new Vector3(0f, 1f, worldDepth));
        heartExtents = GetHeartIconExtents();

        firstHeartPosition = upperLeftCorner;
        firstHeartPosition.x += heartExtents.x;
        firstHeartPosition.y -= heartExtents.y;
        firstHeartPosition.z = 0f;
    }

    private Vector2 GetHeartIconExtents()
    {
        for (int i = 0; i < heartIcons.Count; i++)
        {
            if (heartIcons[i] == null)
                continue;

            SpriteRenderer renderer = heartIcons[i].GetComponent<SpriteRenderer>();
            if (renderer != null)
                return renderer.bounds.extents;
        }

        if (heartIconPrefab != null)
        {
            SpriteRenderer prefabRenderer = heartIconPrefab.GetComponent<SpriteRenderer>();
            if (prefabRenderer != null && prefabRenderer.sprite != null)
            {
                Vector3 localScale = prefabRenderer.transform.localScale;
                Vector3 spriteExtents = prefabRenderer.sprite.bounds.extents;
                return new Vector2(
                    spriteExtents.x * Mathf.Abs(localScale.x),
                    spriteExtents.y * Mathf.Abs(localScale.y)
                );
            }
        }

        return new Vector2(0.5f, 0.5f);
    }

    private static Color GetEnergyBarColor(int energy)
    {
        if (energy >= PlayerData.MaxEnergy)
            return FullEnergyColor;

        if (energy <= LowEnergyThreshold)
            return LowEnergyColor;

        return PartialEnergyColor;
    }

    private static Sprite GetEnergyBarSprite()
    {
        if (energyBarSprite != null)
            return energyBarSprite;

        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave,
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();

        energyBarSprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        energyBarSprite.hideFlags = HideFlags.HideAndDontSave;
        return energyBarSprite;
    }

    private void ShowDeathMessage()
    {
        ResolveUiDocument();
        if (uiDocument == null)
            return;

        VisualElement root = uiDocument.rootVisualElement;
        if (root == null)
            return;

        Label existingMessage = root.Q<Label>(DeathMessageLabelName);
        if (existingMessage != null)
        {
            existingMessage.RemoveFromHierarchy();
        }

        Label deathMessage = new Label(DeathMessageText)
        {
            name = DeathMessageLabelName,
            pickingMode = PickingMode.Ignore
        };

        deathMessage.style.position = Position.Absolute;
        deathMessage.style.top = 48f;
        deathMessage.style.left = 0f;
        deathMessage.style.right = 0f;
        deathMessage.style.marginLeft = StyleKeyword.Auto;
        deathMessage.style.marginRight = StyleKeyword.Auto;
        deathMessage.style.paddingLeft = 14f;
        deathMessage.style.paddingRight = 14f;
        deathMessage.style.paddingTop = 8f;
        deathMessage.style.paddingBottom = 8f;
        deathMessage.style.backgroundColor = new Color(0f, 0f, 0f, 0.65f);
        deathMessage.style.color = Color.white;
        deathMessage.style.fontSize = 22f;
        deathMessage.style.unityFontStyleAndWeight = FontStyle.Bold;
        deathMessage.style.unityTextAlign = TextAnchor.MiddleCenter;
        deathMessage.style.borderTopLeftRadius = 8f;
        deathMessage.style.borderTopRightRadius = 8f;
        deathMessage.style.borderBottomLeftRadius = 8f;
        deathMessage.style.borderBottomRightRadius = 8f;
        deathMessage.style.alignSelf = Align.Center;

        root.Add(deathMessage);
    }

    private void ShowPauseMenu()
    {
        ResolveUiDocument();
        if (uiDocument == null)
            return;

        VisualElement root = uiDocument.rootVisualElement;
        if (root == null)
            return;

        VisualElement existingMenu = root.Q<VisualElement>(PauseMenuRootName);
        if (existingMenu != null)
        {
            existingMenu.RemoveFromHierarchy();
        }

        VisualElement pauseMenu = new VisualElement
        {
            name = PauseMenuRootName,
            pickingMode = PickingMode.Position
        };

        pauseMenu.style.position = Position.Absolute;
        pauseMenu.style.top = 0f;
        pauseMenu.style.left = 0f;
        pauseMenu.style.right = 0f;
        pauseMenu.style.bottom = 0f;
        pauseMenu.style.alignItems = Align.Center;
        pauseMenu.style.justifyContent = Justify.Center;
        pauseMenu.style.backgroundColor = new Color(0f, 0f, 0f, 0.62f);

        VisualElement pausePanel = new VisualElement
        {
            name = "PauseMenuPanel",
            pickingMode = PickingMode.Position
        };

        pausePanel.style.alignItems = Align.Center;
        pausePanel.style.paddingLeft = 18f;
        pausePanel.style.paddingRight = 18f;
        pausePanel.style.paddingTop = 12f;
        pausePanel.style.paddingBottom = 14f;
        pausePanel.style.backgroundColor = new Color(0.045f, 0.048f, 0.046f, 0.97f);
        pausePanel.style.minWidth = 220f;
        pausePanel.style.borderTopWidth = 1;
        pausePanel.style.borderRightWidth = 1;
        pausePanel.style.borderBottomWidth = 1;
        pausePanel.style.borderLeftWidth = 1;
        Color pauseBorder = new Color(0.61f, 0.58f, 0.47f);
        pausePanel.style.borderTopColor = pauseBorder;
        pausePanel.style.borderRightColor = pauseBorder;
        pausePanel.style.borderBottomColor = pauseBorder;
        pausePanel.style.borderLeftColor = pauseBorder;
        pausePanel.style.borderTopLeftRadius = 8f;
        pausePanel.style.borderTopRightRadius = 8f;
        pausePanel.style.borderBottomLeftRadius = 8f;
        pausePanel.style.borderBottomRightRadius = 8f;

        Label pausedLabel = new Label(PauseMenuText)
        {
            name = PauseMenuLabelName,
            pickingMode = PickingMode.Ignore
        };

        pausedLabel.style.marginBottom = 10f;
        pausedLabel.style.color = new Color(0.96f, 0.91f, 0.78f);
        pausedLabel.style.fontSize = 22f;
        pausedLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
        pausedLabel.style.unityTextAlign = TextAnchor.MiddleCenter;

        Button resumeButton = new Button(() => SetPaused(false))
        {
            name = PauseMenuResumeButtonName,
            text = "Resume"
        };
        resumeButton.style.minWidth = 180f;
        resumeButton.style.height = 38f;
        resumeButton.style.backgroundColor = new Color(0.10f, 0.35f, 0.29f);
        resumeButton.style.color = Color.white;
        resumeButton.style.fontSize = 18f;
        resumeButton.style.unityFontStyleAndWeight = FontStyle.Bold;
        resumeButton.style.marginBottom = 5f;

        Button bestiaryButton = new Button(OpenBestiary){name="PauseMenuBestiaryButton",text="Bestiary  (B / Y)"};
        bestiaryButton.style.minWidth=180;bestiaryButton.style.height=38;bestiaryButton.style.backgroundColor=new Color(.19f,.27f,.22f);
        bestiaryButton.style.color=new Color(.96f,.85f,.63f);bestiaryButton.style.fontSize=17;bestiaryButton.style.unityFontStyleAndWeight=FontStyle.Bold;bestiaryButton.style.marginBottom=5;

        Button saveAndQuitButton = new Button(SaveAndQuitToMainMenu)
        {
            name = PauseMenuSaveAndQuitButtonName,
            text = PauseMenuSaveAndQuitText
        };

        saveAndQuitButton.style.minWidth = 180f;
        saveAndQuitButton.style.height = 38f;
        saveAndQuitButton.style.paddingLeft = 14f;
        saveAndQuitButton.style.paddingRight = 14f;
        saveAndQuitButton.style.backgroundColor = new Color(0.31f, 0.24f, 0.18f, 0.96f);
        saveAndQuitButton.style.color = Color.white;
        saveAndQuitButton.style.fontSize = 18f;
        saveAndQuitButton.style.unityFontStyleAndWeight = FontStyle.Bold;
        saveAndQuitButton.style.unityTextAlign = TextAnchor.MiddleCenter;
        saveAndQuitButton.style.borderTopLeftRadius = 6f;
        saveAndQuitButton.style.borderTopRightRadius = 6f;
        saveAndQuitButton.style.borderBottomLeftRadius = 6f;
        saveAndQuitButton.style.borderBottomRightRadius = 6f;

        Label status = new Label("P / Esc / Start to resume") { name = PauseMenuSaveStatusName, pickingMode = PickingMode.Ignore };
        status.style.fontSize = 12f;
        status.style.marginTop = 8f;
        status.style.color = new Color(0.77f, 0.80f, 0.76f);
        status.style.unityTextAlign = TextAnchor.MiddleCenter;
        status.style.whiteSpace = WhiteSpace.Normal;
        pausePanel.Add(pausedLabel);
        pausePanel.Add(resumeButton);
        pausePanel.Add(bestiaryButton);
        var equipment=new Label("EQUIPMENT  •  "+PlayerData.Coins+" coins\n"+TravelEquipment.Manifest()){name="PauseEquipmentManifest",pickingMode=PickingMode.Ignore};
        equipment.style.fontSize=13;equipment.style.color=new Color(.86f,.80f,.61f);equipment.style.unityTextAlign=TextAnchor.MiddleCenter;equipment.style.whiteSpace=WhiteSpace.Normal;equipment.style.marginTop=6;equipment.style.marginBottom=8;equipment.style.maxWidth=370;pausePanel.Add(equipment);
        pausePanel.Add(saveAndQuitButton);
        pausePanel.Add(status);
        pauseMenu.Add(pausePanel);
        root.Add(pauseMenu);
    }

    private void SaveAndQuitToMainMenu()
    {
        if (isSavingAndQuittingToMainMenu)
            return;

        isSavingAndQuittingToMainMenu = true;
        StartCoroutine(SaveAndQuitToMainMenuAfterUiEvent());
    }

    private IEnumerator SaveAndQuitToMainMenuAfterUiEvent()
    {
        if (PlayerSaveSystem.HasActiveSlot && !PlayerSaveSystem.TrySaveActiveSlot())
        {
            // Never discard live progress if disk writing fails.
            Label status = uiDocument?.rootVisualElement.Q<Label>(PauseMenuSaveStatusName);
            if (status != null)
            {
                status.text = "Save failed. Please try again.";
                status.style.color = new Color(1f, 0.62f, 0.42f);
            }
            isSavingAndQuittingToMainMenu = false;
            yield break;
        }
        yield return null;
        PrepareForMainMenuSceneLoad();
        SceneManager.LoadScene(MainMenuSceneName, LoadSceneMode.Single);
    }

    private void PrepareForMainMenuSceneLoad()
    {
        isPaused = false;
        isSceneMapVisible = false;
        isJournalVisible = false;
        isRespawningPlayer = false;
        timeScaleBeforePause = 1f;
        timeScaleBeforeMap = 1f;
        PlayerData.RestoreDefaultPauseState();

        ResolveUiDocument();
        SceneMapOverlay.Hide(uiDocument);
        StoryJournalOverlay.Hide(uiDocument);
        HidePauseMenu();
        HideDeathMessage();
        SetPlayerInputEnabled(true);
    }

    private void HideDeathMessage()
    {
        if (uiDocument == null)
            return;

        VisualElement root = uiDocument.rootVisualElement;
        if (root == null)
            return;

        Label existingMessage = root.Q<Label>(DeathMessageLabelName);
        if (existingMessage != null)
        {
            existingMessage.RemoveFromHierarchy();
        }
    }

    private void HidePauseMenu()
    {
        bestiary.Hide();
        if (uiDocument == null)
            return;

        VisualElement root = uiDocument.rootVisualElement;
        if (root == null)
            return;

        VisualElement existingMenu = root.Q<VisualElement>(PauseMenuRootName);
        if (existingMenu != null)
        {
            existingMenu.RemoveFromHierarchy();
        }
    }

    private void ResetPlayerIsStateFlags()
    {
        Transform playerRoot = GetPlayerStateRoot();
        if (playerRoot == null)
            return;

        HashSet<MonoBehaviour> processedBehaviours = new HashSet<MonoBehaviour>();
        foreach (MonoBehaviour behaviour in playerRoot.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (behaviour == null || !processedBehaviours.Add(behaviour))
                continue;

            ResetBoolMembersWithIsPrefix(behaviour);
        }

        foreach (Animator animator in playerRoot.GetComponentsInChildren<Animator>(true))
        {
            ResetAnimatorBoolParameters(animator);
        }
    }

    private Transform GetPlayerStateRoot()
    {
        if (playerTransform == null)
            return null;

        JonCharacterController jonCharacter = playerTransform.GetComponentInParent<JonCharacterController>();
        if (jonCharacter != null)
            return jonCharacter.transform;

        Hero hero = playerTransform.GetComponentInParent<Hero>();
        if (hero != null)
            return hero.transform;

        return playerTransform;
    }

    private void SetPlayerDeathAnimationState(bool isDead)
    {
        Transform playerRoot = GetPlayerStateRoot();
        if (playerRoot == null)
            return;

        JonCharacterController jonCharacter = playerRoot.GetComponentInChildren<JonCharacterController>(true);
        if (jonCharacter != null)
        {
            jonCharacter.isDead = isDead;
        }
    }

    private static void ResetBoolMembersWithIsPrefix(MonoBehaviour behaviour)
    {
        Type behaviourType = behaviour.GetType();

        foreach (FieldInfo field in behaviourType.GetFields(PlayerStateBindingFlags))
        {
            if (field.FieldType != typeof(bool) ||
                field.IsInitOnly ||
                field.IsLiteral ||
                !HasIsPrefix(field.Name))
            {
                continue;
            }

            field.SetValue(behaviour, false);
        }

        foreach (PropertyInfo property in behaviourType.GetProperties(PlayerStateBindingFlags))
        {
            if (property.PropertyType != typeof(bool) ||
                property.GetIndexParameters().Length > 0 ||
                !HasIsPrefix(property.Name))
            {
                continue;
            }

            MethodInfo setter = property.GetSetMethod(true);
            if (setter == null)
                continue;

            property.SetValue(behaviour, false);
        }
    }

    private static void ResetAnimatorBoolParameters(Animator animator)
    {
        if (animator == null)
            return;

        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.type != AnimatorControllerParameterType.Bool || !HasIsPrefix(parameter.name))
                continue;

            animator.SetBool(parameter.name, false);
        }
    }

    private static bool HasIsPrefix(string memberName)
    {
        return memberName.StartsWith("is", StringComparison.Ordinal) ||
               memberName.StartsWith("Is", StringComparison.Ordinal);
    }

    public void SetOpeningCinematicInput(bool isEnabled)=>SetPlayerInputEnabled(isEnabled);

    private void SetPlayerInputEnabled(bool isEnabled)
    {
        InputActionAsset inputActions = InputSystem.actions;
        if (inputActions != null)
        {
            foreach (string actionName in PlayerInputActionNames)
            {
                InputAction action = inputActions.FindAction(actionName, throwIfNotFound: false);
                if (action == null)
                    continue;

                if (isEnabled)
                {
                    action.Enable();
                }
                else
                {
                    action.Disable();
                }
            }
        }

        Transform playerRoot = GetPlayerStateRoot();
        if (playerRoot == null)
            return;

        Hero hero = playerRoot.GetComponentInChildren<Hero>(true);
        if (hero != null)
        {
            hero.enabled = isEnabled;
        }

        PlayerInputHandler inputHandler = playerRoot.GetComponentInChildren<PlayerInputHandler>(true);
        if (inputHandler != null)
        {
            inputHandler.enabled = isEnabled;
        }

        if (!isEnabled)
        {
            JonCharacterController jonCharacter = playerRoot.GetComponentInChildren<JonCharacterController>(true);
            if (jonCharacter != null)
            {
                ClearJonCharacterInputState(jonCharacter);
            }
        }
    }

    private static void ClearJonCharacterInputState(JonCharacterController jonCharacter)
    {
        if (jonCharacter == null)
            return;

        Type controllerType = typeof(JonCharacterController);
        foreach (string fieldName in JonCharacterInputRequestFieldNames)
        {
            FieldInfo requestField = controllerType.GetField(fieldName, PlayerStateBindingFlags);
            if (requestField?.FieldType == typeof(bool))
            {
                requestField.SetValue(jonCharacter, false);
            }
        }

        FieldInfo jumpBufferField = controllerType.GetField("jumpBufferExpireTime", PlayerStateBindingFlags);
        if (jumpBufferField?.FieldType == typeof(float))
        {
            jumpBufferField.SetValue(jonCharacter, float.NegativeInfinity);
        }

        FieldInfo movementField = controllerType.GetField("movementVector", PlayerStateBindingFlags);
        if (movementField?.FieldType == typeof(Vector2))
        {
            movementField.SetValue(jonCharacter, Vector2.zero);
        }

        jonCharacter.Move(Vector2.zero);
    }

    private void SetPlayerActive(bool isActive)
    {
        Transform playerRoot = GetPlayerStateRoot();
        if (playerRoot == null)
            return;

        playerRoot.gameObject.SetActive(isActive);
    }

    private void PlayDeathCrossfadeAnimation()
    {
        ResolveCrossfadeAnimator();

        if (transitionAnim == null)
        {
            WarnMissingCrossfadeAnimator();
            return;
        }

        transitionAnim.Play(CrossfadeAnimationName, 0, 0f);
    }

    private void ResolveCrossfadeAnimator()
    {
        if (transitionAnim != null)
            return;

        GameObject crossfadeObject = GameObject.Find(CrossfadeObjectName);
        if (crossfadeObject == null)
            return;

        transitionAnim = crossfadeObject.GetComponent<Animator>();
    }

    private void WarnMissingCrossfadeAnimator()
    {
        if (warnedMissingCrossfadeAnimator)
            return;

        warnedMissingCrossfadeAnimator = true;
        Debug.LogWarning(
            $"GameMaster could not find an Animator on a GameObject named '{CrossfadeObjectName}' to play '{CrossfadeAnimationName}'."
        );
    }

    private IEnumerator RespawnPlayerAfterDelay()
    {
        isRespawningPlayer = true;
        SetPlayerInputEnabled(false);
        try
        {
            ShowDeathMessage();
            PlayDeathCrossfadeAnimation();

            yield return new WaitForSeconds(1f);
            SetPlayerActive(false);

            if (deathRespawnDelay > 0f)
            {
                yield return new WaitForSeconds(deathRespawnDelay);
            }

            ResetPlayerStatsAfterDeath();
            LoadRespawnSceneAfterDeath();
        }
        finally
        {
            SetPlayerInputEnabled(true);
            isRespawningPlayer = false;
        }
    }

    private void LoadRespawnSceneAfterDeath()
    {
        if (TryGetCheckpointRespawnTarget(out string respawnSceneName, out Vector3 respawnPosition))
        {
            QueuePendingSceneRespawn(respawnSceneName, respawnPosition);
            SceneManager.LoadScene(respawnSceneName);
            return;
        }

        ClearPendingSceneRespawn();
        SceneManager.LoadScene(GetBeginningSceneName());
    }

    private static bool TryGetCheckpointRespawnTarget(out string respawnSceneName, out Vector3 respawnPosition)
    {
        if (!hasCheckpointRespawnPosition || string.IsNullOrWhiteSpace(checkpointRespawnSceneName))
        {
            respawnSceneName = null;
            respawnPosition = Vector3.zero;
            return false;
        }

        respawnSceneName = checkpointRespawnSceneName;
        respawnPosition = checkpointRespawnPosition;
        return true;
    }

    private string GetBeginningSceneName()
    {
        return string.IsNullOrWhiteSpace(beginningSceneName)
            ? DefaultBeginningSceneName
            : beginningSceneName.Trim();
    }

    private void RespawnPlayer()
    {
        if (playerTransform == null)
            return;

        Vector3 respawnPosition = playerTransform.position;
        if (TryGetCurrentRespawnPosition(out Vector3 currentRespawnPosition))
        {
            respawnPosition = currentRespawnPosition;
        }

        playerTransform.position = respawnPosition;

        ResetPlayerVelocity(playerTransform);

        ResetPlayerIsStateFlags();
        ResetPlayerStatsAfterDeath();
        RefreshCounters(forceRefresh: true);
    }

    private static void ResetPlayerVelocity(Transform playerTransform)
    {
        if (playerTransform == null)
            return;

        Rigidbody2D playerRigidbody = playerTransform.GetComponent<Rigidbody2D>();
        if (playerRigidbody == null)
        {
            playerRigidbody = playerTransform.GetComponentInParent<Rigidbody2D>();
        }

        if (playerRigidbody == null)
            return;

        playerRigidbody.linearVelocity = Vector2.zero;
        playerRigidbody.angularVelocity = 0f;
    }
}

