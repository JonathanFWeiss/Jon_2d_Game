#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class SkyArchiveSmokeTest
{
    private static int step;
    private static double nextStep;
    private static bool running;
    private static Keyboard keyboard;
    private static PogoableObject jelly;
    private static float initialPogoY;
    private static double pogoDeadline;
    private static bool pogoSent;

    [MenuItem("Tools/Opening Chapter/Smoke Test Sky Archive")]
    private static void StartTest()
    {
        if (!EditorApplication.isPlaying || PlayerSaveSystem.HasActiveSlot ||
            SceneManager.GetActiveScene().name != "Castle5" || running ||
            !Application.CanStreamedLevelBeLoaded("Castle8"))
        {
            Debug.LogWarning("Start Castle5 directly with no active slot after connecting Castle8.");
            return;
        }
        running = true;
        step = 0;
        nextStep = EditorApplication.timeSinceStartup + 1.2;
        EditorApplication.update += Tick;
        EditorApplication.playModeStateChanged += OnPlayModeChange;
        Debug.Log("Sky Archive smoke test started; validates pogo input and archive reward wiring, not the full shaft traversal.");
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
                    jelly = UnityEngine.Object.FindObjectsByType<PogoableObject>().OrderBy(go => go.transform.position.y).FirstOrDefault();
                    Assert(jelly != null, "Existing first jelly is available");
                    keyboard = InputSystem.AddDevice<Keyboard>("StickmanArchiveTestKeyboard");
                    // Give the Input System time to bind the virtual keyboard before input.
                    MovePlayer(jelly.transform.position.x, jelly.transform.position.y + 4.8f);
                    Advance(0.35);
                    break;
                case 1:
                    MovePlayer(jelly.transform.position.x, jelly.transform.position.y + 2.9f);
                    initialPogoY = Player().transform.position.y;
                    Debug.Log($"Pogo setup: player={Player().transform.position}, grounded={Player().isGrounded}, jelly={jelly.transform.position}, move={InputSystem.actions.FindAction("Move").ReadValue<Vector2>()}");
                    // Sample the real impulse while it is rising rather than
                    // relying on a fixed wall-clock delay that can skip the apex.
                    Time.timeScale=.35f;
                    pogoDeadline=EditorApplication.timeSinceStartup+4;
                    pogoSent=false;InputSystem.QueueStateEvent(keyboard,new KeyboardState());InputSystem.Update();
                    Advance(0.008);
                    break;
                case 2:
                    if(!pogoSent)
                    {
                        if(Player().isGrounded){if(EditorApplication.timeSinceStartup>pogoDeadline)throw new InvalidOperationException("Initial real physics never left ground");nextStep=EditorApplication.timeSinceStartup+.008;break;}
                        InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Q));InputSystem.Update();pogoSent=true;nextStep=EditorApplication.timeSinceStartup+.008;break;
                    }
                    if(jelly.hp>0||Player().transform.position.y<=initialPogoY+.4f||Player().GetComponent<Rigidbody2D>().linearVelocity.y<=0)
                    {if(EditorApplication.timeSinceStartup>pogoDeadline)throw new InvalidOperationException("No actual rising jelly bounce: player="+Player().transform.position+", hp="+jelly.hp+", vy="+Player().GetComponent<Rigidbody2D>().linearVelocity.y);nextStep=EditorApplication.timeSinceStartup+.008;break;}
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState());InputSystem.Update();Time.timeScale=1;
                    Debug.Log($"Pogo outcome: starting Y={initialPogoY}, player={Player().transform.position}, vy={Player().GetComponent<Rigidbody2D>().linearVelocity.y}, jelly hp={jelly.hp}, Q pressed={keyboard.qKey.isPressed}, move={InputSystem.actions.FindAction("Move").ReadValue<Vector2>()}");
                    Assert(Player().transform.position.y > initialPogoY + 0.4f &&
                        Player().GetComponent<Rigidbody2D>().linearVelocity.y > 0 && jelly.hp==0,
                        "Real keyboard Pogo action bounces off the jelly");
                    Advance(1.2);
                    break;
                case 3:
                    Assert(jelly != null && jelly.GetComponent<Collider2D>().enabled, "Jelly resets for another bounce");
                    MovePlayer(-25.3f, 54f);
                    Advance(0.3);
                    break;
                case 4:
                    Assert(SceneManager.GetActiveScene().name == "Castle5", "Optional summit doorway waits for Interact");
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
                    Advance(0.3);
                    break;
                case 5:
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                    Advance(2.3);
                    break;
                case 6:
                    Assert(SceneManager.GetActiveScene().name == "Castle8", "Summit route loads Sky Archive");
                    Assert(PlayerData.HasVisitedScene("Castle5") && PlayerData.HasVisitedScene("Castle8"), "Both visited rooms recorded across the transition");
                    Assert(Mathf.Abs(Player().transform.position.x - (-79.2f)) < 2f, "Correct safe archive arrival");
                    Assert(UnityEngine.Object.FindAnyObjectByType<MaxHealthPickup>() != null, "New archive heart exists");
                    MovePlayer(-61f, 2.75f);
                    Advance(0.7);
                    break;
                case 7:
                    Assert(PlayerData.MaxHP == PlayerData.DefaultHP + 1 &&
                        PlayerData.HasCollectedHealthPickup("castle8-sky-archive-heart-01"), "Archive grants one permanent heart");
                    MovePlayer(-83.84f, 2.75f);
                    Advance(.3);
                    break;
                case 8:
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.E));Advance(.25);break;
                case 9:
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState());Advance(2.1);break;
                case 10:
                    Assert(SceneManager.GetActiveScene().name == "Castle5", "Archive returns to Jellyworks");
                    Assert(Mathf.Abs(Player().transform.position.x - (-30f)) < 2f &&
                        Player().transform.position.y > 50f, "Return is beside the summit doorway");
                    MovePlayer(-25.3f, 54f);
                    Advance(0.3);
                    break;
                case 11:
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
                    Advance(0.3);
                    break;
                case 12:
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                    Advance(2.3);
                    break;
                case 13:
                    Assert(SceneManager.GetActiveScene().name == "Castle8", "Summit can be revisited");
                    Assert(PlayerData.MaxHP == PlayerData.DefaultHP + 1 &&
                        UnityEngine.Object.FindAnyObjectByType<MaxHealthPickup>() == null,
                        "Collected archive heart does not respawn");
                    Debug.Log("Sky Archive smoke test PASSED: actual keyboard pogo, jelly reset, summit travel, persistent heart, and safe return. No production saves used.");
                    StopTest();
                    EditorApplication.isPlaying = false;
                    break;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("Sky Archive smoke test FAILED: " + ex.Message + " (step " + step + ")");
            StopTest();
            EditorApplication.isPlaying = false;
        }
    }

    private static JonCharacterController Player()
    {
        JonCharacterController player = UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
        if (player == null) throw new InvalidOperationException("Could not resolve live player");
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
    private static void Advance(double seconds)
    {
        step++;
        nextStep = EditorApplication.timeSinceStartup + seconds;
    }
    private static void Assert(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        Debug.Log("Sky Archive smoke: PASS - " + message);
    }
    private static void OnPlayModeChange(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingPlayMode) StopTest();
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