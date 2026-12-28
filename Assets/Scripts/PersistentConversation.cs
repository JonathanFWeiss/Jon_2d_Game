using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

/// <summary>Replay-safe conversational NPC. Interact advances lines, walking
/// away pauses without consuming the unread line, and a later scene visit
/// allows the next eligible beat. Map/pause overlays suspend the prompt.</summary>
public sealed class PersistentConversation : MonoBehaviour
{
    [SerializeField] private string conversationId="pip-correspondence";
    [SerializeField, Min(.1f)] private float interactionRadius=3.6f;
    [SerializeField] private string requiredVisibilityFlag;
    [SerializeField] private bool autoStartWhenNear;
    private static readonly List<PersistentConversation> Active=new List<PersistentConversation>();
    private static int consumedInteractFrame=-1;
    private ConversationTrack track;
    private ConversationBeat activeBeat;
    private JonCharacterController player;
    private UIDocument document;
    private VisualElement panel, card;
    private Label speakerLabel,lineLabel,footerLabel;
    private int lineIndex,choiceIndex;
    private InputAction choiceAction;
    private bool completedThisVisit;
    private string completionMessage;
    private float nextSearch;
    public string ActiveBeatId=>activeBeat?.id;
    public string ActiveLineId=>activeBeat!=null&&lineIndex>=0&&lineIndex<activeBeat.lines.Length?activeBeat.lines[lineIndex].id:null;
    public int ActiveChoiceIndex=>choiceIndex;
    public bool CompletedThisVisit=>completedThisVisit;

    private void OnEnable()
    {
        if(Draft3StoryRoute.Enabled&&conversationId=="miller-equipment"){gameObject.SetActive(false);return;}
        if(!Active.Contains(this))Active.Add(this);
        track=ConversationCatalog.Get(conversationId);
        if(Draft3StoryRoute.Enabled&&conversationId=="king-contract"&&gameObject.scene.name=="Castle6"&&GetComponent<Draft3KingWageStaging>()==null)gameObject.AddComponent<Draft3KingWageStaging>();
        if(conversationId=="pip-quiet-acre"&&gameObject.scene.name=="GarrisonQuietAcre"&&GetComponent<Draft3QuietAcreStaging>()==null)gameObject.AddComponent<Draft3QuietAcreStaging>();
        if(conversationId=="pip-correspondence"&&GetComponent<Draft3PipLetterStage>()==null)gameObject.AddComponent<Draft3PipLetterStage>();
        if(conversationId=="agnes-near-bank"&&gameObject.scene.name=="CastleStart"&&GetComponent<Draft3AgnesSpurStage>()==null)gameObject.AddComponent<Draft3AgnesSpurStage>();
        activeBeat=null;completedThisVisit=false;lineIndex=0;choiceIndex=0;completionMessage=null;
        SubscribeChoice();
    }

    private void OnDisable()
    {
        Active.Remove(this);panel?.RemoveFromHierarchy();panel=null;card=null;activeBeat=null;
        if(choiceAction!=null){choiceAction.performed-=SelectNextChoice;choiceAction.Dispose();choiceAction=null;}
    }

