using UnityEngine;
using UnityEngine.UIElements;

/// <summary>Persistent flight harness reward. Place only after the later boss victory.</summary>
[RequireComponent(typeof(Collider2D))]
public sealed class SecondWindPickup : MonoBehaviour
{
    private bool collected;
    [SerializeField] private string requiredGauntletKey;
    private void Awake(){if(PlayerData.HasInventoryItem(PlayerData.SecondWindItemName))Destroy(gameObject);}
    private void OnTriggerEnter2D(Collider2D other){
        if(collected||other==null||PlayerData.HP<=0||other.GetComponentInParent<JonCharacterController>()==null)return;
        if(!string.IsNullOrEmpty(requiredGauntletKey)&&!PlayerData.HasCompletedGauntlet(new[]{requiredGauntletKey}))return;
        if(!PlayerData.HasInventoryItem(PlayerData.DashPickupItemName))return;
        collected=true;if(PlayerData.TryGrantUniqueInventoryItem(PlayerData.SecondWindItemName)){
            var document=FindAnyObjectByType<UIDocument>();var root=document?.rootVisualElement;
            if(root!=null){var label=new Label("SECOND WIND\nPress Dash again in midair for a rising burst."){name="SecondWindGrantedMessage",pickingMode=PickingMode.Ignore};
                root.Q<Label>(label.name)?.RemoveFromHierarchy();label.style.position=Position.Absolute;label.style.top=90;label.style.left=0;label.style.right=0;label.style.unityTextAlign=TextAnchor.MiddleCenter;label.style.fontSize=21;label.style.color=new Color(.72f,1f,.93f);label.style.backgroundColor=new Color(0,0,0,.75f);label.style.paddingTop=10;label.style.paddingBottom=10;root.Add(label);label.schedule.Execute(()=>label.RemoveFromHierarchy()).StartingIn(5000);}
            Debug.Log("Second Wind granted.");
        }Destroy(gameObject);
    }
}
