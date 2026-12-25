using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>One-time Millhand transfer permanently fills the outer settling basin after the guardian dies.</summary>
public sealed class DecantingRefillValve:MonoBehaviour
{
    public const string FilledItem="SyrupDecanterBasinFilled";
    public TextMeshPro statusLabel;
    JonCharacterController hero; string previous;
    void Update()
    {
        bool won=PlayerData.HasInventoryItem(SyrupworksDecanter.PassageItem),mill=PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName),full=PlayerData.HasInventoryItem(FilledItem);
        string msg=full?"Settling basin refilled.":!won?"Decanter must be silenced.":!mill?"Millhand glove required.":"E / north: transfer syrup to outer basin.";
        if(msg!=previous){previous=msg;if(statusLabel!=null)statusLabel.text="<color=#D4E7DE><b>SETTLING VALVE</b></color>\n<size=75%>"+msg+"</size>";}
        if(full||!won||!mill||Time.timeScale<=0||PlayerData.HP<=0)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null||Vector2.Distance(hero.transform.position,transform.position)>3f)return;
        var input=InputSystem.actions?.FindAction("Interact",false);if(input!=null&&input.enabled&&input.WasPressedThisFrame()&&PlayerData.TryGrantUniqueInventoryItem(FilledItem))Debug.Log("Decanting outer basin permanently refilled.");
    }
}
