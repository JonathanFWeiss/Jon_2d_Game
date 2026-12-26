using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public sealed class RoomBoundaryFallGuard : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)=>Contact(other);
    void OnTriggerStay2D(Collider2D other)=>Contact(other);
    void Contact(Collider2D other)
    {
        var hero=other.attachedRigidbody!=null?other.attachedRigidbody.GetComponent<JonCharacterController>():other.GetComponentInParent<JonCharacterController>();
        if(hero!=null)hero.RecoverFromEnvironmentalHazard(this,1,Vector2.zero);
    }
}
