using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Original scenic-only source-07 behavior; no sound is generated,
/// no notes are inferred, and the authored cart animation remains authoritative.</summary>
public sealed class Draft3CollectorStaging:MonoBehaviour
{
    public CleanPlateScene scene;
    SpriteRenderer art,hand,helper;
    readonly List<SpriteRenderer> glints=new();
    readonly List<UnityEngine.Object> assets=new();
    Vector3 rest,scale;
    string line;
    float age;
    public bool Turned{get;private set;}
    public int VisualPhrases{get;private set;}
    public bool HandTucked{get;private set;}
    static float Min(string l)=>l switch{"01"=>1.65f,"07"=>.65f,"09"=>1.35f,_=>0};
    public bool CanAdvance(string b,string l)=>b!="a-clean-plate"||Min(l)==0||line==l&&age>=Min(l);
    void Start()
    {
        art=GetComponentInChildren<SpriteRenderer>(true);if(art==null||scene==null){enabled=false;return;}
        rest=art.transform.localPosition;scale=art.transform.localScale;
        var glove=Make("original leather gloved hand",32,23,(x,y)=>{
            bool palm=E(x,y,17,8,13,7),finger=x>=5&&x<=26&&y>=12&&y<=21&&(x-5)%6<4,thumb=E(x,y,5,12,4,5);
            if(!(palm||finger||thumb))return Color.clear;
            if(y<4||x<5)return C("#2D2525");
            return ((x+y)%7==0)?C("#80665B"):C("#544441");
        });
        var glint=Make("silent spoken phrase glint",9,11,(x,y)=>Mathf.Abs(x-4)+Mathf.Abs(y-5)<=4?C("#D6C5A0"):Color.clear);
        hand=Prop("Gloved hand emerges from cart",glove,7);
        helper=Prop("Collector tucks hand",glove,8);
        for(int i=0;i<6;i++)glints.Add(Prop("Visible phrasing cue "+(i+1),glint,7));
        Hide();
    }
    void LateUpdate()
    {
        if(art==null||scene==null||scene.conversation==null||Time.timeScale<=0)return;
        if(scene.conversation.ActiveLineId!=line){line=scene.conversation.ActiveLineId;age=0;}
        age+=Time.deltaTime;Hide();
        // Kneeling/leaning pose is visual only and remains anchored at foot level.
        float stand=line=="01"?Mathf.Clamp01((age-1.0f)/.45f):line==null?0:1;
        art.transform.localScale=new Vector3(scale.x,scale.y*Mathf.Lerp(.77f,1,stand),scale.z);
        art.transform.localPosition=rest+Vector3.down*(1-stand)*.27f;
        art.transform.localRotation=Quaternion.Euler(0,0,Mathf.Lerp(11,0,stand));
        art.flipX=stand<.6f;
        if(line=="01")
        {
            Turned|=stand>.95f;
            var hero=FindAnyObjectByType<JonCharacterController>();
            for(int i=0;i<6;i++)
            {
                float t=age-i*.20f;if(t<0)continue;
                VisualPhrases=Mathf.Max(VisualPhrases,i+1);if(t>.65f)continue;
                var s=glints[i];s.enabled=true;s.transform.position=(i==5&&hero!=null?hero.transform.position:transform.position+Vector3.right*.25f)+new Vector3(i<5?i*.12f:0,1.45f+t*.55f,0);s.color=new Color(1,1,1,1-t/.65f);
            }
        }
        if(line=="07")art.transform.localRotation=Quaternion.Euler(0,0,7*Mathf.Sin(Mathf.Clamp01(age/.65f)*Mathf.PI));
        if(line=="09")
        {
            float q=Mathf.Clamp01(age/.6f),back=Mathf.Clamp01((age-.65f)/.56f),reach=q*(1-back);
            var c=scene.cart.transform.position;
            hand.enabled=true;hand.transform.position=c+new Vector3(-.8f-1.0f*reach,.30f,0);hand.transform.localRotation=Quaternion.Euler(0,0,-70);
            helper.enabled=age>.52f&&back<1;helper.transform.position=hand.transform.position+new Vector3(-.25f,.2f,0);helper.transform.localRotation=Quaternion.Euler(0,0,50);
            hand.color=new Color(1,1,1,1-back);HandTucked|=back>.95f;
        }
    }
    void Hide(){if(hand!=null)hand.enabled=false;if(helper!=null)helper.enabled=false;foreach(var g in glints)g.enabled=false;}
    SpriteRenderer Prop(string name,Sprite sprite,int order){var g=new GameObject(name);g.transform.SetParent(transform,false);var s=g.AddComponent<SpriteRenderer>();s.sprite=sprite;s.sortingLayerName="Ground Structure";s.sortingOrder=order;s.enabled=false;return s;}
    Sprite Make(string name,int w,int h,Func<int,int,Color> color){var t=new Texture2D(w,h,TextureFormat.RGBA32,false){name=name,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};var data=new Color[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++)data[y*w+x]=color(x,y);t.SetPixels(data);t.Apply(false,true);var s=Sprite.Create(t,new Rect(0,0,w,h),new Vector2(.5f,.5f),24);assets.Add(s);assets.Add(t);return s;}
    static bool E(int x,int y,int cx,int cy,int rx,int ry)=>Mathf.Pow((x-cx)/(float)rx,2)+Mathf.Pow((y-cy)/(float)ry,2)<=1;
    static Color C(string hex){ColorUtility.TryParseHtmlString(hex,out Color c);return c;}
    void OnDisable(){Hide();if(art!=null){art.transform.localPosition=rest;art.transform.localScale=scale;art.transform.localRotation=Quaternion.identity;art.flipX=false;}}
    void OnDestroy(){foreach(var a in assets)if(a!=null)Destroy(a);}
}
