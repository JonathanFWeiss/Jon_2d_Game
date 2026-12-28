#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class SyrupworksSmokeTest
{
    private static Keyboard keyboard;
    private static int step;
    private static double nextStep;
    private static bool running;
    private static Vector3 swimStart;
    private static RoomTransition intakeDoor;
    private static double interactDeadline;

    [MenuItem("Tools/Room Design/Smoke Test Original Intake")]
    private static void StartTest()
    {
        if (!EditorApplication.isPlaying || PlayerSaveSystem.HasActiveSlot ||
            SceneManager.GetActiveScene().name != "Castle7" || running)
        {
            Debug.LogWarning("Start Castle7 directly in Play Mode with no active save slot.");
            return;
        }
        if (!Application.CanStreamedLevelBeLoaded("Castle7"))
        {
            Debug.LogWarning("Connect and enable the intake before smoke testing travel.");
            return;
        }
        running = true;
        step = 0;
        nextStep = EditorApplication.timeSinceStartup + 1.2;
        EditorApplication.update += Tick;
        EditorApplication.playModeStateChanged += OnPlayModeChange;
        Debug.Log("Syrupworks smoke test started.");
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
                    Assert(!Player().isSwimming && PlayerData.HP == PlayerData.MaxHP, "Dry safe entry");
                    Assert(!FindSceneObject("Syrupworks patrol").activeInHierarchy, "Patrol waits at intake's far bank");
                    keyboard = InputSystem.AddDevice<Keyboard>("StickmanSyrupworksTestKeyboard");
                    MovePlayer(-57f, -0.6f);
                    Advance(0.35);
                    break;
                case 1:
                    Assert(Player().isSwimming, "Entering syrup activates swimming");
                    swimStart = Player().transform.position;
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D, Key.S));
                    Advance(0.55);
                    break;
                case 2:
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                    Assert(Player().transform.position.x > swimStart.x + 0.5f &&
                        Player().transform.position.y < swimStart.y - 0.5f, "Real directional input swims underwater");
                    MovePlayer(-54f, -1.85f);
                    Advance(0.7);
                    break;
                case 3:
                    Assert(PlayerData.HasCollectedCoinPickup("castle7-intake-cache-01") &&
                        PlayerData.Coins == 8, "Sunken cache collected once");
                    MovePlayer(-46.4f, 2.25f);
                    Advance(0.25);
                    break;
                case 4:
                    Assert(Player().isSwimming, "Player can reach syrup surface beside bank");
                    Time.timeScale=.5f;interactDeadline=EditorApplication.timeSinceStartup+5;
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState());InputSystem.Update();
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D, Key.Space));InputSystem.Update();
                    Advance(.012);
                    break;
                case 5:
                    if(Player().transform.position.x<=-45f||Player().isSwimming)
                    {if(EditorApplication.timeSinceStartup>interactDeadline)throw new InvalidOperationException("No real swim-jump exit; position="+Player().transform.position+", velocity="+Player().GetComponent<Rigidbody2D>().linearVelocity+", swimming="+Player().isSwimming);nextStep=EditorApplication.timeSinceStartup+.012;break;}
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState());InputSystem.Update();Time.timeScale=1;
                    Assert(Player().transform.position.x > -45f && !Player().isSwimming,
                        "Real swim-jump exits onto the far bank");
                    MovePlayer(-41f, 2.75f);
                    Advance(0.35);
                    break;
                case 6:
                    Assert(FindSceneObject("Syrupworks patrol").activeInHierarchy, "Far-bank patrol activates");
                    MovePlayer(-83.8f, 2.75f);
                    Advance(.3);
                    break;
                case 7:
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.E));Advance(.25);break;
                case 8:
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState());Advance(2.1);break;
                case 9:
                    Assert(SceneManager.GetActiveScene().name == "Castle2", "Intake return portal loads Castle2");
                    RoomTransition entrance = UnityEngine.Object.FindObjectsByType<RoomTransition>()
                        .Single(link => link.sceneToLoad == "Castle7");
                    entrance.ChangeSceneNow();
                    Advance(0.5);
                    break;
                case 10:
                    Assert(SceneManager.GetActiveScene().name == "Castle2", "Syrupworks route refuses player without Dash");
                    PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);
                    Player().CanDash = true;
                    intakeDoor=UnityEngine.Object.FindObjectsByType<RoomTransition>().Single(link=>link.sceneToLoad=="Castle7");
                    Assert(intakeDoor.RequiresInteraction&&PlayerData.HasInventoryItem(intakeDoor.RequiredInventoryItem),"Actual fixture owns the real Dash doorway requirement");
                    // The doorway is on a high wall-jump route. Sample real trigger
                    // contact before a fixed wall-clock wait can drop Robin below it.
                    Time.timeScale=.35f;var target=intakeDoor.GetComponent<Collider2D>().bounds.center;
                    MovePlayer(target.x,target.y);InputSystem.QueueStateEvent(keyboard,new KeyboardState());InputSystem.Update();
                    interactDeadline=EditorApplication.timeSinceStartup+4;
                    Advance(0.008);
                    break;
                case 11:
                    if(!intakeDoor.GetComponent<Collider2D>().IsTouching(Player().GetComponent<Collider2D>()))
                    {if(EditorApplication.timeSinceStartup>interactDeadline)throw new InvalidOperationException("No actual intake trigger overlap at "+Player().transform.position);nextStep=EditorApplication.timeSinceStartup+.008;break;}
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.E));Advance(.008);break;
                case 12:
                    if(!intakeDoor.IsTransitioning){if(EditorApplication.timeSinceStartup>interactDeadline)throw new InvalidOperationException("Actual E failed while touching the Dash doorway at "+Player().transform.position);nextStep=EditorApplication.timeSinceStartup+.008;break;}
                    Assert(intakeDoor.IsTransitioning,"Real keyboard Interact begins unlocked intake transition");
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState());InputSystem.Update();Time.timeScale=1;Advance(2.3);break;
                case 13:
                    Assert(SceneManager.GetActiveScene().name == "Castle7", "Earned Dash and Interact reopen the intake");
                    Assert(Mathf.Abs(Player().transform.position.x - (-79.24f)) < 2f, "Correct intake arrival");
                    Assert(PlayerData.Coins == 8 && GameObject.Find("Sunken intake cache") == null,
                        "Sunken cache does not respawn when revisiting");
                    Debug.Log("Syrupworks smoke test PASSED: safe entry, real swimming and exit, persistent underwater cache, patrol, Dash-gated bidirectional travel. No production saves used.");
                    StopTest();
                    EditorApplication.isPlaying = false;
                    break;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("Syrupworks smoke test FAILED: " + ex.Message + " (step " + step + ")");
            StopTest();
            EditorApplication.isPlaying = false;
        }
    }

    private static JonCharacterController Player()
    {
        JonCharacterController player = UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
        if (player == null)
            throw new InvalidOperationException("Could not resolve player");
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
        return SceneManager.GetActiveScene().GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
            .Single(t => t.name == name).gameObject;
    }

    private static void Advance(double seconds)
    {
        step++;
        nextStep = EditorApplication.timeSinceStartup + seconds;
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
        Debug.Log("Syrupworks smoke: PASS - " + message);
    }

    private static void OnPlayModeChange(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingPlayMode)
            StopTest();
    }

    private static void StopTest()
    {
        EditorApplication.update -= Tick;
        EditorApplication.playModeStateChanged -= OnPlayModeChange;
        if (keyboard != null && keyboard.added)
            InputSystem.RemoveDevice(keyboard);
        keyboard = null;
        running = false;Time.timeScale=1;
    }
}
#endif