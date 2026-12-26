using UnityEngine;

/// <summary>Physical authored four-side room backstop. The rectangle is a
/// fallback behind intentional terrain/doorways, not a camera clamp. If an
/// extreme impulse ever tunnels through the boundary, use the same grounded
/// hazard recovery rather than permitting an infinite fall or gate bypass.</summary>
public sealed class RoomBoundaryEnclosure : MonoBehaviour
{
    public float left,right,bottom,top;
    public BoxCollider2D westWall,eastWall,ceiling,floor,fallGuard;
    JonCharacterController hero;
    void FixedUpdate()
    {
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();
        if(hero==null||hero.isDead||RoomTransition.IsRoomTransitionInProgress)return;
        Vector2 p=hero.transform.position;
        if(p.x<left-2||p.x>right+2||p.y<bottom-2||p.y>top+2)
            hero.RecoverFromEnvironmentalHazard(this,1,Vector2.zero);
    }
    public bool ContainsPlayablePosition(Vector2 p,float margin=0f)=>p.x>=left+margin&&p.x<=right-margin&&p.y>=bottom+margin&&p.y<=top-margin;
}
