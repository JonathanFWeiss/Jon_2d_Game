using TMPro;
using UnityEngine;

/// <summary>A real rising-burst receiver. Possession of the flight harness is
/// insufficient: the hero must physically pass through while Second Wind is active.</summary>
[RequireComponent(typeof(Collider2D))]
public sealed class WindspanBurstReceiver : MonoBehaviour
{
    public const string LatchItemName = "WindspanLatch";
    [SerializeField] private GameObject shutter;
    [SerializeField] private SpriteRenderer[] indicators;
    [SerializeField] private TextMeshPro statusLabel;

    public bool IsLatched => PlayerData.HasInventoryItem(LatchItemName);

    private void OnEnable() => Refresh();
    private void OnTriggerEnter2D(Collider2D other)=>TryReceive(other);
    private void OnTriggerStay2D(Collider2D other)=>TryReceive(other);

    private void TryReceive(Collider2D other)
    {
        if(IsLatched||other==null||Time.timeScale<=0||PlayerData.HP<=0)return;
        var hero=other.GetComponentInParent<JonCharacterController>();
        if(hero==null||!hero.HasSecondWind||!hero.IsSecondWindBurst)return;
        if(!PlayerData.TryGrantUniqueInventoryItem(LatchItemName))return;
        Refresh();
        Debug.Log("Windspan receiver opened by an actual Second Wind burst.");
    }

    private void Refresh()
    {
        if(shutter!=null)shutter.SetActive(!IsLatched);
        if(indicators!=null)foreach(var light in indicators)
            if(light!=null)light.color=IsLatched?new Color(.70f,1f,.85f):new Color(.23f,.86f,.94f);
        if(statusLabel!=null)statusLabel.text=IsLatched?
            "<color=#A7FAE3><b>WINDSPAN LATCH OPEN</b></color>":
            "<color=#A7FAE3><b>BURST RECEIVER</b></color>\n<size=76%>Dash again in midair through the frame.</size>";
    }
}

