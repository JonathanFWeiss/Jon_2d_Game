using UnityEngine;

// Starts an encounter only when the player arrives, rather than as soon as the room loads.
[RequireComponent(typeof(BoxCollider2D))]
public sealed class EncounterActivationZone : MonoBehaviour
{
    [SerializeField] private GameObject[] encounterTargets;
    private bool activated;

    private void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
        if (encounterTargets == null || encounterTargets.Length == 0)
        {
            Debug.LogWarning("Encounter activation zone has no targets.", this);
            return;
        }

        foreach (GameObject target in encounterTargets)
        {
            if (target != null && target != gameObject && !transform.IsChildOf(target.transform))
                target.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other) => TryActivate(other);
    private void OnTriggerStay2D(Collider2D other) => TryActivate(other);

    private void TryActivate(Collider2D other)
    {
        if (activated || other == null || encounterTargets == null)
            return;
        if (other.GetComponentInParent<JonCharacterController>() == null &&
            other.GetComponentInParent<Hero>() == null)
            return;

        activated = true;
        foreach (GameObject target in encounterTargets)
        {
            if (target != null && target != gameObject && !transform.IsChildOf(target.transform))
                target.SetActive(true);
        }
        GetComponent<BoxCollider2D>().enabled = false;
    }

    private void OnDrawGizmosSelected()
    {
        BoxCollider2D area = GetComponent<BoxCollider2D>();
        if (area == null)
            return;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0.9f, 0.7f, 0.2f, 0.9f);
        Gizmos.DrawWireCube(area.offset, area.size);
    }
}