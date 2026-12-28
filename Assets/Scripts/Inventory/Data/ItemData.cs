
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewItem",
    menuName = "Inventory/Item Data"
)]
public class ItemData : ScriptableObject
{
    [Header("Basic Information")]
    public string itemName;
    [TextArea] public string description;

    [Header("Item Visual")]
    public Sprite icon;

    [Header("Stack Settings")]
    public int maxStack = 64;
}
