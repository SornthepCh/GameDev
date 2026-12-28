
using UnityEngine;
using System;

public class InventorySystem : MonoBehaviour
{
    [Header("Inventory Settings")]
    [SerializeField] private int slotCount = 28;

    private InventorySlot[] slots;

    public InventorySlot[] Slots => slots;

    // Event แจ้งเตือนเมื่อ Inventory เปลี่ยนแปลง
    public event Action OnInventoryChanged;
    public void MoveOrMergeItems(int sourceIndex, int targetIndex, bool splitHalf)
    {
        if (sourceIndex < 0 || targetIndex < 0 ||
            sourceIndex >= slots.Length || targetIndex >= slots.Length)
            return;

        if (sourceIndex == targetIndex)
            return;

        InventorySlot source = slots[sourceIndex];
        InventorySlot target = slots[targetIndex];

        if (source.IsEmpty)
            return;

        // กรณีคลิกขวา: แบ่งครึ่งไปช่องว่าง
        if (splitHalf)
        {
            if (!target.IsEmpty)
                return;

            int splitAmount = (source.amount + 1) / 2;

            target.item = source.item;
            target.amount = splitAmount;

            source.amount -= splitAmount;

            if (source.amount <= 0)
            {
                source.item = null;
                source.amount = 0;
            }

            OnInventoryChanged?.Invoke();
            return;
        }

        // กรณีช่องปลายทางว่าง: ย้ายทั้งหมด
        if (target.IsEmpty)
        {
            target.item = source.item;
            target.amount = source.amount;

            source.item = null;
            source.amount = 0;
        }
        // กรณีเป็นไอเทมชนิดเดียวกัน: รวมกอง
        else if (source.item == target.item)
        {
            int space = target.item.maxStack - target.amount;

            if (space <= 0)
                return;

            int moveAmount = Mathf.Min(source.amount, space);

            target.amount += moveAmount;
            source.amount -= moveAmount;

            if (source.amount <= 0)
            {
                source.item = null;
                source.amount = 0;
            }
        }
        // กรณีเป็นไอเทมต่างชนิด: สลับตำแหน่ง
        else
        {
            ItemData tempItem = source.item;
            int tempAmount = source.amount;

            source.item = target.item;
            source.amount = target.amount;

            target.item = tempItem;
            target.amount = tempAmount;
        }

        OnInventoryChanged?.Invoke();
    }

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

        int originalAmount = amount;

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
                break;
        }

        // 2. หากยังเหลือ ให้หาช่องว่าง
        if (amount > 0)
        {
            foreach (InventorySlot slot in slots)
            {
                if (!slot.IsEmpty)
                    continue;

                int addAmount = Mathf.Min(amount, item.maxStack);

                slot.item = item;
                slot.amount = addAmount;
                amount -= addAmount;

                if (amount <= 0)
                    break;
            }
        }

        // 3. แจ้งเตือน UI เมื่อมีการเปลี่ยนแปลง
        if (amount < originalAmount)
        {
            OnInventoryChanged?.Invoke();
        }

        return amount;
    }
    public void SwapItems(int indexA, int indexB)
    {
        if (indexA < 0 || indexB < 0 ||
            indexA >= slots.Length || indexB >= slots.Length)
            return;

        if (indexA == indexB)
            return;

        InventorySlot slotA = slots[indexA];
        InventorySlot slotB = slots[indexB];

        // สลับข้อมูลไอเทม
        ItemData tempItem = slotA.item;
        int tempAmount = slotA.amount;

        slotA.item = slotB.item;
        slotA.amount = slotB.amount;

        slotB.item = tempItem;
        slotB.amount = tempAmount;

        // แจ้ง UI ให้อัปเดต
        OnInventoryChanged?.Invoke();
    }
}