    private void Update()
    {
        if(Draft3OpeningCinematic.InProgress){Hide();return;}if(track==null)return;
        if(choiceAction==null||choiceAction.bindings.Count==0||!choiceAction.enabled||(choiceAction.controls.Count==0&&(Keyboard.current!=null||Gamepad.current!=null)))SubscribeChoice();
        if(player==null&&Time.unscaledTime>=nextSearch)
        {
            nextSearch=Time.unscaledTime+.4f;player=FindAnyObjectByType<JonCharacterController>();
        }
        bool near=player!=null&&HasFocus(player.transform.position);
        if(!near||PlayerData.HP<=0)
        {
            if(PlayerData.HP>0&&conversationId=="pip-correspondence"&&ActiveBeatId=="pip-reply"&&ActiveLineId=="05")
            {
                var pip=GetComponent<Draft3PipLetterStage>();
                if(pip!=null&&pip.LingerReady)ConversationProgress.Advance(track,activeBeat,lineIndex);
                else ConversationProgress.SkipPipLinger(track,activeBeat);
                completedThisVisit=ConversationProgress.IsComplete(track,activeBeat);
            }
            activeBeat=null;Hide();return;
        }
        if(Time.timeScale<=0){Hide();return;}
        if(document==null)document=FindAnyObjectByType<UIDocument>();
        if(document==null||document.rootVisualElement==null)return;

        ConversationBeat nextBeat=ConversationProgress.NextAvailable(track);
        InputAction interact=InputSystem.actions?.FindAction("Interact",throwIfNotFound:false);
        bool pressed=interact!=null&&interact.enabled&&interact.WasPressedThisFrame();
        if(activeBeat==null && CanBegin(nextBeat) && (pressed||(!completedThisVisit&&autoStartWhenNear)))
        {
            consumedInteractFrame=Time.frameCount;
            activeBeat=nextBeat;
            lineIndex=ConversationProgress.FirstUnread(track,activeBeat);
            choiceIndex=0;
            Debug.Log("Conversation opened: "+activeBeat.id+" at line "+lineIndex);
        }
        else if(activeBeat!=null&&pressed)
        {
            consumedInteractFrame=Time.frameCount;
            var staged=GetComponent<Draft3MillerStaging>();
            if(staged!=null&&!staged.CanAdvance(ActiveBeatId,ActiveLineId))return;
            var watchStage=GetComponent<Draft3WatchStaging>();
            if(watchStage!=null&&!watchStage.CanAdvance(ActiveBeatId,ActiveLineId))return;
            var collectorStage=GetComponent<Draft3CollectorStaging>();
            if(collectorStage!=null&&!collectorStage.CanAdvance(ActiveBeatId,ActiveLineId))return;
            var wageStage=GetComponent<Draft3KingWageStaging>();
            if(wageStage!=null&&!wageStage.CanAdvance(ActiveBeatId,ActiveLineId))return;
            var pipStage=GetComponent<Draft3PipLetterStage>();
            if(pipStage!=null&&!pipStage.CanAdvance(ActiveBeatId,ActiveLineId))return;
            var laterAgnes=GetComponent<Draft3AgnesLaterScenicStage>();
            if(laterAgnes!=null&&!laterAgnes.CanAdvance(ActiveBeatId,ActiveLineId))return;
            var agnesStage=GetComponent<Draft3AgnesSpurStage>();
            if(agnesStage!=null&&!agnesStage.CanAdvance(ActiveBeatId,ActiveLineId))return;
            var civilStage=GetComponent<Draft3CivilScenicActions>();
            if(civilStage!=null&&!civilStage.CanAdvance(ActiveBeatId,ActiveLineId))return;
            if(!ConversationProgress.Advance(track,activeBeat,lineIndex,choiceIndex))return;
            choiceIndex=0;
            if(ConversationProgress.IsComplete(track,activeBeat))
            {
                Debug.Log("Conversation finished: "+activeBeat.id);
                completionMessage=activeBeat.grantMessage;
                activeBeat=null;completedThisVisit=true;
            }
            else lineIndex=ConversationProgress.FirstUnread(track,activeBeat);
        }

        if(GetComponent<Draft3PipLetterStage>() is Draft3PipLetterStage pipLinger&&pipLinger.HideLinger(ActiveBeatId,ActiveLineId)){Hide();return;}
        EnsurePanel();
        if(activeBeat!=null&&lineIndex>=0&&lineIndex<activeBeat.lines.Length)
        {
            ConversationLine line=activeBeat.lines[lineIndex];
            bool hasChoices=line.choices!=null&&line.choices.Length>0;
            speakerLabel.text=line.speaker;
            speakerLabel.style.fontSize=20;
            lineLabel.text=line.text;
            lineLabel.style.display=DisplayStyle.Flex;
            string action=string.IsNullOrWhiteSpace(line.actionLabel)?"next":line.actionLabel;
            if(hasChoices)
            {
                string options="";
                for(int i=0;i<line.choices.Length;i++)options+=(i==0?"":"   |   ")+(i==choiceIndex?"> ":"  ")+line.choices[i].label;
                footerLabel.text=options+"\nTab / LB: choose   E / north: confirm   |   Walk away to pause";
            }
            else if(GetComponent<Draft3MillerStaging>() is Draft3MillerStaging scene&&!scene.CanAdvance(ActiveBeatId,ActiveLineId))footerLabel.text="Watch the scene   |   Walk away to pause";
            else if(GetComponent<Draft3WatchStaging>() is Draft3WatchStaging watch&&!watch.CanAdvance(ActiveBeatId,ActiveLineId))footerLabel.text="Watch the scene   |   Walk away to pause";
            else if(GetComponent<Draft3CollectorStaging>() is Draft3CollectorStaging collector&&!collector.CanAdvance(ActiveBeatId,ActiveLineId))footerLabel.text="Watch the scene   |   Walk away to pause";
            else if(GetComponent<Draft3KingWageStaging>() is Draft3KingWageStaging wage&&!wage.CanAdvance(ActiveBeatId,ActiveLineId))footerLabel.text="Watch the scene   |   Walk away to pause";
            else if(GetComponent<Draft3PipLetterStage>() is Draft3PipLetterStage pip&&!pip.CanAdvance(ActiveBeatId,ActiveLineId))footerLabel.text="Watch the scene   |   Walk away to pause";
            else if(GetComponent<Draft3AgnesLaterScenicStage>() is Draft3AgnesLaterScenicStage later&&!later.CanAdvance(ActiveBeatId,ActiveLineId))footerLabel.text="Watch the scene   |   Walk away to pause";
            else if(GetComponent<Draft3AgnesSpurStage>() is Draft3AgnesSpurStage agnes&&!agnes.CanAdvance(ActiveBeatId,ActiveLineId))footerLabel.text="Watch the scene   |   Walk away to pause";
            else if(GetComponent<Draft3CivilScenicActions>() is Draft3CivilScenicActions civil&&!civil.CanAdvance(ActiveBeatId,ActiveLineId))footerLabel.text="Watch the scene   |   Walk away to pause";
            else footerLabel.text=$"E / north button: {action}   {lineIndex+1} / {activeBeat.lines.Length}   |   Walk away to pause";
            footerLabel.style.display=DisplayStyle.Flex;
            card.style.width=Length.Percent(78);
        }
        else
        {
            speakerLabel.style.fontSize=17;
            speakerLabel.text=track.displayName;
            lineLabel.style.display=DisplayStyle.None;
            nextBeat=ConversationProgress.NextAvailable(track);
            footerLabel.text=completedThisVisit?(!string.IsNullOrEmpty(completionMessage)?completionMessage:CanBegin(nextBeat)?"There is more to discuss.":"Talk again on a later visit")+(CanBegin(nextBeat)?"\nE / north button: continue":""):nextBeat!=null?"E / north button: talk":"No new conversation yet";
            footerLabel.style.display=DisplayStyle.Flex;
            card.style.width=StyleKeyword.Auto;
        }
        panel.style.display=DisplayStyle.Flex;
    }

