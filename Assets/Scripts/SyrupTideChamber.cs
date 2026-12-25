using TMPro;
using UnityEngine;

/// <summary>Water surface and real swimming collider travel together. No player positioning or forced levitation.</summary>
public sealed class SyrupTideChamber:MonoBehaviour
{
    public Transform water, rim;
    public BoxCollider2D swimmingVolume;
    public float left=-49,right=-8,bottom=1.03f,low=1.13f,high=9.6f,rate=5.4f;
    public string persistentHighItem;
    public TextMeshPro gauge;
    public float Surface{get;private set;}
    public float Target{get;private set;}
    public bool AtTarget=>Mathf.Abs(Surface-Target)<.05f;
    public Bounds SwimmingBounds=>swimmingVolume!=null?swimmingVolume.bounds:new Bounds();
    void Awake(){Snap(!string.IsNullOrEmpty(persistentHighItem)&&PlayerData.HasInventoryItem(persistentHighItem));}
    void Update()
    {
        if(!string.IsNullOrEmpty(persistentHighItem))Target=PlayerData.HasInventoryItem(persistentHighItem)?high:low;
        if(Time.timeScale<=0)return;
        float next=Mathf.MoveTowards(Surface,Target,rate*Time.deltaTime);
        if(!Mathf.Approximately(next,Surface)){Surface=next;Present();}
    }
    public void Request(bool raised){Target=raised?high:low;Present();}
    public void Snap(bool raised){Surface=Target=raised?high:low;Present();}
    void Present()
    {
        float height=Mathf.Max(.05f,Surface-bottom),width=right-left,cx=(left+right)*.5f;
        if(water!=null)
        {
            water.position=new Vector3(cx,bottom+height*.5f,water.position.z);water.localScale=new Vector3(width,height,1);
            // A residual film on the arena floor is decorative, not a pool.
            // Disabling the whole swimming object also clears existing swimmer contacts.
            bool actualPool=!string.IsNullOrEmpty(persistentHighItem)||Surface>low+.18f;
            if(water.gameObject.activeSelf!=actualPool)water.gameObject.SetActive(actualPool);
        }
        if(rim!=null){rim.position=new Vector3(cx,Surface,rim.position.z);}
        if(gauge!=null){string state=AtTarget?(Target>low+.1f?"FULL":"DRAINED"):(Target>Surface?"FILLING  ↑":"DRAINING  ↓");gauge.text=$"<color=#EBC574><b>{state}</b></color>\n<size=75%>TIDE  {Mathf.Clamp01((Surface-low)/(high-low))*100:0}%</size>";}
    }
}

