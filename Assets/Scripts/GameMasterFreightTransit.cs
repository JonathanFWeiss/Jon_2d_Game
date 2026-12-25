using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public partial class GameMaster
{
    const string FreightOverlayName="FreightTransitOverlay";
    static readonly Color FreightGold=new Color(.96f,.79f,.48f),FreightIvory=new Color(.92f,.90f,.82f),FreightMuted=new Color(.68f,.78f,.74f),FreightTeal=new Color(.13f,.37f,.34f);
    InputAction freightToggle,freightBrowse,freightConfirm,freightCancel;
    VisualElement freightOverlay,freightChoices;
    Label freightStatus;
    Button freightDepartButton;
    FreightTransitStation freightSource;
    IReadOnlyList<FreightTransitStation.Stop> freightDestinations=Array.Empty<FreightTransitStation.Stop>();
    readonly List<Label> freightRows=new List<Label>();
    int freightSelection;
    float freightPriorScale=1f;
    bool FreightVisible=>freightOverlay!=null&&freightOverlay.parent!=null;

    void SubscribeFreightActions()
    {
        if(freightToggle==null)
        {
            freightToggle=new InputAction("Freight register",InputActionType.Button);freightToggle.AddBinding("<Keyboard>/t");freightToggle.AddBinding("<Gamepad>/rightStickPress");freightToggle.performed+=OnFreightToggle;
            freightBrowse=new InputAction("Freight browse",InputActionType.Button);freightBrowse.AddBinding("<Keyboard>/upArrow");freightBrowse.AddBinding("<Keyboard>/downArrow");freightBrowse.AddBinding("<Gamepad>/dpad/up");freightBrowse.AddBinding("<Gamepad>/dpad/down");freightBrowse.performed+=OnFreightBrowse;
            freightConfirm=new InputAction("Freight depart",InputActionType.Button);freightConfirm.AddBinding("<Keyboard>/e");freightConfirm.AddBinding("<Keyboard>/enter");freightConfirm.AddBinding("<Gamepad>/buttonNorth");freightConfirm.performed+=OnFreightConfirm;
            freightCancel=new InputAction("Freight cancel",InputActionType.Button);freightCancel.AddBinding("<Gamepad>/buttonEast");freightCancel.performed+=OnFreightCancel;
        }
        freightToggle.Enable();freightBrowse.Enable();freightConfirm.Enable();freightCancel.Enable();
    }
    void UnsubscribeFreightActions()
    {
        CloseFreightTransit();
        if(freightToggle!=null){freightToggle.performed-=OnFreightToggle;freightToggle.Dispose();freightToggle=null;}
        if(freightBrowse!=null){freightBrowse.performed-=OnFreightBrowse;freightBrowse.Dispose();freightBrowse=null;}
        if(freightConfirm!=null){freightConfirm.performed-=OnFreightConfirm;freightConfirm.Dispose();freightConfirm=null;}
        if(freightCancel!=null){freightCancel.performed-=OnFreightCancel;freightCancel.Dispose();freightCancel=null;}
    }
    void OnFreightToggle(InputAction.CallbackContext _)
    {
        if(FreightVisible){CloseFreightTransit();return;}
        if(isPaused||isSceneMapVisible||isRespawningPlayer||isSavingAndQuittingToMainMenu||Time.timeScale<=0||PlayerData.HP<=0)return;
        ResolvePlayer();if(playerTransform==null)return;
        var station=FindAnyObjectByType<FreightTransitStation>();
        if(station==null||!station.IsNear(playerTransform.position)||PersistentConversation.ClaimsInteract(playerTransform.position)||FindObjectsByType<RoomTransition>().Any(d=>d.IsTransitioning))return;
        ResolveUiDocument();if(uiDocument?.rootVisualElement==null)return;
        bool registered=station.Register(playerTransform.position);
        freightSource=station;freightDestinations=registered?station.Destinations():Array.Empty<FreightTransitStation.Stop>();freightSelection=0;
        BuildFreightMenu(registered);
        freightPriorScale=Time.timeScale;Time.timeScale=0;SetPlayerInputEnabled(false);doorwayPrompt.Hide();
    }
    void BuildFreightMenu(bool registered)
    {
        freightOverlay?.RemoveFromHierarchy();freightRows.Clear();
        freightOverlay=new VisualElement{name=FreightOverlayName,pickingMode=PickingMode.Position};
        freightOverlay.style.position=Position.Absolute;freightOverlay.style.top=0;freightOverlay.style.bottom=0;freightOverlay.style.left=0;freightOverlay.style.right=0;freightOverlay.style.backgroundColor=new Color(.005f,.009f,.008f,.92f);freightOverlay.style.alignItems=Align.Center;freightOverlay.style.justifyContent=Justify.Center;
        var panel=new VisualElement{name="FreightTransitPanel"};panel.style.width=Length.Percent(88);panel.style.maxWidth=760;panel.style.maxHeight=Length.Percent(92);panel.style.backgroundColor=new Color(.055f,.09f,.083f,.99f);panel.style.paddingLeft=24;panel.style.paddingRight=24;panel.style.paddingTop=18;panel.style.paddingBottom=18;
        panel.style.borderTopWidth=panel.style.borderBottomWidth=panel.style.borderLeftWidth=panel.style.borderRightWidth=1;panel.style.borderTopColor=panel.style.borderBottomColor=panel.style.borderLeftColor=panel.style.borderRightColor=FreightGold;
        panel.Add(StoryJournalOverlay.Text("NEUTRAL FREIGHT REGISTER",28,FreightGold,true));
        var title=StoryJournalOverlay.Text(freightSource.Definition.Name.ToUpperInvariant()+"  |  "+(registered?"REGISTERED":"UNAVAILABLE"),16,FreightMuted,true);title.name="FreightCurrentStop";title.style.marginBottom=12;panel.Add(title);
        freightStatus=StoryJournalOverlay.Text(!registered?"Reach this post through the ordinary roads first.":!FreightTransitStation.NetworkReady?"Post recorded. The neutral freight network opens with the Transit Seal.":freightDestinations.Count==0?"No other registered destinations yet. Explore and register more freight posts.":"Choose an already registered refuge. No fare is required.",16,FreightIvory);freightStatus.name="FreightTravelStatus";freightStatus.style.whiteSpace=WhiteSpace.Normal;freightStatus.style.marginBottom=12;panel.Add(freightStatus);
        var scroll=new ScrollView(ScrollViewMode.Vertical){name="FreightChoices"};scroll.style.maxHeight=Length.Percent(66);scroll.style.minHeight=70;scroll.style.flexGrow=1;freightChoices=scroll;panel.Add(scroll);
        for(int i=0;i<freightDestinations.Count;i++)
        {
            int index=i;var stop=freightDestinations[i];string region=WorldRegionCatalog.RegionFor(stop.Scene);string label=region==stop.Name?stop.Name:stop.Name+"   |   "+region;var row=StoryJournalOverlay.Text(label,17,FreightIvory,true);row.name="freight-stop-"+stop.Scene;row.style.whiteSpace=WhiteSpace.Normal;row.style.paddingLeft=12;row.style.paddingRight=8;row.style.paddingTop=8;row.style.paddingBottom=8;row.style.marginBottom=4;row.pickingMode=PickingMode.Position;row.RegisterCallback<ClickEvent>(_=>{freightSelection=index;RefreshFreightSelection();});freightRows.Add(row);scroll.Add(row);
        }
        var actions=new VisualElement();actions.style.flexDirection=FlexDirection.Row;actions.style.marginTop=12;actions.style.justifyContent=Justify.SpaceBetween;
        freightDepartButton=new Button(DepartFreight){name="FreightDepart",text="Travel to selected post"};freightDepartButton.style.flexGrow=1;freightDepartButton.style.minHeight=35;freightDepartButton.style.backgroundColor=FreightTeal;freightDepartButton.style.color=FreightIvory;freightDepartButton.SetEnabled(freightDestinations.Count>0);
        var back=new Button(CloseFreightTransit){name="FreightCancel",text="Return to room"};back.style.minHeight=35;back.style.marginLeft=8;back.style.color=FreightIvory;back.style.backgroundColor=new Color(.20f,.26f,.23f);actions.Add(freightDepartButton);actions.Add(back);panel.Add(actions);
        var footer=StoryJournalOverlay.Text("ARROWS / D-PAD: select    E / NORTH: travel    T / R3 / ESC / START / B: close",13,FreightMuted);footer.style.whiteSpace=WhiteSpace.Normal;footer.style.unityTextAlign=TextAnchor.MiddleCenter;footer.style.marginTop=10;panel.Add(footer);
        freightOverlay.Add(panel);uiDocument.rootVisualElement.Add(freightOverlay);RefreshFreightSelection();
    }
    void RefreshFreightSelection()
    {
        for(int i=0;i<freightRows.Count;i++)freightRows[i].style.backgroundColor=i==freightSelection?FreightTeal:new Color(.10f,.16f,.14f);
        if(freightSelection>=0&&freightSelection<freightRows.Count&&freightChoices is ScrollView scroll)scroll.ScrollTo(freightRows[freightSelection]);
        if(freightDepartButton!=null&&freightSelection>=0&&freightSelection<freightDestinations.Count)freightDepartButton.text="Travel to "+freightDestinations[freightSelection].Name;
    }
    void OnFreightBrowse(InputAction.CallbackContext ctx)
    {
        if(!FreightVisible||freightDestinations.Count==0)return;
        int dir=ctx.control.name.IndexOf("up",StringComparison.OrdinalIgnoreCase)>=0?-1:1;freightSelection=(freightSelection+dir+freightDestinations.Count)%freightDestinations.Count;RefreshFreightSelection();
    }
    void OnFreightConfirm(InputAction.CallbackContext _){if(FreightVisible)DepartFreight();}
    void OnFreightCancel(InputAction.CallbackContext _){if(FreightVisible)CloseFreightTransit();}
    void DepartFreight()
    {
        if(!FreightVisible||freightSource==null||playerTransform==null||freightSelection<0||freightSelection>=freightDestinations.Count)return;
        var source=freightSource;string destination=freightDestinations[freightSelection].Scene;Vector3 position=playerTransform.position;
        if(!source.CanDepart(position,destination)){freightStatus.text="This route is not currently available. Return to the room and check your permits.";return;}
        CloseFreightTransit();source.Depart(position,destination);
    }
    void CloseFreightTransit()
    {
        if(!FreightVisible)return;
        freightOverlay.RemoveFromHierarchy();freightOverlay=null;freightRows.Clear();freightSource=null;freightDestinations=Array.Empty<FreightTransitStation.Stop>();freightChoices=null;freightStatus=null;freightDepartButton=null;
        Time.timeScale=freightPriorScale>0?freightPriorScale:1f;if(!isRespawningPlayer)SetPlayerInputEnabled(true);
    }
}
