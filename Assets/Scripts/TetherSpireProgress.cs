using TMPro;
using UnityEngine;

/// <summary>Distinct from the original Windspan latch: this actual burst opens
/// the spire's observation balcony, while the return permit still needs a real lever.</summary>
[RequireComponent(typeof(Collider2D))]
public sealed class TetherSpireProgress:MonoBehaviour
{
    public const string LatchItem="TetherSpireBurst";
    public const string PassageItem="TetherSpireReturn";
    public GameObject shutter;
    public TextMeshPro status;
    public bool Latched=>PlayerData.HasInventoryItem(LatchItem);
    void OnEnable()=>Refresh();
    void OnTriggerEnter2D(Collider2D c)=>Receive(c);
    void OnTriggerStay2D(Collider2D c)=>Receive(c);
    void Receive(Collider2D c)
    {
        if(Latched||c==null||Time.timeScale<=0||PlayerData.HP<=0)return;var h=c.GetComponentInParent<JonCharacterController>();
        if(h==null||!h.HasSecondWind||!h.IsSecondWindBurst||!PlayerData.TryGrantUniqueInventoryItem(LatchItem))return;Refresh();Debug.Log("Tether Spire receiver caught a genuine rising Second Wind burst.");
    }
    void Refresh(){if(shutter!=null)shutter.SetActive(!Latched);if(status!=null)status.text=Latched?"<color=#B9F4D9><b>OBSERVATORY LATCH OPEN</b></color>":"<color=#B9F4D9><b>WIND-VANE RECEIVER</b></color>\n<size=76%>Jump, Dash, then Dash again through the frame.</size>";}
}
