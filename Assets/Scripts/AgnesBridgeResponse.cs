using TMPro;
using UnityEngine;

/// <summary>Physical response to the one-time Millhand scratch in Agnes's talk.
/// The bridge is scenery on the existing safe crossing; no collision geometry changes.</summary>
public sealed class AgnesBridgeResponse : MonoBehaviour
{
    [SerializeField] private Transform body;
    [SerializeField] private TextMeshPro nameLabel;
    private Vector3 restingPosition;
    private Quaternion restingRotation;
    private bool scratched, named;
    private float reactionRemaining;
    private readonly SpriteRenderer[] sugar=new SpriteRenderer[14];
    private Sprite sugarArt;
    private Texture2D sugarPixels;
    private Vector3 sugarOrigin;
    public bool SugarEmitted {get;private set;}
    public int VisibleSugarCount { get {int n=0;foreach(var s in sugar)if(s!=null&&s.enabled)n++;return n;} }
    public bool HasReacted=>scratched;
    public bool IsReacting=>reactionRemaining>0;

    private void OnEnable()
    {
        if(body!=null){restingPosition=body.localPosition;restingRotation=body.localRotation;}
        scratched=PlayerData.HasTriggeredDiscoverableVisibility("agnes-chain-scratched");
        named=PlayerData.HasTriggeredDiscoverableVisibility("agnes-name-known");
        UpdateName();
    }
    private void Update()
    {
        bool nowNamed=PlayerData.HasTriggeredDiscoverableVisibility("agnes-name-known");
        if(nowNamed!=named){named=nowNamed;UpdateName();}
        if(!scratched&&PlayerData.HasTriggeredDiscoverableVisibility("agnes-chain-scratched"))
        {scratched=true;reactionRemaining=1.4f;BeginSugar();Debug.Log("Agnes relaxes after the Millhand pull; ancient sugar falls.");}
        if(body==null||reactionRemaining<=0)return;
        reactionRemaining=Mathf.Max(0,reactionRemaining-Time.deltaTime);
        float elapsed=1.4f-reactionRemaining;
        float wave=Mathf.Sin(elapsed*14f)*(reactionRemaining/1.4f);
        body.localPosition=restingPosition+new Vector3(0,Mathf.Abs(wave)*.12f,0);
        body.localRotation=restingRotation*Quaternion.Euler(0,0,wave*1.3f);
        UpdateSugar(elapsed);
        if(reactionRemaining<=0){body.localPosition=restingPosition;body.localRotation=restingRotation;}
    }
    private void BeginSugar()
    {
        if(sugarArt==null)
        {
            sugarPixels=new Texture2D(9,9,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
            for(int y=0;y<9;y++)for(int x=0;x<9;x++)
                sugarPixels.SetPixel(x,y,Mathf.Abs(x-4)+Mathf.Abs(y-4)<=4?(y>4?new Color(1f,.96f,.78f):new Color(.83f,.69f,.43f)):Color.clear);
            sugarPixels.Apply();sugarArt=Sprite.Create(sugarPixels,new Rect(0,0,9,9),new Vector2(.5f,.5f),40);
            for(int i=0;i<sugar.Length;i++)
            {
                var g=new GameObject("Agnes falling ancient sugar "+i);g.transform.SetParent(transform,false);
                sugar[i]=g.AddComponent<SpriteRenderer>();sugar[i].sprite=sugarArt;sugar[i].sortingOrder=20;sugar[i].enabled=false;
            }
        }
        var bank=GameObject.Find("Agnes far bank");
        sugarOrigin=(bank!=null?bank.transform.position:transform.position)+new Vector3(-.30f,.85f,0);
        SugarEmitted=true;
        UpdateSugar(0);
    }
    private void UpdateSugar(float elapsed)
    {
        for(int i=0;i<sugar.Length;i++)
        {
            var s=sugar[i];if(s==null)continue;
            float t=elapsed-i*.022f;
            s.enabled=t>=0&&t<1.05f;
            if(!s.enabled)continue;
            float dx=((i%7)-3)*.19f;
            s.transform.position=sugarOrigin+new Vector3(dx*t,.32f*t-1.6f*t*t,0);
            s.transform.rotation=Quaternion.Euler(0,0,i*43+t*100);
            s.transform.localScale=Vector3.one*(.63f+(i%4)*.16f);
            s.color=new Color(1,1,1,Mathf.Clamp01((1.05f-t)*4));
        }
    }
    private void OnDestroy(){if(sugarArt!=null)Destroy(sugarArt);if(sugarPixels!=null)Destroy(sugarPixels);}
    private void UpdateName()
    {
        if(nameLabel!=null)nameLabel.text=named?"<color=#F3C77A>AGNES</color>":"<color=#F3C77A>THE DRAWBRIDGE</color>";
    }
}
