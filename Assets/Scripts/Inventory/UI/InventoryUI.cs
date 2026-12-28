
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InventorySystem inventory;
    [SerializeField] private Transform inventoryGrid;
    [SerializeField] private Transform hotbarGrid;
    [SerializeField] private GameObject slotPrefab;

    [Header("Slot Settings")]
    [SerializeField] private int mainInventorySlots = 21;

    private InventorySlotUI[] slotUI;

    private void Start()
    {
        CreateSlots();
        RefreshInventory();
    }

    private void CreateSlots()
    {
        int totalSlots = inventory.Slots.Length;

        slotUI = new InventorySlotUI[totalSlots];

        for (int i = 0; i < totalSlots; i++)
        {
            Transform parent = i < mainInventorySlots
                ? inventoryGrid
                : hotbarGrid;

            GameObject newSlot = Instantiate(slotPrefab, parent);

            slotUI[i] = newSlot.GetComponent<InventorySlotUI>();
        }
    }

    public void RefreshInventory()
    {
        if (slotUI == null) return;

        for (int i = 0; i < slotUI.Length; i++)
        {
            slotUI[i].UpdateSlot(inventory.Slots[i]);
        }
    }
    
}
