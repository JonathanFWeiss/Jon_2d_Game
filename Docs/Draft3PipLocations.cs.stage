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
                    Vector3 shift=new Vector3(-67.4f,2.2f,0)-old.transform.position;
                    old.transform.position+=shift;if(label!=null)label.transform.position+=shift;
                }
            }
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
        actor.transform.position=scene==Yeast?new Vector3(-69.1f,2.2f,0):new Vector3(-74.0f,4.2f,0);
        var sprite=actor.AddComponent<SpriteRenderer>();sprite.sprite=source.pip;
        sprite.sortingLayerName="Ground Structure";sprite.sortingOrder=3;
        float scale=2.4f/source.pip.bounds.size.y;actor.transform.localScale=new Vector3(scale,scale,1);
        var talk=actor.AddComponent<PersistentConversation>();talk.ConfigureInactive(Track,scene==Battlements?2.6f:2.5f);
        var title=new GameObject("Pip name");title.transform.SetParent(actor.transform,false);
        title.transform.localPosition=new Vector3(0,2.15f/scale,0);title.transform.localScale=Vector3.one/scale;
        var sample=FindAnyObjectByType<TextMeshPro>();var text=title.AddComponent<TextMeshPro>();text.font=sample!=null&&sample.font!=null?sample.font:TMP_Settings.defaultFontAsset;if(sample!=null)text.fontSharedMaterial=sample.fontSharedMaterial;text.text="PIP";text.fontSize=4.1f;
        text.color=new Color(.95f,.78f,.48f);text.alignment=TextAlignmentOptions.Center;
        text.rectTransform.sizeDelta=new Vector2(8,2);var labelRenderer=title.GetComponent<MeshRenderer>();labelRenderer.sortingLayerName="Foreground";labelRenderer.sortingOrder=2;
        actor.SetActive(true);
    }

    // Original, noncolliding masonry oven. Deliberately drawn behind the actor and checkpoint.
    Texture2D ovenTexture;Sprite ovenSprite;
    void BuildOven()
    {
        const int w=80,h=88;ovenTexture=new Texture2D(w,h,TextureFormat.RGBA32,false){name="Original warm garrison rest oven",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        Color Clear=Color.clear;Color dark=new Color(.15f,.12f,.11f),brick=new Color(.36f,.25f,.17f),rim=new Color(.62f,.43f,.23f),glow=new Color(.90f,.42f,.11f);
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)
        {
            float dx=x-39.5f,dy=y-49;bool house=x>=6&&x<=73&&y>=4&&y<=49||dy>=0&&dx*dx+dy*dy<=34*34;
            bool arch=Mathf.Abs(dx)<=20&&y>=11&&y<=42||y>42&&dx*dx+(y-42)*(y-42)<=400;
            Color c=Clear;
            if(house){
                if(arch){c=dark;if(y<25&&Mathf.Abs(dx)<13){float fire=(Mathf.Sin(x*.53f)*.5f+.5f)*7+14;c=y<fire?Color.Lerp(glow,rim,(x+y)%7/7f):dark;}}
                else {int offset=(y/9)%2==0?0:8;bool mortar=y%9==0||(x+offset)%17==0;c=mortar?dark:Color.Lerp(brick,rim,((x*11+y*7)%13)/42f);}
                if((y>=12&&y<=16||y>=40&&y<=42)&&Mathf.Abs(dx)<22)c=rim;
            }
            if(y>=6&&y<=10&&x>=2&&x<=77)c=rim;
            ovenTexture.SetPixel(x,y,c);
        }
        ovenTexture.Apply();
        ovenSprite=Sprite.Create(ovenTexture,new Rect(0,0,w,h),new Vector2(.5f,.5f),27);
        var r=gameObject.AddComponent<SpriteRenderer>();r.sprite=ovenSprite;r.sortingLayerName="Ground Structure";r.sortingOrder=-1;
    }
    void OnDestroy(){if(ovenSprite!=null)Destroy(ovenSprite);if(ovenTexture!=null)Destroy(ovenTexture);}
}
