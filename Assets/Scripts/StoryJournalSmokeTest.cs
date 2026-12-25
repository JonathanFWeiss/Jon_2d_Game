#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public static class StoryJournalSmokeTest
{
    private static int step;
    private static double next;
    private static bool running;
    private static Keyboard keyboard;
    private static Gamepad gamepad;

    [MenuItem("Tools/Opening Chapter/Smoke Test Field Journal")]
    private static void Begin()
    {
        if (!EditorApplication.isPlaying || PlayerSaveSystem.HasActiveSlot || running || SceneManager.GetActiveScene().name != "Castle9")
        {
            Debug.LogWarning("Start Castle9 directly in Play Mode without an active save slot.");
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
            if (PlayerSaveSystem.HasActiveSlot) throw new InvalidOperationException("Test no longer isolated");
            var doc = UnityEngine.Object.FindAnyObjectByType<UIDocument>();
            var journal = doc?.rootVisualElement.Q<VisualElement>(StoryJournalOverlay.RootName);
            var map = doc?.rootVisualElement.Q<VisualElement>("SceneMapOverlay");
            switch (step++)
            {
                case 0:
                    Check(!StoryJournal.IsRecorded("depot-manifest"), "Clue not discovered at distant entrance");
                    keyboard = InputSystem.AddDevice<Keyboard>("StickmanJournalKeyboard");
                    gamepad = InputSystem.AddDevice<Gamepad>("StickmanJournalGamepad");
                    var player = UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
                    player.transform.position = new Vector3(-43.5f,2.8f,0);
                    var rb = player.GetComponent<Rigidbody2D>();
                    rb.position = player.transform.position;
                    rb.linearVelocity = Vector2.zero;
                    Physics2D.SyncTransforms();
                    Wait(.6);
                    break;
                case 1:
                    Check(StoryJournal.IsRecorded("depot-manifest"), "Approach records actual manifest clue");
                    Check(!StoryJournal.IsRecorded("archive-docket") && !StoryJournal.Record("depot-manifest"), "Unseen clues stay hidden and re-collection is rejected");
                    KeyInput(Key.J);
                    Wait(.35);
                    break;
                case 2:
                    Check(journal != null && Time.timeScale == 0, "J opens journal and freezes gameplay");
                    Check(journal.Q<Label>("JournalCurrentLead")?.text == "CURRENT LEAD  •  "+AdventureLead.Current,
                        "Journal displays the non-spoiling current lead derived from saved progress");
                    Check(journal.Q<VisualElement>("clue-depot-manifest") != null &&
                        journal.Q<VisualElement>("clue-archive-docket") == null &&
                        journal.Q<Label>("JournalProgress").text == "Evidence recovered: 1 / " + StoryJournal.Entries.Count,
                        "Journal shows exactly the recovered clue");
                    KeyInput();
                    Debug.Log("Field journal preview ready.");
                    Wait(15);
                    break;
                case 3:
                    KeyInput(Key.M);
                    Wait(.35);
                    break;
                case 4:
                    Check(journal == null && map != null && Time.timeScale == 0, "M switches journal to map");
                    KeyInput();
                    Wait(.2);
                    break;
                case 5:
                    PadShoulder(true);
                    Wait(.35);
                    break;
                case 6:
                    Check(journal != null && map == null && Time.timeScale == 0, "Controller right shoulder switches map to journal");
                    PadShoulder(false);
                    Wait(.2);
                    break;
                case 7:
                    PadShoulder(true);
                    Wait(.35);
                    break;
                case 8:
                    Check(journal == null && map == null && Time.timeScale > 0, "Controller shoulder closes journal and restores gameplay");
                    Debug.Log("FIELD JOURNAL SMOKE TEST PASSED.");
                    Stop();
                    EditorApplication.ExitPlaymode();
                    break;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("FIELD JOURNAL SMOKE TEST FAILED: " + ex);
            Stop();
            EditorApplication.ExitPlaymode();
        }
    }
    private static void KeyInput(params Key[] keys)
    {
        InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
        InputSystem.Update();
    }
    private static void PadShoulder(bool down)
    {
        InputSystem.QueueStateEvent(gamepad,down ? new GamepadState().WithButton(GamepadButton.RightShoulder) : new GamepadState());
        InputSystem.Update();
    }
    private static void Wait(double seconds) => next = EditorApplication.timeSinceStartup + seconds;
    private static void Check(bool valid,string desc)
    {
        if (!valid) throw new InvalidOperationException(desc);
        Debug.Log("Journal test: " + desc);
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
