
using System;

[Serializable]
public class InventorySlot
{
    public ItemData item;
    public int amount;

    public bool IsEmpty => item == null || amount <= 0;

    public InventorySlot()
    {
        item = null;
        amount = 0;
    }
}
