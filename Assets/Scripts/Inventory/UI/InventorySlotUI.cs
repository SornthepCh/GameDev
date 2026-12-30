
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System;
public class InventorySlotUI : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler,
    IDropHandler,
    IPointerClickHandler,
    IPointerEnterHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    [Header("UI References")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemAmount;
    private InventoryUI inventoryUI;
    private int slotIndex;
    public int SlotIndex => slotIndex;
    private bool isLeftDragging;
    private bool pickedUpOnRightClick;
    private bool isLeftDistributing;
    public void OnPointerDown(PointerEventData eventData)
    {
        pickedUpOnRightClick = false;

        if (eventData.button == PointerEventData.InputButton.Right)
        {
            pickedUpOnRightClick = inventoryUI.StartRightClick(slotIndex);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            inventoryUI.EndRightDrag();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        inventoryUI.TrackLeftDistributionSlot(slotIndex);
        inventoryUI.DistributeOneItem(slotIndex);
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        // ป้องกันการหยิบครึ่งกองแล้ววางกลับช่องเดิมทันที
        if (eventData.button == PointerEventData.InputButton.Right
            && pickedUpOnRightClick)
        {
            pickedUpOnRightClick = false;
            return;
        }

        pickedUpOnRightClick = false;
        inventoryUI.HandleSlotClick(slotIndex, eventData);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        // ถ้ากำลังถือไอเทมบน Cursor ให้เริ่มแบ่งไอเทม
        if (inventoryUI.HasCursorItem)
        {
            isLeftDistributing = true;
            inventoryUI.BeginLeftDistribution(slotIndex);
            return;
        }

        // ถ้าไม่ได้ถือไอเทม ใช้ระบบลากเดิม
        if (itemIcon.sprite == null || !itemIcon.enabled)
            return;

        isLeftDragging = true;
        inventoryUI.BeginDrag(this, eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isLeftDragging)
            return;

        inventoryUI.UpdateDrag(eventData);
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        if (isLeftDistributing)
        {
            inventoryUI.EndLeftDistribution();
            isLeftDistributing = false;
            return;
        }

        if (!isLeftDragging)
            return;

        inventoryUI.EndDrag();
        isLeftDragging = false;
    }
    public void OnDrop(PointerEventData eventData)
    {
        // ไม่ให้ระบบ Drop ปกติทำงานตอนคลิกขวา
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        inventoryUI.DropItem(slotIndex);
    }
    public void Initialize(InventoryUI owner, int index)
    {
        inventoryUI = owner;
        slotIndex = index;
    }
    public Sprite GetItemIcon()
    {
        return itemIcon.sprite;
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
