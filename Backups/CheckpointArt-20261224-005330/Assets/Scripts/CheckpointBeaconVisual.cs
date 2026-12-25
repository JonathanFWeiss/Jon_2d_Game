using UnityEngine;

/// <summary>Field beacon presentation; never changes checkpoint trigger dimensions or saving behavior.</summary>
public sealed class CheckpointBeaconVisual : MonoBehaviour
{
    private static Sprite beaconSprite;
    private SpriteRenderer beacon;
    private float activatedUntil;
    public bool Ready => beacon != null && beacon.enabled;

    public static CheckpointBeaconVisual Attach(Checkpoint checkpoint)
    {
        if (WorldRegionCatalog.RegionFor(checkpoint.gameObject.scene.name)==null) return null;
        var placeholder = checkpoint.GetComponent<SpriteRenderer>();
        var trigger = checkpoint.GetComponent<Collider2D>();
        if (placeholder == null || !placeholder.enabled || trigger == null ||
            !trigger.enabled) return null;
        if (beaconSprite == null) beaconSprite = Resources.Load<Sprite>("FieldCheckpointBeacon");
        if (beaconSprite == null) return null;
        var visual = checkpoint.gameObject.AddComponent<CheckpointBeaconVisual>();
        visual.Initialize(placeholder, trigger.bounds);
        return visual;
    }

    private void Initialize(SpriteRenderer placeholder, Bounds bounds)
    {
        if (bounds.size.x < .1f || bounds.size.y < .1f) return;
        const float height = 2.7f;
        float width = Mathf.Clamp(height * beaconSprite.bounds.size.x / beaconSprite.bounds.size.y, 1.8f, 3.2f);
        var child = new GameObject("Field signal beacon art");
        child.transform.SetParent(transform, false);
        float floorY = bounds.min.y;
        RaycastHit2D floor = Physics2D.Raycast(bounds.center, Vector2.down,
            bounds.extents.y + .85f, LayerMask.GetMask("Ground"));
        if (floor.collider != null && Mathf.Abs(floor.point.y - floorY) <= .85f)
            floorY = floor.point.y;
        child.transform.position = new Vector3(bounds.center.x, floorY + height * .5f, transform.position.z);
        Vector3 inherited = transform.lossyScale;
        child.transform.localScale = new Vector3(
            width / (beaconSprite.bounds.size.x * Mathf.Max(.001f, Mathf.Abs(inherited.x))),
            height / (beaconSprite.bounds.size.y * Mathf.Max(.001f, Mathf.Abs(inherited.y))), 1f);
        beacon = child.AddComponent<SpriteRenderer>();
        beacon.sprite = beaconSprite;
        beacon.sortingLayerName = "Ground Structure";
        beacon.sortingOrder = 2;
        placeholder.enabled = false;
        foreach (var renderer in GetComponentsInChildren<SpriteRenderer>(true))
            if (renderer.gameObject.name.StartsWith("Pentagram_")) renderer.enabled = false;
    }

    public void Pulse()
    {
        if (!Ready) return;
        activatedUntil = Time.unscaledTime + 1.5f;
    }

    private void LateUpdate()
    {
        if (!Ready) return;
        float pulse = Mathf.Clamp01((activatedUntil - Time.unscaledTime) / 1.5f);
        beacon.color = Color.Lerp(Color.white, new Color(.85f,1f,.75f), pulse);
    }
}
