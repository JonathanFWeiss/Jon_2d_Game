using UnityEngine;

// Lightweight nearby conversation for safe-room NPCs. A dialogue object remains hidden
// until the hero approaches, then disappears again when they leave.
public sealed class NearbyDialogue : MonoBehaviour
{
    [SerializeField] private GameObject messageObject;
    [SerializeField, Min(0.1f)] private float activationRadius = 5f;
    private Transform player;
    private float nextSearchTime;

    private void OnEnable()
    {
        SetVisible(false);
    }

    private void Update()
    {
        if (player == null && Time.unscaledTime >= nextSearchTime)
        {
            nextSearchTime = Time.unscaledTime + 0.5f;
            JonCharacterController controller = FindAnyObjectByType<JonCharacterController>();
            if (controller != null)
                player = controller.transform;
            else
            {
                Hero hero = FindAnyObjectByType<Hero>();
                if (hero != null)
                    player = hero.transform;
            }
        }

        bool inRange = player != null &&
            (player.position - transform.position).sqrMagnitude <= activationRadius * activationRadius;
        SetVisible(inRange && PlayerData.HP > 0);
    }

    private void OnDisable()
    {
        SetVisible(false);
    }

    private void SetVisible(bool visible)
    {
        if (messageObject != null && messageObject != gameObject &&
            !transform.IsChildOf(messageObject.transform) && messageObject.activeSelf != visible)
            messageObject.SetActive(visible);
    }
}