using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable] public sealed class ConversationChoice
{
    public string label, grantFlag;
}
[Serializable] public sealed class ConversationLine
{
    public string id, speaker, text, actionLabel, grantFlag, requiredFlag, excludedFlag;
    public ConversationChoice[] choices;
}
[Serializable] public sealed class ConversationBeat
{
    public string id, requiredItem, requiredFlag, excludedFlag, requiredGauntlet, grantItem, grantFlag, grantMessage, grantClue;
    public string[] requiredItems, requiredFlags, countedFlags;
    public int minimumFlagCount;
    public bool skipIfUnavailable, allowSameVisit;
    public ConversationLine[] lines;
}
[Serializable] public sealed class ConversationTrack
{
    public string id, displayName;
    public ConversationBeat[] beats;
}

/// <summary>Data-driven authored conversations. Stable track, beat and line
/// identifiers let a save retain dialogue history across scene revisits.</summary>
public static class ConversationCatalog
{
    [Serializable] private sealed class Source { public ConversationTrack[] tracks; }
    private static Dictionary<string,ConversationTrack> catalog;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetCache()=>catalog=null;

    public static ConversationTrack Get(string id)
    {
        if(catalog==null)Load();
        return !string.IsNullOrEmpty(id)&&catalog.TryGetValue(id,out ConversationTrack track)?track:null;
    }

    private static void Load()
    {
        catalog=new Dictionary<string,ConversationTrack>(StringComparer.Ordinal);
        TextAsset source=Resources.Load<TextAsset>("ConversationCatalog");
        if(source==null)return;
        Source parsed;
        try{parsed=JsonUtility.FromJson<Source>(source.text);}
        catch(ArgumentException ex){Debug.LogError("Dialogue catalog invalid: "+ex.Message);return;}
        if(parsed==null||parsed.tracks==null)return;
        foreach(var track in parsed.tracks)
        {
            if(track==null||!ValidId(track.id)||string.IsNullOrWhiteSpace(track.displayName)||
                track.beats==null||track.beats.Length==0||catalog.ContainsKey(track.id))
            {Debug.LogError("Invalid or duplicate conversation track.");continue;}
            var beatIds=new HashSet<string>(StringComparer.Ordinal);
            bool valid=true;
            foreach(var beat in track.beats)
            {
                if(beat==null||!ValidId(beat.id)||!beatIds.Add(beat.id)||beat.lines==null||beat.lines.Length==0)
                {valid=false;break;}
                var lineIds=new HashSet<string>(StringComparer.Ordinal);
                foreach(var line in beat.lines)
                    if(line==null||!ValidId(line.id)||!lineIds.Add(line.id)||string.IsNullOrWhiteSpace(line.speaker)||string.IsNullOrWhiteSpace(line.text)||
                        (line.choices!=null&&line.choices.Length>0&&!ValidChoices(line.choices)))
                    {valid=false;break;}
            }
            if(valid)catalog.Add(track.id,track);else Debug.LogError("Invalid dialogue beats in "+track.id);
        }
    }

    private static bool ValidId(string id)
    {
        if(string.IsNullOrWhiteSpace(id))return false;
        foreach(char c in id)if(!(char.IsLetterOrDigit(c)||c=='-'))return false;
        return true;
    }
    private static bool ValidChoices(ConversationChoice[] choices)
    {
        if(choices.Length<2||choices.Length>4)return false;
        var flags=new HashSet<string>(StringComparer.Ordinal);
        foreach(var choice in choices)if(choice==null||string.IsNullOrWhiteSpace(choice.label)||string.IsNullOrWhiteSpace(choice.grantFlag)||!flags.Add(choice.grantFlag))return false;
        return true;
    }
}

public static class ConversationProgress
{
    private const string Prefix="conversation:";
    private static string BeatKey(ConversationTrack track,ConversationBeat beat)=>Prefix+track.id+":"+beat.id;
    private static string LineKey(ConversationTrack track,ConversationBeat beat,ConversationLine line)=>BeatKey(track,beat)+":line:"+line.id;
    public static bool IsComplete(ConversationTrack track,ConversationBeat beat)=>
        track!=null&&beat!=null&&PlayerData.HasTriggeredDiscoverableVisibility(BeatKey(track,beat)+":complete");
    public static bool HasRead(ConversationTrack track,ConversationBeat beat,ConversationLine line)=>
        track!=null&&beat!=null&&line!=null&&PlayerData.HasTriggeredDiscoverableVisibility(LineKey(track,beat,line));

