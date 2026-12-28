using UnityEngine;
/// <summary>Original folded paper admiral hat. Noncolliding scenic prop.</summary>
public sealed class Draft3AgnesPaperHat:MonoBehaviour
{
    Texture2D pixels;Sprite art;
    void OnEnable()
    {
        if(art!=null)return;
        const int w=46,h=30;pixels=new Texture2D(w,h,TextureFormat.RGBA32,false){name="Original folded paper admiral hat",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        Color dark=new Color(.48f,.39f,.26f),paper=new Color(.95f,.86f,.64f),shadow=new Color(.74f,.66f,.48f);
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)
        {
            float dx=Mathf.Abs(x-22.5f);bool shape=y>=4&&y<=24&&dx<=22-y*.65f;
            Color c=Color.clear;
            if(shape)c=y<=6||dx>20-y*.65f?dark:(x<22?paper:shadow);
            if(y>=6&&y<=18&&Mathf.Abs(x-23)<1&&shape)c=dark;
            if(y>=7&&y<=10&&shape&&x%6==0)c=shadow;
            pixels.SetPixel(x,y,c);
        }
        pixels.Apply();art=Sprite.Create(pixels,new Rect(0,0,w,h),new Vector2(.5f,.5f),32);
        var r=gameObject.AddComponent<SpriteRenderer>();r.sprite=art;r.sortingLayerName="Ground Structure";r.sortingOrder=22;
        var p=transform.parent!=null?transform.parent.lossyScale:Vector3.one;transform.localScale=new Vector3(1.10f/(art.bounds.size.x*Mathf.Abs(p.x)),.72f/(art.bounds.size.y*Mathf.Abs(p.y)),1);
    }
    void OnDestroy(){if(art!=null)Destroy(art);if(pixels!=null)Destroy(pixels);}
}
