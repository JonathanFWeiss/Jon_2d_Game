using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class CultureNurseryLatch:MonoBehaviour
{
    public TextMeshPro statusLabel;
    public bool Released=>PlayerData.HasInventoryItem(CultureNurseryProgress.PassageItem);
    string last="";JonCharacterController hero;
    void Update()
    {
        bool vent=PlayerData.HasInventoryItem(YeastSporeHollowsProgress.VentPermit),mill=PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName);int count=CultureNurseryProgress.MarkedCount;
        string message=Released?"Nursery return released.":count<3?$"Strike the three marked pressure buds ({count}/3).":!vent?"Open Spore Hollows ventilation first.":!mill?"Millhand glove required.":"E / north button: release the root hatch.";
        if(last!=message){last=message;if(statusLabel!=null)statusLabel.text="<color=#D4E7DE><b>NURSERY ROOT HATCH</b></color>\n<size=75%>"+message+"</size>";}
        if(Released||count<3||!vent||!mill||Time.timeScale<=0||PlayerData.HP<=0)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null||Vector2.Distance(transform.position,hero.transform.position)>3f)return;
        var input=InputSystem.actions?.FindAction("Interact",false);if(input!=null&&input.enabled&&input.WasPressedThisFrame()&&PlayerData.TryGrantUniqueInventoryItem(CultureNurseryProgress.PassageItem))Debug.Log("Nursery root hatch released after three genuine spring-bud strikes.");
    }
}
