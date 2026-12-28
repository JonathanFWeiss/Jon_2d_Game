using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>Draft 3 source 06a scenic acting at the original watch. Only
/// renderer presentation, no collision, reward, choice or save mutation.</summary>
public sealed class Draft3WatchStaging:MonoBehaviour
{
    public BrindleRoofWatchState state;
    PersistentConversation talk;
    SpriteRenderer portal,head,watch,clock,receipt,report,hand,rule;
    TextMeshPro clockText,timetable,reportText;
    readonly List<UnityEngine.Object> generated=new();
    string line;
    float age;
    public bool PortalVisible=>portal!=null&&portal.enabled&&head.enabled;
    public bool TimetableVisible=>timetable!=null&&timetable.enabled;
    public bool HelmetTurned{get;private set;}
    public bool RubbingShown{get;private set;}
    public bool WatchWound{get;private set;}
    public bool ReportRuled{get;private set;}
    static float Min(string l)=>l switch{"01"=>.75f,"02"=>.85f,"07"=>1.1f,"08"=>.75f,"11"=>.85f,"16"=>.85f,_=>0};
    public bool CanAdvance(string b,string l)=>b!="terms-of-surrender"||Min(l)==0||l==line&&age>=Min(l);
    void Start()
    {
        talk=GetComponent<PersistentConversation>();
        if(state==null||state.captain==null){enabled=false;return;}
        var src=state.captain.art.sprite;
        // Original character art top section only. No new hostile actor.
        var r=src.rect;var crop=new Rect(r.x,r.y+r.height*.50f,r.width,r.height*.50f);
        var s=Sprite.Create(src.texture,crop,new Vector2(.5f,.5f),src.pixelsPerUnit);generated.Add(s);
        portal=Place("Eye-level original portal",Make("portal",56,65,(x,y)=>{
            if(!E(x,y,27,32,26,31))return Color.clear;
            if(!E(x,y,27,32,22,26))return ((x+y)%8==0)?C("#E0C18A"):C("#6DABA9");
            if(!E(x,y,27,32,18,22))return C("#335A64");return C("#121F30");
        }),2.7f,1.95f,4);
        head=Place("Brindle helmet through portal",s,2.7f,1.95f,5);
        head.transform.localScale=Vector3.one*(1.75f/Mathf.Max(.01f,s.bounds.size.y));
        var watchSprite=state.watchProp.GetComponentInChildren<SpriteRenderer>(true)?.sprite;
        watch=Place("Held original watch",watchSprite,-.8f,.6f,8);if(watchSprite!=null)watch.transform.localScale=Vector3.one*(.78f/Mathf.Max(.01f,watchSprite.bounds.size.y));
        var parchment=Make("watch and report paper",73,34,(x,y)=>{
            if(x<1||x>71||y<1||y>32)return Color.clear;
            if(x<4||x>68||y<4||y>29)return C("#8D7352");
            return ((x+y)%19==0)?C("#D9C69E"):C("#E8D8B1");
        });
        var face=Make("mill clock face",32,32,(x,y)=>{
            if(!E(x,y,15,15,15,15))return Color.clear;
            if(!E(x,y,15,15,12,12))return C("#987044");
            var v=new Vector2(x-15,y-15);float a=48*Mathf.Deg2Rad,b=124*Mathf.Deg2Rad;var m=new Vector2(Mathf.Sin(a),Mathf.Cos(a));var h=new Vector2(Mathf.Sin(b),Mathf.Cos(b));if(Vector2.Dot(v,m)>=0&&Vector2.Dot(v,m)<=11&&Mathf.Abs(v.x*m.y-v.y*m.x)<.85f||Vector2.Dot(v,h)>=0&&Vector2.Dot(v,h)<=7&&Mathf.Abs(v.x*h.y-v.y*h.x)<1.1f)return C("#503B34");
            return C("#E1C99E");
        });
        var grip=Make("scenic hand",19,15,(x,y)=>{
            bool palm=E(x,y,9,6,7,5),finger=y>=8&&y<=13&&x>=4&&x<=14&&(x-4)%4<3,thumb=E(x,y,3,8,2,3);
            if(!(palm||finger||thumb))return Color.clear;
            return y<3||x<=3?C("#704632"):C("#D1A56F");
        });
        clock=Place("Mill clock",face,4.8f,2.6f,4);
        clockText=Label("Clock time 4.08","4.08",4.8f,1.4f,3.2f,C("#F0D399"));
        receipt=Place("Two-column timetable inside watch",parchment,-1.85f,2.65f,6);
        timetable=Label("Watch timetable","EAST MILL   4.10\nBOTH SIDES", -1.85f,2.60f,3.3f,C("#352D29"));
        report=Place("Officer report",parchment,0.2f,1.6f,6);
        reportText=Label("Officer report name","ROBIN",.2f,1.75f,3.25f,C("#352D29"));
        hand=Place("Scenic hand turns helmet / winds crown",grip,2.2f,1.85f,8);
        rule=Place("Neat report rule",Make("ink ruled line",40,2,(x,y)=>C("#42352C")),.2f,1.35f,9);
        Hide();
    }
    void LateUpdate()
    {
        if(talk==null||portal==null||Time.timeScale<=0)return;
        if(talk.ActiveLineId!=line){line=talk.ActiveLineId;age=0;}
        age+=Time.deltaTime;Hide();
        if(!state.WatchAvailable)return;
        var n=int.TryParse(line,out int parsed)?parsed:0;
        portal.enabled=true;head.enabled=true;
        float show=n==1?Mathf.Clamp01(age/.55f):1;
        head.transform.localPosition=new Vector3(2.7f+.35f*(1-show),1.95f,0);
        head.transform.localRotation=Quaternion.Euler(0,0,-8);
        head.color=new Color(1,1,1,show);
        portal.transform.localScale=new Vector3(.88f+.12f*show,.75f+.25f*show,1);
        clock.enabled=true;clockText.enabled=true;
        var ground=state.watchProp.GetComponentInChildren<SpriteRenderer>(true);
        if(ground!=null)ground.enabled=n==0||n==1;
        if(n>=2&&n<=10){watch.enabled=true;watch.transform.localPosition=new Vector3(-.75f,.5f,0);watch.transform.localRotation=Quaternion.identity;}
        if(n==2||n>=8&&n<=10){float q=n==2?Mathf.Clamp01(age/.65f):1;receipt.enabled=true;timetable.enabled=true;receipt.transform.localScale=new Vector3(.3f+.7f*q,1,1);timetable.color=new Color(.21f,.18f,.16f,q);if(n>=8){hand.enabled=true;hand.transform.localPosition=new Vector3(-2.7f+1.65f*Mathf.PingPong(age*2.8f,1),2.42f,0);hand.transform.localRotation=Quaternion.Euler(0,0,25);RubbingShown|=age>.5f;}}
        if(n==7){float q=Mathf.Clamp01(age/.8f);head.transform.localRotation=Quaternion.Euler(0,0,Mathf.Lerp(-8,28,q));hand.enabled=true;hand.transform.localPosition=new Vector3(2.15f,1.8f+.42f*q,0);HelmetTurned|=q>.95f;}
        if(n==11){watch.enabled=true;watch.transform.localPosition=new Vector3(1.95f,.65f,0);watch.transform.localRotation=Quaternion.Euler(0,0,12*Mathf.Sin(age*14));hand.enabled=true;hand.transform.localPosition=new Vector3(2.15f,.85f+.13f*Mathf.Sin(age*14),0);WatchWound|=age>.65f;}
        if(n>=12){report.enabled=true;reportText.enabled=true;}
        if(n==16){float q=Mathf.Clamp01(age/.7f);rule.enabled=true;rule.transform.localScale=new Vector3(q,1,1);rule.transform.localPosition=new Vector3(.2f-(1-q)*1.1f,1.32f,0);ReportRuled|=q>.95f;}
    }
    void Hide(){foreach(var s in new[]{portal,head,watch,clock,receipt,report,hand,rule})if(s!=null)s.enabled=false;foreach(var t in new[]{clockText,timetable,reportText})if(t!=null)t.enabled=false;}
    SpriteRenderer Place(string name,Sprite sprite,float x,float y,int order){var g=new GameObject(name);g.transform.SetParent(transform,false);g.transform.localPosition=new Vector3(x,y,0);var s=g.AddComponent<SpriteRenderer>();s.sprite=sprite;s.sortingLayerName="Ground Structure";s.sortingOrder=order;s.enabled=false;return s;}
    TextMeshPro Label(string name,string text,float x,float y,float size,Color color){var g=new GameObject(name);g.transform.SetParent(transform,false);g.transform.localPosition=new Vector3(x,y,0);var t=g.AddComponent<TextMeshPro>();t.text=text;t.color=color;t.fontSize=size;t.alignment=TextAlignmentOptions.Center;t.rectTransform.sizeDelta=new Vector2(5,1.3f);t.GetComponent<MeshRenderer>().sortingLayerName="Ground Structure";t.GetComponent<MeshRenderer>().sortingOrder=8;t.enabled=false;return t;}
    Sprite Make(string name,int w,int h,Func<int,int,Color> color){var t=new Texture2D(w,h,TextureFormat.RGBA32,false){name=name,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};var data=new Color[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++)data[y*w+x]=color(x,y);t.SetPixels(data);t.Apply(false,true);var s=Sprite.Create(t,new Rect(0,0,w,h),new Vector2(.5f,.5f),16);generated.Add(s);generated.Add(t);return s;}
    static bool E(int x,int y,int cx,int cy,int rx,int ry)=>Mathf.Pow((x-cx)/(float)rx,2)+Mathf.Pow((y-cy)/(float)ry,2)<=1;
    static Color C(string hex){ColorUtility.TryParseHtmlString(hex,out Color c);return c;}
    void OnDisable(){Hide();}
    void OnDestroy(){foreach(var a in generated)if(a!=null)Destroy(a);}
}

