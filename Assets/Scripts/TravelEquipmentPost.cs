using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Physical merchant shelf. Preview first, commit on a distinct second
/// input while nearby; walking away or opening a menu cancels the quote.</summary>
public sealed class TravelEquipmentPost:MonoBehaviour
{
    public string itemId;
    public TextMeshPro statusLabel;
    public SpriteRenderer stock;
    public float radius=2.15f;
    public TravelEquipment.Offer Offer=>TravelEquipment.Get(itemId);
    public bool Purchased=>TravelEquipment.Owned(itemId);
    public bool Previewing=>previewUntil>Time.unscaledTime;
    private float previewUntil;
    private JonCharacterController hero;
    private string lastText;
    void OnEnable(){previewUntil=0;Refresh();}
    void Update()
    {
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();
        bool near=hero!=null&&Vector2.Distance(hero.transform.position,transform.position)<=radius;
        if(!near||Time.timeScale<=0||PlayerData.HP<=0||Purchased||Offer==null){previewUntil=0;Refresh();return;}
        if(PlayerData.Coins<Offer.Cost)previewUntil=0;
        var interact=InputSystem.actions?.FindAction("Interact",false);
        if(interact!=null&&interact.enabled&&interact.WasPressedThisFrame()&&PlayerData.Coins>=Offer.Cost)
        {
            if(!Previewing)previewUntil=Time.unscaledTime+8f;
            else
            {
                previewUntil=0;
                if(PlayerData.TryPurchaseTravelEquipment(itemId))
                {
                    if(PlayerSaveSystem.HasActiveSlot)PlayerSaveSystem.TrySaveActiveSlot();
                    Debug.Log("Travel equipment purchased: "+Offer.Name+" for "+Offer.Cost+" coins.");
                }
            }
        }
        Refresh();
    }
    void Refresh()
    {
        if(Offer==null)return;
        if(stock!=null)stock.enabled=!Purchased;
        if(statusLabel==null)return;
        string state=Purchased?"<color=#A0E2BA>ISSUED • permanently owned</color>":PlayerData.Coins<Offer.Cost?"<color=#F0C478>Need "+(Offer.Cost-PlayerData.Coins)+" more coins</color>":Previewing?"<color=#B9F4D9>E / north again: confirm purchase</color>":"<color=#CAE6D4>E / north: preview purchase</color>";
        string value=$"<color=#F3C77A><b>{Offer.Name.ToUpperInvariant()}</b></color>\n<size=76%>{Offer.Effect}</size>\n<size=72%>{(Purchased?"":Offer.Cost+" coins | ")}{state}</size>";
        if(value==lastText)return;lastText=value;statusLabel.text=value;
    }
}
