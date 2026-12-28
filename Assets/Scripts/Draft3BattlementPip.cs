using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Source 02: Pip runs ahead along the existing parapet after Robin
/// signs. This is a noninteractive scenic actor, not an AI or combat target.</summary>
public sealed class Draft3BattlementPip : MonoBehaviour
{
    static readonly Vector2[] Path={new Vector2(-74.6f,4.18f),new Vector2(-70.35f,4.18f),
        new Vector2(-66.65f,6.18f),new Vector2(-60.9f,6.18f),new Vector2(-57.6f,8.18f),
        new Vector2(-52.8f,8.18f),new Vector2(-49.6f,10.18f),new Vector2(-44.9f,10.18f)};
    SpriteRenderer art; JonCharacterController hero;
    float along, travelled, begin;
    int leg; bool finished;
    public float Travelled=>travelled;
    public bool Visible=>art!=null&&art.enabled;
    public static void Install()
    {
        if(SceneManager.GetActiveScene().name!="CastleGarrisonBattlements"||!Draft3StoryRoute.Enabled||
            !PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Contract)||
            PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Acre)||
            FindAnyObjectByType<Draft3BattlementPip>()!=null)return;
        var prefab=Resources.Load<GameObject>("Draft3OpeningCinematic");
        var source=prefab!=null?prefab.GetComponent<Draft3OpeningCinematic>():null;
        if(source==null||source.pip==null){Debug.LogError("Draft3 Battlements scenic Pip art missing");return;}
        var actor=new GameObject("Pip running along the battlements (scenic)");
        actor.transform.position=Path[0];var staging=actor.AddComponent<Draft3BattlementPip>();
        staging.art=actor.AddComponent<SpriteRenderer>();staging.art.sprite=source.pip;
        staging.art.sortingLayerName="Ground Structure";staging.art.sortingOrder=2;
        float scale=2.15f/source.pip.bounds.size.y;actor.transform.localScale=new Vector3(scale,scale,1);
    }
    void Start(){hero=FindAnyObjectByType<JonCharacterController>();begin=Time.time+.65f;}
    void Update()
    {
        if(finished||art==null||Time.timeScale<=0)return;
        if(hero==null){hero=FindAnyObjectByType<JonCharacterController>();return;}
        if(!hero.isGrounded&&travelled<=0||Time.time<begin||hero.transform.position.x<-81f&&travelled<=0)return;
        Vector2 a=Path[leg],b=Path[leg+1];float distance=Vector2.Distance(a,b);
        float step=5.2f*Time.deltaTime;along+=step;travelled+=step;
        float t=Mathf.Clamp01(along/distance);bool jump=Mathf.Abs(b.y-a.y)>.5f;
        Vector2 p=Vector2.Lerp(a,b,t);
        p.y+=jump?Mathf.Sin(Mathf.PI*t)*1.45f:Mathf.Abs(Mathf.Sin(travelled*5.8f))*.13f;
        transform.position=p;
        transform.localRotation=Quaternion.Euler(0,0,jump?-5f:Mathf.Sin(travelled*6f)*2.8f);
        if(t<1)return;
        along=0;leg++;
        if(leg>=Path.Length-1){finished=true;art.enabled=false;}
    }
}

