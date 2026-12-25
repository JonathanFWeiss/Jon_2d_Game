using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>The lens exposes a real erased inscription. Interacting with the
/// exposed inscription records the census and releases the previously hidden
/// two-way portal seam; neither flag is granted by simply entering the room.</summary>
public sealed class MarginLensReveal : MonoBehaviour
{
    public const string SeamItem="ArchiveMarginSeam";
    public const string CensusClue="archive-erased-census";
    public TextMeshPro markLabel;
    public SpriteRenderer marker;
    public float interactionRadius=3.1f;
    private bool? lens,lastRevealed;
    private JonCharacterController player;
    public bool HasLens=>PlayerData.HasInventoryItem(MarginLensPickup.ItemName);
    public bool IsRevealed=>PlayerData.HasInventoryItem(SeamItem);
    public static bool IsHiddenRoute(string item)=>(item==SeamItem&&!PlayerData.HasInventoryItem(SeamItem))||((item=="WhiteCartRoadOpen"||item=="WhiteCartRoadReturn")&&!PlayerData.HasInventoryItem("WhiteCartRoadOpen"));
    // The Bindery has a later unconditional return edge into the Annex. Conceal
    // the secret destination itself until its original margin seam is earned,
    // rather than leaking it via a locked shortcut in the regional graph.
    public static bool IsHiddenScene(string scene)=>(scene=="ArchiveErasedAnnex"&&!PlayerData.HasInventoryItem(SeamItem))||(scene=="GarrisonWhiteCartRoad"&&!PlayerData.HasInventoryItem("WhiteCartRoadOpen"));
    private void Start()=>Refresh();
    private void Update()
    {
        if(lens!=HasLens||lastRevealed!=IsRevealed)Refresh();
        if(!HasLens||IsRevealed||Time.timeScale<=0||PlayerData.HP<=0)return;
        if(player==null)player=FindAnyObjectByType<JonCharacterController>();
        if(player==null||((Vector2)(player.transform.position-transform.position)).sqrMagnitude>interactionRadius*interactionRadius)return;
        var interact=InputSystem.actions?.FindAction("Interact",false);
        if(interact==null||!interact.enabled||!interact.WasPressedThisFrame()||PersistentConversation.ClaimsInteract(player.transform.position))return;
        StoryJournal.Record(CensusClue);
        if(PlayerData.TryGrantUniqueInventoryItem(SeamItem)){Refresh();Debug.Log("Margin Lens read erased census and exposed the archive portal seam.");}
    }
    private void Refresh()
    {
        lens=HasLens;lastRevealed=IsRevealed;
        if(marker!=null)marker.color=IsRevealed?new Color(.42f,.90f,.80f):HasLens?new Color(.77f,.87f,1f):new Color(.27f,.23f,.31f,.65f);
        if(markLabel!=null)markLabel.text=IsRevealed?"<color=#A7FAE3><b>ERASED CENSUS</b></color>\n<size=76%>Lot 811 recorded. The concealed passage is open.</size>":HasLens?"<color=#C3DFFF><b>FAINT PORTAL SEAM</b></color>\n<size=76%>E / north: examine the erased ink.</size>":"<color=#8F8AA9>ERASED CENSUS</color>\n<size=76%>The writing is illegible.</size>";
    }
}
