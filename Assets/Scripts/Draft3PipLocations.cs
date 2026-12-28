using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Draft 3 optional correspondence travels with Pip; existing checkpoints
/// and ledges are used without new collision, recovery or saved-slot changes.</summary>
public sealed class Draft3PipLocations : MonoBehaviour
{
    public const string Track="pip-correspondence", First="pip-first-letter", Reply="pip-reply", Roof="pip-practical-education";
    public const string FirstRest="draft3-pip-garrison-oven-rest", ReplyRest="draft3-pip-yeast-oven-rest";
    const string Garrison="Castle6", Yeast="YeastRestOven", Battlements="CastleGarrisonBattlements";
    static string Complete(string beat)=>"conversation:"+Track+":"+beat+":complete";
    public static bool Eligible(string beat,Func<string,bool> flag)
    {
        if(!flag(Draft3StoryRoute.Acre))return false;
        switch(beat){case First:return flag(FirstRest);case Reply:return flag(Complete(First))&&flag(ReplyRest);
            case Roof:return flag(Complete(Reply));default:return false;}
    }
    // Called by the existing rest trigger even when a revisited checkpoint is already the saved anchor.
    public static void OnRest(Checkpoint rest)
    {
        if(!Draft3StoryRoute.Enabled||rest==null||!rest.RestoresHealth||!PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Acre))return;
        string scene=rest.gameObject.scene.name;
        string grant=scene==Garrison?FirstRest:scene==Yeast&&PlayerData.HasTriggeredDiscoverableVisibility(Complete(First))?ReplyRest:null;
        if(grant!=null&&PlayerData.MarkDiscoverableVisibilityTriggered(grant))Debug.Log("Draft3 Pip actual rest: "+grant);
    }
    public static string BeatAt(string scene)=>scene==Garrison?First:scene==Yeast?Reply:scene==Battlements?Roof:null;
    public static bool Fits(string scene,string beat)=>beat!=null&&BeatAt(scene)==beat;
    public static bool FloorApproach(string scene,Vector2 actor,Vector2 player)
        =>scene!=Battlements||Mathf.Abs(actor.y-player.y)<1.05f;

    public static void Install()
    {
        if(!Draft3StoryRoute.Enabled)return;
        string scene=SceneManager.GetActiveScene().name;
        if(scene!=Garrison&&scene!=Yeast&&scene!=Battlements)return;
        bool acre=PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Acre);
        bool first=PlayerData.HasTriggeredDiscoverableVisibility(Complete(First));
        bool reply=PlayerData.HasTriggeredDiscoverableVisibility(Complete(Reply));
        bool roof=PlayerData.HasTriggeredDiscoverableVisibility(Complete(Roof));
        if(scene==Garrison)
        {
            if(!acre)return; // maintain the original contract-era scenic cast
            var old=GameObject.Find("Pip the archer");var label=GameObject.Find("Pip name");
            if(old!=null)
            {
                if(first){old.SetActive(false);if(label!=null)label.SetActive(false);}
                else
                {
                    Vector3 shift=new Vector3(-69.3f,2.2f,0)-old.transform.position;
                    old.transform.position+=shift;if(label!=null)label.transform.position+=shift;
                }
            }
            var welcome=GameObject.Find("Garrison welcome")?.GetComponent<TextMeshPro>();if(welcome!=null)welcome.text="<color=#F3C77A><b>DONUT GARRISON</b></color>\n<size=80%>The King is east.</size>";
            var restSign=GameObject.Find("Rest station sign")?.GetComponent<TextMeshPro>();if(restSign!=null)restSign.text="<color=#D4E7DE>Garrison rest oven</color>\n<size=80%>Checkpoint and full health</size>";
            // The visual rest oven sits behind the existing single garrison checkpoint.
            if(GameObject.Find("Garrison rest oven (scenic)")==null)
            {
                var decor=new GameObject("Garrison rest oven (scenic)");decor.transform.position=new Vector3(-71.1f,3.08f,0);
                decor.AddComponent<Draft3PipLocations>().BuildOven();
            }
            return;
        }
        if(!acre||scene==Yeast&&(!first||reply)||scene==Battlements&&(!reply||roof))return;
        var p=Resources.Load<GameObject>("Draft3OpeningCinematic");
        var source=p!=null?p.GetComponent<Draft3OpeningCinematic>():null;
        if(source==null||source.pip==null){Debug.LogError("Draft3 Pip location original art missing");return;}
        var actor=new GameObject("Pip the archer");actor.SetActive(false);
        // Yeast: west floor, away from Spore Hollows door (-65.8). Roof: first ledge -75..-69 at top y3.
        actor.transform.position=scene==Yeast?new Vector3(-68.4f,2.2f,0):new Vector3(-74.0f,4.2f,0);
        var sprite=actor.AddComponent<SpriteRenderer>();sprite.sprite=source.pip;
        sprite.sortingLayerName="Ground Structure";sprite.sortingOrder=3;
        float scale=2.4f/source.pip.bounds.size.y;actor.transform.localScale=new Vector3(scale,scale,1);
        var talk=actor.AddComponent<PersistentConversation>();talk.ConfigureInactive(Track,scene==Battlements?2.6f:2.5f);
        var title=new GameObject("Pip name");title.transform.SetParent(actor.transform,false);
        title.transform.localPosition=new Vector3(0,(scene==Yeast?2.65f:2.15f)/scale,0);title.transform.localScale=Vector3.one/scale;
        var sample=FindAnyObjectByType<TextMeshPro>();var text=title.AddComponent<TextMeshPro>();text.font=sample!=null&&sample.font!=null?sample.font:TMP_Settings.defaultFontAsset;if(sample!=null)text.fontSharedMaterial=sample.fontSharedMaterial;text.text="PIP";text.fontSize=4.1f;
        text.color=new Color(.95f,.78f,.48f);text.alignment=TextAlignmentOptions.Center;
        text.rectTransform.sizeDelta=new Vector2(8,2);var labelRenderer=title.GetComponent<MeshRenderer>();labelRenderer.sortingLayerName="Foreground";labelRenderer.sortingOrder=2;
        actor.SetActive(true);
    }

    // Original, noncolliding masonry oven. Deliberately drawn behind the actor and checkpoint.
    Texture2D ovenTexture;Sprite ovenSprite;
    void BuildOven()
    {
        const int w=92,h=96;ovenTexture=new Texture2D(w,h,TextureFormat.RGBA32,false){name="Original warm garrison rest oven",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        Color dark=new Color(.085f,.075f,.065f),shadow=new Color(.19f,.13f,.085f),brick=new Color(.39f,.26f,.15f),
            copper=new Color(.68f,.42f,.19f),hot=new Color(1f,.62f,.15f),ember=new Color(.60f,.13f,.035f),iron=new Color(.20f,.20f,.18f);
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)
        {
            float dx=x-45.5f,dy=y-50,archY=y-41;
            bool house=x>=8&&x<=83&&y>=5&&y<=50||dy>=0&&dx*dx+dy*dy<=38*38;
            bool opening=Mathf.Abs(dx)<=21&&y>=12&&y<=41||archY>=0&&dx*dx+archY*archY<=21*21;
            bool outerArch=Mathf.Abs(dx)<=26&&y>=8&&y<=41||archY>=0&&dx*dx+archY*archY<=26*26;
            float noise=((x*73+y*29+x*y*3)%19)/19f;
            Color c=Color.clear;
            if(house)
            {
                if(opening)
                {
                    float radiance=Mathf.Max(0,1f-Vector2.Distance(new Vector2(x,y),new Vector2(45,17))/29f);
                    c=Color.Lerp(dark,shadow,radiance*.65f);
                    if(y<28&&Mathf.Abs(dx)<18)
                    {
                        float flame=13+9*Mathf.Pow(Mathf.Max(0,Mathf.Sin(x*.47f)),2)+4*Mathf.Sin(x*.87f);
                        if(y<flame)c=Color.Lerp(ember,hot,Mathf.Clamp01((flame-y)/11f+noise*.18f));
                        if(y<15&&(x+y)%5==0)c=hot;
                    }
                }
                else if(outerArch)
                {
                    bool bevel=x<=22||y>=62;c=Color.Lerp(iron,copper,bevel?.68f:.29f);
                    if((x+y)%13==0)c=Color.Lerp(c,hot,.25f);
                    if(y%17==0&&Mathf.Abs(dx)>=23)c=iron;
                }
                else
                {
                    int row=y/10,offset=(row%2)*9,col=(x+offset)/18;bool mortar=y%10==0||(x+offset)%18==0;
                    float block=((row*13+col*7)%11)/11f,light=Mathf.Clamp01(.78f-x/145f+noise*.18f);
                    c=mortar?shadow:Color.Lerp(shadow,brick,light*.7f+block*.2f);
                    if(y%10==9&&!mortar)c=Color.Lerp(c,copper,.22f);
                    if(dx*dx+dy*dy>35*35&&dy>0)c=Color.Lerp(c,dark,.35f);
                }
            }
            if(y>=5&&y<=9&&x>=3&&x<=88)c=y==9?copper:Color.Lerp(iron,shadow,(x%8)/8f);
            if(y>=79&&y<=94&&x>=36&&x<=55){c=y%7==0?iron:Color.Lerp(shadow,copper,(56-x)/48f);if(x<=38||x>=54)c=iron;}
            if((x==26||x==65)&&(y==13||y==34||y==51))c=hot;
            ovenTexture.SetPixel(x,y,c);
        }
        ovenTexture.Apply();
        ovenSprite=Sprite.Create(ovenTexture,new Rect(0,0,w,h),new Vector2(.5f,.5f),31);
        var r=gameObject.AddComponent<SpriteRenderer>();r.sprite=ovenSprite;r.sortingLayerName="Ground Structure";r.sortingOrder=-1;
    }
    void OnDestroy(){if(ovenSprite!=null)Destroy(ovenSprite);if(ovenTexture!=null)Destroy(ovenTexture);}
}
