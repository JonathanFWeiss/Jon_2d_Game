using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>Pause-only field guide; discovery is spoiler-safe, and all data is per-save.</summary>
public sealed class BestiaryOverlay
{
    private static readonly Color Gold=new Color(.96f,.79f,.48f);
    private static readonly Color Ivory=new Color(.92f,.90f,.82f);
    private static readonly Color Muted=new Color(.67f,.75f,.70f);
    private static readonly Color Edge=new Color(.32f,.38f,.33f);
    private static readonly Color Selected=new Color(.21f,.34f,.29f);
    private VisualElement overlay,detail;
    private ScrollView scroll;
    private readonly List<BestiarySpecies> shown=new List<BestiarySpecies>();
    private readonly List<Button> rows=new List<Button>();
    private int selection;
    public bool Visible=>overlay!=null&&overlay.parent!=null;
    public string SelectedId=>selection>=0&&selection<shown.Count?shown[selection].Id:null;
    public int EntryCount=>shown.Count;

    public bool Show(UIDocument doc,Action close)
    {
        if(doc==null||doc.rootVisualElement==null)return false;
        Hide();
        overlay=new VisualElement{name="BestiaryOverlay",pickingMode=PickingMode.Position};
        overlay.style.position=Position.Absolute;overlay.style.top=0;overlay.style.bottom=0;overlay.style.left=0;overlay.style.right=0;
        overlay.style.backgroundColor=new Color(.005f,.009f,.008f,.89f);overlay.style.alignItems=Align.Center;overlay.style.justifyContent=Justify.Center;
        var panel=new VisualElement{name="BestiaryPanel"};
        panel.style.width=Length.Percent(92);panel.style.height=Length.Percent(88);panel.style.maxWidth=920;panel.style.maxHeight=620;
        panel.style.backgroundColor=new Color(.065f,.085f,.075f,.99f);panel.style.paddingLeft=21;panel.style.paddingRight=21;panel.style.paddingTop=15;panel.style.paddingBottom=14;
        Border(panel,Gold,1);
        var heading=new VisualElement();heading.style.flexDirection=FlexDirection.Row;heading.style.alignItems=Align.Center;heading.style.justifyContent=Justify.SpaceBetween;
        var title=StoryJournalOverlay.Text("BESTIARY",30,Gold,true);title.style.marginBottom=4;heading.Add(title);
        var back=new Button(()=>close?.Invoke()){name="BestiaryBack",text="Back to pause"};
        back.style.fontSize=15;back.style.paddingLeft=15;back.style.paddingRight=15;back.style.height=34;back.style.color=Ivory;back.style.backgroundColor=new Color(.21f,.25f,.20f);heading.Add(back);panel.Add(heading);
        var progress=StoryJournalOverlay.Text("FIELD GUIDE   |   "+BestiaryProgress.DiscoveredCount+" / "+BestiaryCatalog.Species.Count+" species recorded",15,Muted,true);progress.name="BestiaryProgress";progress.style.marginBottom=12;panel.Add(progress);

        var body=new VisualElement();body.style.flexDirection=FlexDirection.Row;body.style.flexGrow=1;body.style.minHeight=0;
        scroll=new ScrollView(ScrollViewMode.Vertical){name="BestiaryList"};scroll.style.width=Length.Percent(37);scroll.style.minWidth=155;scroll.style.flexShrink=0;scroll.style.marginRight=13;scroll.style.backgroundColor=new Color(.035f,.050f,.045f);
        scroll.style.paddingLeft=5;scroll.style.paddingRight=5;scroll.style.paddingTop=5;scroll.style.paddingBottom=5;Border(scroll,Edge,1);
        body.Add(scroll);
        detail=new VisualElement{name="BestiaryDetail"};detail.style.flexGrow=1;detail.style.minWidth=0;detail.style.paddingLeft=19;detail.style.paddingRight=15;detail.style.paddingTop=14;detail.style.paddingBottom=10;detail.style.backgroundColor=new Color(.095f,.12f,.105f);Border(detail,Edge,1);body.Add(detail);panel.Add(body);
        var footer=StoryJournalOverlay.Text("ARROWS / D-PAD: browse       ESC / START / controller B: back       B / Y: toggle",14,Muted);
        footer.style.marginTop=10;footer.style.unityTextAlign=TextAnchor.MiddleCenter;panel.Add(footer);overlay.Add(panel);
        doc.rootVisualElement.Add(overlay);

        foreach(var species in BestiaryCatalog.Species)
        {
            if(!BestiaryProgress.IsDiscovered(species.Id))continue;
            int index=shown.Count;shown.Add(species);
            var entry=new Button(()=>Select(index)){name="bestiarystep-"+species.Id,text=species.Name+"\nDefeated: "+BestiaryProgress.Defeated(species.Id)};
            entry.style.unityTextAlign=TextAnchor.MiddleLeft;entry.style.whiteSpace=WhiteSpace.Normal;entry.style.fontSize=15;entry.style.minHeight=56;entry.style.paddingLeft=11;entry.style.color=Ivory;entry.style.marginBottom=4;entry.style.flexShrink=0;
            entry.style.backgroundColor=new Color(.105f,.13f,.115f);Border(entry,Edge,1);rows.Add(entry);scroll.Add(entry);
        }
        if(shown.Count==0)
        {
            scroll.Add(StoryJournalOverlay.Text("No entries yet",16,Muted,true));
            detail.Add(StoryJournalOverlay.Text("Unwritten pages",23,Gold,true));
            detail.Add(StoryJournalOverlay.Text("Approach a living foe or land a strike to record its species. Defeat it to add to your tally.",18,Ivory));
            detail.Add(StoryJournalOverlay.Text("The guide only reveals enemies you have actually encountered.",15,Muted));selection=-1;
        }
        else Select(0);
        return true;
    }

