using TMPro;
using UnityEngine;

/// <summary>A pair of identical physical swimming reservoirs transfer a fixed
/// cross-section of liquid between them. One interpolation factor drives both
/// water objects and their colliders; no fake waterline or player teleport.
/// The deliberate Millhand action and earned summit passage remain separate.</summary>
public sealed class SyrupEqualizationChamber : MonoBehaviour
{
    public const string TransferItem="SyrupEqualizationTransfer";
    public const string StableItem="SyrupEqualizationStable";
    public const string PassageItem="SyrupEqualizationReturn";
    public GameObject westWater,eastWater;
    public Transform westRim,eastRim;
    public MovingPlatform2D westLowDeck,eastLowDeck;
    public TextMeshPro statusLabel;
    public float width=28f,bottom=-4f,westCenter=-52f,eastCenter=6f;
    public float highTop=14f,lowTop=2f,transferSeconds=5.5f;
    public float TransferProgress {get;private set;}
    public float WestSurface=>Mathf.Lerp(highTop,lowTop,TransferProgress);
    public float EastSurface=>Mathf.Lerp(lowTop,highTop,TransferProgress);
    public float CombinedHeight=>WestSurface+EastSurface-2*bottom;
    public float CrossSection=>CombinedHeight*width;
    public bool Transferred=>PlayerData.HasInventoryItem(TransferItem);
    public bool AtEquilibrium=>Transferred&&TransferProgress>=.9999f;
    bool ready;
    void Start()
    {
        ready=westWater!=eastWater&&ValidPool(westWater)&&ValidPool(eastWater)&&
            width>0&&Mathf.Abs(westCenter-eastCenter)>width&&highTop>lowTop&&lowTop>bottom&&transferSeconds>0;
        if(!ready){Debug.LogError("Equalization requires two genuine matched swimming triggers and valid dimensions.");enabled=false;return;}
        TransferProgress=Transferred?1:0;Apply();
    }
    static bool ValidPool(GameObject water)
    {
        if(water==null||water.GetComponent<SwimmableWater>()==null)return false;
        var box=water.GetComponent<BoxCollider2D>();
        return box!=null&&box.isTrigger&&box.size==Vector2.one&&box.offset==Vector2.zero&&water.GetComponent<SpriteRenderer>()!=null;
    }
    void Update()
    {
        if(!ready||Time.timeScale<=0)return;
        float target=Transferred?1:0;
        if(!Mathf.Approximately(TransferProgress,target))
        {
            TransferProgress=Mathf.MoveTowards(TransferProgress,target,Time.deltaTime/transferSeconds);
            Apply();
        }
        if(AtEquilibrium&&!PlayerData.HasInventoryItem(StableItem))
        {
            if(PlayerData.TryGrantUniqueInventoryItem(StableItem))Debug.Log("Syrupworks equalization physically settled; separate summit release now eligible.");
            UpdateLabel();
        }
    }
    void Apply()
    {
        ApplyPool(westWater,westRim,westCenter,WestSurface);
        ApplyPool(eastWater,eastRim,eastCenter,EastSurface);
        SetLowDeck(westLowDeck,WestSurface);
        SetLowDeck(eastLowDeck,EastSurface);
        UpdateLabel();
    }
    void SetLowDeck(MovingPlatform2D deck,float surface)
    {
        if(deck==null)return;
        bool low=surface<=lowTop+1.0f;
        if(deck.gameObject.activeSelf!=low)deck.gameObject.SetActive(low);
    }
    void ApplyPool(GameObject water,Transform rim,float center,float surface)
    {
        float height=surface-bottom;
        water.transform.position=new Vector3(center,bottom+height*.5f,water.transform.position.z);
        water.transform.localScale=new Vector3(width,height,1);
        if(!water.activeSelf)water.SetActive(true);
        if(rim!=null){rim.position=new Vector3(center,surface,rim.position.z);if(!rim.gameObject.activeSelf)rim.gameObject.SetActive(true);}
    }
    void UpdateLabel()
    {
        if(statusLabel==null)return;
        statusLabel.text=$"<color=#F3C77A>WEST {WestSurface-bottom:F1}   |   EAST {EastSurface-bottom:F1}</color>\n<size=76%>"+
            (AtEquilibrium?"Equalized. East well is full.":Transferred?"Liquid transferring — wait for the new waterline.":"Millhand: open the balance manifold.")+"</size>";
    }
}

