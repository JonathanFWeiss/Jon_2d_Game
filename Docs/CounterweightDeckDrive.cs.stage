using UnityEngine;

/// <summary>A genuine paired passenger mechanism. Both real kinematic decks
/// share one fixed-step travel fraction: one rises precisely as the other
/// descends. MovingPlatform2D remains responsible for carrying passengers.</summary>
[DefaultExecutionOrder(-100)]
public sealed class CounterweightDeckDrive : MonoBehaviour
{
    public MovingPlatform2D westDeck,eastDeck;
    public Vector2 westLow,westHigh,eastLow,eastHigh;
    [Min(.05f)]public float speed=2.8f;
    [Min(0)]public float endpointDwell=1.4f;
    public float Fraction {get;private set;}
    public bool Ready {get;private set;}
    public int Direction {get;private set;}=1;
    public float DwellRemaining {get;private set;}
    float distance;
    void Awake()
    {
        distance=Vector2.Distance(westLow,westHigh);
        Ready=westDeck!=null&&eastDeck!=null&&westDeck!=eastDeck&&distance>.1f&&speed>0&&
            Mathf.Abs(westLow.x-westHigh.x)<.001f&&Mathf.Abs(eastLow.x-eastHigh.x)<.001f&&
            westHigh.y>westLow.y&&eastHigh.y>eastLow.y&&
            Mathf.Abs(Vector2.Distance(eastLow,eastHigh)-distance)<.001f;
        if(!Ready)Debug.LogError("Counterweight drive requires two separate equal-rise vertical decks.");
        Fraction=0;Direction=1;DwellRemaining=endpointDwell;
    }
    void FixedUpdate()
    {
        if(!Ready||Time.timeScale<=0)return;
        if(DwellRemaining>0){DwellRemaining=Mathf.Max(0,DwellRemaining-Time.fixedDeltaTime);return;}
        Fraction=Mathf.MoveTowards(Fraction,Direction>0?1:0,speed*Time.fixedDeltaTime/distance);
        if(Fraction==0||Fraction==1){Direction=Fraction>=1?-1:1;DwellRemaining=endpointDwell;}
    }
    public bool Owns(MovingPlatform2D deck)=>deck!=null&&(deck==westDeck||deck==eastDeck);
    public Vector2 PositionFor(MovingPlatform2D deck)
    {
        if(deck==westDeck)return Vector2.Lerp(westLow,westHigh,Fraction);
        if(deck==eastDeck)return Vector2.Lerp(eastHigh,eastLow,Fraction);
        return deck!=null?deck.CurrentPosition:Vector2.zero;
    }
}
