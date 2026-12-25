#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;

public static class PauseMenuSmokeTest
{
    private static Keyboard keyboard;
    private static Gamepad gamepad;
    private static int step;
    private static double next;
    private static bool running;

    [MenuItem("Tools/Opening Chapter/Smoke Test Pause Menu")]
    private static void Begin()
    {
        if (!EditorApplication.isPlaying || PlayerSaveSystem.HasActiveSlot || running ||
            UnityEngine.Object.FindAnyObjectByType<GameMaster>() == null)
        {
            Debug.LogWarning("Start gameplay directly with no active save slot.");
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
            if (PlayerSaveSystem.HasActiveSlot) throw new InvalidOperationException("Test not isolated");
            var doc = UnityEngine.Object.FindAnyObjectByType<UIDocument>();
            var menu = doc?.rootVisualElement.Q<VisualElement>("PauseMenu");
            var map = doc?.rootVisualElement.Q<VisualElement>("SceneMapOverlay");
            switch(step++)
            {
                case 0:
                    keyboard = InputSystem.AddDevice<Keyboard>("StickmanPauseKeyboard");
                    Wait(.5);
                    break;
                case 1:
                    KeyInput(Key.P);
                    Wait(.3);
                    break;
                case 2:
                    Check(menu != null && Mathf.Approximately(Time.timeScale, 0), "P opens pause and stops gameplay");
                    Check(menu.Q<Button>("PauseMenuSaveAndQuitButton") != null && menu.Q<Button>("PauseMenuResumeButton") != null, "Resume and Save & Quit controls available");
                    KeyInput();
                    Wait(.2);
                    break;
                case 3:
                    KeyInput(Key.Escape);
                    Wait(.3);
                    break;
                case 4:
                    Check(menu == null && Time.timeScale > 0, "Escape resumes gameplay");
                    KeyInput();
                    Wait(.2);
                    break;
                case 5:
                    KeyInput(Key.M);
                    Wait(.3);
                    break;
                case 6:
                    Check(map != null && Time.timeScale == 0, "M map opens");
                    KeyInput();
                    Wait(.2);
                    break;
                case 7:
                    KeyInput(Key.Escape);
                    Wait(.3);
                    break;
                case 8:
                    Check(map == null && menu == null && Time.timeScale > 0, "Escape closes map without opening pause");
                    KeyInput();
                    gamepad = InputSystem.AddDevice<Gamepad>("StickmanPauseGamepad");
                    Wait(.5);
                    break;
                case 9:
                    PadStart(true);
                    Wait(.3);
                    break;
                case 10:
                    Check(menu != null && Time.timeScale == 0, "Controller Start opens pause");
                    PadStart(false);
                    Wait(.2);
                    break;
                case 11:
                    PadStart(true);
                    Wait(.3);
                    break;
                case 12:
                    Check(menu == null && Time.timeScale > 0, "Controller Start resumes");
                    PadStart(false);
                    Wait(.2);
                    break;
                case 13:
                    KeyInput(Key.P);
                    Wait(.3);
                    break;
                case 14:
                    Check(menu != null, "Pause menu opens again");
                    var quit = menu.Q<Button>("PauseMenuSaveAndQuitButton");
                    Check(quit != null, "Save & Quit button found");
                    KeyInput();
                    using (var evt = NavigationSubmitEvent.GetPooled())
                    {
                        evt.target = quit;
                        quit.SendEvent(evt);
                    }
                    Wait(2);
                    break;
                case 15:
                    Check(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "MainMenu" && Time.timeScale > 0, "Save & Quit returns to main menu without leaving time paused");
                    Debug.Log("PAUSE MENU SMOKE TEST PASSED.");
                    Stop();
                    EditorApplication.ExitPlaymode();
                    break;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("PAUSE MENU SMOKE TEST FAILED: " + ex);
            Stop();
            EditorApplication.ExitPlaymode();
        }
    }
    private static void KeyInput(params Key[] keys)
    {
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
        InputSystem.Update();
    }
    private static void PadStart(bool pressed)
    {
        InputSystem.QueueStateEvent(gamepad, pressed ? new GamepadState().WithButton(GamepadButton.Start) : new GamepadState());
        InputSystem.Update();
    }
    private static void Wait(double seconds) => next = EditorApplication.timeSinceStartup + seconds;
    private static void Check(bool condition, string msg)
    {
        if (!condition) throw new InvalidOperationException(msg);
        Debug.Log("Pause test: " + msg);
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
        if (gamepad != null && gamepad.added) InputSystem.RemoveDevice(gamepad);
        keyboard = null;
        gamepad = null;
        running = false;
    }
}
#endif