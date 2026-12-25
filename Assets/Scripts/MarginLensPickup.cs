using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(Collider2D))]
public sealed class MarginLensPickup : MonoBehaviour
{
    public const string ItemName="MarginLens";
    private bool collected;
    private void Awake(){if(PlayerData.HasInventoryItem(ItemName))Destroy(gameObject);}
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(collected||other==null||PlayerData.HP<=0||other.GetComponentInParent<JonCharacterController>()==null||!PlayerData.HasCompletedGauntlet(new[]{ArchiveStackerBoss.CompletionKey}))return;
        collected=true;
        if(PlayerData.TryGrantUniqueInventoryItem(ItemName))
        {
            var root=FindAnyObjectByType<UIDocument>()?.rootVisualElement;
            if(root!=null)
            {
                var l=new Label("MARGIN LENS\nErased ink and hidden portal seams become visible."){name="MarginLensGrantedMessage",pickingMode=PickingMode.Ignore};
                root.Q<Label>(l.name)?.RemoveFromHierarchy();l.style.position=Position.Absolute;l.style.top=90;l.style.left=0;l.style.right=0;l.style.unityTextAlign=TextAnchor.MiddleCenter;l.style.fontSize=21;l.style.color=new Color(.80f,.95f,1);l.style.backgroundColor=new Color(0,0,0,.76f);l.style.paddingTop=10;l.style.paddingBottom=10;root.Add(l);l.schedule.Execute(()=>l.RemoveFromHierarchy()).StartingIn(5500);
            }
            Debug.Log("Margin Lens granted after Stacker victory.");
        }
        Destroy(gameObject);
    }
}

