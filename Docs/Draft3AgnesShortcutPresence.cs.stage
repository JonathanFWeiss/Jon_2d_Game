using UnityEngine;
/// <summary>Reverse link remains authored for map validation, hidden until the actual shortcut is earned.</summary>
public sealed class Draft3AgnesShortcutPresence:MonoBehaviour
{
    void Start()
    {
        if(!Draft3StoryRoute.Enabled||!PlayerData.HasInventoryItem(Draft3AgnesLaterVisit.ShortcutPermit)||
            !PlayerData.HasTriggeredDiscoverableVisibility(Draft3AgnesLaterVisit.SpanDown))gameObject.SetActive(false);
    }
}
