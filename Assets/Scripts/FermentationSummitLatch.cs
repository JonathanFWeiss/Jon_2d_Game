using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Independent persistent summit passage. The east vent must actually
/// have been uncapped, even if the player reaches the summit another way.</summary>
public sealed class FermentationSummitLatch:MonoBehaviour
{
    public TextMeshPro statusLabel;
    public bool Released=>PlayerData.HasInventoryItem(YeastChimneyProgress.PassageItem);
    JonCharacterController hero;
    string last="";
    void Update()
    {
        bool vent=PlayerData.HasInventoryItem(YeastChimneyProgress.VentItem),mill=PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName);
        string status=Released?"Passage released.":!vent?"Uncap the east chimney first.":!mill?"Millhand glove required.":"E / north button: release the cellar latch.";
        if(status!=last){last=status;if(statusLabel!=null)statusLabel.text="<color=#D4E7DE><b>OLD CELLAR LATCH</b></color>\n<size=75%>"+status+"</size>";}
        if(Released||!vent||!mill||Time.timeScale<=0||PlayerData.HP<=0)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null||Vector2.Distance(transform.position,hero.transform.position)>3.0f)return;
        var a=InputSystem.actions?.FindAction("Interact",false);if(a!=null&&a.enabled&&a.WasPressedThisFrame()&&PlayerData.TryGrantUniqueInventoryItem(YeastChimneyProgress.PassageItem))Debug.Log("Fermentation summit cellar latch released.");
    }
}