    public static ConversationBeat NextAvailable(ConversationTrack track)
    {
        if(track==null||track.beats==null)return null;
        foreach(var beat in track.beats)
        {
            if(IsComplete(track,beat))continue;
            bool eligible=Draft3StoryRoute.BeatAllowed(track.id,beat.id)&&(Draft3StoryRoute.Enabled&&track.id==Draft3PipLocations.Track||HasItem(beat.requiredItem))&&HasFlag(beat.requiredFlag)&&
                (string.IsNullOrWhiteSpace(beat.excludedFlag)||!HasFlag(beat.excludedFlag))&&
                (string.IsNullOrWhiteSpace(beat.requiredGauntlet)||PlayerData.HasCompletedGauntlet(new[]{beat.requiredGauntlet}));
            if(beat.requiredItems!=null)foreach(string item in beat.requiredItems)eligible&=HasItem(item);
            if(beat.requiredFlags!=null)foreach(string flag in beat.requiredFlags)eligible&=HasFlag(flag);
            if(beat.minimumFlagCount>0)
            {
                int seen=0;
                var distinct=new HashSet<string>(StringComparer.Ordinal);
                if(beat.countedFlags!=null)foreach(string flag in beat.countedFlags)
                    if(!string.IsNullOrWhiteSpace(flag)&&distinct.Add(flag)&&HasFlag(flag))seen++;
                eligible&=seen>=beat.minimumFlagCount;
            }
            if(!eligible){if(beat.skipIfUnavailable)continue;return null;}
            return beat;
        }
        return null;
    }

    public static int FirstUnread(ConversationTrack track,ConversationBeat beat)
    {
        if(track==null||beat==null||beat.lines==null)return -1;
        for(int i=0;i<beat.lines.Length;i++)if(LineEligible(beat.lines[i])&&!HasRead(track,beat,beat.lines[i]))return i;
        return beat.lines.Length;
    }

    public static bool Advance(ConversationTrack track,ConversationBeat beat,int lineIndex,int choiceIndex=-1)
    {
        if(track==null||beat==null||beat!=NextAvailable(track)||lineIndex<0||lineIndex>=beat.lines.Length||
            FirstUnread(track,beat)!=lineIndex)return false;
        var line=beat.lines[lineIndex];
        if(line.choices!=null&&line.choices.Length>0)
        {
            if(choiceIndex<0||choiceIndex>=line.choices.Length)return false;
            PlayerData.MarkDiscoverableVisibilityTriggered(line.choices[choiceIndex].grantFlag);
        }
        bool changed=PlayerData.MarkDiscoverableVisibilityTriggered(LineKey(track,beat,line));
        if(changed&&!string.IsNullOrWhiteSpace(line.grantFlag))PlayerData.MarkDiscoverableVisibilityTriggered(line.grantFlag);
        if(FirstUnread(track,beat)==beat.lines.Length)
        {
            if(!string.IsNullOrWhiteSpace(beat.grantItem))PlayerData.TryGrantUniqueInventoryItem(beat.grantItem);
            if(!string.IsNullOrWhiteSpace(beat.grantFlag))PlayerData.MarkDiscoverableVisibilityTriggered(beat.grantFlag);
            if(!string.IsNullOrWhiteSpace(beat.grantClue))StoryJournal.Record(beat.grantClue);
            PlayerData.MarkDiscoverableVisibilityTriggered(BeatKey(track,beat)+":complete");
        }
        return changed;
    }
    // Only source 14 optional linger line may be skipped as the player leaves.
    public static bool SkipPipLinger(ConversationTrack track,ConversationBeat beat)
    {
        if(track==null||beat==null||track.id!="pip-correspondence"||beat.id!="pip-reply")return false;
        int i=FirstUnread(track,beat);
        if(i<0||i>=beat.lines.Length||beat.lines[i].id!="05")return false;
        PlayerData.MarkDiscoverableVisibilityTriggered("pip-reply-linger-skipped");
        if(FirstUnread(track,beat)!=beat.lines.Length)return false;
        PlayerData.MarkDiscoverableVisibilityTriggered(BeatKey(track,beat)+":complete");
        return true;
    }
    private static bool HasItem(string id)=>string.IsNullOrWhiteSpace(id)||PlayerData.HasInventoryItem(id);
    private static bool HasFlag(string id)=>string.IsNullOrWhiteSpace(id)||PlayerData.HasTriggeredDiscoverableVisibility(id);
    private static bool LineEligible(ConversationLine line)=>line!=null&&HasFlag(line.requiredFlag)&&
        (string.IsNullOrWhiteSpace(line.excludedFlag)||!PlayerData.HasTriggeredDiscoverableVisibility(line.excludedFlag));
}
