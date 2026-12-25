using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Visible local wind corridors contribute a bounded horizontal velocity
/// only through the ordinary airborne movement path. No teleport or extra impulse.</summary>
public sealed class WindGustField:MonoBehaviour
{
    public const string VaneItem="AirmailVaneReversed",PassageItem="AirmailReturnPermit";
    public float left=-44,right=-29,bottom=8,top=19,speed=5.8f;
    public bool blowsEast=true,alternatingLull;public string reverseItem="";
    public float blowingSeconds=4.8f,lullSeconds=1.5f,phaseOffset;
    public TextMeshPro directionLabel;
    public int AppliedFrames{get;private set;}
    static readonly HashSet<WindGustField> active=new HashSet<WindGustField>();
    static Sprite pixel;
    SpriteRenderer[] particles;string lastLabel;
    public bool Reversed=>!string.IsNullOrEmpty(reverseItem)&&PlayerData.HasInventoryItem(reverseItem);
    public bool Blowing=>!alternatingLull||Mathf.Repeat(Time.time+phaseOffset,blowingSeconds+lullSeconds)<blowingSeconds;
    public float Direction=>(blowsEast?1f:-1f)*(Reversed?-1f:1f);
    public float Velocity=>Blowing?Direction*speed:0;
    public bool Contains(Vector2 p)=>p.x>left&&p.x<right&&p.y>bottom&&p.y<top;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetRegistry()=>active.Clear();
    void OnEnable()=>active.Add(this);
    void OnDisable()=>active.Remove(this);
    void Awake()
    {
        if(pixel==null)pixel=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f),Texture2D.whiteTexture.width);
        particles=new SpriteRenderer[Mathf.Clamp(Mathf.RoundToInt((right-left)*2),20,64)];
        for(int i=0;i<particles.Length;i++)
        {
            var o=new GameObject("Visible crosswind ribbon");o.transform.SetParent(transform,false);o.transform.localScale=new Vector3(.42f+(i%4)*.10f,.075f+(i%3)*.025f,1);var r=o.AddComponent<SpriteRenderer>();r.sprite=pixel;r.sortingLayerName="Foreground";r.sortingOrder=-5;particles[i]=r;
        }
    }
    public static float At(Vector2 p,Scene scene,bool applied=false)
    {
        float v=0;foreach(var f in active)if(f!=null&&f.gameObject.scene==scene&&f.isActiveAndEnabled&&f.Contains(p)){float local=f.Velocity;v+=local;if(applied&&Mathf.Abs(local)>.1f)f.AppliedFrames++;}
        return Mathf.Clamp(v,-7.4f,7.4f);
    }
    void Update()
    {
        string label=Blowing?(Direction>0?"WIND EAST  →":"WIND WEST  ←"):"LULL — WIND RETURNS";
        if(label!=lastLabel){lastLabel=label;if(directionLabel!=null)directionLabel.text="<color=#CCE7F0><b>"+label+"</b></color>\n<size=76%>Airborne current only.</size>";}
        if(particles==null)return;float width=right-left,height=top-bottom;
        for(int i=0;i<particles.Length;i++)
        {
            var r=particles[i];float phase=Mathf.Repeat(i*width/particles.Length+Time.time*Velocity*.8f,width),y=bottom+(i*.618034f%1f)*height+Mathf.Sin(i+Time.time*.85f)*.16f;
            r.transform.position=new Vector3(left+phase,y,0);float fade=Mathf.Clamp01(Mathf.Min(phase,width-phase)/1.8f);r.color=new Color(.75f,.90f,.99f,(Blowing ? .43f : .10f)*fade);
        }
    }
    void OnDrawGizmosSelected(){Gizmos.color=new Color(.5f,.8f,1,.6f);Gizmos.DrawWireCube(new Vector3((left+right)*.5f,(bottom+top)*.5f,0),new Vector3(right-left,top-bottom,.1f));}
}

