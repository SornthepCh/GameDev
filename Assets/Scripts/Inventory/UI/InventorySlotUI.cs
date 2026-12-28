
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System;
public class InventorySlotUI : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler,
    IDropHandler
{
    [Header("UI References")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemAmount;
    private InventoryUI inventoryUI;
    private int slotIndex;
    public int SlotIndex => slotIndex;
    public void Initialize(InventoryUI owner, int index)
    {
        inventoryUI = owner;
        slotIndex = index;
    }
    public Sprite GetItemIcon()
    {
        return itemIcon.sprite;
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (itemIcon.sprite == null || !itemIcon.enabled)
            return;

        inventoryUI.BeginDrag(this, eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        inventoryUI.UpdateDrag(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        inventoryUI.EndDrag();
    }

    public void OnDrop(PointerEventData eventData)
    {
        inventoryUI.DropItem(slotIndex);
    }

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
