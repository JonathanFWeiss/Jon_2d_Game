using UnityEngine;

/// <summary>Millhand authorization physically rotates the visible deck. Collision
/// is enabled only once the bridge is horizontal; old saves and revisits apply
/// the earned final pose without another interaction.</summary>
public sealed class RoofworksDrawbridge:MonoBehaviour
{
    public const string BridgeItem="GarrisonRoofworksBridge",PassageItem="GarrisonRoofworksReturn";
    public Transform pivot;
    public BoxCollider2D deckCollider;
    public float length=5.2f,deckThickness=.75f,raisedAngle=84,rotationSpeed=55;
    public bool IsDeployed{get;private set;}
    public float Angle{get;private set;}
    public float FinalLeft=>pivot!=null?pivot.position.x:transform.position.x;
    public float FinalRight=>FinalLeft+length;
    public float FinalTop=>(pivot!=null?pivot.position.y:transform.position.y)+deckThickness*.5f;
    void Awake(){SetPose(PlayerData.HasInventoryItem(BridgeItem)?0:raisedAngle);}
    void Update(){float target=PlayerData.HasInventoryItem(BridgeItem)?0:raisedAngle;if(Mathf.Abs(Angle-target)>.05f)SetPose(Mathf.MoveTowards(Angle,target,rotationSpeed*Time.deltaTime));else if(IsDeployed!=(target==0))SetPose(target);}
    void SetPose(float a){Angle=a;if(pivot!=null)pivot.localRotation=Quaternion.Euler(0,0,a);IsDeployed=a<=.05f;if(deckCollider!=null)deckCollider.enabled=IsDeployed;}
}
