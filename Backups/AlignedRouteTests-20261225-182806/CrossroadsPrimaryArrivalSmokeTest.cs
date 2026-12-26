#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
/// <summary>Actual automatic door trigger in both directions from a local
/// controlled approach fixture. No direct scene loads, grants or enemy changes.</summary>
public static class CrossroadsPrimaryArrivalSmokeTest
{
    static Keyboard kb; static double next, deadline; static int phase; static bool running;
    static RoomTransition source;
    [MenuItem("Tools/Adventure QA/Smoke Test Crossroads Primary Door Arrival")]
    static void Begin()
    {
        if (running || !EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "CastleStart" ||
            PlayerSaveSystem.HasActiveSlot || string.IsNullOrEmpty(SessionState.GetString("BreakfastWar.QA.SaveRoot", "")))
        { Debug.LogWarning("Use the isolated primary arrival case."); return; }
        running = true; phase = 0; next = EditorApplication.timeSinceStartup + 1.5; deadline = next + 45;
        EditorApplication.update += Tick; EditorApplication.playModeStateChanged += OnPlay;
    }
    static JonCharacterController Hero() => UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static RoomTransition Door(string dst) => UnityEngine.Object.FindObjectsByType<RoomTransition>().Single(x => x.sceneToLoad == dst);
    static void Keys(params Key[] keys) => InputSystem.QueueStateEvent(kb, new KeyboardState(keys));
    static void Check(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); Debug.Log("Crossroads primary door QA: " + message); }
    static void Tick()
    {
        double t = EditorApplication.timeSinceStartup; if (t < next) return;
        try
        {
            if (t > deadline || PlayerSaveSystem.HasActiveSlot) throw new InvalidOperationException("Isolated door trial timed out.");
            var hero = Hero(); string scene = SceneManager.GetActiveScene().name;
            switch (phase)
            {
                case 0:
                    kb = InputSystem.AddDevice<Keyboard>("Crossroads actual automatic doorway");
                    source = Door("Castle2");
                    Check(source.targetEntryId == "CastleStartToCastle2" && !source.RequiresInteraction, "Actual original east automatic door targets primary Crossroads arrival.");
                    var area = source.GetComponent<Collider2D>().bounds;
                    var body = hero.GetComponent<Rigidbody2D>();
                    var solid = hero.GetComponentsInChildren<Collider2D>().First(c => c.enabled && !c.isTrigger);
                    float x = area.min.x - solid.bounds.extents.x - .55f;
                    var support = Physics2D.Raycast(new Vector2(x, area.center.y + .1f), Vector2.down, 5.5f, LayerMask.GetMask("Ground"));
                    Check(support.collider != null && !support.collider.isTrigger && support.distance>.1f && Mathf.Abs(support.point.y-4f)<.2f, "Actual solid walk-up floor next to original door: " + support.point);
                    float footOffset = hero.transform.position.y - solid.bounds.min.y;
                    hero.transform.position = new Vector3(x, support.point.y + footOffset + .08f, 0);
                    body.position = hero.transform.position; body.linearVelocity = Vector2.zero; Physics2D.SyncTransforms();
                    phase++; next = t + .8; break;
                case 1:
                    Check(scene == "CastleStart" && hero.isGrounded && !source.IsTransitioning, "Local walk-up fixture grounded outside original doorway: "+scene+" "+hero.transform.position+" grounded="+hero.isGrounded);
                    Keys(Key.D); phase++; next = t + .05; break;
                case 2:
                    if (scene == "Castle2" || (source != null && source.IsTransitioning)) { Keys(); phase++; }
                    next = t + .05; break;
                case 3:
                    if (scene != "Castle2") { next = t + .1; break; }
                    phase++; next = t + 1.6; break;
                case 4:
                    Check(scene == "Castle2" && hero.isGrounded && PlayerData.HP == PlayerData.MaxHP &&
                        Mathf.Abs(hero.transform.position.x + 85.2f) < .4f && !Door("CastleStart").IsTransitioning,
                        "Real Crossroads arrival remains grounded at corrected west entry; no automatic backtrack.");
                    var doc = UnityEngine.Object.FindAnyObjectByType<UIDocument>();
                    var label = doc.rootVisualElement.Q<Label>("DoorDestination");
                    Check(label != null && label.text == "Outer Approach", "Live prompt points to actual Outer Approach, not the locked Quiet Acre gate.");
                    Check(hero.transform.position.x < Door("GarrisonQuietAcre").transform.position.x - 2f && !PlayerData.HasInventoryItem("QuietAcreReturnPermit"),
                        "Quiet Acre return remains separately locked and untouched.");
                    source = Door("CastleStart"); Keys(Key.A); phase++; next = t + .05; break;
                case 5:
                    if (scene == "CastleStart" || (source != null && source.IsTransitioning)) { Keys(); phase++; }
                    next = t + .05; break;
                case 6:
                    if (scene != "CastleStart") { next = t + .1; break; }
                    phase++; next = t + 1.5; break;
                case 7:
                    Check(scene == "CastleStart" && hero.isGrounded && !Door("Castle2").IsTransitioning,
                        "Actual reciprocal walk-through returned safely without automatic bounce.");
                    Debug.Log("CROSSROADS PRIMARY ARRIVAL SMOKE TEST PASSED: actual outward and return portal triggers, safe grounded entry and correct live destination prompt.");
                    Stop(); EditorApplication.ExitPlaymode(); break;
            }
        }
        catch(Exception e) { Debug.LogError("CROSSROADS PRIMARY ARRIVAL SMOKE TEST FAILED phase " + phase + ": " + e); Stop(); EditorApplication.ExitPlaymode(); }
    }
    static void OnPlay(PlayModeStateChange s) { if (s == PlayModeStateChange.ExitingPlayMode) Stop(); }
    static void Stop()
    {
        EditorApplication.update -= Tick; EditorApplication.playModeStateChanged -= OnPlay;
        if (kb != null && kb.added) InputSystem.RemoveDevice(kb);
        kb = null; source = null; running = false;
    }
}
#endif
