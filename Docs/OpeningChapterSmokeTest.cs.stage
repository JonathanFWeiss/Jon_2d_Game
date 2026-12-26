#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class OpeningChapterSmokeTest
{
    private static int step;
    private static double nextStep;
    private static Keyboard keyboard;
    private static InputAction interact;
    private static bool interactStarted;
    private static bool running;
    private static int coinsBeforeSecondReturn;

    [MenuItem("Tools/Opening Chapter/Smoke Test Live Garrison")]
    private static void StartTest()
    {
        if (!EditorApplication.isPlaying || PlayerSaveSystem.HasActiveSlot ||
            SceneManager.GetActiveScene().name != "Castle6" || running)
        {
            Debug.LogWarning("Start Castle6 directly in Play Mode with no active save slot before running the opening smoke test.");
            return;
        }
        running = true;
        step = 0;
        nextStep = EditorApplication.timeSinceStartup + 1.2;
        EditorApplication.update += Tick;
        EditorApplication.playModeStateChanged += OnPlayModeChange;
        Debug.Log("Opening smoke test started. No real save slot is active.");
    }

    private static void OnPlayModeChange(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingPlayMode)
            StopTest();
    }

    private static void Tick()
    {
        if (!running || EditorApplication.timeSinceStartup < nextStep)
            return;
        try
        {
            if (!EditorApplication.isPlaying || PlayerSaveSystem.HasActiveSlot)
                throw new InvalidOperationException("Live test no longer isolated.");
            switch (step)
            {
                case 0:
                    Assert(SceneManager.GetActiveScene().name == "Castle6", "Garrison is active");
                    PlayerData.RemoveHP(1);
                    Assert(PlayerData.HP == PlayerData.MaxHP - 1, "Synthetic damage applied");
                    MovePlayer(-73, 2.75f);
                    Advance(0.75);
                    break;
                case 1:
                    Assert(PlayerData.HP == PlayerData.MaxHP, "Rest station restored full health");
                    MovePlayer(-56, 2.75f);
                    Advance(0.65);
                    break;
                case 2:
                    Assert(FindSceneObject("Quartermaster dialogue").activeInHierarchy, "Quartermaster dialogue shows near NPC");
                    MovePlayer(-37, 2.75f);
                    Advance(0.65);
                    break;
                case 3:
                    Assert(!FindSceneObject("Quartermaster dialogue").activeInHierarchy, "Dialogue hides away from NPC");
                    MovePlayer(-83.8f, 2.75f);
                    Advance(.3);
                    break;
                case 4:
                    keyboard=InputSystem.AddDevice<Keyboard>("Opening return QA");
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.E));Advance(.25);break;
                case 5:
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState());Advance(2.1);break;
                case 6:
                    Assert(SceneManager.GetActiveScene().name == "CastleStart", "Return portal loads CastleStart");
                    Assert(Mathf.Abs(Player().transform.position.x - (-78.7f)) < 2f, "Return arrival outside doorway");
                    MovePlayer(-76.3f, 2.75f);
                    Advance(0.8);
                    break;
                case 7:
                    Assert(SceneManager.GetActiveScene().name == "CastleStart", "Optional doorway does not auto-load");
                    interact = InputSystem.actions?.FindAction("Interact", throwIfNotFound: false);
                    Assert(interact != null && interact.enabled, "Interact action managed and enabled");
                    Assert(PlayerData.HasCollectedCoinPickup("castle-arrival-coin-01"), "Arrival coin was recorded as one-time");
                    coinsBeforeSecondReturn = PlayerData.Coins;
                    interact.started += MarkStarted;
                    if(keyboard==null)keyboard = InputSystem.AddDevice<Keyboard>("StickmanOpeningTestKeyboard");
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
                    Advance(0.4);
                    break;
                case 8:
                    if (keyboard != null)
                        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                    Assert(interactStarted, "Synthetic E started the real Interact binding");
                    Advance(2);
                    break;
                case 9:
                    Assert(SceneManager.GetActiveScene().name == "Castle6", "Interact doorway loads garrison");
                    Assert(Mathf.Abs(Player().transform.position.x - (-79.24f)) < 2f, "Garrison entry spawn correct");
                    MovePlayer(-83.8f, 2.75f);
                    Advance(.3);
                    break;
                case 10:
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.E));Advance(.25);break;
                case 11:
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState());Advance(2.1);break;
                case 12:
                    Assert(SceneManager.GetActiveScene().name == "CastleStart", "Second return works");
                    Assert(PlayerData.Coins == coinsBeforeSecondReturn, "Returning to the doorway did not duplicate tutorial coins");
                    Assert(Vector2.Distance(FindSceneObject("Recruit pancake").transform.position,Player().transform.position)>3f&&PlayerData.HP>0, "Recruit is physically separated from safe arrival.");
                    Assert(Vector2.Distance(FindSceneObject("Jetpack Pancake").transform.position,Player().transform.position)>3f,"Aerial foe is physically separated from safe arrival.");
                    MovePlayer(-69, 4.5f);
                    Advance(0.35);
                    break;
                case 13:
                    Assert(FindSceneObject("Recruit pancake").activeInHierarchy, "First ground encounter starts on approach");
                    Assert(Vector2.Distance(FindSceneObject("Jetpack Pancake").transform.position,Player().transform.position)>2f,"Prewarmed aerial foe remains separated at the first encounter.");
                    MovePlayer(-55, 13f);
                    Advance(0.35);
                    break;
                case 14:
                    Assert(FindSceneObject("Jetpack Pancake").activeInHierarchy, "Later encounter starts on approach");
                    Debug.Log("Opening chapter smoke test PASSED: restorative checkpoint, nearby dialogue, bidirectional room travel, optional Interact and both encounter zones. No production saves used.");
                    StopTest();
                    EditorApplication.isPlaying = false;
                    break;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("Opening chapter smoke test FAILED: " + ex.Message);
            StopTest();
            EditorApplication.isPlaying = false;
        }
    }

    private static void MarkStarted(InputAction.CallbackContext context) => interactStarted = true;

    private static void Advance(double waitSeconds)
    {
        step++;
        nextStep = EditorApplication.timeSinceStartup + waitSeconds;
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
        Debug.Log("Opening smoke: PASS - " + message);
    }

    private static JonCharacterController Player()
    {
        JonCharacterController player = UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
        if (player == null)
            throw new InvalidOperationException("Could not find live player");
        return player;
    }

    private static void MovePlayer(float x, float y)
    {
        JonCharacterController player = Player();
        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        body.position = new Vector2(x, y);
        body.linearVelocity = Vector2.zero;
        player.transform.position = new Vector3(x, y, player.transform.position.z);
        Physics2D.SyncTransforms();
    }

    private static GameObject FindSceneObject(string name)
    {
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            Transform found = root.GetComponentsInChildren<Transform>(true)
                .FirstOrDefault(t => t.name.Trim() == name);
            if (found != null)
                return found.gameObject;
        }
        throw new InvalidOperationException("Could not find scene object " + name);
    }

    private static void StopTest()
    {
        EditorApplication.update -= Tick;
        EditorApplication.playModeStateChanged -= OnPlayModeChange;
        if (interact != null)
            interact.started -= MarkStarted;
        interact = null;
        interactStarted = false;
        if (keyboard != null && keyboard.added)
            InputSystem.RemoveDevice(keyboard);
        keyboard = null;
        running = false;
    }
}
#endif