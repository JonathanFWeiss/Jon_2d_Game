using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public static class StoryJournal
{
    public sealed class Entry
    {
        public readonly string id, title, location, note;
        public Entry(string id, string title, string location, string note)
        {
            this.id = id; this.title = title; this.location = location; this.note = note;
        }
    }

    private static readonly Entry[] entries =
    {
        new Entry("glaze-briefing", "Glaze's briefing", "Donut Garrison",
            "The Pancakes hold the old keep. Their captain may know where the missing human was taken."),
        new Entry("tower-dispatch", "Intercepted dispatch", "Signal Tower",
            "Recover the fallen before sunrise. Wagons must be sealed. No questions."),
        new Entry("intake-ledger", "Shift ledger", "Syrupworks Intake",
            "Both armies report separate harvests to the same freight line. The line must never stop."),
        new Entry("archive-docket", "Outbound freight docket", "Sky Archive",
            "Battlefield recovery is being shipped to a transit station. The destination is not a battlefield."),
        new Entry("depot-manifest", "Restricted cargo manifest", "Freight Depot",
            "Cargo from both armies is listed on the same outbound manifest. Final destination withheld."),
        new Entry("customs-warrant", "Inspection warrant", "Transit Customs",
            "The passenger manifest lists one human. Her identity was marked confidential."),
        new Entry("marn-account", "Marn's testimony", "Neutral Station",
            "A courier saw a human woman on the northbound freight, alive. Follow the rails beyond the castle."),
        new Entry("railhead-log", "Northbound transfer log", "North Railhead",
            "An authorized human passenger disembarked at the pump district. The cargo press was moved to night shifts."),
        new Entry("sluice-record", "Altered sluice record", "Pressure Lock",
            "The pump works diverted syrup from civilian kitchens to a classified freight process. Both factions signed the order."),
        new Entry("saint-orras-seal", "Consignment seal", "Service Tunnel",
                        "The freight is marked for Saint Orra's. The insignia is a school bell, not the crest of either army."),
        new Entry("mill-seed-ledger", "Mill seed ledger", "Mill Annex",
            "The mill kept its true harvest figures. The record might help a scholar test the official supply estimates."),
        new Entry(MarginLensReveal.CensusClue, "Erased census entry", "Special Collections",
            "The Margin Lens revealed lot 811 beneath Julian's erased name and a receipt bearing the school bell of Saint Orra's Infant School."),
        new Entry("freight-register-811", "Lot 811", "Freight Junction",
            "Thirteen field carts. One part to Saint Orra's; three parts sold through the far ports. Punched stars mark other worlds."),
        new Entry("living-bell", "Bell for the living", "Sorting Gallery",
            "The emergency bell stopped the sorting belts. A living worker was trapped in an incoming hamper."),
        new Entry("king-contract-letter", "A familiar hand", "Donut Garrison", "Pip found wrapping paper at the East Mill in Robin's mother's handwriting: FOR THE LITTLE ONES. CUT LENGTHWAYS. The King wants Mistress Bess and her workers home. Find the miller and ask about the parcel."),
        new Entry("miller-wrapper-packing","The packing-house fork","First Stack Keep","Bess identifies the wrapper's two holes as packing-house order marks. The wall was bricked up by her grandmother; when Bess removed a brick, someone on the other side put it back."),
        new Entry("brindle-watch-timetable","Both sides of the watch","East Mill Roof","The captain’s watch carries a timetable with the same East Mill appointment on both sides. He asked Robin to clear his landing and kept count of his thirteen men."),
        new Entry("quiet-acre-missing-fallen","The empty field","Quiet Acre","Pip remembers two fallen Pancakes and can point out an arrow, but the battlefield has been cleared. There is no trace of the soldier at the end of it."),
        new Entry("clean-plate-under-road","A clean plate","Quiet Acre","An anonymous Collector recognized the tune Robin remembers from his mother. The white-covered cart disappeared beneath the road, leaving a brass pull ring."),
        new Entry("civil-interval-receipt","One replacement","White Cart Road","Brindle was offered one replacement from a punishment company, not a named release for Kit. He returned Julian\u0027s warrant after Robin opened the grate with Millhand."),
        new Entry("julian-grave-warrant","Julian","Donut Garrison","The King paid upkeep for Julian's grave for nine years; it has become a tennis court. He signed a warrant authorizing Robin to open one grave and asked him to keep looking for his boy.")
    };
    public static IReadOnlyList<Entry> Entries => entries;
    private const string Prefix = "story-journal:";
    public static Entry Find(string id)
    {
        foreach (var entry in entries)
            if (string.Equals(entry.id, id, StringComparison.Ordinal)) return entry;
        return null;
    }
    public static bool IsRecorded(string id) => Find(id) != null && PlayerData.HasTriggeredDiscoverableVisibility(Prefix + id);
    public static bool Record(string id) => Find(id) != null && PlayerData.MarkDiscoverableVisibilityTriggered(Prefix + id);
}

