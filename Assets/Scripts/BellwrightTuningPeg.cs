using TMPro;
using UnityEngine;

/// <summary>A real attack target with one tracked hit per tuning cycle. It is
/// deliberately not an EnemyBase, so a tuning strike never inflates Bestiary.
/// Wrong targets keep HP unchanged and therefore cannot be farmed for energy.</summary>
[RequireComponent(typeof(Rigidbody2D),typeof(BoxCollider2D))]
public sealed class BellwrightTuningPeg:MonoBehaviour
{
    public GarrisonBellwright guardian;
    public int index;
    public SpriteRenderer art;
    public TextMeshPro label;
    public int hp{get;private set;}=1;
    public void ResetPeg(){hp=1;}
    public void TakeDamage(int amount){if(amount>0&&hp>0&&guardian!=null&&guardian.TryTune(index)){hp=0;guardian.RefreshPegs();}}
    public void Present(bool tuning,bool ready,bool tuned,bool defeated)
    {
        var box=GetComponent<BoxCollider2D>();if(box!=null)box.enabled=tuning;
        Color color=ready?new Color(.56f,1,.82f):tuned?new Color(.51f,.76f,.60f):new Color(.59f,.57f,.52f);if(art!=null)art.color=color;
        if(label!=null)label.text=defeated?"<color=#A7FAE3>ORDERS SILENCED</color>":tuned?"<color=#A7FAE3>TUNED</color>":index==0?(ready?"<color=#A7FAE3>UPPER TUNING PEG</color>\n<size=76%>Up + sword / upward slash</size>":"<color=#B9A78D>UPPER TUNING PEG</color>\n<size=76%>Wait for green</size>"):(ready?"<color=#A7FAE3>LOWER TUNING PEG</color>\n<size=76%>Strike with sword</size>":"<color=#B9A78D>LOWER TUNING PEG</color>\n<size=76%>Wait for green</size>");
    }
}
