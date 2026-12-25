using TMPro;
using UnityEngine;

/// <summary>One physical sword target, not a creature or Bestiary entry. Only the no-Bell route needs it.</summary>
public sealed class ExportBrakeTarget : MonoBehaviour
{
    public int hp=1;
    public ExportHighChainControl control;
    public Collider2D strikeCollider;
    public SpriteRenderer indicator;
    public TextMeshPro label;
    public bool IsBroken=>PlayerData.HasInventoryItem(ExportHighChainControl.BrakeItem);
    private void Start()=>Refresh();
    private void Update()=>Refresh();
    public void TakeDamage(int amount)
    {
        if(amount<=0||IsBroken||control==null||!control.HasPrerequisites||control.Bell)return;
        if(PlayerData.TryGrantUniqueInventoryItem(ExportHighChainControl.BrakeItem)){hp=0;Refresh();Debug.Log("EXPORT BRAKE STRUCK: physical machinery stopped.");}
    }
    private void Refresh()
    {
        hp=IsBroken?0:1;
        bool armed=control!=null&&control.HasPrerequisites&&!control.Bell&&!IsBroken;
        if(strikeCollider!=null)strikeCollider.enabled=armed;
        if(indicator!=null)indicator.color=IsBroken?new Color(.45f,.91f,.62f):armed?new Color(1f,.52f,.26f):new Color(.58f,.65f,.7f);
        if(label!=null)label.text=IsBroken?"BRAKE STOPPED":control!=null&&control.Bell?"LEN HAS THE BELT":"STRIKE BRAKE";
    }
}
