#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class CargoLiftSmokeTest
{
    private static int step;
    private static double next;
    private static double boardingDeadline;
    private static bool running;
    private static Keyboard keyboard;
    private static MovingPlatform2D carriage;
    private static float boardingY;

    [MenuItem("Tools/Room Design/Smoke Test Cargo Lift")]
    private static void Begin()
    {
        if (!EditorApplication.isPlaying || PlayerSaveSystem.HasActiveSlot || running ||
            SceneManager.GetActiveScene().name != "Castle9" || !Application.CanStreamedLevelBeLoaded("Castle10"))
        {
            Debug.LogWarning("Start Castle9 directly in Play Mode after connecting Castle10.");
            return;
        }
        running = true;
        step = 0;
        next = EditorApplication.timeSinceStartup + 1.0;
        EditorApplication.update += Tick;
        EditorApplication.playModeStateChanged += OnPlayMode;
    }
    private static void Tick()
    {
        if (EditorApplication.timeSinceStartup < next) return;
        try
        {
            if (PlayerSaveSystem.HasActiveSlot) throw new InvalidOperationException("Test is not isolated");
            switch (step++)
            {
                case 0:
                    keyboard = InputSystem.AddDevice<Keyboard>("StickmanCargoLiftKeyboard");
                    Place(16.6f,18.74f);
                    Wait(.4);
                    break;
                case 1:
                    KeyInput(Key.E);
                    Wait(.3);
                    break;
                case 2:
                    KeyInput();
                    Wait(1.5);
                    break;
                case 3:
                    Check(SceneManager.GetActiveScene().name == "Castle9", "Lift cannot be entered before permit");
                    Check(PlayerData.TryGrantUniqueInventoryItem(FreightPermitTerminal.PermitItemName), "Test fixture grants the previously tested permit");
                    KeyInput(Key.E);
                    Wait(.3);
                    break;
                case 4:
                    KeyInput();
                    Wait(2.3);
                    break;
                case 5:
                    Check(SceneManager.GetActiveScene().name == "Castle10", "Authorized route enters cargo lift");
                    Check(Mathf.Abs(Player().transform.position.x + 79.2f) < 2f, "Safe lift arrival");
                    carriage = UnityEngine.Object.FindAnyObjectByType<MovingPlatform2D>();
                    Check(carriage != null, "Moving carriage exists");
                    boardingDeadline = EditorApplication.timeSinceStartup + 12;
                    Wait(.1);
                    break;
                case 6:
                    if (carriage.CurrentPosition.y > 2.1f)
                    {
                        if (EditorApplication.timeSinceStartup > boardingDeadline) throw new InvalidOperationException("Carriage did not return to ground");
                        step = 6; Wait(.1); break;
                    }
                    // Scripted boarding setup; ride is actual rigidbody passenger motion.
                    Place(carriage.CurrentPosition.x + 1f, carriage.CurrentPosition.y + 2.2f);
                    boardingY = Player().transform.position.y;
                    Wait(2.2);
                    break;
                case 7:
                    Debug.Log($"Cargo ride: player={Player().transform.position}, carriage={carriage.CurrentPosition}, boardingY={boardingY}");
                    Check(Player().transform.position.y > boardingY + 3f && PlayerData.HP == PlayerData.MaxHP, "Real moving carriage lifts the grounded passenger safely");
                    boardingDeadline = EditorApplication.timeSinceStartup + 5;
                    Wait(.1);
                    break;
                case 8:
                    if (carriage.CurrentPosition.y < 14.5f)
                    {
                        if (EditorApplication.timeSinceStartup > boardingDeadline) throw new InvalidOperationException("Carriage did not reach upper landing");
                        step = 8; Wait(.1); break;
                    }
                    Check(Player().transform.position.y > 13, "Passenger reaches upper portion of shaft");
                    // At top, jump toward the landing with normal keyboard input.
                    KeyInput(Key.D, Key.Space);
                    Wait(.65);
                    break;
                case 9:
                    KeyInput();
                    Wait(.5);
                    break;
                case 10:
                    Debug.Log($"Upper landing outcome: player={Player().transform.position}, HP={PlayerData.HP}");
                    Check(Player().transform.position.x > -66f && Player().transform.position.y > 16f, "Normal right jump disembarks on the upper landing");
                    Place(-57.5f,18.4f);
                    Wait(.7);
                    break;
                case 11:
                    Check(PlayerData.HasCollectedCoinPickup("castle10-lift-cache-01"), "Upper station one-time pay cache collected");
                    Debug.Log("Cargo Lift upper station preview ready.");
                    Wait(12);
                    break;
                case 12:
                    Place(-83.84f,3f);
                    Wait(.35);
                    break;
                case 13:
                    KeyInput(Key.E);
                    Wait(.3);
                    break;
                case 14:
                    KeyInput();
                    Wait(2.3);
                    break;
                case 15:
                    Check(SceneManager.GetActiveScene().name == "Castle9" && Mathf.Abs(Player().transform.position.x - 18.8f) < 2f, "Return lands safely at Freight Depot");
                    Debug.Log("CARGO LIFT SMOKE TEST PASSED.");
                    Stop();
                    EditorApplication.ExitPlaymode();
                    break;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("CARGO LIFT SMOKE TEST FAILED: " + ex);
            Stop();
            EditorApplication.ExitPlaymode();
        }
    }
    private static JonCharacterController Player() => UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x,float y)
    {
        var player = Player();
        player.transform.position = new Vector3(x,y,0);
        var rb = player.GetComponent<Rigidbody2D>();
        rb.position = player.transform.position;
        rb.linearVelocity = Vector2.zero;
        Physics2D.SyncTransforms();
    }
    private static void KeyInput(params Key[] keys) => InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
    private static void Wait(double seconds) => next = EditorApplication.timeSinceStartup + seconds;
    private static void Check(bool valid,string desc)
    {
        if (!valid) throw new InvalidOperationException(desc);
        Debug.Log("Cargo lift test: " + desc);
    }
    private static void OnPlayMode(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingPlayMode) Stop();
    }
    private static void Stop()
    {
        EditorApplication.update -= Tick;
        EditorApplication.playModeStateChanged -= OnPlayMode;
        if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
        keyboard = null;
        carriage = null;
        running = false;
    }
}
#endif