#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Tests reward wiring and route gating, not the difficulty of the boss fight.
public static class FirstStackProgressionSmokeTest
{
    private static int step;
    private static double nextStep;
    private static bool running;
    private static Keyboard keyboard;

    [MenuItem("Tools/Opening Chapter/Smoke Test First Stack Progression")]
    private static void StartTest()
    {
        if (!EditorApplication.isPlaying || PlayerSaveSystem.HasActiveSlot ||
            SceneManager.GetActiveScene().name != "Castle3" || running)
        {
            Debug.LogWarning("Start Castle3 directly in Play Mode with no active save slot.");
            return;
        }
        running = true;
        keyboard=InputSystem.AddDevice<Keyboard>("First Stack explicit door QA");
        step = 0;
        nextStep = EditorApplication.timeSinceStartup + 1.2;
        EditorApplication.update += Tick;
        EditorApplication.playModeStateChanged += OnPlayModeChange;
        Debug.Log("First Stack progression smoke test started.");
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
                    Assert(DashReward() != null && !DashReward().gameObject.activeInHierarchy, "Dash chest hidden before victory");
                    Assert(!PlayerData.HasInventoryItem(PlayerData.DashPickupItemName), "Fresh player lacks Dash");
                    RoomTransition route = UnityEngine.Object.FindObjectsByType<RoomTransition>()
                        .Single(link => link.sceneToLoad == "Castle4");
                    route.ChangeSceneNow();
                    Advance(0.7);
                    break;
                case 1:
                    Assert(SceneManager.GetActiveScene().name == "Castle3", "Forward route refuses a player without Dash");
                    MovePlayer(-40f, 3f);
                    Advance(1.2);
                    break;
                case 2:
                    BossBase boss = UnityEngine.Object.FindAnyObjectByType<BossBase>();
                    Assert(boss != null, "First Stack spawns when its arena is entered");
                    Assert(!DashReward().gameObject.activeInHierarchy, "Reward remains hidden during combat");
                    // Drive the existing death flow with a synthetic hit; no production slot is active.
                    boss.TakeDamage(boss.hp + 1);
                    Advance(1);
                    break;
                case 3:
                    Assert(PlayerData.HasCompletedGauntlet(new[] { "castle3-first-stack" }), "Boss victory logged under stable key");
                    Assert(DashReward() != null && DashReward().gameObject.activeInHierarchy, "Dash chest revealed on victory");
                    MovePlayer(-27.8f, 2.75f);
                    Advance(0.75);
                    break;
                case 4:
                    Assert(PlayerData.HasInventoryItem(PlayerData.DashPickupItemName) && Player().CanDash, "Player can collect and use Dash");
                    Assert(PlayerData.GetInventoryItemCount(PlayerData.DashPickupItemName) == 1, "Dash is granted once");
                    MovePlayer(-19.56f, 2.75f);
                    Advance(.3);
                    break;
                case 5:
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.E));Advance(.25);break;
                case 6:
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState());Advance(2.1);break;
                case 7:
                    Assert(SceneManager.GetActiveScene().name == "Castle4", "Dash unlocks the onward room");
                    Assert(Player().CanDash, "Dash survives the room transition");
                    MovePlayer(-83.8f, 2.75f);
                    Advance(.3);
                    break;
                case 8:
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.E));Advance(.25);break;
                case 9:
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState());Advance(2.1);break;
                case 10:
                    Assert(SceneManager.GetActiveScene().name == "Castle3", "Onward room has a working return route");
                    Assert(UnityEngine.Object.FindAnyObjectByType<BossBase>() == null, "Completed First Stack does not respawn");
                    Assert(DashReward() == null, "Already-owned Dash reward is not recreated");
                    Assert(PlayerData.GetInventoryItemCount(PlayerData.DashPickupItemName) == 1, "Returning preserves one Dash grant");
                    Debug.Log("First Stack progression smoke test PASSED: locked route, live boss spawn/death, reward reveal, collection, forward and return traversal. No production saves used.");
                    StopTest();
                    EditorApplication.isPlaying = false;
                    break;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("First Stack progression smoke test FAILED: " + ex.Message);
            StopTest();
            EditorApplication.isPlaying = false;
        }
    }

    private static DashPickup DashReward()
    {
        return SceneManager.GetActiveScene().GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<DashPickup>(true)).SingleOrDefault();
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
        Debug.Log("First Stack smoke: PASS - " + message);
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
        if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);keyboard=null;
        running = false;
    }
}
#endif