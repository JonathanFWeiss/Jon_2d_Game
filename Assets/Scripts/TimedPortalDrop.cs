using UnityEngine;

/// <summary>Reusable fictional portal-drop hazard. Predictable telegraph, visible falling
/// orb with real damage area, and a recovery interval; scaled time freezes on pause.</summary>
public sealed class TimedPortalDrop : MonoBehaviour
{
    public enum DropStage { Quiet, Warning, Falling, Impact }
    [Min(.5f)] public float quietSeconds=2.35f;
    [Min(.5f)] public float warningSeconds=1.05f;
    [Min(.2f)] public float fallSeconds=.65f;
    [Min(.08f)] public float impactSeconds=.22f;
    [Min(0)] public float initialDelay=1f;
    [Min(3f)] public float dropHeight=7f;
    [Min(.4f)] public float hitRadius=.8f;
    public DropStage Stage{get;private set;}
    public float StageRemaining{get;private set;}
    private float startTime;
    private bool hit;
    private JonCharacterController player;
    private SpriteRenderer portal,orb,marker;
    private static Sprite solid,ring,ball;
    private void Awake(){
        if(solid==null)solid=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f),Texture2D.whiteTexture.width);
        if(ring==null)ring=MakePixelSprite(true);if(ball==null)ball=MakePixelSprite(false);
        portal=Visual("Blue portal warning",ring,new Vector3(0,dropHeight,0),new Vector2(2.9f,.9f),5);
        orb=Visual("Falling fantasy orb",ball,new Vector3(0,dropHeight,0),new Vector2(hitRadius*2,hitRadius*2),6);
        marker=Visual("Portal impact warning marker",solid,new Vector3(0,.12f,0),new Vector2(hitRadius*3.2f,.24f),5);
    }
    private static Sprite MakePixelSprite(bool isRing){
        const int size=32;var texture=new Texture2D(size,size,TextureFormat.RGBA32,false);texture.filterMode=FilterMode.Point;
        var pixels=new Color32[size*size];float c=(size-1)*.5f;
        for(int y=0;y<size;y++)for(int x=0;x<size;x++){
            float dx=x-c,dy=y-c,d=Mathf.Sqrt(dx*dx+dy*dy);
            if(isRing){
                if(d>14.6f||d<8f)continue;
                pixels[y*size+x]=d<10.5f?new Color32(104,234,255,255):d<13?new Color32(42,155,235,255):new Color32(40,80,161,230);
            }else{
                if(d>14.5f)continue;
                float light=Mathf.Clamp01((-.65f*dx+.85f*dy+15)/34f);
                pixels[y*size+x]=d>12.5f?new Color32(34,38,55,255):(Color32)Color.Lerp(new Color32(42,44,66,255),new Color32(176,181,194,255),light);
            }
        }
        texture.SetPixels32(pixels);texture.Apply();return Sprite.Create(texture,new Rect(0,0,size,size),new Vector2(.5f,.5f),size);
    }
    private SpriteRenderer Visual(string n,Sprite sprite,Vector3 center,Vector2 size,int order){
        var go=new GameObject(n);go.transform.SetParent(transform,false);go.transform.localPosition=center;
        go.transform.localScale=new Vector3(size.x/sprite.bounds.size.x,size.y/sprite.bounds.size.y,1);
        var r=go.AddComponent<SpriteRenderer>();r.sprite=sprite;r.sortingLayerName="Foreground";r.sortingOrder=order;return r;
    }
    private void OnEnable(){startTime=Time.time+Mathf.Max(0,initialDelay);Stage=DropStage.Quiet;StageRemaining=initialDelay+quietSeconds;hit=false;Refresh();}
    private void Update(){
        if(Time.timeScale<=0)return;
        float q=Mathf.Max(.5f,quietSeconds),w=Mathf.Max(.5f,warningSeconds),f=Mathf.Max(.2f,fallSeconds),i=Mathf.Max(.08f,impactSeconds);
        float elapsed=Time.time-startTime,cycle=elapsed<0?elapsed:Mathf.Repeat(elapsed,q+w+f+i);
        DropStage current=cycle<q?DropStage.Quiet:cycle<q+w?DropStage.Warning:cycle<q+w+f?DropStage.Falling:DropStage.Impact;
        StageRemaining=current==DropStage.Quiet?q-cycle:current==DropStage.Warning?q+w-cycle:current==DropStage.Falling?q+w+f-cycle:q+w+f+i-cycle;
        if(Stage!=current){Stage=current;if(Stage==DropStage.Falling)hit=false;Refresh();}
        if(portal==null||orb==null||marker==null)return;
        if(Stage==DropStage.Warning){
            portal.color=new Color(.75f,.96f,1f,.65f+.25f*Mathf.Sin(Time.time*15f));
            marker.color=new Color(1f,.65f,.16f,.85f+.12f*Mathf.Sin(Time.time*16f));
        }
        if(Stage==DropStage.Falling){
            float t=Mathf.Clamp01((cycle-q-w)/f);orb.transform.localPosition=new Vector3(0,Mathf.Lerp(dropHeight,.5f,t*t+.12f*t*(1-t)),0);
        }else if(Stage==DropStage.Impact)orb.transform.localPosition=new Vector3(0,.5f,0);
        if((Stage!=DropStage.Falling&&Stage!=DropStage.Impact)||hit||PlayerData.HP<=0)return;
        if(player==null)player=FindAnyObjectByType<JonCharacterController>();if(player==null)return;
        Vector2 p=player.transform.position,o=orb.transform.position;
        if(Vector2.Distance(p,o)>hitRadius+ .75f)return;
        int before=PlayerData.HP;PlayerData.RemoveHP(1);
        if(PlayerData.LastCombatHitShielded)hit=true;else if(PlayerData.HP<before){hit=true;var body=player.GetComponent<Rigidbody2D>();if(body!=null)body.AddForce(new Vector2(p.x>=o.x?2.3f:-2.3f,1.8f),ForceMode2D.Impulse);}
    }
    private void Refresh(){
        if(portal==null||orb==null||marker==null)return;
        portal.enabled=Stage==DropStage.Warning||Stage==DropStage.Falling;
        orb.enabled=Stage==DropStage.Falling||Stage==DropStage.Impact;
        marker.color=Stage==DropStage.Quiet?new Color(.34f,.68f,.64f,.45f):Stage==DropStage.Warning?new Color(1f,.62f,.16f,.95f):new Color(.96f,.16f,.13f,.95f);
        portal.color=new Color(.75f,.96f,1f,1);
        if(Stage==DropStage.Warning)orb.transform.localPosition=new Vector3(0,dropHeight,0);
    }
}
