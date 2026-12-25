using TMPro;
using UnityEngine;

/// <summary>The old mail cage only awakens when its receiver catches a genuine rising Second Wind burst.</summary>
[RequireComponent(typeof(Collider2D))]
public sealed class AirmailGantryLatch:MonoBehaviour
{
    public const string Item="AirmailGantryLift";
    public GameObject lift;
    public TextMeshPro status;
    public bool Latched=>PlayerData.HasInventoryItem(Item);
    void OnEnable()=>Refresh();
    void OnTriggerEnter2D(Collider2D c)=>Receive(c);
    void OnTriggerStay2D(Collider2D c)=>Receive(c);
    void Receive(Collider2D c)
    {
        if(Latched||c==null||Time.timeScale<=0||PlayerData.HP<=0)return;
        var h=c.GetComponentInParent<JonCharacterController>();
        if(h==null||!h.HasSecondWind||!h.IsSecondWindBurst||!PlayerData.TryGrantUniqueInventoryItem(Item))return;
        Refresh();Debug.Log("Airmail gantry receiver caught a genuine Second Wind and released the physical mail cage.");
    }
    void Refresh()
    {
        if(lift!=null)lift.SetActive(Latched);
        if(status!=null)status.text=Latched?"<color=#A7FAE3><b>HIGH MAIL CAGE RELEASED</b></color>\n<size=75%>Ride up to the gantry.</size>":"<color=#CCE7F0><b>HIGH MAIL RECEIVER</b></color>\n<size=75%>Jump left, Dash, then Dash again through the frame.</size>";
    }
}
