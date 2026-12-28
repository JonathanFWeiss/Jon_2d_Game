using UnityEngine;
/// <summary>Record actual grounded entry onto the lowered optional span / empty moat.
/// A dialogue cue or remote action cannot set this flag.</summary>
public sealed class Draft3AgnesMoatArrival:MonoBehaviour
{
    public const string Arrived="agnes-entered-empty-moat";
    [SerializeField] BoxCollider2D physicalSpan;
    void OnTriggerStay2D(Collider2D other)
    {
        if(!Draft3StoryRoute.Enabled||!PlayerData.HasTriggeredDiscoverableVisibility(Draft3AgnesLaterVisit.SpanDown)||physicalSpan==null||
            !physicalSpan.enabled||!physicalSpan.gameObject.activeInHierarchy||PlayerData.HP<=0)return;
        var h=other.GetComponentInParent<JonCharacterController>();if(h==null||!h.isGrounded||h.isDead)return;
        var p=h.transform.position;var bounds=physicalSpan.bounds;
        if(p.x<bounds.min.x+.20f||p.x>bounds.max.x-.20f||Mathf.Abs(p.y-(bounds.max.y+1.74f))>.6f)return;
        if(PlayerData.MarkDiscoverableVisibilityTriggered(Arrived))Debug.Log("Agnes source12: actual grounded entry onto the lowered service span.");
    }
}
