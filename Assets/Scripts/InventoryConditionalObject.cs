using UnityEngine;
/// <summary>Show a persistent world-state character or prop only after an earned item.</summary>
public sealed class InventoryConditionalObject : MonoBehaviour
{
    public string item;
    public GameObject target;
    private void Start()=>Refresh();
    private void Update()=>Refresh();
    private void Refresh(){if(target==null)return;bool desired=PlayerData.HasInventoryItem(item);if(target.activeSelf!=desired)target.SetActive(desired);}
}
