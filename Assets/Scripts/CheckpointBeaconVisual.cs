using TMPro;
using UnityEngine;

/// <summary>World checkpoint presentation. The original field beacon replaces
/// the star in the actual prefab and editor; runtime aligns it to safe terrain
/// and displays a distinct recovery/rest role and the selected checkpoint.</summary>
public sealed class CheckpointBeaconVisual : MonoBehaviour
{
    public const string BeaconChildName = "Field signal beacon art";
    public const string LabelChildName = "Field signal beacon role";
    private static Sprite beaconSprite;
    private static TMP_FontAsset labelFont;
    private static Material labelMaterial;
    private static CheckpointBeaconVisual currentBeacon;
    private SpriteRenderer beacon;
    private TextMeshPro roleLabel;
    private Checkpoint checkpoint;
    private float activatedUntil;
    private bool isCurrent;
    public bool Ready => beacon != null && beacon.enabled;
    public bool IsCurrentCheckpoint => isCurrent;
    public bool IsRest => checkpoint != null && checkpoint.RestoresHealth;
    public string VisibleRole => roleLabel != null ? roleLabel.text : string.Empty;

    public static CheckpointBeaconVisual Attach(Checkpoint checkpoint)
    {
        var marker = checkpoint.GetComponent<SpriteRenderer>();
        var trigger = checkpoint.GetComponent<Collider2D>();
        if (marker == null || trigger == null || !marker.enabled || !trigger.enabled)
        {
            SetExistingVisible(checkpoint, false);
            return null;
        }
        if (beaconSprite == null) beaconSprite = Resources.Load<Sprite>("FieldCheckpointBeacon");
        if (labelFont == null) labelFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if (labelMaterial == null) labelMaterial = Resources.Load<Material>("Fonts & Materials/LiberationSans SDF - Outline");
        if (beaconSprite == null) return null;

        var visual = checkpoint.gameObject.AddComponent<CheckpointBeaconVisual>();
        visual.checkpoint = checkpoint;
        Configure(checkpoint, beaconSprite, labelFont, labelMaterial, true, out visual.beacon, out visual.roleLabel);
        // The root renderer remains a visibility marker in the editor but does not
        // render a sprite itself. Hide any legacy visual references at runtime too.
        marker.enabled = false;
        HideLegacyStars(checkpoint, false);
        visual.RefreshAppearance();
        return visual;
    }

#if UNITY_EDITOR
    /// <summary>Editor-only explicit prefab/scene migration. No physics or save fields are edited.</summary>
    public static bool ConfigureEditorPreview(Checkpoint checkpoint, Sprite sprite, TMP_FontAsset font, Material material)
    {
        if (checkpoint == null || sprite == null) return false;
        var marker = checkpoint.GetComponent<SpriteRenderer>();
        var trigger = checkpoint.GetComponent<Collider2D>();
        if (marker == null || trigger == null) return false;
        // Preserve the enabled state: some original checkpoints are deliberately hidden.
        bool visible = marker.enabled && trigger.enabled;
        marker.sprite = null;
        HideLegacyStars(checkpoint, true);
        if (!visible) { SetExistingVisible(checkpoint, false); return true; }
        Configure(checkpoint, sprite, font, material, false, out _, out _);
        return true;
    }
#endif

