using UnityEngine;

/// <summary>One real sword-interactable chalk tile per warning. No Bestiary
/// inflation or energy gain from moving this environmental prop.</summary>
[RequireComponent(typeof(BoxCollider2D),typeof(Rigidbody2D))]
public sealed class BrindleChalkTile:MonoBehaviour
{
    public BrindleDropCaptain captain;
    public SpriteRenderer art;
    public int hp{get;private set;}=1;
    BoxCollider2D box;
    void Awake(){box=GetComponent<BoxCollider2D>();EndMark();}
    public void BeginMark(float x,float y){if(box==null)box=GetComponent<BoxCollider2D>();hp=1;transform.position=new Vector3(x,y,transform.position.z);box.enabled=true;if(art!=null){art.enabled=true;art.color=Color.white;}}
    public void EndMark(){if(box==null)box=GetComponent<BoxCollider2D>();box.enabled=false;if(art!=null)art.enabled=false;}
    public void TakeDamage(int amount){if(amount>0&&hp>0&&captain!=null&&captain.TryMoveChalk()){hp=0;transform.position=new Vector3(captain.MarkX,transform.position.y,transform.position.z);if(art!=null)art.color=new Color(.65f,.86f,.76f);}}
}
