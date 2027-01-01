
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.EventSystems;
public class InventoryUI : MonoBehaviour
{
    [Header("Inventory Panel")]
    [SerializeField] private GameObject inventoryPanel;
    [Header("References")]
    [SerializeField] private InventorySystem inventory;
    [SerializeField] private Transform inventoryGrid;
    [SerializeField] private Transform hotbarGrid;
    [SerializeField] private GameObject slotPrefab;
    [Header("Drag Settings")]
    [SerializeField] private Image dragIcon;

    [Header("Slot Settings")]
    [SerializeField] private int mainInventorySlots = 21;

    private InventorySlotUI[] slotUI;
    private int draggedSlotIndex = -1;
    private bool isSplitDrag;
    private ItemData cursorItem;
    private int cursorAmount;
    private bool isRightDragging;
    private int lastDistributedSlot = -1;
    private bool isLeftDistributing;
    private List<int> leftDistributionSlots = new List<int>();
    private Dictionary<int, int> leftOriginalAmounts =
    new Dictionary<int, int>();
    private int leftStartAmount;
    public bool HasCursorItem => cursorItem != null && cursorAmount > 0;
    public bool IsInventoryOpen =>
    inventoryPanel != null && inventoryPanel.activeSelf;
    private bool pendingCollectClick;
    private int pendingCollectSlot = -1;
    private ItemData pendingCollectItem;
    private float pendingCollectTime;
    private const float DoubleClickTime = 0.2f;
    private int lastPickedSlot = -1;
    private ItemData lastPickedItem;
    private float lastPickedTime;
    private void UpdateLeftDistributionPreview()
    {
        int totalSlots = leftDistributionSlots.Count;

        if (totalSlots == 0)
            return;

        int baseAmount = leftStartAmount / totalSlots;
        int remainder = leftStartAmount % totalSlots;

        for (int i = 0; i < totalSlots; i++)
        {
            int index = leftDistributionSlots[i];

            InventorySlot target = inventory.Slots[index];

            int originalAmount = leftOriginalAmounts[index];

            int amountToPlace =
                baseAmount + (i < remainder ? 1 : 0);

            int space = cursorItem.maxStack - originalAmount;

            amountToPlace = Mathf.Min(amountToPlace, space);

            target.item = cursorItem;
            target.amount = originalAmount + amountToPlace;
        }

        inventory.NotifyInventoryChanged();
    }
    public void BeginLeftDistribution(int slotIndex)
    {
        if (!HasCursorItem)
            return;

        isLeftDistributing = true;

        leftDistributionSlots.Clear();
        leftOriginalAmounts.Clear();

        leftStartAmount = cursorAmount;

        TrackLeftDistributionSlot(slotIndex);
    }

    public void TrackLeftDistributionSlot(int slotIndex)
    {
        if (!isLeftDistributing || !HasCursorItem)
            return;

        if (slotIndex < 0 || slotIndex >= inventory.Slots.Length)
            return;

        if (leftDistributionSlots.Contains(slotIndex))
            return;

        InventorySlot target = inventory.Slots[slotIndex];

        // ไม่รับไอเทมคนละชนิด
        if (!target.IsEmpty && target.item != cursorItem)
            return;

        // บันทึกจำนวนเดิมของช่องไว้
        leftOriginalAmounts[slotIndex] =
            target.IsEmpty ? 0 : target.amount;

        leftDistributionSlots.Add(slotIndex);

        // คำนวณและแสดงผลทันที
        UpdateLeftDistributionPreview();
    }