    private static void Configure(Checkpoint checkpoint, Sprite sprite, TMP_FontAsset font, Material material,
        bool alignToGround, out SpriteRenderer visual, out TextMeshPro label)
    {
        var trigger = checkpoint.GetComponent<Collider2D>();
        var bounds = trigger.bounds;
        Vector3 center = bounds.center;
        float floorY = bounds.min.y;
        if (!alignToGround || bounds.size.x < .1f || bounds.size.y < .1f)
        {
            // Prefab contents and disabled scene objects may not have live physics bounds.
            if (trigger is BoxCollider2D box)
            {
                center = checkpoint.transform.TransformPoint(box.offset);
                floorY = checkpoint.transform.TransformPoint(box.offset + Vector2.down * box.size.y * .5f).y;
            }
            else
            {
                center = checkpoint.transform.position;
                floorY = center.y - 1.2f;
            }
        }
        if (alignToGround)
        {
            float distance = Mathf.Max(1.5f, bounds.extents.y + .85f);
            var hit = Physics2D.Raycast(center, Vector2.down, distance, LayerMask.GetMask("Ground"));
            if (hit.collider != null && hit.collider.gameObject.scene == checkpoint.gameObject.scene &&
                Mathf.Abs(hit.point.y-floorY) <= .85f) floorY = hit.point.y;
        }
        bool rest = checkpoint.RestoresHealth;
        float height = rest ? 2.7f : 2.25f;
        float width = Mathf.Clamp(height * sprite.bounds.size.x / sprite.bounds.size.y, 1.55f, 3.2f);
        Transform root = checkpoint.transform;
        Transform child = FindOrCreate(root, BeaconChildName);
        child.position = new Vector3(center.x, floorY + height*.5f, root.position.z);
        Vector3 inherited = root.lossyScale;
        child.localScale = new Vector3(width/(sprite.bounds.size.x*ScaleAbs(inherited.x)),height/(sprite.bounds.size.y*ScaleAbs(inherited.y)),1f);
        visual=child.GetComponent<SpriteRenderer>(); if(visual==null)visual=child.gameObject.AddComponent<SpriteRenderer>();
        visual.sprite=sprite;
        visual.sortingLayerName="Ground Structure";visual.sortingOrder=2;
        visual.enabled=true;visual.color=InactiveColor(rest);

        Transform textChild=FindOrCreate(root,LabelChildName);
        label=textChild.GetComponent<TextMeshPro>(); if(label==null)label=textChild.gameObject.AddComponent<TextMeshPro>();
        label.transform.position=new Vector3(center.x,floorY+height+.42f,root.position.z);
        label.transform.localScale=new Vector3(1f/ScaleAbs(inherited.x),1f/ScaleAbs(inherited.y),1f);
        if(font!=null)label.font=font;
        if(material!=null)label.fontSharedMaterial=material;
        label.fontSize=2.65f;label.alignment=TextAlignmentOptions.Center;
        label.rectTransform.sizeDelta=new Vector2(7.5f,1.0f);
        label.text=rest?"REST":"RECOVERY";label.color=RoleColor(rest);label.enabled=true;
        var renderer=label.GetComponent<MeshRenderer>();if(renderer!=null){renderer.sortingLayerName="Foreground";renderer.sortingOrder=14;}
    }
    private static Transform FindOrCreate(Transform root,string name)
    {
        Transform t=root.Find(name);
        if(t!=null)return t;
        var child=new GameObject(name);child.transform.SetParent(root,false);return child.transform;
    }
    private static float ScaleAbs(float value)=>Mathf.Max(.001f,Mathf.Abs(value));

    private static void HideLegacyStars(Checkpoint checkpoint,bool clearSprite)
    {
        foreach(var r in checkpoint.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if(!r.gameObject.name.StartsWith("Pentagram_"))continue;
            r.enabled=false;
            if(clearSprite)r.sprite=null;
        }
    }
    private static void SetExistingVisible(Checkpoint checkpoint,bool visible)
    {
        var child=checkpoint.transform.Find(BeaconChildName);
        if(child!=null&&child.TryGetComponent<SpriteRenderer>(out var art))art.enabled=visible;
        var role=checkpoint.transform.Find(LabelChildName);
        if(role!=null&&role.TryGetComponent<TextMeshPro>(out var text))text.enabled=visible;
        if(!visible)HideLegacyStars(checkpoint,false);
    }

    private void Start()
    {
        if(!Ready||checkpoint==null)return;
        var data=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(data);
        if(!data.hasCheckpointRespawnPosition||data.checkpointRespawnSceneName!=gameObject.scene.name)return;
        var bounds=checkpoint.GetComponent<Collider2D>().bounds;
        bounds.Expand(.3f);
        bool matches=checkpoint.FixedRespawnAnchor!=null?
            Vector2.Distance(checkpoint.FixedRespawnAnchor.position,data.checkpointRespawnPosition)<.35f:
            bounds.Contains(new Vector3(data.checkpointRespawnPosition.x,data.checkpointRespawnPosition.y,bounds.center.z));
        if(matches)SelectCurrent();
    }

    public void Pulse()
    {
        if(!Ready)return;
        SelectCurrent();
        activatedUntil=Time.unscaledTime+1.5f;
    }

    private void SelectCurrent()
    {
        if(currentBeacon!=null&&currentBeacon!=this)
        {
            currentBeacon.isCurrent=false;
            currentBeacon.RefreshAppearance();
        }
        currentBeacon=this;isCurrent=true;RefreshAppearance();
    }
    private void OnDisable(){if(currentBeacon==this)currentBeacon=null;}

    private static Color InactiveColor(bool rest)=>rest?new Color(.88f,.86f,.80f):new Color(.62f,.86f,1f);
    private static Color RoleColor(bool rest)=>rest?new Color(1f,.85f,.57f):new Color(.61f,1f,.94f);
    private void RefreshAppearance()
    {
        if(!Ready)return;
        beacon.color=isCurrent?Color.Lerp(InactiveColor(IsRest),Color.white,.75f):InactiveColor(IsRest);
        if(roleLabel!=null)
        {
            roleLabel.text=(IsRest?"REST":"RECOVERY")+(isCurrent?"  |  ACTIVE":"");
            roleLabel.color=isCurrent?Color.white:RoleColor(IsRest);
        }
    }
    private void LateUpdate()
    {
        if(!Ready)return;
        float pulse=Mathf.Clamp01((activatedUntil-Time.unscaledTime)/1.5f);
        Color baseColor=isCurrent?Color.Lerp(InactiveColor(IsRest),Color.white,.75f):InactiveColor(IsRest);
        beacon.color=Color.Lerp(baseColor,new Color(.82f,1f,.73f),pulse);
    }
}

