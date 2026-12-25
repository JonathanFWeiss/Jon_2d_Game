using UnityEngine;

/// <summary>Draw the actual wheel path, not decorative platforms. The deck and
/// rider still use CircularMovingPlatform2D's physical passenger tracking.</summary>
[RequireComponent(typeof(CircularMovingPlatform2D))]
public sealed class TetherOrbitVisual:MonoBehaviour
{
    LineRenderer orbit,tether;Material material;
    CircularMovingPlatform2D mover;
    void Start()
    {
        mover=GetComponent<CircularMovingPlatform2D>();var shader=Shader.Find("Sprites/Default");if(shader==null)return;material=new Material(shader);
        Vector2 center=mover.centerPoint!=null?(Vector2)mover.centerPoint.position:mover.centerPosition;
        orbit=Line("Wheel sweep",64,.10f,new Color(.85f,.65f,.35f,.33f));orbit.loop=true;for(int i=0;i<64;i++){float a=2*Mathf.PI*i/64;orbit.SetPosition(i,center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*mover.radius);}
        tether=Line("Physical basket tether",2,.13f,new Color(.91f,.71f,.37f,.67f));
    }
    LineRenderer Line(string n,int count,float width,Color color){var o=new GameObject(n);o.transform.SetParent(transform,true);var l=o.AddComponent<LineRenderer>();l.useWorldSpace=true;l.positionCount=count;l.startWidth=l.endWidth=width;l.startColor=l.endColor=color;l.material=material;l.sortingLayerName="Background";l.sortingOrder=26;return l;}
    void LateUpdate(){if(tether==null||mover==null)return;tether.SetPosition(0,mover.centerPoint!=null?(Vector2)mover.centerPoint.position:mover.centerPosition);tether.SetPosition(1,mover.CurrentPosition);}
    void OnDestroy(){if(material!=null)Destroy(material);}
}
