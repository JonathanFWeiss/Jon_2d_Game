using System.Collections.Generic;
using UnityEngine;

/// <summary>Original scenic source 11 chalk acting and G4 paper-ticket transfer.
/// No collision, route or reward changes; progression waits for required action.</summary>
public sealed class Draft3AgnesLaterScenicStage : MonoBehaviour
{
    PersistentConversation talk;
    LineRenderer chalkRect;
    SpriteRenderer chalk,ticket;
    readonly List<SpriteRenderer> looseTickets=new();
    Texture2D paperTex,stickTex;Sprite paper,stick;
    Material chalkMaterial;
    string beat,line;float age;
    public bool ChalkDrawn{get;private set;}
    public bool TicketFolded{get;private set;}
    public bool CanAdvance(string b,string l)=>b!="thursday-plans"||l!="01"?b!="whole-row"||l!="07"||TicketFolded:ChalkDrawn;
    static Sprite MakePaper(int w,int h,bool isStick,out Texture2D t)
    {
        t=new Texture2D(w,h,TextureFormat.RGBA32,false){name=isStick?"Original chalk piece":"Original theatre ticket",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            Color c=Color.clear;
            if(x>0&&x<w-1&&y>0&&y<h-1){
                c=isStick?new Color(.88f,.83f,.62f):new Color(.92f,.80f,.51f);
                if(x==1||y==1)c=new Color(.49f,.35f,.17f);
                if(!isStick&&(y==3||y==7)&&x>3&&x<w-4)c=new Color(.45f,.31f,.19f);
                if(!isStick&&x==w-5&&y%2==0)c=new Color(.60f,.38f,.21f);
            }
            t.SetPixel(x,y,c);
        }
        t.Apply();return Sprite.Create(t,new Rect(0,0,w,h),new Vector2(.5f,.5f),32);
    }
    SpriteRenderer Prop(string name,Sprite s)
    {var o=new GameObject(name);o.transform.SetParent(transform,false);var r=o.AddComponent<SpriteRenderer>();r.sprite=s;r.sortingLayerName="Ground Structure";r.sortingOrder=19;r.enabled=false;return r;}
    void Start()
    {
        talk=GetComponent<PersistentConversation>();paper=MakePaper(20,12,false,out paperTex);stick=MakePaper(12,5,true,out stickTex);
        chalk=Prop("Pip's actual chalk",stick);ticket=Prop("Folded Thursday ticket",paper);
        var rect=new GameObject("Pip chalk rectangle on the bank");rect.transform.SetParent(transform,false);chalkRect=rect.AddComponent<LineRenderer>();
        chalkRect.useWorldSpace=true;chalkRect.startWidth=.055f;chalkRect.endWidth=.055f;chalkRect.positionCount=0;
        var shader=Shader.Find("Sprites/Default");if(shader!=null){chalkMaterial=new Material(shader);chalkRect.material=chalkMaterial;}
        chalkRect.startColor=chalkRect.endColor=new Color(.95f,.86f,.63f,.92f);chalkRect.sortingLayerName="Foreground";chalkRect.sortingOrder=2;
        chalkRect.enabled=false;
        for(int i=0;i<8;i++){var r=Prop("Thursday tickets on the rail "+i,paper);looseTickets.Add(r);At(r,transform.position+new Vector3(-1.05f+i*.31f,.82f+(i%3)*.15f,0),.34f,.19f,(i*47)%60-30);}
        foreach(var r in looseTickets)r.enabled=false;
    }
    void At(SpriteRenderer r,Vector3 p,float w,float h,float angle)
    {
        r.enabled=true;r.transform.position=p;r.transform.rotation=Quaternion.Euler(0,0,angle);var s=r.sprite.bounds.size;var parent=r.transform.parent.lossyScale;
        r.transform.localScale=new Vector3(w/(Mathf.Abs(parent.x)*s.x),h/(Mathf.Abs(parent.y)*s.y),1);
    }
    void Update()
    {
        if(talk==null)return;
        if(beat!=talk.ActiveBeatId||line!=talk.ActiveLineId){beat=talk.ActiveBeatId;line=talk.ActiveLineId;age=0;}else age+=Time.deltaTime;
        bool evening=beat=="thursday-plans",front=beat=="whole-row";
        chalk.enabled=false;chalkRect.enabled=false;ticket.enabled=false;
        foreach(var r in looseTickets)r.enabled=front;
        if(evening)
        {
            var center=transform.position+new Vector3(-.5f,-.49f,0);
            Vector3[] corners={center+new Vector3(-.8f,-.25f,0),center+new Vector3(.8f,-.25f,0),center+new Vector3(.8f,.4f,0),center+new Vector3(-.8f,.4f,0),center+new Vector3(-.8f,-.25f,0)};
            float t=line=="01"?Mathf.Clamp01(age/1.3f):1;
            float progress=t*4;int count=Mathf.Min(4,Mathf.FloorToInt(progress));var tip=Vector3.Lerp(corners[count],corners[Mathf.Min(4,count+1)],progress-count);
            chalkRect.enabled=true;chalkRect.positionCount=count+2;
            for(int i=0;i<=count;i++)chalkRect.SetPosition(i,corners[i]);chalkRect.SetPosition(count+1,tip);
            if(t<1)At(chalk,tip+new Vector3(.09f,.04f,0),.20f,.09f,20);
            else ChalkDrawn=true;
        }
        if(front)
        {
            Vector3 rail=transform.position+new Vector3(.05f,.95f,0),hat=transform.position+new Vector3(.28f,.88f,0);
            if(line=="07")
            {
                float f=Mathf.Clamp01(age/1.1f);At(ticket,Vector3.Lerp(rail,hat,Mathf.SmoothStep(0,1,f))+Vector3.up*Mathf.Sin(f*Mathf.PI)*.6f,Mathf.Lerp(.36f,.16f,f),Mathf.Lerp(.19f,.10f,f),-15f);
                if(looseTickets.Count>3)looseTickets[3].enabled=false;
                if(f>=1)TicketFolded=true;
            }
        }
    }
    void OnDestroy(){if(paper!=null)Destroy(paper);if(stick!=null)Destroy(stick);if(paperTex!=null)Destroy(paperTex);if(stickTex!=null)Destroy(stickTex);if(chalkMaterial!=null)Destroy(chalkMaterial);}
}
