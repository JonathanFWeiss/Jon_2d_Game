using TMPro;
using UnityEngine;

/// <summary>A fantasy inspection lantern sweeping a marked column. Solid terrain
/// actually occludes the beam; warning, recovery and sheltered routes are safe.
/// The Millhand cutoff is persistent; sweep state itself is local to the visit.</summary>
public sealed class ViaductInspectionScanner : MonoBehaviour
{
    public const string CutoffItem="LastDispatchCutoff",ReturnItem="LastDispatchReturnPermit";
    public enum SweepPhase { Rest, Warning, Sweep, Stopped }
    public float left=-72f,right=-45f,emitterY=13f,lowest=-5f,sweepSpeed=5f,warningSeconds=1.7f,restSeconds=2.5f;
    public Transform lantern;
    public SpriteRenderer signal;
    public TextMeshPro status;
    public string scannerName="INSPECTION LANTERN";
    public SweepPhase Phase{get;private set;}
    public float BeamX{get;private set;}
    public float BeamBottom{get;private set;}
    public bool HitThisSweep{get;private set;}
    public int SweepCount{get;private set;}
    public bool BeamVisible=>beam!=null&&beam.enabled;
    JonCharacterController hero;
    SpriteRenderer beam;
    static Sprite pixel;
    int groundMask,direction=1;
    float phaseTime;
    bool activeArea;

    void Awake()
    {
        groundMask=LayerMask.GetMask("Ground");
        if(pixel==null)pixel=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f),Texture2D.whiteTexture.width);
        var o=new GameObject("Actual occluded inspection beam");o.transform.SetParent(transform,false);beam=o.AddComponent<SpriteRenderer>();beam.sprite=pixel;beam.sortingLayerName="Foreground";beam.sortingOrder=8;beam.enabled=false;
        ResetCycle();
    }
    void ResetCycle(){Phase=SweepPhase.Rest;phaseTime=0;direction=1;BeamX=left;HitThisSweep=false;RefreshBeam(false);}
    void FixedUpdate()
    {
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();
        if(PlayerData.HasInventoryItem(CutoffItem)){Phase=SweepPhase.Stopped;RefreshBeam(false);return;}
        if(hero==null||PlayerData.HP<=0){activeArea=false;ResetCycle();return;}
        Vector2 p=hero.transform.position;
        bool nearby=p.x>=left-6&&p.x<=right+6&&p.y<=emitterY+1&&p.y>=lowest-2;
        if(!nearby){if(activeArea)ResetCycle();activeArea=false;return;}
        activeArea=true;phaseTime+=Time.fixedDeltaTime;
        switch(Phase)
        {
            case SweepPhase.Rest:
                if(phaseTime>=restSeconds){Phase=SweepPhase.Warning;phaseTime=0;BeamX=direction>0?left:right;HitThisSweep=false;RefreshBeam(true);}
                break;
            case SweepPhase.Warning:
                RefreshBeam(true);
                if(phaseTime>=warningSeconds){Phase=SweepPhase.Sweep;phaseTime=0;SweepCount++;RefreshBeam(true);}
                break;
            case SweepPhase.Sweep:
                float previous=BeamX;
                BeamX=Mathf.MoveTowards(BeamX,direction>0?right:left,sweepSpeed*Time.fixedDeltaTime);
                RefreshBeam(true);
                if(!HitThisSweep&&p.x>=Mathf.Min(previous,BeamX)-.7f&&p.x<=Mathf.Max(previous,BeamX)+.7f&&p.y>=BeamBottom+.2f&&p.y<=emitterY)
                {
                    int before=PlayerData.HP;PlayerData.RemoveHP(1);
                    if(PlayerData.HP<before||PlayerData.LastCombatHitShielded)HitThisSweep=true;
                }
                if(Mathf.Abs(BeamX-(direction>0?right:left))<.01f){direction=-direction;Phase=SweepPhase.Rest;phaseTime=0;RefreshBeam(false);}
                break;
            case SweepPhase.Stopped: ResetCycle();break;
        }
    }
    void RefreshBeam(bool visible)
    {
        if(lantern!=null)lantern.position=new Vector3(BeamX,emitterY,0);
        if(beam==null)return;
        if(visible)
        {
            var hit=Physics2D.Raycast(new Vector2(BeamX,emitterY-.15f),Vector2.down,Mathf.Max(.1f,emitterY-lowest),groundMask);
            BeamBottom=hit.collider!=null?hit.point.y:lowest;
            float height=Mathf.Max(.05f,emitterY-BeamBottom);
            beam.transform.position=new Vector3(BeamX,BeamBottom+height*.5f,0);
            beam.transform.localScale=new Vector3(Phase==SweepPhase.Warning?.16f:.48f,height,1);
            beam.color=Phase==SweepPhase.Warning?new Color(1,.78f,.25f,.45f):new Color(1,.31f,.16f,.72f);
        }
        beam.enabled=visible;
    }
    void Update()
    {
        string phase=Phase==SweepPhase.Stopped?"CUTOFF SECURED":Phase==SweepPhase.Warning?"WARNING — move into cover":Phase==SweepPhase.Sweep?"SWEEP — stay below a roof":"Lantern recovering";
        string color=Phase==SweepPhase.Stopped?"A7FAE3":Phase==SweepPhase.Sweep?"FF986B":"F6D68E";
        if(status!=null){string label=$"<color=#{color}><b>{scannerName}</b></color>\n<size=76%>{phase}</size>";if(status.text!=label)status.text=label;}
        if(signal!=null)signal.color=Phase==SweepPhase.Stopped?new Color(.45f,1,.75f):Phase==SweepPhase.Sweep?new Color(1,.28f,.14f):Phase==SweepPhase.Warning?new Color(1,.76f,.24f):new Color(.66f,.73f,.78f);
    }
}
