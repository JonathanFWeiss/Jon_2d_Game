#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public static class FreightLoopSmokeTest
{
    private static Keyboard keyboard;
    private static int step;
    private static double next;
    private static bool running;

    [MenuItem("Tools/Scene Map/Smoke Test Freight Loop")]
    private static void Begin()
    {
        if (!EditorApplication.isPlaying || PlayerSaveSystem.HasActiveSlot || running ||
            SceneManager.GetActiveScene().name != "Castle7" || !Application.CanStreamedLevelBeLoaded("Castle9"))
        {
            Debug.LogWarning("Start Castle7 directly in Play Mode, no active save slot.");
            return;
        }
        running = true;
        step = 0;
        next = EditorApplication.timeSinceStartup + 1.1;
        EditorApplication.update += Tick;
        EditorApplication.playModeStateChanged += OnPlayMode;
    }

    private static void Tick()
    {
        if (EditorApplication.timeSinceStartup < next) return;
        try
        {
            Check(!PlayerSaveSystem.HasActiveSlot, "Test remains isolated");
            switch (step++)
            {
                case 0:
                    keyboard = InputSystem.AddDevice<Keyboard>("StickmanFreightTestKeyboard");
                    Check(!PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName), "Fresh slot lacks permit");
                    Place(-21.5f, 3f);
                    Wait(0.4);
                    break;
                case 1:
                    CheckPrompt("Freight Depot", "Locked: Freight permit required");
                    KeyE(true);
                    Wait(0.3);
                    break;
                case 2:
                    KeyE(false);
                    Wait(1.6);
                    break;
                case 3:
                    Check(SceneManager.GetActiveScene().name == "Castle7", "Locked intake shortcut cannot bypass depot");
                    SceneManager.LoadScene("Castle4");
                    Wait(1.8);
                    break;
                case 4:
                    Place(2.4f,26.75f);
                    Wait(0.4);
                    break;
                case 5:
                    CheckPrompt("Freight Depot", "E / controller north: enter");
                    KeyE(true);
                    Wait(0.3);
                    break;
                case 6:
                    KeyE(false);
                    Wait(2);
                    break;
                case 7:
                    Check(SceneManager.GetActiveScene().name == "Castle9", "Signal Tower route enters Freight Depot");
                    Check(Mathf.Abs(Player().transform.position.x - (-79.2f)) < 2, "Safe depot arrival");
                    Check(PlayerData.HasVisitedScene("Castle9"), "New room is recorded");
                    Place(-43.5f, 2.8f);
                    Wait(0.5);
                    break;
                case 8:
                    Check(Player().transform.position.y > 1f && PlayerData.HP == PlayerData.MaxHP, "Depot floor supports player without hazard damage");
                    Check(!PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName), "Terminal requires interaction");
                    var terminal = UnityEngine.Object.FindAnyObjectByType<FreightPermitTerminal>();
                    Check(terminal != null, "Freight control exists in live scene");
                    Debug.Log($"Freight terminal setup: player={Player().transform.position}, terminal={terminal.transform.position}, HP={PlayerData.HP}, interactEnabled={InputSystem.actions.FindAction("Interact").enabled}");
                    KeyE(true);
                    Wait(0.3);
                    break;
                case 9:
                    KeyE(false);
                    Debug.Log($"Terminal outcome: player={Player().transform.position}, key={keyboard.eKey.isPressed}, HP={PlayerData.HP}");
                    Check(PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName), "Interact authorizes freight shortcut");
                    Check(Mathf.Abs(Player().transform.position.x - (-43.5f)) < 2f, "Player remains safely at freight controls");
                    Debug.Log("Freight terminal preview ready.");
                    Wait(15);
                    break;
                case 10:
                    Place(-34.5f, 3f);
                    Wait(0.4);
                    break;
                case 11:
                    CheckPrompt("Syrupworks Intake", "E / controller north: enter");
                    KeyE(true);
                    Wait(0.3);
                    break;
                case 12:
                    KeyE(false);
                    Wait(2);
                    break;
                case 13:
                    Check(SceneManager.GetActiveScene().name == "Castle7", "Authorized freight lift returns to Syrupworks");
                    Check(Mathf.Abs(Player().transform.position.x - (-25.9f)) < 2, "Correct intake return entry");
                    Place(-21.5f, 3f);
                    Wait(0.4);
                    break;
                case 14:
                    KeyE(true);
                    Wait(0.3);
                    break;
                case 15:
                    KeyE(false);
                    Wait(2);
                    break;
                case 16:
                    Check(SceneManager.GetActiveScene().name == "Castle9", "Unlocked shortcut works in both directions");
                    Check(PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName), "Permit persists across room loads");
                    Check(Mathf.Abs(Player().transform.position.x - (-39.2f)) < 2, "Correct depot return entry");
                    Debug.Log("FREIGHT LOOP SMOKE TEST PASSED: locked route, terminal interaction, both return entries, permanent key.");
                    Stop();
                    EditorApplication.ExitPlaymode();
                    break;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("FREIGHT LOOP SMOKE TEST FAILED: " + ex);
            Stop();
            EditorApplication.ExitPlaymode();
        }
    }

    private static void CheckPrompt(string destination, string instruction)
    {
        UIDocument document = UnityEngine.Object.FindAnyObjectByType<UIDocument>();
        var panel = document?.rootVisualElement.Q<VisualElement>("RoomDoorwayPrompt");
        Check(panel != null && panel.resolvedStyle.display == DisplayStyle.Flex &&
            panel.Q<Label>("DoorDestination").text == destination &&
            panel.Q<Label>("DoorInstruction").text == instruction,
            "Doorway prompt: " + destination + " / " + instruction);
    }

    private static JonCharacterController Player() => UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x, float y)
    {
        var player = Player();
        player.transform.position = new Vector3(x, y, 0);
        var rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.position = player.transform.position;
            rb.linearVelocity = Vector2.zero;
        }
        Physics2D.SyncTransforms();
    }

    private static void KeyE(bool down)
    {
        InputSystem.QueueStateEvent(keyboard, down ? new KeyboardState(Key.E) : new KeyboardState());
        // Allow the next normal game frame to process Interact for WasPressedThisFrame.
    }
    private static void Wait(double delay) => next = EditorApplication.timeSinceStartup + delay;
    private static void Check(bool valid, string msg)
    {
        if (!valid) throw new InvalidOperationException(msg);
        if (msg != "Test remains isolated") Debug.Log("Freight test: " + msg);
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
        running = false;
    }
}
#endif