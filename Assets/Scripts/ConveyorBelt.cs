using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>A grounded-only conveyor adds its actual surface velocity to the
/// existing movement controller, never teleporting the player through colliders.</summary>
public sealed class ConveyorBelt : MonoBehaviour
{
    [Min(1)] public float length=10;
    public float speed=2.8f;
    public float surfaceY=7f;
    private static readonly List<ConveyorBelt> active=new List<ConveyorBelt>();
    private readonly List<Transform> chevrons=new List<Transform>();
    private static Sprite solid;
    private bool parked;
    public bool IsParked=>parked;
    public float SurfaceSpeed=>parked?0:speed;
    public void SetParked(bool value){parked=value;}
    public float Left=>transform.position.x-length*.5f;
    public float Right=>transform.position.x+length*.5f;
    private void OnEnable(){if(!active.Contains(this))active.Add(this);}
    private void OnDisable(){active.Remove(this);}
    public static float VelocityAt(Vector2 foot,Scene scene)
    {
        foreach(var belt in active)
        {
            if(belt==null||belt.gameObject.scene!=scene)continue;
            if(foot.x>=belt.Left&&foot.x<=belt.Right&&Mathf.Abs(foot.y-belt.surfaceY)<.55f)return belt.SurfaceSpeed;
        }
        return 0;
    }
    private void Awake()
    {
        if(solid==null)solid=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f),Texture2D.whiteTexture.width);
        var track=MakeMark("Moving conveyor track",new Vector3(0,surfaceY-transform.position.y-.12f,0),new Vector2(length,.2f),new Color(.11f,.22f,.23f),0);
        int count=Mathf.Max(1,Mathf.FloorToInt(length/1.5f));
        for(int i=0;i<count;i++)
        {
            var arrow=new GameObject("Belt direction marker");arrow.transform.SetParent(transform,false);chevrons.Add(arrow.transform);
            for(int j=0;j<2;j++)
            {
                var arm=new GameObject("Chevron arm");arm.transform.SetParent(arrow.transform,false);arm.transform.localPosition=new Vector3(-Mathf.Sign(speed)*.1f,j==0?.07f:-.07f,0);
                arm.transform.localScale=new Vector3(.30f,.075f,1);arm.transform.localRotation=Quaternion.Euler(0,0,(j==0?-1:1)*Mathf.Sign(speed)*35f);
                var r=arm.AddComponent<SpriteRenderer>();r.sprite=solid;r.sortingLayerName="Foreground";r.sortingOrder=4;r.color=new Color(.46f,.92f,.78f,.85f);
            }
        }
    }
    private Transform MakeMark(string name,Vector3 local,Vector2 scale,Color color,int order)
    {
        var obj=new GameObject(name);obj.transform.SetParent(transform,false);obj.transform.localPosition=local;obj.transform.localScale=new Vector3(scale.x,scale.y,1);
        var r=obj.AddComponent<SpriteRenderer>();r.sprite=solid;r.sortingLayerName="Foreground";r.sortingOrder=order;r.color=color;return obj.transform;
    }
    private void Update()
    {
        for(int i=0;i<chevrons.Count;i++)
        {
            float offset=Mathf.Repeat(Time.time*SurfaceSpeed+i*1.5f,length);
            chevrons[i].localPosition=new Vector3(offset-length*.5f,surfaceY-transform.position.y-.08f,0);
        }
    }
}
