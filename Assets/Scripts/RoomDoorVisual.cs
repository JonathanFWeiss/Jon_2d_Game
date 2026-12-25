using UnityEngine;

/// <summary>Castle doorway presentation only; existing colliders and transition rules remain unchanged.</summary>
public sealed class RoomDoorVisual : MonoBehaviour
{
    private static Sprite doorSprite;
    private static Sprite solidSprite;
    private RoomTransition route;
    private SpriteRenderer doorway;
    private SpriteRenderer[] shutters;
    private SpriteRenderer statusLamp;
    private bool? lastLocked,lastHidden;
    public bool Locked => !string.IsNullOrEmpty(route.RequiredInventoryItem) &&
        !PlayerData.HasInventoryItem(route.RequiredInventoryItem);
    public bool Ready => doorway != null;
    public bool RenderedLocked => Ready && shutters[0].enabled;
    public bool RenderedHidden=>Ready&&!doorway.enabled;

    public static void Attach(RoomTransition transition)
    {
        if (WorldRegionCatalog.RegionFor(transition.gameObject.scene.name)==null ||
            string.IsNullOrWhiteSpace(transition.sceneToLoad) ||
            WorldRegionCatalog.RegionFor(transition.sceneToLoad)==null) return;
        SpriteRenderer placeholder = transition.GetComponent<SpriteRenderer>();
        Collider2D trigger = transition.GetComponent<Collider2D>();
        if (placeholder == null || !placeholder.enabled || trigger == null || !trigger.enabled) return;
        if (doorSprite == null) doorSprite = Resources.Load<Sprite>("CastleDoorway");
        if (doorSprite == null) return; // fail safely: keep the original visual
        var visual = transition.gameObject.AddComponent<RoomDoorVisual>();
        visual.Initialize(transition, placeholder, trigger.bounds);
    }

    private void Initialize(RoomTransition transition, SpriteRenderer placeholder, Bounds bounds)
    {
        route = transition;
        if (bounds.size.x < 0.1f || bounds.size.y < 0.1f) return;
        float height = Mathf.Clamp(bounds.size.y, 2.4f, 5.1f);
        float width = Mathf.Clamp(bounds.size.x * 1.12f, 1.55f, 3.15f);
        Vector3 center = new Vector3(bounds.center.x, bounds.min.y + height * .5f, transform.position.z);
        doorway = CreateRenderer("Castle doorway art", doorSprite, center, width, height, 0);
        if (solidSprite == null)
            solidSprite = Sprite.Create(Texture2D.whiteTexture,
                new Rect(0, 0, Texture2D.whiteTexture.width, Texture2D.whiteTexture.height),
                new Vector2(.5f,.5f), Texture2D.whiteTexture.width);
        shutters = new SpriteRenderer[3];
        for (int i = 0; i < shutters.Length; ++i)
        {
            var bar = CreateRenderer("Locked doorway bar", solidSprite,
                center + new Vector3((i - 1) * width * .17f, -height * .055f, 0),
                width * .07f, height * .70f, 1);
            bar.color = new Color(.33f,.25f,.16f,.94f);
            shutters[i] = bar;
        }
        statusLamp = CreateRenderer("Doorway status lamp", solidSprite,
            center + new Vector3(0,height*.40f,0), width*.14f,height*.045f,2);
        placeholder.enabled = false;
        Refresh();
    }

    private SpriteRenderer CreateRenderer(string name, Sprite sprite, Vector3 center, float width, float height, int order)
    {
        GameObject child = new GameObject(name);
        child.transform.SetParent(transform, false);
        child.transform.position = center;
        Vector3 inherited = transform.lossyScale;
        child.transform.localScale = new Vector3(
            width / (sprite.bounds.size.x * Mathf.Max(.001f, Mathf.Abs(inherited.x))),
            height / (sprite.bounds.size.y * Mathf.Max(.001f, Mathf.Abs(inherited.y))), 1f);
        var renderer = child.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingLayerName = "Ground Structure";
        renderer.sortingOrder = order + 2;
        return renderer;
    }

    private void LateUpdate()
    {
        if (Ready) Refresh();
    }

    private void Refresh()
    {
        bool locked = Locked;
        bool hidden=MarginLensReveal.IsHiddenRoute(route.RequiredInventoryItem);
        if(lastLocked==locked&&lastHidden==hidden)return;
        lastHidden=hidden;doorway.enabled=!hidden;statusLamp.enabled=!hidden;
        lastLocked = locked;
        doorway.color = locked ? new Color(.78f,.68f,.56f) : Color.white;
        foreach (var shutter in shutters) shutter.enabled = locked&&!hidden;
        statusLamp.color = locked ? new Color(1f,.64f,.20f) : new Color(.42f,.91f,.74f);
    }
}
