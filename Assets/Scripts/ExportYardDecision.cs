using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

/// <summary>The final three choices are previews, never committed by proximity or the first press.
/// Leave the object to cancel the preview. An ending is mutually exclusive and saved per slot.</summary>
public sealed class ExportYardDecision : MonoBehaviour
{
    public const string ReadyFlag="yard-decision-ready",JointWatchItem="ExportJointWatch",EndingA="ExportEndingBreakDrive",EndingB="ExportEndingTakeWatch",EndingC="ExportEndingOpenGranaries";
    public const string QuillPlanFlag="conversation:quill-correspondence:quill-seed-ledger:complete";
    public static readonly string[] Items={EndingA,EndingB,EndingC};
    static readonly string[] Names={"BREAK THE DRIVE","TAKE THE WATCH","OPEN THE GRANARIES"};
    static readonly string[] Dialogue={
        "ROBIN: Break it. Keep the pumps. Bring the families here and feed whoever we can reach.\nBRINDLE: We can bring them through the troop gates. Some of the villages are three days from a gate.",
        "ROBIN: Keep the line going. Publish the figures. Give the families the names. I'll take responsibility for every order.\nBRINDLE: I can give you the watch. You'll have to find yourself a captain.",
        "ROBIN: We empty the engines. Everybody works the pumps.\nKING OF DONUTS: My engineers say we can hold the river at the second stair. The people on the first stair are packing."};
    static readonly string[] Consequences={"Collection ends. The city stays dry. The distant schools lose their supply tonight.","The schools stay open. The next drop goes ahead. Brindle resigns.","Collection ends. Fourteen days of food. The lower streets flood and both armies must hold the pumps."};
    public Transform[] stations;
    public TextMeshPro[] signs;
    public SpriteRenderer[] indicators;
    public GameObject whistleProp;
    public GameObject emptyHook;
    private JonCharacterController hero;
    private UIDocument document;
    private VisualElement panel;
    private Label heading,body,footer;
    private bool snapshotFailed;
    public int PendingChoice{get;private set;}=-1;
    public static int CommittedChoice{get{for(int i=0;i<Items.Length;i++)if(PlayerData.HasInventoryItem(Items[i]))return i;return -1;}}
    public static bool YardReady=>ExportRescueBank.SecuredTotal==40&&PlayerData.HasTriggeredDiscoverableVisibility(ReadyFlag);
    public static bool QuillPlanReady=>PlayerData.HasTriggeredDiscoverableVisibility(QuillPlanFlag);
    public static bool JointWatch=>QuillPlanReady&&PlayerData.HasInventoryItem(JointWatchItem);
    public bool CanPreview(int choice)=>YardReady&&CommittedChoice<0&&(choice<2||JointWatch);
    private void OnDisable(){panel?.RemoveFromHierarchy();panel=null;PendingChoice=-1;}
    private void Update()
    {
        if(stations==null||stations.Length!=3)return;
        int committed=CommittedChoice;
        if(whistleProp!=null&&whistleProp.activeSelf!=JointWatch)whistleProp.SetActive(JointWatch);
        if(emptyHook!=null&&emptyHook.activeSelf==JointWatch)emptyHook.SetActive(!JointWatch);
        for(int i=0;i<3;i++)
        {
            string caption=committed==i?"CHOSEN":committed>=0?"DECISION MADE":!YardReady?"Speak to Mother":i==2&&!JointWatch?QuillPlanReady?"Bring plan to the King":"Visit Quill in the Archive":"E / north: inspect";
            string prop=i==0?"RED HANDLE":i==1?"POCKET WATCH":JointWatch?"WHISTLE":"EMPTY HOOK";
            if(signs!=null&&i<signs.Length&&signs[i]!=null)signs[i].text="<color=#F2D49C><b>"+prop+"</b></color>\n<size=78%>"+Names[i]+"\n"+caption+"</size>";
            if(indicators!=null&&i<indicators.Length&&indicators[i]!=null)indicators[i].color=committed==i?new Color(.72f,1f,.78f):CanPreview(i)?Color.white:new Color(.73f,.75f,.78f);
        }
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();
        if(hero==null||PlayerData.HP<=0||Time.timeScale<=0){Hide();return;}
        int nearby=-1;float distance=2.05f;
        for(int i=0;i<3;i++){if(stations[i]==null)continue;float d=Vector2.Distance(hero.transform.position,stations[i].position);if(d<distance){distance=d;nearby=i;}}
        if(nearby<0){PendingChoice=-1;Hide();return;}
        if(PendingChoice!=nearby)PendingChoice=-1;
        if(PersistentConversation.ClaimsInteract(hero.transform.position)){Hide();return;}
        var interact=InputSystem.actions?.FindAction("Interact",false);
        if(interact!=null&&interact.enabled&&interact.WasPressedThisFrame()&&CanPreview(nearby))
        {
            if(PendingChoice!=nearby){PendingChoice=nearby;snapshotFailed=false;Debug.Log("YARD PREVIEW ONLY: "+Items[nearby]);}
            else if(PlayerSaveSystem.HasActiveSlot&&!PlayerSaveSystem.TrySavePreEndingSnapshot()){snapshotFailed=true;}
            else if(PlayerData.TryGrantUniqueInventoryItem(Items[nearby]))
            {
                PendingChoice=-1;committed=nearby;PlayerData.MarkDiscoverableVisibilityTriggered("yard-decision-committed");if(PlayerSaveSystem.HasActiveSlot)PlayerSaveSystem.TrySaveActiveSlot();Debug.Log("YARD DECISION COMMITTED: "+Items[nearby]);
            }
        }
        EnsurePanel();if(panel==null)return;
        heading.text=Names[nearby];
        if(committed>=0){body.text=committed==nearby?Consequences[nearby]:"The choice has already been made.";footer.text=committed==nearby?"Decision recorded. Continue through the chosen passage.":"No further choice is possible.";}
        else if(!CanPreview(nearby)){body.text=!YardReady?"Bring all forty to safety, then speak to Mother.":QuillPlanReady?"Bring the plan to the King.":"Visit Quill in the Archive. The service stair returns to her reading court.";footer.text="Not yet available.";}
        else if(PendingChoice==nearby){body.text=Dialogue[nearby]+"\n\n"+Consequences[nearby];footer.text=snapshotFailed?"Could not preserve the pre-choice save. No choice committed. E to retry.":"E / north again: COMMIT  •  Walk away to leave the choice open";}
        else{body.text="Inspect this object to see the consequence first.";footer.text="E / north: preview (no commitment)";}
        panel.style.display=DisplayStyle.Flex;
    }
    private void Hide(){if(panel!=null)panel.style.display=DisplayStyle.None;}
    private void EnsurePanel()
    {
        if(document==null)document=FindAnyObjectByType<UIDocument>();if(document==null||document.rootVisualElement==null)return;
        if(panel!=null&&panel.parent==document.rootVisualElement)return;
        panel=new VisualElement{name="YardDecisionPanel",pickingMode=PickingMode.Ignore};panel.style.position=Position.Absolute;panel.style.left=Length.Percent(10);panel.style.right=Length.Percent(10);panel.style.bottom=18;panel.style.alignItems=Align.Center;
        var card=new VisualElement{pickingMode=PickingMode.Ignore};card.style.maxWidth=950;card.style.paddingLeft=22;card.style.paddingRight=22;card.style.paddingTop=15;card.style.paddingBottom=15;card.style.backgroundColor=new Color(.035f,.038f,.044f,.97f);
        heading=StoryJournalOverlay.Text("",22,new Color(.98f,.83f,.53f),true);heading.name="YardDecisionHeading";body=StoryJournalOverlay.Text("",19,new Color(.94f,.93f,.86f));body.name="YardDecisionBody";body.style.marginTop=8;body.style.marginBottom=12;footer=StoryJournalOverlay.Text("",15,new Color(.70f,.88f,.78f),true);footer.name="YardDecisionFooter";
        card.Add(heading);card.Add(body);card.Add(footer);panel.Add(card);document.rootVisualElement.Add(panel);
    }
}