    public void Navigate(int delta)
    {
        if(!Visible||shown.Count==0)return;
        Select(Mathf.Clamp(selection+delta,0,shown.Count-1));
    }

    private void Select(int index)
    {
        if(index<0||index>=shown.Count)return;
        selection=index;var species=shown[index];
        for(int i=0;i<rows.Count;i++)
        {
            rows[i].style.backgroundColor=i==index?Selected:new Color(.105f,.13f,.115f);
            Border(rows[i],i==index?Gold:Edge,1);
        }
        scroll.ScrollTo(rows[index]);
        detail.Clear();
        var strip=new VisualElement();strip.style.flexDirection=FlexDirection.Row;strip.style.alignItems=Align.Center;strip.style.marginBottom=15;
        var portraitBox=new VisualElement{name="BestiaryPortrait"};portraitBox.style.width=122;portraitBox.style.height=122;portraitBox.style.flexShrink=0;portraitBox.style.marginRight=17;portraitBox.style.backgroundColor=new Color(.04f,.06f,.05f);portraitBox.style.alignItems=Align.Center;portraitBox.style.justifyContent=Justify.Center;Border(portraitBox,Edge,1);
        var sprite=BestiaryPortraits.Get(species.Id);
        if(sprite!=null)
        {
            var portrait=new Image{sprite=sprite,scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore};
            portrait.style.width=Length.Percent(90);portrait.style.height=Length.Percent(90);portraitBox.Add(portrait);
        }
        else portraitBox.Add(StoryJournalOverlay.Text("?",44,Muted,true));
        strip.Add(portraitBox);
        var info=new VisualElement();info.style.flexGrow=1;info.style.minWidth=0;
        var name=StoryJournalOverlay.Text(species.Name,24,Gold,true);name.name="BestiarySelectedName";name.style.marginBottom=4;info.Add(name);
        info.Add(StoryJournalOverlay.Text(species.Kind,15,Muted));
        var count=StoryJournalOverlay.Text("DEFEATED  "+BestiaryProgress.Defeated(species.Id),21,Ivory,true);count.name="BestiaryDefeatedCount";count.style.marginTop=12;info.Add(count);
        strip.Add(info);detail.Add(strip);
        var loreHeading=StoryJournalOverlay.Text("FIELD NOTES",15,Gold,true);loreHeading.style.marginBottom=6;detail.Add(loreHeading);
        var notes=new ScrollView(ScrollViewMode.Vertical);notes.style.flexGrow=1;notes.style.minHeight=0;
        var lore=StoryJournalOverlay.Text(species.Lore,19,Ivory);lore.name="BestiaryLore";notes.Add(lore);detail.Add(notes);
    }

    private static void Border(VisualElement e,Color c,float w)
    {
        e.style.borderTopColor=c;e.style.borderBottomColor=c;e.style.borderLeftColor=c;e.style.borderRightColor=c;
        e.style.borderTopWidth=w;e.style.borderBottomWidth=w;e.style.borderLeftWidth=w;e.style.borderRightWidth=w;
        e.style.borderTopLeftRadius=5;e.style.borderTopRightRadius=5;e.style.borderBottomLeftRadius=5;e.style.borderBottomRightRadius=5;
    }

    public void Hide()
    {
        overlay?.RemoveFromHierarchy();overlay=null;detail=null;scroll=null;shown.Clear();rows.Clear();selection=-1;
    }
}
