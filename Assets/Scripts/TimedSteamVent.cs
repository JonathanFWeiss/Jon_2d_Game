using UnityEngine;

/// <summary>A small, reusable environmental steam vent. Idle and warning are harmless;
/// active steam can damage the player at most once per burst. Scaled game time freezes it on pause.</summary>
public sealed class TimedSteamVent : MonoBehaviour
{
    public enum VentStage { Quiet, Warning, Active }
    [Min(.3f)] public float quietSeconds=2.0f;
    [Min(.25f)] public float warningSeconds=.9f;
    [Min(.15f)] public float activeSeconds=.65f;
    [Min(0)] public float initialDelay=1.2f;
    [Min(.4f)] public float width=1.55f;
    [Min(1f)] public float height=4.5f;
    public VentStage Stage {get;private set;}
    public float StageRemaining {get;private set;}
    private float startTime;
    private bool hit;
    private JonCharacterController player;
    private SpriteRenderer column,marker;
    private SpriteRenderer[] streaks;
    private static Sprite solid;

    private void Awake()
    {
        if(solid==null)solid=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f),Texture2D.whiteTexture.width);
        column=MakeVisual("Steam forecast column",new Vector3(0,height*.5f,0),new Vector3(width,height,1),3);
        marker=MakeVisual("Steam vent floor marker",new Vector3(0,.12f,0),new Vector3(width,.24f,1),4);
        streaks=new SpriteRenderer[3];
        for(int i=0;i<streaks.Length;i++)streaks[i]=MakeVisual("Steam streak",new Vector3((i-1)*width*.23f,height*.5f,0),new Vector3(width*(i==1?.18f:.11f),height*.93f,1),4);
    }
    private SpriteRenderer MakeVisual(string n,Vector3 local,Vector3 scale,int order)
    {
        var go=new GameObject(n);go.transform.SetParent(transform,false);go.transform.localPosition=local;
        go.transform.localScale=new Vector3(scale.x/solid.bounds.size.x,scale.y/solid.bounds.size.y,1);
        var r=go.AddComponent<SpriteRenderer>();r.sprite=solid;r.sortingLayerName="Foreground";r.sortingOrder=order;return r;
    }
    private void OnEnable()
    {
        startTime=Time.time+Mathf.Max(0,initialDelay);hit=false;Stage=VentStage.Quiet;StageRemaining=initialDelay+quietSeconds;
        RefreshVisuals();
    }
    private void Update()
    {
        if(Time.timeScale<=0)return;
        float q=Mathf.Max(.3f,quietSeconds),w=Mathf.Max(.25f,warningSeconds),a=Mathf.Max(.15f,activeSeconds);
        float elapsed=Time.time-startTime;float cycle=elapsed<0?elapsed:Mathf.Repeat(elapsed,q+w+a);
        VentStage current=cycle<q?VentStage.Quiet:cycle<q+w?VentStage.Warning:VentStage.Active;
        StageRemaining=current==VentStage.Quiet?q-cycle:current==VentStage.Warning?q+w-cycle:q+w+a-cycle;
        if(current!=Stage){Stage=current;if(Stage==VentStage.Active)hit=false;RefreshVisuals();}
        if(Stage==VentStage.Warning&&column!=null)
            column.color=new Color(1f,.58f,.13f,.19f+.08f*Mathf.Sin(Time.time*14f));
        if(Stage!=VentStage.Active||hit||PlayerData.HP<=0)return;
        if(player==null)player=FindAnyObjectByType<JonCharacterController>();if(player==null)return;
        Vector3 p=player.transform.position,basePos=transform.position;
        if(Mathf.Abs(p.x-basePos.x)>width*.5f+.2f||p.y<basePos.y-.1f||p.y>basePos.y+height+.2f)return;
        int before=PlayerData.HP;PlayerData.RemoveHP(1);
        if(PlayerData.LastCombatHitShielded)hit=true;
        else if(PlayerData.HP<before){
            hit=true;var body=player.GetComponent<Rigidbody2D>();if(body!=null)body.AddForce(new Vector2(p.x>=basePos.x?2.8f:-2.8f,1.8f),ForceMode2D.Impulse);
        }
    }
    private void RefreshVisuals()
    {
        if(column==null||marker==null||streaks==null)return;
        column.color=Stage==VentStage.Quiet?new Color(1f,.6f,.2f,0):Stage==VentStage.Warning?new Color(1f,.58f,.13f,.23f):new Color(1f,.85f,.49f,.46f);
        marker.color=Stage==VentStage.Quiet?new Color(.48f,.76f,.65f,.6f):Stage==VentStage.Warning?new Color(1f,.61f,.15f,1):Color.white;
        foreach(var r in streaks)r.color=Stage==VentStage.Active?new Color(1f,.94f,.77f,.78f):Stage==VentStage.Warning?new Color(1f,.63f,.2f,.10f):Color.clear;
    }
}