public static class StoryJournalOverlay
{
    public const string RootName = "StoryJournalOverlay";
    private const int PageSize = 5;
    private static int EvidencePageCount => Mathf.Max(1, Mathf.CeilToInt(RecordedCount() / (float)PageSize));
    public static int PageCount => EvidencePageCount+(FieldDispatches.VisibleCount>0?1:0);
    private static int RecordedCount() { int count=0; foreach(var clue in StoryJournal.Entries) if(StoryJournal.IsRecorded(clue.id))count++; return count; }
    public static void Hide(UIDocument doc) => doc?.rootVisualElement?.Q<VisualElement>(RootName)?.RemoveFromHierarchy();

    public static bool Show(UIDocument doc, int page = 0)
    {
        if (doc == null || doc.rootVisualElement == null) return false;
        Hide(doc);
        VisualElement overlay = new VisualElement { name = RootName, pickingMode = PickingMode.Ignore };
        overlay.style.position = Position.Absolute;
        overlay.style.top = 0;
        overlay.style.left = 0;
        overlay.style.right = 0;
        overlay.style.bottom = 0;
        overlay.style.alignItems = Align.Center;
        overlay.style.justifyContent = Justify.Center;
        overlay.style.backgroundColor = new Color(0, 0, 0, .79f);
        VisualElement card = new VisualElement { pickingMode = PickingMode.Ignore };
        card.style.width = 810;
        card.style.height = 600;
        card.style.flexShrink = 0;
        card.style.paddingLeft = 28;
        card.style.paddingRight = 28;
        card.style.paddingTop = 20;
        card.style.paddingBottom = 16;
        card.style.backgroundColor = new Color(.045f, .048f, .046f, .98f);
        card.style.borderTopWidth = 1;
        card.style.borderRightWidth = 1;
        card.style.borderBottomWidth = 1;
        card.style.borderLeftWidth = 1;
        Color border = new Color(.65f, .62f, .52f);
        card.style.borderTopColor = border;
        card.style.borderRightColor = border;
        card.style.borderBottomColor = border;
        card.style.borderLeftColor = border;
        card.style.borderTopLeftRadius = 8;
        card.style.borderTopRightRadius = 8;
        card.style.borderBottomLeftRadius = 8;
        card.style.borderBottomRightRadius = 8;
        card.Add(Text("Field Journal", 27, new Color(.96f,.91f,.78f), true));
        var lead=Text("CURRENT LEAD  •  "+AdventureLead.Current,16,new Color(.76f,.86f,.79f));
        lead.name="JournalCurrentLead";
        lead.style.marginTop=5;
        card.Add(lead);
        int count = RecordedCount();
        page=Mathf.Clamp(page,0,PageCount-1);
        bool dispatchPage=page>=EvidencePageCount;
        if(dispatchPage)
        {
            var dispatchProgress=Text("OPTIONAL FIELD DISPATCHES  |  "+FieldDispatches.DeliveredCount+" / "+FieldDispatches.VisibleCount+" delivered",15,new Color(.95f,.75f,.40f),true);
            dispatchProgress.name="JournalDispatchProgress";dispatchProgress.style.marginTop=12;dispatchProgress.style.marginBottom=8;card.Add(dispatchProgress);
            var dispatchList=new VisualElement{pickingMode=PickingMode.Ignore};dispatchList.style.flexGrow=1;dispatchList.style.flexShrink=0;
            foreach(var d in FieldDispatches.Visible)
            {
                var row=new VisualElement{name="dispatch-"+d.Id,pickingMode=PickingMode.Ignore};row.style.marginBottom=7;row.style.flexShrink=0;
                var state=FieldDispatches.State(d.Id);Color c=state==FieldDispatches.Status.Delivered?new Color(.58f,.85f,.66f):state==FieldDispatches.Status.Ready?new Color(.77f,.99f,.67f):new Color(.89f,.84f,.70f);
                row.Add(Text(d.Title+"  |  "+d.Poster+" · "+d.Location,16,c,true));
                var status=Text(d.StateText+"  |  "+d.Progress+" objectives  |  +"+d.Reward+" coins",14,c);status.name="dispatch-status-"+d.Id;row.Add(status);
                var details=Text(state==FieldDispatches.Status.Delivered?d.Thanks:string.Join("   ",System.Linq.Enumerable.Select(d.Objectives,o=>(o.Done?"[x] ":"[ ] ")+o.Label)),13,new Color(.77f,.83f,.79f));details.name="dispatch-objectives-"+d.Id;details.style.flexShrink=0;row.Add(details);AddRowSeparator(row);dispatchList.Add(row);
            }
            card.Add(dispatchList);
        }
        else
        {
        var progress = Text("Evidence recovered: " + count + " / " + StoryJournal.Entries.Count, 15, new Color(.95f,.75f,.40f), true);
        progress.name = "JournalProgress";
        progress.style.marginTop = 12;
        progress.style.marginBottom = 8;
        card.Add(progress);
        VisualElement list = new VisualElement { pickingMode = PickingMode.Ignore };
        list.style.flexGrow = 1;
        list.style.flexShrink = 0;
        if (count == 0)
            list.Add(Text("Speak to Glaze and approach marked documents to record clues.", 16, new Color(.67f,.70f,.66f)));
        int recordIndex=0;
        foreach (var clue in StoryJournal.Entries)
        {
            if (!StoryJournal.IsRecorded(clue.id)) continue;
            int index=recordIndex++;
            if(index<page*PageSize||index>=(page+1)*PageSize)continue;
            VisualElement row = new VisualElement { name = "clue-" + clue.id, pickingMode = PickingMode.Ignore };
            row.style.marginBottom = 6;
            row.style.flexShrink = 0;
            var title=Text(clue.title + "  |  " + (Draft3StoryRoute.Enabled&&clue.id=="miller-wrapper-packing"?"East Mill Roof":clue.location), 16, new Color(.89f,.84f,.70f), true);title.style.flexShrink=0;row.Add(title);
            var note=Text(clue.note, 14, new Color(.77f,.83f,.79f));note.style.marginTop=2;note.style.flexShrink=0;row.Add(note);
            AddRowSeparator(row);
            list.Add(row);
        }
        card.Add(list);
        }
        var footer = Text((PageCount>1 ? $"Page {page+1} / {PageCount}   Tab / LB: next page    " : "") + (FieldDispatches.VisibleCount>0&&!dispatchPage?"Dispatches on last page    ":"")+"J / RB: close     M / Select: map", 13, new Color(.71f,.75f,.72f));
        footer.style.unityTextAlign = TextAnchor.MiddleCenter;
        footer.style.flexShrink=0;
        card.Add(footer);
        overlay.Add(card);
        overlay.RegisterCallback<GeometryChangedEvent>(evt =>
        {
            float scale = Mathf.Clamp(Mathf.Min((evt.newRect.width - 32) / 810f, (evt.newRect.height - 32) / 600f), .15f, 1f);
            card.style.scale = new Scale(new Vector3(scale,scale,1));
        });
        doc.rootVisualElement.Add(overlay);
        return true;
    }

    private static void AddRowSeparator(VisualElement row)
    {
        var line=new VisualElement{pickingMode=PickingMode.Ignore};line.style.height=1;line.style.minHeight=1;line.style.flexShrink=0;line.style.marginTop=5;line.style.backgroundColor=new Color(.22f,.27f,.24f);row.Add(line);
    }

    public static Label Text(string text, float size, Color color, bool bold = false)
    {
        Label label = new Label(text) { pickingMode = PickingMode.Ignore };
        label.style.fontSize = size;
        label.style.color = color;
        label.style.whiteSpace = WhiteSpace.Normal;
        label.style.unityFontStyleAndWeight = bold ? FontStyle.Bold : FontStyle.Normal;
        return label;
    }
}