    public void EndLeftDistribution()
    {
        if (!isLeftDistributing)
            return;

        isLeftDistributing = false;

        int distributedAmount = 0;

        foreach (int index in leftDistributionSlots)
        {
            int original = leftOriginalAmounts[index];

            int current = inventory.Slots[index].amount;

            distributedAmount += current - original;
        }

        cursorAmount -= distributedAmount;

        if (cursorAmount <= 0)
        {
            cursorItem = null;
            cursorAmount = 0;
        }

        leftDistributionSlots.Clear();
        leftOriginalAmounts.Clear();

        inventory.NotifyInventoryChanged();
        UpdateCursorIcon();
    }
    public bool StartRightClick(int slotIndex)
    {
        if (cursorItem == null || cursorAmount <= 0)
            return false;

        BeginRightDrag();

        // วางไอเทม 1 ชิ้นลงช่องที่เริ่มลากทันที
        DistributeOneItem(slotIndex);

        return false;
    }
    public void EndRightDrag()
    {
        isRightDragging = false;
        lastDistributedSlot = -1;
    }
    public void DistributeOneItem(int slotIndex)
    {
        if (!isRightDragging)
            return;

        if (cursorItem == null || cursorAmount <= 0)
            return;

        if (slotIndex < 0 || slotIndex >= inventory.Slots.Length)
            return;

        if (lastDistributedSlot == slotIndex)
            return;

        InventorySlot target = inventory.Slots[slotIndex];

        // ไม่วางทับไอเทมคนละชนิด
        if (!target.IsEmpty && target.item != cursorItem)
            return;

        // ตรวจสอบจำนวนสูงสุด
        if (target.amount >= cursorItem.maxStack)
            return;

        if (target.IsEmpty)
        {
            target.item = cursorItem;
            target.amount = 0;
        }

        target.amount++;
        cursorAmount--;

        lastDistributedSlot = slotIndex;

        if (cursorAmount <= 0)
        {
            cursorItem = null;
            cursorAmount = 0;
            isRightDragging = false;
        }

        inventory.NotifyInventoryChanged();
        UpdateCursorIcon();
    }
    public void BeginRightDrag()
    {
        if (cursorItem == null || cursorAmount <= 0)
            return;

        isRightDragging = true;
        lastDistributedSlot = -1;
    }
    public void PickUpHalfItem(int slotIndex)
    {
        if (cursorItem != null)
            return;

        if (slotIndex < 0 || slotIndex >= inventory.Slots.Length)
            return;

        InventorySlot slot = inventory.Slots[slotIndex];

        if (slot.IsEmpty)
            return;

        cursorItem = slot.item;
        cursorAmount = (slot.amount + 1) / 2;

        inventory.TakeHalfItem(slotIndex);

        UpdateCursorIcon();
    }
    private void Update()
    {
        // กด Tab เพื่อเปิดหรือปิดกระเป๋า
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleInventory();
        }

        // กด Esc เพื่อปิดกระเป๋าเท่านั้น
        if (Input.GetKeyDown(KeyCode.Escape) && IsInventoryOpen)
        {
            SetInventoryOpen(false);
        }

        // ตรวจสอบว่าคลิกครั้งแรกหมดเวลารอแล้วหรือยัง
        if (pendingCollectClick &&
            Time.unscaledTime - pendingCollectTime > DoubleClickTime)
        {
            ResolvePendingCollectClick();
        }

        // อัปเดตตำแหน่งไอคอนบน Cursor
        if (cursorItem == null)
            return;

