using UnityEngine;

// Prewarms proximity encounters before any target enters the live gameplay camera.
[RequireComponent(typeof(BoxCollider2D))]
public sealed class EncounterActivationZone : MonoBehaviour
{
    [SerializeField] private GameObject[] encounterTargets;
    // At the fastest sustained dash (20 units/s), eight world units give
    // roughly 0.4 s of offscreen lead beyond the actual camera edge.
    public const float CameraLeadDistance = 8f;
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

        Activate();
    }

    // Cinemachine may lead or lag the hero, and vertical camera framing varies
    // between rooms. Use the real render camera rather than fixed hero distance.
    // The original trigger is retained as a fallback (e.g. no camera).
    private void LateUpdate()
    {
        if (activated || encounterTargets == null || Time.timeScale <= 0f)
            return;
        var camera = Camera.main;
        if (camera == null || !camera.isActiveAndEnabled || !camera.orthographic)
            return;
        foreach (var target in encounterTargets)
        {
            if (target == null || target == gameObject || transform.IsChildOf(target.transform))
                continue;
            if (IsWithinCameraLead(camera, target.transform.position))
            {
                Activate();
                return;
            }
        }
    }

    public static bool IsWithinCameraLead(Camera camera, Vector3 worldPosition)
    {
        if (camera == null || !camera.orthographic) return false;
        var viewport = camera.WorldToViewportPoint(worldPosition);
        if (viewport.z <= 0f) return false;
        float height = 2f * Mathf.Max(.001f, camera.orthographicSize);
        float width = height * Mathf.Max(.001f, camera.aspect);
        float horizontalLead = CameraLeadDistance / width;
        float verticalLead = CameraLeadDistance / height;
        return viewport.x >= -horizontalLead && viewport.x <= 1f + horizontalLead &&
            viewport.y >= -verticalLead && viewport.y <= 1f + verticalLead;
    }

    private void Activate()
    {
        if (activated) return;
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