    public static bool HasVisibleFocus(Vector2 position)
    {
        if(Draft3OpeningCinematic.InProgress)return false;
        foreach(var npc in Active)if(npc!=null&&npc.isActiveAndEnabled&&npc.HasFocus(position))return true;
        return false;
    }
    public static bool ClaimsInteract(Vector2 position)
    {
        if(Draft3OpeningCinematic.InProgress)return false;
        if(consumedInteractFrame==Time.frameCount)return true;
        foreach(var npc in Active)
            if(npc!=null&&npc.isActiveAndEnabled&&npc.HasFocus(position)&&
                (npc.activeBeat!=null||npc.CanBegin(ConversationProgress.NextAvailable(npc.track))))return true;
        return false;
    }

    public void ConfigureInactive(string id,float radius)
    {
        if(gameObject.activeInHierarchy)throw new System.InvalidOperationException("Configure a created conversation before activation.");
        conversationId=id;interactionRadius=radius;autoStartWhenNear=false;
    }
    private bool StrictPip=>Draft3StoryRoute.Enabled&&conversationId==Draft3PipLocations.Track;
    private bool CanBegin(ConversationBeat beat)=>beat!=null&&(!completedThisVisit||beat.allowSameVisit)&&
        (!StrictPip||Draft3PipLocations.Fits(gameObject.scene.name,beat.id));
    private bool Visible=>track!=null&&(string.IsNullOrWhiteSpace(requiredVisibilityFlag)||PlayerData.HasTriggeredDiscoverableVisibility(requiredVisibilityFlag))&&
        (!StrictPip||(activeBeat!=null?Draft3PipLocations.Fits(gameObject.scene.name,activeBeat.id):CanBegin(ConversationProgress.NextAvailable(track))));
    private void SubscribeChoice()
    {
        if(choiceAction!=null){choiceAction.performed-=SelectNextChoice;choiceAction.Dispose();}
        choiceAction=new InputAction("Conversation choice",InputActionType.Button);
        choiceAction.AddBinding("<Keyboard>/tab");choiceAction.AddBinding("<Gamepad>/leftShoulder");choiceAction.performed+=SelectNextChoice;choiceAction.Enable();
    }
    private void SelectNextChoice(InputAction.CallbackContext context)
    {
        if(timePausedOrNotNear()||activeBeat==null||lineIndex<0||lineIndex>=activeBeat.lines.Length)return;
        var choices=activeBeat.lines[lineIndex].choices;if(choices!=null&&choices.Length>0)choiceIndex=(choiceIndex+1)%choices.Length;
    }
    private bool timePausedOrNotNear()=>Time.timeScale<=0||player==null||PlayerData.HP<=0||!HasFocus(player.transform.position);
    private bool HasFocus(Vector2 position)
    {
        if(!Visible||StrictPip&&!Draft3PipLocations.FloorApproach(gameObject.scene.name,transform.position,position))return false;
        float distance=((Vector2)transform.position-position).sqrMagnitude;
        if(distance>interactionRadius*interactionRadius)return false;
        foreach(var other in Active)
        {
            if(other==null||other==this||!other.isActiveAndEnabled||!other.Visible)continue;
            float candidate=((Vector2)other.transform.position-position).sqrMagnitude;
            if(candidate>other.interactionRadius*other.interactionRadius)continue;
            if(candidate<distance-.0001f || (Mathf.Abs(candidate-distance)<=.0001f&&other.GetInstanceID()<GetInstanceID()))return false;
        }
        return true;
    }

