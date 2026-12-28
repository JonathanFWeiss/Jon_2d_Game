using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class RoomTransition : MonoBehaviour
{
    public Animator transitionAnim;
    public string sceneToLoad;

    [Tooltip("Entry point ID to use in the scene being loaded. Leave blank to use that scene's default player position.")]
    public string targetEntryId;

    [SerializeField] private float transitionTime = 1f; // Duration of the transition animation
    [Tooltip("Require the existing Interact action (E / gamepad north button) to use this doorway.")]
    [SerializeField] private bool requireInteraction;
    [Tooltip("Optional inventory item needed to use this route. Leave blank for an unrestricted doorway.")]
    [SerializeField] private string requiredInventoryItem;
    public string RequiredInventoryItem => string.IsNullOrWhiteSpace(requiredInventoryItem)
        ? string.Empty : requiredInventoryItem.Trim();
    public string EffectiveRequiredItem=>Draft3StoryRoute.EffectiveInventoryItem(gameObject.scene.name,sceneToLoad,RequiredInventoryItem);
    public string StoryBlockReason=>Draft3OpeningCinematic.InProgress&&gameObject.scene.name=="CastleStart"?"Wait for the welcoming party to clear":Draft3StoryRoute.StoryBlock(gameObject.scene.name,sceneToLoad);
    public bool RouteLocked=>!string.IsNullOrEmpty(StoryBlockReason)||Draft3StoryRoute.IsLocked(gameObject.scene.name,sceneToLoad,RequiredInventoryItem);
    public bool RequiresInteraction => requireInteraction;
    public bool IsTransitioning => isTransitioning;
    private bool isTransitioning;
    private static RoomTransition activeTransition;
    public static bool IsRoomTransitionInProgress => activeTransition != null && activeTransition.isTransitioning;
    private readonly HashSet<Collider2D> playersInDoorway = new HashSet<Collider2D>();
    private InputAction interactAction;

    private void Awake()
    {
        RoomDoorVisual.Attach(this);
        if (requireInteraction)
            interactAction = InputSystem.actions?.FindAction("Interact", throwIfNotFound: false);
    }

    private void Update()
    {
        if (!requireInteraction || isTransitioning || Time.timeScale <= 0 || PlayerData.HP <= 0)
            return;
        playersInDoorway.RemoveWhere(collider => collider == null || !collider.enabled ||
            !collider.gameObject.activeInHierarchy);
        if (playersInDoorway.Count == 0)
            return;
        foreach (Collider2D inside in playersInDoorway)
        {
            var hero=inside.GetComponentInParent<JonCharacterController>();
            if(hero!=null && PersistentConversation.ClaimsInteract(hero.transform.position))return;
        }
        if (interactAction == null)
            interactAction = InputSystem.actions?.FindAction("Interact", throwIfNotFound: false);
        if (interactAction != null && interactAction.enabled && interactAction.WasPressedThisFrame())
            TryBeginTransition();
    }

    public void ChangeSceneNow()
    {
        // Protect direct calls as well as trigger-driven transitions.
        if (!CanLoadTargetScene())
        {
            isTransitioning = false;
            if(activeTransition==this)activeTransition=null;
            return;
        }

        RoomTransitionData.SetTarget(sceneToLoad, targetEntryId);
        SceneManager.LoadScene(sceneToLoad);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsPlayerCollider(other))
            return;
        if (requireInteraction)
        {
            playersInDoorway.Add(other);
            return;
        }
        TryBeginTransition();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (requireInteraction && IsPlayerCollider(other))
            playersInDoorway.Add(other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (requireInteraction)
            playersInDoorway.Remove(other);
    }

    private void OnDisable()
    {
        playersInDoorway.Clear();
        if(activeTransition==this)activeTransition=null;
    }

    private bool IsPlayerCollider(Collider2D other)
    {
        if (other == null)
            return false;
        // Preserve the original tag-based behavior of the automatic portals.
        return other.CompareTag("Player") || (requireInteraction &&
            other.GetComponentInParent<JonCharacterController>() != null);
    }

    private void TryBeginTransition()
    {
        if (isTransitioning || IsRoomTransitionInProgress || !CanLoadTargetScene())
            return;
        Debug.Log("Entering new room");
        StartCoroutine(TransitionCoroutine());
    }

    private bool CanLoadTargetScene()
    {
        if (string.IsNullOrWhiteSpace(sceneToLoad))
        {
            Debug.LogWarning($"{nameof(RoomTransition)} on {name} has no scene to load.", this);
            return false;
        }

        if (RouteLocked)
        {
            Debug.Log($"Doorway '{name}' requires {(!string.IsNullOrEmpty(StoryBlockReason)?StoryBlockReason:EffectiveRequiredItem)}.", this);
            return false;
        }

        // Do not start a fade for unfinished rooms absent from the player build.
        if (!Application.CanStreamedLevelBeLoaded(sceneToLoad))
        {
            Debug.LogWarning($"{nameof(RoomTransition)} on {name} targets unavailable scene '{sceneToLoad}'.", this);
            return false;
        }

        return true;
    }

    IEnumerator TransitionCoroutine()
    {
        isTransitioning = true;
        activeTransition=this;

        if (transitionAnim != null)
        {
            transitionAnim.SetTrigger("Start");
        }

        yield return new WaitForSeconds(transitionTime); // Wait for the animation to finish
        ChangeSceneNow();
    }
}
