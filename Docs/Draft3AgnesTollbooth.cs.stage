using UnityEngine;
/// <summary>Original noncolliding wooden relief tollbooth; Hob's actor is visible in the hatch.</summary>
public sealed class Draft3AgnesTollbooth:MonoBehaviour
{
    Texture2D pixels;Sprite art;
    void Start()
    {
        const int w=64,h=78;
        pixels=new Texture2D(w,h,TextureFormat.RGBA32,false){name="Original relief tollbooth",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        Color umber=new Color(.19f,.12f,.075f),wood=new Color(.50f,.30f,.14f),gold=new Color(.73f,.49f,.22f);
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)
        {
            float dx=Mathf.Abs(x-31.5f);bool body=x>=7&&x<=56&&y>=3&&y<=62;
            bool roof=y>=62&&y<=75&&dx<=32f-(y-62)*1.9f;
            bool window=x>=15&&x<=48&&y>=25&&y<=51;
            Color c=Color.clear;
            if(body&&!window){float n=((x*23+y*17)%11)/45f;c=(x%9==0||y%15==0)?umber:Color.Lerp(wood,gold,n);if(x<=10||x>=53||y<=7)c=umber;}
            if(body&&window&&(x<=17||x>=46||y<=27||y>=49))c=gold;
            if(roof)c=y%5==0?umber:Color.Lerp(umber,gold,.45f+((x+y)%6)*.04f);
            if(y>=19&&y<=23&&x>=3&&x<=60)c=gold;
            pixels.SetPixel(x,y,c);
        }
        pixels.Apply();art=Sprite.Create(pixels,new Rect(0,0,w,h),new Vector2(.5f,.5f),28);
        var booth=new GameObject("Actual Hob relief tollbooth");booth.transform.SetParent(transform,false);booth.transform.localPosition=new Vector3(0,.30f,0);
        var r=booth.AddComponent<SpriteRenderer>();r.sprite=art;r.sortingLayerName="Ground Structure";r.sortingOrder=2;
    }
    void OnDestroy(){if(art!=null)Destroy(art);if(pixels!=null)Destroy(pixels);}
}