        if (dragIcon != null && dragIcon.gameObject.activeSelf)
        {
            dragIcon.transform.position = Input.mousePosition;
        }
    }
    public void ToggleInventory()
    {
        SetInventoryOpen(!IsInventoryOpen);
    }

    public void SetInventoryOpen(bool isOpen)
    {
        if (inventoryPanel == null)
            return;

        inventoryPanel.SetActive(isOpen);
    }
    private void UpdateCursorIcon()
    {
        if (cursorItem == null || cursorAmount <= 0)
        {
            dragIcon.gameObject.SetActive(false);
            return;
        }

        dragIcon.sprite = cursorItem.icon;
        dragIcon.enabled = true;
        dragIcon.gameObject.SetActive(true);

        dragIcon.transform.position = Input.mousePosition;
    }
    public void HandleSlotClick(
    int slotIndex,
    PointerEventData eventData)
    {
        bool isRightClick =
            eventData.button == PointerEventData.InputButton.Right;

        if (slotIndex < 0 || slotIndex >= inventory.Slots.Length)
            return;

        if (!isRightClick && cursorItem != null)
        {
            InventorySlot target = inventory.Slots[slotIndex];
            // ตรวจจับการคลิกซ้ำที่ช่องต้นทางที่เพิ่งหยิบ
            if (target.IsEmpty &&
                slotIndex == lastPickedSlot &&
                cursorItem == lastPickedItem &&
                Time.unscaledTime - lastPickedTime <= DoubleClickTime)
            {
                lastPickedSlot = -1;
                CollectMatchingItems();
                return;
            }
            // อนุญาตให้ดับเบิลคลิกบนช่องว่าง
            // หรือช่องที่มีไอเทมชนิดเดียวกัน
            bool canCollect =
                target.IsEmpty || target.item == cursorItem;

            if (canCollect)
            {
                bool isSecondClick =
                    pendingCollectClick &&
                    pendingCollectSlot == slotIndex &&
                    pendingCollectItem == cursorItem &&
                    Time.unscaledTime - pendingCollectTime <= DoubleClickTime;

                if (isSecondClick)
                {
                    pendingCollectClick = false;
                    pendingCollectSlot = -1;
                    pendingCollectItem = null;

                    CollectMatchingItems();
                    return;
                }

                // บันทึกคลิกครั้งแรก
                pendingCollectClick = true;
                pendingCollectSlot = slotIndex;
                pendingCollectItem = cursorItem;
                pendingCollectTime = Time.unscaledTime;

                return;
            }

            ResolvePendingCollectClick();
        }

        if (cursorItem != null)
        {
            inventory.PlaceCursorItem(
                slotIndex,
                ref cursorItem,
                ref cursorAmount,
                isRightClick
            );

            UpdateCursorIcon();
            return;
        }

        if (isRightClick)
        {
            PickUpHalfItem(slotIndex);
            return;
        }

        PickUpItem(slotIndex, eventData);
    }
    private void CollectMatchingItems()
    {
        if (cursorItem == null)
            return;

        int maxStack = cursorItem.maxStack;

        // เก็บตำแหน่งช่องที่มีไอเทมชนิดเดียวกัน
        List<int> matchingSlots = new List<int>();

        for (int i = 0; i < inventory.Slots.Length; i++)
        {
            InventorySlot slot = inventory.Slots[i];

            if (slot.IsEmpty)
                continue;

            if (slot.item != cursorItem)
                continue;

            matchingSlots.Add(i);
        }

        // เรียงจากจำนวนไอเทมน้อยที่สุดไปมากที่สุด
        matchingSlots.Sort((a, b) =>
            inventory.Slots[a].amount.CompareTo(
                inventory.Slots[b].amount
            )
        );

        // ดูดไอเทมตามลำดับที่เรียงไว้
        foreach (int index in matchingSlots)
        {
            if (cursorAmount >= maxStack)
                break;

            InventorySlot slot = inventory.Slots[index];

            int space = maxStack - cursorAmount;
            int amountToTake = Mathf.Min(space, slot.amount);

            cursorAmount += amountToTake;
            slot.amount -= amountToTake;

            if (slot.amount <= 0)
            {
                slot.item = null;
                slot.amount = 0;
            }
        }

        inventory.NotifyInventoryChanged();
        UpdateCursorIcon();
    }
    private void ResolvePendingCollectClick()
    {
        if (!pendingCollectClick)
            return;

        int slotIndex = pendingCollectSlot;

        pendingCollectClick = false;
        pendingCollectSlot = -1;

        if (cursorItem == null ||
            slotIndex < 0 ||
            slotIndex >= inventory.Slots.Length)
            return;

        inventory.PlaceCursorItem(
            slotIndex,
            ref cursorItem,
            ref cursorAmount,
            false
        );

        UpdateCursorIcon();
    }
    public void PickUpItem(int slotIndex, UnityEngine.EventSystems.PointerEventData eventData)
    {
        // ถ้ามีไอเทมอยู่บน Cursor แล้ว ไม่ให้หยิบเพิ่ม
        if (cursorItem != null)
            return;

        if (slotIndex < 0 || slotIndex >= inventory.Slots.Length)
            return;

        InventorySlot slot = inventory.Slots[slotIndex];

        if (slot.IsEmpty)
            return;

        // เก็บข้อมูลไอเทมไว้บน Cursor
        cursorItem = slot.item;
        cursorAmount = slot.amount;

        // บันทึกช่องที่หยิบ เพื่อใช้ตรวจจับดับเบิลคลิก
        lastPickedSlot = slotIndex;
        lastPickedItem = cursorItem;
        lastPickedTime = Time.unscaledTime;
        // นำไอเทมออกจากช่อง
        inventory.TakeItem(slotIndex, cursorAmount);

        // แสดงไอคอนบนเมาส์
        dragIcon.sprite = cursorItem.icon;
        dragIcon.gameObject.SetActive(true);
        dragIcon.transform.position = eventData.position;
    }
    private void OnEnable()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged += RefreshInventory;
        }
    }

    private void OnDisable()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged -= RefreshInventory;
        }
    }
    public void BeginDrag(
    InventorySlotUI source,
    UnityEngine.EventSystems.PointerEventData eventData)
    {
        if (source == null) return;

        draggedSlotIndex = source.SlotIndex;
        isSplitDrag = eventData.button ==
            UnityEngine.EventSystems.PointerEventData.InputButton.Right;

        dragIcon.sprite = source.GetItemIcon();
        dragIcon.gameObject.SetActive(true);
        dragIcon.transform.position = eventData.position;
    }

    public void UpdateDrag(UnityEngine.EventSystems.PointerEventData eventData)
    {
        if (!dragIcon.gameObject.activeSelf) return;

        dragIcon.transform.position = eventData.position;
    }

    public void DropItem(int targetIndex)
    {
        if (draggedSlotIndex < 0)
            return;

        inventory.MoveOrMergeItems(
            draggedSlotIndex,
            targetIndex,
            isSplitDrag
        );
    }

    public void EndDrag()
    {
        draggedSlotIndex = -1;
        isSplitDrag = false;

        dragIcon.gameObject.SetActive(false);
    }
    private void Start()
    {
        CreateSlots();
        RefreshInventory();
        inventoryPanel.SetActive(false);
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
            slotUI[i].Initialize(this, i);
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
