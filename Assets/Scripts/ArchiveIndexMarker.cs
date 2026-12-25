using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>A recovered index reinstates a real pair of folded shelves.
/// The translucent outlines are decorative only; actual colliders are active
/// only after the Lens has read that marker in the correct order.</summary>
public sealed class ArchiveIndexMarker:MonoBehaviour
{
    public const string FirstItem="ArchiveIndexWest";
    public const string SecondItem="ArchiveIndexMiddle";
    public const string ThirdItem="ArchiveIndexEast";
    public const string PassageItem="ArchiveIndexInspectionPermit";
    public string item=FirstItem,previousItem,indexName="WEST INDEX";
    public TextMeshPro inscription;
    public SpriteRenderer indicator;
    public GameObject[] revealedShelves;
    public SpriteRenderer[] ghostOutlines;
    public float interactionRadius=3.1f;
    private JonCharacterController hero;private bool initialized,lastRead,lastReady,lastLens;
    public bool HasLens=>PlayerData.HasInventoryItem(MarginLensPickup.ItemName);
    public bool Ready=>HasLens&&(string.IsNullOrWhiteSpace(previousItem)||PlayerData.HasInventoryItem(previousItem));
    public bool Read=>PlayerData.HasInventoryItem(item);
    private void Start()=>Refresh();
    private void Update()
    {
        if(!initialized||lastRead!=Read||lastReady!=Ready||lastLens!=HasLens)Refresh();
        if(Read||!Ready||PlayerData.HP<=0||Time.timeScale<=0)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();
        if(hero==null||((Vector2)(hero.transform.position-transform.position)).sqrMagnitude>interactionRadius*interactionRadius)return;
        var interact=InputSystem.actions?.FindAction("Interact",false);
        if(interact==null||!interact.enabled||!interact.WasPressedThisFrame()||PersistentConversation.ClaimsInteract(hero.transform.position))return;
        if(PlayerData.TryGrantUniqueInventoryItem(item)){Refresh();Debug.Log("Archive Lens corrected "+indexName+"; physical shelves extended.");}
    }
    private void Refresh()
    {
        initialized=true;lastRead=Read;lastReady=Ready;lastLens=HasLens;
        if(revealedShelves!=null)foreach(var shelf in revealedShelves)if(shelf!=null)shelf.SetActive(lastRead);
        if(ghostOutlines!=null)foreach(var ghost in ghostOutlines)if(ghost!=null)
        {ghost.enabled=!lastRead;ghost.color=lastLens?new Color(.61f,.75f,1f,.48f):new Color(.42f,.42f,.59f,.20f);}
        if(indicator!=null)indicator.color=lastRead?new Color(.52f,1f,.77f):lastReady?new Color(.77f,.84f,1f):new Color(.48f,.40f,.60f);
        if(inscription!=null)inscription.text=$"<color=#{(lastRead?"A7FAE3":"DCCEFF")}><b>{indexName}</b></color>\n<size=76%>"+(lastRead?"Corrected. Shelves extended.":!lastLens?"Margin Lens required to read erased ink.":!lastReady?"Correct the preceding index first.":"E / north: read the ink and extend the shelves.")+"</size>";
    }
}
