using UnityEngine;

/// <summary>Draining really shrinks the swimming trigger and visible water to
/// the basin floor, then disables it. The same permanent item controls reload.</summary>
public sealed class CastleAqueductDrain:MonoBehaviour
{
    public const string DrainItem="AqueductDrained",PassageItem="AqueductReturnPermit";
    public GameObject water;public Transform rim;public float width=38f, bottom=-6f, initialTop=3.4f, centerX=-38f, drainSpeed=3.2f;
    public float SurfaceY {get;private set;}
    public bool Drained=>PlayerData.HasInventoryItem(DrainItem);
    void Start(){SurfaceY=Drained?bottom:initialTop;Apply();}
    void Update(){if(!Drained||SurfaceY<=bottom)return;SurfaceY=Mathf.MoveTowards(SurfaceY,bottom,drainSpeed*Time.deltaTime);Apply();}
    void Apply(){if(water==null)return;float height=SurfaceY-bottom;bool filled=height>.06f;if(filled){water.transform.position=new Vector3(centerX,bottom+height*.5f,0);water.transform.localScale=new Vector3(width,height,1);if(!water.activeSelf)water.SetActive(true);if(rim!=null){rim.position=new Vector3(centerX,SurfaceY,0);rim.gameObject.SetActive(true);}}else{water.SetActive(false);if(rim!=null)rim.gameObject.SetActive(false);}}
}
