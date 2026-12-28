
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    [Header("Inventory Settings")]
    [SerializeField] private int slotCount = 30;

    private InventorySlot[] slots;

    public InventorySlot[] Slots => slots;

    private void Awake()
    {
        InitializeInventory();
    }

    private void InitializeInventory()
    {
        slots = new InventorySlot[slotCount];

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = new InventorySlot();
        }
    }

    public int AddItem(ItemData item, int amount)
    {
        if (item == null || amount <= 0)
            return amount;

        // 1. เติมลงช่องที่มีไอเทมชนิดเดียวกันก่อน
        foreach (InventorySlot slot in slots)
        {
            if (slot.item != item)
                continue;

            if (slot.amount >= item.maxStack)
                continue;

            int space = item.maxStack - slot.amount;
            int addAmount = Mathf.Min(amount, space);

            slot.amount += addAmount;
            amount -= addAmount;

            if (amount <= 0)
                return 0;
        }

        // 2. หากยังเหลือ ให้หาช่องว่าง
        foreach (InventorySlot slot in slots)
        {
            if (!slot.IsEmpty)
                continue;

            int addAmount = Mathf.Min(amount, item.maxStack);

            slot.item = item;
            slot.amount = addAmount;
            amount -= addAmount;

            if (amount <= 0)
                return 0;
        }

        // คืนจำนวนที่เหลือ หากกระเป๋าเต็ม
        return amount;
    }
}
