using UnityEngine;

/// <summary>Original pixel wind ring, independent of collision and gameplay state.</summary>
public sealed class SecondWindBurstVisual : MonoBehaviour
{
    private static Sprite ring;
    private SpriteRenderer renderer2d;
    private float start;
    public static void Spawn(Vector3 position,float direction){
        var go=new GameObject("Second Wind burst");go.transform.position=position;go.transform.rotation=Quaternion.Euler(0,0,direction>0?24:-24);go.AddComponent<SecondWindBurstVisual>();
    }
    private void Awake(){
        if(ring==null){const int n=32;var tex=new Texture2D(n,n,TextureFormat.RGBA32,false);tex.filterMode=FilterMode.Point;var pixels=new Color32[n*n];
            for(int y=0;y<n;y++)for(int x=0;x<n;x++){float dx=x-15.5f,dy=y-15.5f,r=Mathf.Sqrt(dx*dx+dy*dy);if(r>=10.5f&&r<=14.6f)pixels[y*n+x]=r<12?new Color32(213,255,244,255):new Color32(75,219,208,245);}
            tex.SetPixels32(pixels);tex.Apply();ring=Sprite.Create(tex,new Rect(0,0,n,n),new Vector2(.5f,.5f),n);}
        renderer2d=gameObject.AddComponent<SpriteRenderer>();renderer2d.sprite=ring;renderer2d.sortingLayerName="Foreground";renderer2d.sortingOrder=12;start=Time.time;
    }
    private void Update(){float t=Mathf.Clamp01((Time.time-start)/.32f);transform.localScale=new Vector3(Mathf.Lerp(.8f,3.4f,t),Mathf.Lerp(.75f,2f,t),1);renderer2d.color=new Color(1,1,1,1-t);if(t>=1)Destroy(gameObject);}
}
