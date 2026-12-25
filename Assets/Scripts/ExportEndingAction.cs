using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

/// <summary>Each epilogue has a small actual player-controlled action, with a stable one-time flag.</summary>
public sealed class ExportEndingAction : MonoBehaviour
{
    public const string MainStoryComplete="BreakfastWarMainStoryComplete";
    public string requiredItem,recordFlag,actionTitle,readyText,doneText,lockedText="Complete the preceding exchange first.";
    public string[] prerequisiteFlags;
    public bool countOnTouch,finale;
    public TextMeshPro sign;
    public SpriteRenderer indicator;
    public float radius=1.65f;
    private JonCharacterController hero;
    private UIDocument document;
    private VisualElement card;
    public bool Done=>!string.IsNullOrWhiteSpace(recordFlag)&&PlayerData.HasTriggeredDiscoverableVisibility(recordFlag);
    public bool Ready
    {
        get
        {
            if(!PlayerData.HasInventoryItem(requiredItem))return false;
            if(prerequisiteFlags!=null)foreach(string flag in prerequisiteFlags)if(!PlayerData.HasTriggeredDiscoverableVisibility(flag))return false;
            return true;
        }
    }
    private void OnDisable(){card?.RemoveFromHierarchy();card=null;}
    private void Update()
    {
        if(sign!=null)sign.text="<color=#E8D99E><b>"+actionTitle+"</b></color>\n<size=76%>"+(Done?doneText:Ready?readyText:lockedText)+"</size>";
        if(indicator!=null)indicator.color=Done?new Color(.46f,.93f,.72f):Ready?new Color(1f,.87f,.61f):new Color(.63f,.65f,.67f);
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();
        bool near=hero!=null&&Vector2.Distance(hero.transform.position,transform.position)<=radius&&Time.timeScale>0&&PlayerData.HP>0;
        if(!near){if(card!=null)card.style.display=DisplayStyle.None;return;}
        if(!Ready||PersistentConversation.ClaimsInteract(hero.transform.position))return;
        var interact=InputSystem.actions?.FindAction("Interact",false);
        bool pressed=interact!=null&&interact.enabled&&interact.WasPressedThisFrame();
        if(!Done&&(countOnTouch||pressed))
        {
            if(PlayerData.MarkDiscoverableVisibilityTriggered(recordFlag))
            {
                if(finale)PlayerData.TryGrantUniqueInventoryItem(MainStoryComplete);
                if(PlayerSaveSystem.HasActiveSlot)PlayerSaveSystem.TrySaveActiveSlot();Debug.Log("ENDING ACTION: "+recordFlag);
            }
        }
        if(finale&&Done&&pressed)ShowCredits();
    }
    private void ShowCredits()
    {
        if(document==null)document=FindAnyObjectByType<UIDocument>();if(document==null||document.rootVisualElement==null)return;
        if(card!=null&&card.style.display.value==DisplayStyle.Flex){card.style.display=DisplayStyle.None;return;}
        if(card==null||card.parent==null)
        {
            card=new VisualElement{name="BreakfastWarEndingCard",pickingMode=PickingMode.Ignore};card.style.position=Position.Absolute;card.style.left=Length.Percent(15);card.style.right=Length.Percent(15);card.style.top=Length.Percent(20);card.style.bottom=Length.Percent(20);card.style.justifyContent=Justify.Center;card.style.alignItems=Align.Center;card.style.backgroundColor=new Color(.022f,.026f,.03f,.97f);
            card.Add(StoryJournalOverlay.Text("CONFECTION CRUSADE",28,new Color(.98f,.84f,.55f),true));card.Add(StoryJournalOverlay.Text(actionTitle,23,new Color(.91f,.94f,.86f),true));card.Add(StoryJournalOverlay.Text("Forty soldiers returned. Your decision is recorded.",18,new Color(.86f,.89f,.86f)));card.Add(StoryJournalOverlay.Text("Main story complete • E / north to close, or walk away. Exploration stays open.",14,new Color(.66f,.83f,.75f)));document.rootVisualElement.Add(card);
        }
        card.style.display=DisplayStyle.Flex;
    }
}
