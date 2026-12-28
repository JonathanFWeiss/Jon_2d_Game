using UnityEngine;

/// <summary>Source 09: original scenic spur moves from bridge to Robin's pocket.
/// No new collision, item grant, or movement constraint.</summary>
public sealed class Draft3AgnesSpurStage : MonoBehaviour
{
    PersistentConversation talk;
    JonCharacterController hero;
    SpriteRenderer spur;
    Texture2D pixels;
    Sprite art;
    float age;
    bool active;
    public bool Pocketed {get;private set;}
    public bool CanAdvance(string beat,string line)=>beat!="agnes-name"||line!="01"||Pocketed;
    void Start()
    {
        talk=GetComponent<PersistentConversation>();
        pixels=new Texture2D(17,17,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
        for(int y=0;y<17;y++)for(int x=0;x<17;x++)
        {
            float d=Vector2.Distance(new Vector2(x,y),new Vector2(6,8));
            bool ring=d>=3&&d<=5&&x<10; bool neck=x>=9&&x<=12&&y>=7&&y<=9;
            bool star=Vector2.Distance(new Vector2(x,y),new Vector2(13,8))<=2.3f||x==13&&y>=4&&y<=12||y==8&&x>=9&&x<=16;
            pixels.SetPixel(x,y,ring||neck||star?(y>=8?new Color(.92f,.82f,.56f):new Color(.43f,.31f,.22f)):Color.clear);
        }
        pixels.Apply();art=Sprite.Create(pixels,new Rect(0,0,17,17),new Vector2(.5f,.5f),40);
        var prop=new GameObject("Agnes source 09 recovered spur");prop.transform.SetParent(transform,false);
        spur=prop.AddComponent<SpriteRenderer>();spur.sprite=art;spur.sortingOrder=18;spur.enabled=false;
    }
    void Update()
    {
        if(talk==null||spur==null)return;
        bool line=talk.ActiveBeatId=="agnes-name"&&talk.ActiveLineId=="01";
        if(!line){active=false;spur.enabled=false;return;}
        if(Pocketed)return;if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null)return;
        if(!active){active=true;age=0;}
        age+=Time.deltaTime;
        var from=hero.transform.position+new Vector3(-.36f,-.63f,0);
        var pocket=hero.transform.position+new Vector3(-.19f,.12f,0);
        float t=Mathf.SmoothStep(0,1,Mathf.Clamp01(age/.82f));
        spur.transform.position=Vector3.Lerp(from,pocket,t)+Vector3.up*(Mathf.Sin(t*Mathf.PI)*.35f);
        spur.transform.rotation=Quaternion.Euler(0,0,Mathf.Lerp(-30,45,t));spur.enabled=age<.95f;
        if(age>=.95f){Pocketed=true;spur.enabled=false;Debug.Log("Agnes source 09: recovered spur visibly pocketed.");}
    }
    void OnDestroy(){if(art!=null)Destroy(art);if(pixels!=null)Destroy(pixels);}
}
