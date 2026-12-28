using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Original scenic acting for Pip source 13-15. Props are
/// noncolliding, not game rewards or combat projectiles.</summary>
public sealed class Draft3PipLetterStage : MonoBehaviour
{
    PersistentConversation talk;
    SpriteRenderer actor,arrow,letter,card,ball,flower,upperPortal,lowerPortal,halfA,halfB;
    readonly List<UnityEngine.Object> generated=new();
    string beat,line;float age;
    public bool TiedLetter {get;private set;}
    public bool CardShown {get;private set;}
    public bool FlowerFell {get;private set;}
    public bool PortalShotPlayed {get;private set;}
    public bool LingerReady=>beat=="pip-reply"&&line=="05"&&age>=3f;
    public bool HideLinger(string b,string l)=>b=="pip-reply"&&l=="05"&&!LingerReady;
    static float Minimum(string b,string l)
    {
        if(b=="pip-first-letter")return l=="01"?.9f:l=="06"?.6f:0;
        if(b=="pip-reply")return l=="04"?1.25f:l=="05"?3f:0;
        if(b=="pip-practical-education")return l=="03"||l=="03h"?1.65f:l=="07"?.65f:0;
        return 0;
    }
    public bool CanAdvance(string b,string l)=>Minimum(b,l)==0||b==beat&&l==line&&age>=Minimum(b,l);
    static Color C(string hex){ColorUtility.TryParseHtmlString(hex,out var c);return c;}
    static bool Oval(int x,int y,float cx,float cy,float rx,float ry)=>Mathf.Pow((x-cx)/rx,2)+Mathf.Pow((y-cy)/ry,2)<=1;
    Sprite Make(string name,int w,int h,Func<int,int,Color> pixel)
    {
        var tex=new Texture2D(w,h,TextureFormat.RGBA32,false){name=name,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)tex.SetPixel(x,y,pixel(x,y));tex.Apply();
        var s=Sprite.Create(tex,new Rect(0,0,w,h),new Vector2(.5f,.5f),32);s.name=name;generated.Add(s);generated.Add(tex);return s;
    }
    SpriteRenderer Prop(string name,Sprite sprite)
    {var g=new GameObject(name);g.transform.SetParent(transform,false);var r=g.AddComponent<SpriteRenderer>();r.sprite=sprite;r.sortingLayerName="Ground Structure";r.sortingOrder=18;r.enabled=false;return r;}
    void Start()
    {
        talk=GetComponent<PersistentConversation>();actor=GetComponentInChildren<SpriteRenderer>();
        if(talk==null||actor==null){enabled=false;return;}
        arrow=Prop("Pip's original letter arrow",Make("Arrow with gold shaft",48,10,(x,y)=>x>=6&&x<=41&&(y==4||y==5)?C("#C3A47E"):x>=41&&Mathf.Abs(y-4)<=47-x?C("#E6E3D4"):x<=8&&Mathf.Abs(y-4)<=4-x/3?C("#BD6053"):Color.clear));
        var paper=Make("Pip correspondence parchment",32,22,(x,y)=>x>0&&x<31&&y>0&&y<21?(x==1||y==1?C("#A18C68"):(y==6||y==11||y==15)&&x>4&&x<26?C("#6B5D4F"):C("#F2E1BE")):Color.clear);
        letter=Prop("Letter winds around Hob's spiked ball",paper);card=Prop("HOW WAS MY AIM? pinned inside Pip's hat",paper);
        var iron=Make("Original spiked iron letter ball",36,36,(x,y)=>{float d=Vector2.Distance(new Vector2(x,y),new Vector2(18,18));if(d<=12)return y>18?C("#6C8890"):C("#394753");if(d<=17&&((x+y)%11<3||(x-y+36)%11<3))return C("#A8A9A0");return Color.clear;});
        ball=Prop("Hob's letter ball",iron);
        flower=Prop("Pressed yellow flower",Make("Original pressed yellow flower",24,32,(x,y)=>{
            if(y<18&&Mathf.Abs(x-(9+y/5))<=1)return C("#798C48");
            if(Oval(x,y,11,22,4,8)||Oval(x,y,10,22,9,4)||Oval(x,y,15,23,3,5))return Oval(x,y,11,22,2,2)?C("#A97832"):C("#F6D26B");
            if(Oval(x,y,6,10,4,2))return C("#8AA758");return Color.clear;}));
        var ring=Make("Original portal rim",40,24,(x,y)=>Oval(x,y,20,12,19,11)&&!Oval(x,y,20,12,16,8)?C("#74D4D1"):Oval(x,y,20,12,16,8)?new Color(.12f,.22f,.30f,.65f):Color.clear);
        upperPortal=Prop("Hob upper portal",ring);lowerPortal=Prop("Hob lower portal",ring);
        var shard=Make("Split scenic iron ball",18,36,(x,y)=>Oval(x,y,17,18,16,13)?C("#71818B"):Color.clear);
        halfA=Prop("Falling ball left half",shard);halfB=Prop("Falling ball right half",shard);halfB.flipX=true;
    }
    void At(SpriteRenderer r,Vector3 p,float w,float h,float angle=0)
    {if(r==null)return;r.enabled=true;r.transform.position=p;r.transform.rotation=Quaternion.Euler(0,0,angle);var z=r.sprite.bounds.size;var parent=r.transform.parent.lossyScale;r.transform.localScale=new Vector3(w/(z.x*Mathf.Abs(parent.x)),h/(z.y*Mathf.Abs(parent.y)),1);}
    void HideAll(){foreach(var r in new[]{arrow,letter,card,ball,flower,upperPortal,lowerPortal,halfA,halfB})if(r!=null)r.enabled=false;}
    void Update()
    {
        if(talk==null||actor==null)return;string b=talk.ActiveBeatId,l=talk.ActiveLineId;
        if(b!=beat||l!=line){beat=b;line=l;age=0;}else age+=Time.deltaTime;
        HideAll();if(b==null||l==null)return;Vector3 p=actor.bounds.center;Vector3 lap=p+new Vector3(.64f,-.44f,0);
        if(b=="pip-first-letter")
        {
            At(arrow,lap+new Vector3(.28f,0,0),1.18f,.25f,12);float t=l=="01"?Mathf.Clamp01(age/.8f):1;
            At(letter,lap+new Vector3(.14f,.59f*(1-t)+.06f,0),.45f,.31f,15);if(t>=1)TiedLetter=true;
            if(l=="05"||l=="06"){At(card,p+new Vector3(.29f,.87f,0),.52f,.35f,-12);if(l=="06"&&age>=.55f)CardShown=true;}
        }
        if(b=="pip-reply")
        {
            At(ball,lap,.8f,.8f);float unroll=l=="04"?Mathf.Clamp01(age/.8f):l=="04b"||l=="05"?1:0;
            At(letter,lap+new Vector3(.56f*unroll,.07f+.17f*unroll,0),.6f,.32f,Mathf.Lerp(-22,5,unroll));
            float fall=l=="04"?Mathf.Clamp01((age-.45f)/.65f):l=="04b"||l=="05"?1:0;
            if(fall>0){At(flower,Vector3.Lerp(lap+new Vector3(.58f,.28f,0),p+new Vector3(1.1f,-.93f,0),fall),.34f,.46f,fall*85);if(fall>=1)FlowerFell=true;}
        }
        if(b=="pip-practical-education")
        {
            At(card,p+new Vector3(.29f,.87f,0),.45f,.3f,l=="07"?Mathf.Lerp(-30,-7,Mathf.Clamp01(age/.6f)):-7);
            if(l=="03"||l=="03h")
            {
                At(upperPortal,p+new Vector3(.7f,2.05f,0),.95f,.5f);At(lowerPortal,p+new Vector3(1.45f,-.45f,0),.95f,.5f);
                if(age<.75f){At(arrow,Vector3.Lerp(p+new Vector3(.7f,.0f,0),p+new Vector3(.7f,2.05f,0),age/.75f),1.04f,.23f,90);At(ball,p+new Vector3(1.45f,2.25f-age,0),.72f,.72f);}
                else if(age<1.12f){float t=(age-.75f)/.37f;At(arrow,p+new Vector3(1.45f,-.4f+t*1.6f,0),1.04f,.23f,90);At(ball,p+new Vector3(1.45f,1.5f-t*.3f,0),.72f,.72f);}
                else{float t=Mathf.Clamp01((age-1.12f)/.53f);At(halfA,p+new Vector3(1.45f-.65f*t,1.2f-1.8f*t,0),.34f,.72f,-40*t);At(halfB,p+new Vector3(1.45f+.65f*t,1.2f-1.8f*t,0),.34f,.72f,40*t);if(t>=.95f)PortalShotPlayed=true;}
            }
        }
    }
    void OnDisable()=>HideAll();
    void OnDestroy(){foreach(var obj in generated)if(obj!=null)Destroy(obj);}
}
