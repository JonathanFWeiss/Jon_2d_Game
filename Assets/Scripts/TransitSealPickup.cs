using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(Collider2D))]
public sealed class TransitSealPickup : MonoBehaviour
{
    public const string ItemName = "TransitSeal";
    private bool collected;
    private void Awake()
    {
        if (PlayerData.HasInventoryItem(ItemName))
        {
            collected = true;
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D other) => TryCollect(other);
    private void OnCollisionEnter2D(Collision2D collision) => TryCollect(collision.collider);

    private void TryCollect(Collider2D other)
    {
        if (collected || other == null || other.GetComponentInParent<JonCharacterController>() == null) return;
        collected = true;
        if (PlayerData.TryGrantUniqueInventoryItem(ItemName))
        {
            Debug.Log("Transit seal obtained. Neutral transit station opened.");
            UIDocument doc = FindAnyObjectByType<UIDocument>();
            if (doc != null && doc.rootVisualElement != null)
            {
                Label toast = StoryJournalOverlay.Text("Transit Seal obtained", 18, new Color(.96f,.82f,.53f), true);
                toast.name = "TransitSealToast";
                toast.style.position = Position.Absolute;
                toast.style.top = 80;
                toast.style.left = Length.Percent(24);
                toast.style.right = Length.Percent(24);
                toast.style.unityTextAlign = TextAnchor.MiddleCenter;
                toast.style.paddingTop = 10;
                toast.style.paddingBottom = 10;
                toast.style.backgroundColor = new Color(.03f,.04f,.03f,.92f);
                doc.rootVisualElement.Add(toast);
                toast.schedule.Execute(() => toast.RemoveFromHierarchy()).StartingIn(2500);
            }
        }
        Destroy(gameObject);
    }
}