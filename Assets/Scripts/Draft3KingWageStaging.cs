using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>Second wage source 08 original scenic props. Actual inventory,
/// contract acceptance and the existing seven-crown pickup remain distinct.</summary>
public sealed class Draft3KingWageStaging:MonoBehaviour
{
    PersistentConversation talk;
    readonly List<UnityEngine.Object> assets=new();
    readonly List<SpriteRenderer> crowns=new();
    SpriteRenderer desk,portrait,warrant,quill,stopHand,sand;
    TextMeshPro nameText;
    string line;
    float age,crownScale;
    public bool CrownsUniform=>VisibleCrowns==7&&crowns.TrueForAll(r=>Mathf.Abs(Mathf.Max(r.bounds.size.x,r.bounds.size.y)-CoinPickup.VisualDiameter)<.02f);
    public int VisibleCrowns=>crowns.FindAll(c=>c.enabled).Count;
    public bool PortraitPresented{get;private set;}
    public bool BlankSignedWarrant{get;private set;}
    public bool NameWrittenAndSanded{get;private set;}
    static float Min(string l)=>l switch{"01"=>1.25f,"09"=>.85f,"13"=>1.05f,"16"=>1.4f,_=>0};
    public bool CanAdvance(string b,string l)=>b!="the-second-wage"||Min(l)==0||line==l&&age>=Min(l);
    void Start()
    {
        talk=GetComponent<PersistentConversation>();
        var wood=Make("king's desk",82,33,(x,y)=>{
            if(y>=19&&x>=1&&x<=80)return y>=28?C("#A78150"):y>=25?C("#695039"):C("#4C372D");
            if(y<19&&(x>=7&&x<=14||x>=67&&x<=74))return C("#534034");
            return Color.clear;
        });
        var portraitArt=Make("Julian portrait - one blue sprinkle",52,71,(x,y)=>{
            if(x<2||x>49||y<2||y>68)return Color.clear;
            if(x<6||x>45||y<6||y>64)return (x+y)%9==0?C("#AA884D"):C("#73532C");
            if(x<8||x>43||y<8||y>62)return C("#C2A66C");
            bool donut=E(x,y,26,36,17,20)&&!E(x,y,26,36,6,8);
            if(y>=52&&y<=60&&x>=30&&x<=39&&Mathf.Abs(x-(30+(y-52)))<=1)return C("#589CDA");
            if(donut){if(y>=46)return C("#DFA35E");if((x==17||x==35)&&y>=35&&y<=37)return C("#403129");if(y==26&&x>=21&&x<=31)return C("#8D5431");return ((x+y)%7==0)?C("#E7B36D"):C("#BA7946");}
            return y>=9?C("#34485A"):C("#314054");
        });
        var paper=Make("blank-name royal warrant",78,43,(x,y)=>{
            if(x<1||x>76||y<1||y>41)return Color.clear;
            if(x<3||y<3)return C("#9C825F");
            if(E(x,y,62,9,6,6))return C("#9F4941");
            if(y==30&&x>=12&&x<=66||y==25&&x>=12&&x<=55||y==11&&x>=8&&x<=35)return C("#8D795A");
            return ((x+y)%21==0)?C("#D6C19A"):C("#E4D3AF");
        });
        var feather=Make("royal signing quill",27,31,(x,y)=>{
            if(Mathf.Abs(x-(y*.7f+1))<1.2f)return C("#554D44");
            if(y>=10&&E(x,y,17,21,7,9)&&x>=y*.55f-1)return C("#EADEB8");
            return Color.clear;
        });
        var handArt=Make("King's interrupted hand",24,19,(x,y)=>{
            if(!E(x,y,12,7,10,6)&&!(x>=5&&x<=19&&y>=11&&y<=17&&(x-5)%4<3))return Color.clear;
            return y<3?C("#7B5332"):C("#CCA568");
        });
        var sandArt=Make("drying ink sand",31,10,(x,y)=>(x*13+y*3)%8==0&&y<9?C("#D7B574"):Color.clear);
        var coinArt=Make("scenic crown coin",18,18,(x,y)=>{
            if(!E(x,y,8,8,8,8))return Color.clear;
            if(!E(x,y,8,8,6,6))return C("#9D6F29");
            if(y>=6&&y<=11&&x>=4&&x<=12&&(y==6||y==11&&(x==4||x==8||x==12)))return C("#F6D17A");
            return C("#CE9B44");
        });
        desk=Place("Scenic royal desk",wood,2.7f,1.4f,-1);
        portrait=Place("Julian single-blue-sprinkle portrait",portraitArt,2.5f,3.0f,5);
        portrait.transform.localScale=Vector3.one*.85f;
        warrant=Place("Royal warrant blank for grave",paper,2.7f,2.55f,6);
        quill=Place("Signing quill",feather,2.2f,2.9f,7);
        stopHand=Place("King hesitates and reaches",handArt,1.25f,2.5f,7);
        sand=Place("Sand drying ink",sandArt,2.65f,2.15f,8);
        var text=new GameObject("JULIAN warrant name");text.transform.SetParent(transform,false);text.transform.localPosition=new Vector3(2.6f,2.5f-transform.position.y,0);
        nameText=text.AddComponent<TextMeshPro>();nameText.text="JULIAN";nameText.fontSize=2.6f;nameText.alignment=TextAlignmentOptions.Center;nameText.color=C("#473528");nameText.rectTransform.sizeDelta=new Vector2(3,1);nameText.GetComponent<MeshRenderer>().sortingLayerName="Ground Structure";nameText.GetComponent<MeshRenderer>().sortingOrder=8;
        var reward=FindAnyObjectByType<KingSecondWageReveal>();var original=reward!=null&&reward.coin!=null?reward.coin.GetComponent<SpriteRenderer>()?.sprite:null;
        if(original!=null&&string.Equals(original.name,"Coin",StringComparison.OrdinalIgnoreCase))coinArt=original;
        crownScale=CoinPickup.VisualDiameter/Mathf.Max(coinArt.bounds.size.x,coinArt.bounds.size.y);
        for(int i=0;i<7;i++){var c=Place("Scenic crown "+(i+1),coinArt,1.3f+(i%4)*.67f,2.0f+(i/4)*.59f,6);c.transform.localScale=Vector3.one*crownScale;crowns.Add(c);}
        Hide();
    }
    void LateUpdate()
    {
        if(talk==null||desk==null||Time.timeScale<=0)return;
        if(talk.ActiveBeatId!="the-second-wage"){Hide();line=null;age=0;return;}
        if(talk.ActiveLineId!=line){line=talk.ActiveLineId;age=0;}
        age+=Time.deltaTime;Hide();
        int n=int.TryParse(line,out int value)?value:0;
        desk.enabled=true;
        if(n==1)
        {
            int count=age<.9f?Mathf.Clamp(Mathf.FloorToInt(age*10)+1,0,6):7;
            for(int i=0;i<count;i++){crowns[i].enabled=true;crowns[i].transform.localScale=Vector3.one*(crownScale*(i==6?Mathf.Clamp01((age-.9f)*6):1));}
        }
        if(n>=9&&n<13){portrait.enabled=true;float q=n==9?Mathf.Clamp01(age/.65f):1;portrait.transform.position=new Vector3(transform.position.x+2.5f,3+.6f*(1-q),0);portrait.transform.localRotation=Quaternion.Euler(0,0,-12*(1-q));PortraitPresented|=q>.95f;}
        if(n>=13)
        {
            warrant.enabled=true;
            if(n==13){quill.enabled=true;quill.transform.position=new Vector3(transform.position.x+2.0f+Mathf.PingPong(age*2,1.2f),2.75f,0);BlankSignedWarrant|=age>.8f;}
            if(n==16){nameText.enabled=age>.35f;quill.enabled=age<.65f;quill.transform.position=new Vector3(transform.position.x+2.05f+Mathf.Clamp01(age/.55f)*1.35f,2.8f,0);stopHand.enabled=age>=.5f&&age<1.05f;stopHand.transform.position=new Vector3(transform.position.x+1.3f+.3f*Mathf.Sin(age*5),2.5f,0);sand.enabled=age>=.9f;sand.color=new Color(1,1,1,Mathf.Clamp01(1-(age-.9f)*.7f));NameWrittenAndSanded|=age>=1.25f;}
        }
    }
    void Hide(){foreach(var s in new[]{desk,portrait,warrant,quill,stopHand,sand})if(s!=null)s.enabled=false;foreach(var c in crowns)c.enabled=false;if(nameText!=null)nameText.enabled=false;}
    SpriteRenderer Place(string name,Sprite sprite,float x,float y,int order){var g=new GameObject(name);g.transform.SetParent(transform,false);g.transform.position=new Vector3(transform.position.x+x,y,0);var s=g.AddComponent<SpriteRenderer>();s.sprite=sprite;s.sortingLayerName="Ground Structure";s.sortingOrder=order;s.enabled=false;return s;}
    Sprite Make(string name,int w,int h,Func<int,int,Color> color){var t=new Texture2D(w,h,TextureFormat.RGBA32,false){name=name,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};var data=new Color[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++)data[y*w+x]=color(x,y);t.SetPixels(data);t.Apply(false,true);var s=Sprite.Create(t,new Rect(0,0,w,h),new Vector2(.5f,.5f),20);assets.Add(s);assets.Add(t);return s;}
    static bool E(int x,int y,int cx,int cy,int rx,int ry)=>Mathf.Pow((x-cx)/(float)rx,2)+Mathf.Pow((y-cy)/(float)ry,2)<=1;
    static Color C(string hex){ColorUtility.TryParseHtmlString(hex,out Color c);return c;}
    void OnDisable(){Hide();}
    void OnDestroy(){foreach(var a in assets)if(a!=null)Destroy(a);}
}

