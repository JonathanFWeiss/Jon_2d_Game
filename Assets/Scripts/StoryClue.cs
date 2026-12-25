using UnityEngine;
using UnityEngine.UIElements;

public sealed class StoryClue : MonoBehaviour
{
    [SerializeField] private string clueId;
    [SerializeField, Min(0.1f)] private float discoveryRadius = 6.5f;
    private JonCharacterController player;
    private float nextSearch;
    private void Update()
    {
        if (Time.timeScale <= 0 || PlayerData.HP <= 0 || StoryJournal.IsRecorded(clueId))
            return;
        if (player == null && Time.unscaledTime >= nextSearch)
        {
            nextSearch = Time.unscaledTime + .5f;
            player = FindAnyObjectByType<JonCharacterController>();
        }
        if (player == null || ((Vector2)(player.transform.position - transform.position)).sqrMagnitude > discoveryRadius * discoveryRadius)
            return;
        if (!StoryJournal.Record(clueId)) return;
        var entry = StoryJournal.Find(clueId);
        Debug.Log("Journal clue recorded: " + clueId);
        UIDocument doc = FindAnyObjectByType<UIDocument>();
        if (doc == null || doc.rootVisualElement == null) return;
        VisualElement root = doc.rootVisualElement;
        root.Q<VisualElement>("StoryClueToast")?.RemoveFromHierarchy();
        VisualElement toast = new VisualElement { name = "StoryClueToast", pickingMode = PickingMode.Ignore };
        toast.style.position = Position.Absolute;
        toast.style.top = 14;
        toast.style.right = 14;
        toast.style.paddingLeft = 14;
        toast.style.paddingRight = 14;
        toast.style.paddingTop = 8;
        toast.style.paddingBottom = 8;
        toast.style.maxWidth = Length.Percent(58);
        toast.style.backgroundColor = new Color(.04f,.05f,.04f,.92f);
        toast.Add(StoryJournalOverlay.Text("Clue recorded: " + entry.title, 15, new Color(.96f,.82f,.53f), true));
        toast.Add(StoryJournalOverlay.Text("J / right shoulder: journal", 12, new Color(.76f,.87f,.78f)));
        root.Add(toast);
        toast.schedule.Execute(() => toast.RemoveFromHierarchy()).StartingIn(2800);
    }
}