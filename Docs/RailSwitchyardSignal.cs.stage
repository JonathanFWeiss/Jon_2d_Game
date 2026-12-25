using TMPro;
using UnityEngine;

/// <summary>Read-only route indicator: distinguishes the saved request from
/// the carriage's actual current, depot-committed journey.</summary>
public sealed class RailSwitchyardSignal : MonoBehaviour
{
    public const string RouteItem="HarvestSwitchyardHighRail";
    public const string ReturnItem="HarvestSwitchyardReturn";
    public MovingPlatform2D carriage;
    public TextMeshPro label;
    public SpriteRenderer[] lowRail,highRail;
    bool previousRequest,previousActive,initialized;
    public bool RequestedHigh=>PlayerData.HasInventoryItem(RouteItem);
    public bool ActiveHigh=>carriage!=null&&carriage.HighForkCommitted;
    void Update()
    {
        bool request=RequestedHigh,active=ActiveHigh;
        if(initialized&&request==previousRequest&&active==previousActive)return;
        previousRequest=request;previousActive=active;initialized=true;
        Color live=new Color(.88f,.63f,.30f,.9f),cold=new Color(.30f,.48f,.49f,.45f);
        foreach(var r in lowRail??System.Array.Empty<SpriteRenderer>())if(r!=null)r.color=active?cold:live;
        foreach(var r in highRail??System.Array.Empty<SpriteRenderer>())if(r!=null)r.color=active?live:cold;
        if(label!=null)label.text=active?"<color=#F5D089><b>HIGH RAIL ACTIVE</b></color>\n<size=76%>Carriage serves the upper receiver.</size>":request?"<color=#F5D089><b>HIGH RAIL QUEUED</b></color>\n<size=76%>Current journey finishes; switch engages at depot.</size>":"<color=#F5D089><b>LOW RAIL ACTIVE</b></color>\n<size=76%>Ride to the switch house.</size>";
    }
}
