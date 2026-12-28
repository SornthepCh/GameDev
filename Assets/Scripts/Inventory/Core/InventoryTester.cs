
using UnityEngine;

public class InventoryTester : MonoBehaviour
{
    [SerializeField] private InventorySystem inventory;
    [SerializeField] private ItemData testItem;

    [ContextMenu("Test Add 70 Items")]
    private void TestAddItems()
    {
        int remaining = inventory.AddItem(testItem, 70);
        FindAnyObjectByType<InventoryUI>().RefreshInventory();
        Debug.Log("Remaining Items: " + remaining);

        InventorySlot[] slots = inventory.Slots;

        for (int i = 0; i < slots.Length; i++)
        {
            if (!slots[i].IsEmpty)
            {
                Debug.Log(
                    "Slot " + (i + 1) +
                    " : " + slots[i].item.itemName +
                    " x " + slots[i].amount
                );
            }
        }
    }
}
