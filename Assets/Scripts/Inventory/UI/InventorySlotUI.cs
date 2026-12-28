
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventorySlotUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemAmount;

    public void UpdateSlot(InventorySlot slot)
    {
        if (slot == null || slot.IsEmpty)
        {
            itemIcon.enabled = false;
            itemAmount.text = "";
            return;
        }

        itemIcon.enabled = true;
        itemIcon.sprite = slot.item.icon;

        itemAmount.text = slot.amount > 1
            ? slot.amount.ToString()
            : "";
    }
}
