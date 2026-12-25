using TMPro;
using UnityEngine;

/// <summary>A worn siege scaffold physically loses support after genuine hero
/// contact. It never hurts directly, and repairs only when the returning deck
/// will not intersect the player. The worked Millhand brace is permanent.</summary>
[RequireComponent(typeof(BoxCollider2D),typeof(Rigidbody2D))]
public sealed class AshenScaffoldDeck:MonoBehaviour
{
    public const string BracedItem="AshParapetsBraced",ReturnItem="AshParapetsReturnPermit";
    public enum DeckPhase { Stable, Warning, Fallen, SafetyHold, Braced }
    public float warningSeconds=1.05f,rebuildSeconds=4f;
    public SpriteRenderer deckArt,signal;
    public TextMeshPro label;
    public DeckPhase Phase{get;private set;}
    public int GenuineContacts{get;private set;}
    public int GenuineFalls{get;private set;}
    public bool IsSolid=>box!=null&&box.enabled;
    public float Remaining=>Mathf.Max(0,Mathf.Max(.01f,Phase==DeckPhase.Warning?warningSeconds:rebuildSeconds)-elapsed);
    BoxCollider2D box;
    JonCharacterController hero;
    Vector3 artStart;
    Color originalArt;
    float elapsed;

    void Awake(){box=GetComponent<BoxCollider2D>();if(deckArt!=null){artStart=deckArt.transform.localPosition;originalArt=deckArt.color;}Phase=DeckPhase.Stable;}
    void OnCollisionStay2D(Collision2D contact)
    {
        if(Phase!=DeckPhase.Stable||PlayerData.HP<=0||PlayerData.HasInventoryItem(BracedItem))return;
        var p=contact.collider.GetComponentInParent<JonCharacterController>();if(p==null||!p.isGrounded)return;
        if(p.transform.position.y<box.bounds.max.y+.45f)return;
        hero=p;Phase=DeckPhase.Warning;elapsed=0;GenuineContacts++;
        Debug.Log("Ashen scaffold true foot contact: "+name);
    }
    bool ReturnClear()
    {
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();
        if(hero==null)return true;
        Vector3 center=transform.TransformPoint(box.offset);
        var size=new Vector3(Mathf.Abs(transform.lossyScale.x)*box.size.x+.15f,Mathf.Abs(transform.lossyScale.y)*box.size.y+.15f,2);
        var volume=new Bounds(center,size);
        foreach(var c in hero.GetComponentsInChildren<Collider2D>())if(c.enabled&&!c.isTrigger&&volume.Intersects(c.bounds))return false;
        return true;
    }
    void Solid(DeckPhase phase){box.enabled=true;Phase=phase;elapsed=0;if(deckArt!=null){deckArt.enabled=true;deckArt.transform.localPosition=artStart;deckArt.transform.localRotation=Quaternion.identity;deckArt.color=originalArt;}}
    void FixedUpdate()
    {
        bool braced=PlayerData.HasInventoryItem(BracedItem);
        if(braced)
        {
            if(Phase==DeckPhase.Braced)return;
            if(box.enabled||ReturnClear())Solid(DeckPhase.Braced);else Phase=DeckPhase.SafetyHold;
            return;
        }
        if(Phase==DeckPhase.Braced){Solid(DeckPhase.Stable);return;}
        elapsed+=Time.fixedDeltaTime;
        if(Phase==DeckPhase.Warning&&elapsed>=warningSeconds){box.enabled=false;Phase=DeckPhase.Fallen;elapsed=0;GenuineFalls++;Debug.Log("Ashen scaffold lost physical support: "+name);}
        else if((Phase==DeckPhase.Fallen&&elapsed>=rebuildSeconds)||Phase==DeckPhase.SafetyHold){if(ReturnClear())Solid(DeckPhase.Stable);else Phase=DeckPhase.SafetyHold;}
    }
    void Update()
    {
        if(deckArt!=null)
        {
            if(Phase==DeckPhase.Warning){float p=Mathf.Clamp01(elapsed/Mathf.Max(.05f,warningSeconds));deckArt.transform.localPosition=artStart+Vector3.down*(p*.075f);deckArt.color=Color.Lerp(originalArt,new Color(1,.55f,.24f),p);}
            else if(Phase==DeckPhase.Fallen||Phase==DeckPhase.SafetyHold){float p=Mathf.Clamp01(elapsed/.45f);deckArt.transform.localPosition=artStart+Vector3.down*(p*1.5f);deckArt.transform.localRotation=Quaternion.Euler(0,0,p*18);deckArt.color=new Color(originalArt.r,originalArt.g,originalArt.b,1-p);deckArt.enabled=p<1;}
        }
        if(signal!=null)signal.color=Phase==DeckPhase.Braced?new Color(.45f,1,.72f):Phase==DeckPhase.Warning?new Color(1,.48f,.12f):Phase==DeckPhase.Stable?new Color(.85f,.68f,.4f):new Color(.35f,.31f,.28f);
        if(label!=null){string t=Phase==DeckPhase.Braced?"BRACED":Phase==DeckPhase.Warning?"GIVING WAY":Phase==DeckPhase.Fallen?"REFORMING":Phase==DeckPhase.SafetyHold?"CLEAR THE DECK":"WORN SCAFFOLD";if(label.text!=t)label.text=t;}
    }
}