    private void Hide(){if(panel!=null)panel.style.display=DisplayStyle.None;}

    private void EnsurePanel()
    {
        if(panel!=null&&panel.parent==document.rootVisualElement)return;
        panel?.RemoveFromHierarchy();
        document.rootVisualElement.Q<VisualElement>("ConversationPanel")?.RemoveFromHierarchy();
        panel=new VisualElement{name="ConversationPanel",pickingMode=PickingMode.Ignore};
        panel.style.position=Position.Absolute;panel.style.left=Length.Percent(7);panel.style.right=Length.Percent(7);
        panel.style.bottom=18;panel.style.alignItems=Align.Center;
        card=new VisualElement{pickingMode=PickingMode.Ignore};
        card.style.minWidth=180;card.style.maxWidth=860;card.style.paddingLeft=20;card.style.paddingRight=20;
        card.style.paddingTop=13;card.style.paddingBottom=12;
        card.style.backgroundColor=new Color(.035f,.041f,.038f,.97f);
        card.style.borderTopWidth=1;card.style.borderBottomWidth=1;card.style.borderLeftWidth=1;card.style.borderRightWidth=1;
        Color border=new Color(.60f,.55f,.41f);card.style.borderTopColor=border;card.style.borderBottomColor=border;card.style.borderLeftColor=border;card.style.borderRightColor=border;
        card.style.borderTopLeftRadius=7;card.style.borderTopRightRadius=7;card.style.borderBottomLeftRadius=7;card.style.borderBottomRightRadius=7;
        speakerLabel=StoryJournalOverlay.Text("",20,new Color(.98f,.82f,.53f),true);speakerLabel.name="ConversationSpeaker";
        speakerLabel.style.unityTextAlign=TextAnchor.MiddleLeft;card.Add(speakerLabel);
        lineLabel=StoryJournalOverlay.Text("",19,new Color(.94f,.94f,.88f));lineLabel.name="ConversationLine";lineLabel.style.marginTop=5;lineLabel.style.marginBottom=10;card.Add(lineLabel);
        footerLabel=StoryJournalOverlay.Text("",13,new Color(.70f,.83f,.76f));footerLabel.name="ConversationFooter";
        footerLabel.style.unityTextAlign=TextAnchor.MiddleLeft;card.Add(footerLabel);
        panel.Add(card);document.rootVisualElement.Add(panel);
    }
}





