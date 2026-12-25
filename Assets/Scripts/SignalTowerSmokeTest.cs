#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class SignalTowerSmokeTest
{
    private static Keyboard keyboard;
    private static int step;
    private static double nextStep;
    private static bool running;
    private static int startingCoins;

    [MenuItem("Tools/Scene Map/Smoke Test Signal Tower Dash")]
    private static void StartTest()
    {
        if (!EditorApplication.isPlaying || PlayerSaveSystem.HasActiveSlot ||
            SceneManager.GetActiveScene().name != "Castle4" || running)
        {
            Debug.LogWarning("Start Castle4 directly in Play Mode with no active save slot.");
            return;
        }
        running = true;
        step = 0;
        nextStep = EditorApplication.timeSinceStartup + 1.2;
        EditorApplication.update += Tick;
        EditorApplication.playModeStateChanged += OnPlayModeChange;
        Debug.Log("Signal Tower smoke test started. Virtual keyboard drives real game input.");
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
                    Assert(UnityEngine.Object.FindObjectsByType<BeamHazard>().Length == 2, "Two beam curtains exist");
                    keyboard = InputSystem.AddDevice<Keyboard>("StickmanSignalTestKeyboard");
                    MovePlayer(-67.5f, 2.75f);
                    Advance(0.25);
                    break;
                case 1:
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
                    Advance(0.42);
                    break;
                case 2:
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                    Assert(PlayerData.HP < PlayerData.MaxHP, "Walking into a curtain causes damage");
                    Advance(0.8);
                    break;
                case 3:
                    PlayerData.RestoreFullHP();
                    PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);
                    Player().CanDash = true;
                    MovePlayer(-67.7f, 2.75f);
                    Advance(1.2);
                    break;
                case 4:
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
                    Advance(0.08);
                    break;
                case 5:
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D, Key.LeftShift));
                    Advance(0.42);
                    break;
                case 6:
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                    Assert(Player().transform.position.x > -66f, "Actual dash input crosses first curtain");
                    Assert(PlayerData.HP == PlayerData.MaxHP, "Dash through first curtain is damage-free");
                    MovePlayer(-50.7f, 4.75f);
                    Advance(0.7);
                    break;
                case 7:
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
                    Advance(0.08);
                    break;
                case 8:
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D, Key.LeftShift));
                    Advance(0.42);
                    break;
                case 9:
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                    Assert(Player().transform.position.x > -49f, "Actual dash input crosses raised curtain");
                    Assert(PlayerData.HP == PlayerData.MaxHP, "Dash through raised curtain is damage-free");
                    startingCoins = PlayerData.Coins;
                    MovePlayer(-28f, 2.75f);
                    Advance(0.7);
                    break;
                case 10:
                    Assert(PlayerData.HasCollectedCoinPickup("castle4-signal-cache-01") &&
                        PlayerData.Coins == startingCoins + 10, "Signal cache grants ten coins once");
                    SceneManager.LoadScene("Castle4");
                    Advance(1.2);
                    break;
                case 11:
                    Assert(PlayerData.Coins == startingCoins + 10 &&
                        PlayerData.HasCollectedCoinPickup("castle4-signal-cache-01"), "Cache claim survives reload");
                    Assert(GameObject.Find("Signal Tower dispatch cache") == null, "Claimed cache cannot be farmed");
                    Debug.Log("Signal Tower smoke test PASSED: walking damages the player; real Dash input crosses both beams unharmed; one-time cache survives reload. No production saves used.");
                    StopTest();
                    EditorApplication.isPlaying = false;
                    break;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("Signal Tower smoke test FAILED: " + ex.Message + " (step " + step + ")");
            StopTest();
            EditorApplication.isPlaying = false;
        }
    }

    private static JonCharacterController Player()
    {
        JonCharacterController player = UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
        if (player == null)
            throw new InvalidOperationException("Could not resolve the live player");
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
        if (!condition)
            throw new InvalidOperationException(message);
        Debug.Log("Signal Tower smoke: PASS - " + message);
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
        running = false;
    }
}
#endif