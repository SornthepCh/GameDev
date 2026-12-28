
using UnityEngine;
using UnityEngine.UI;
public class InventoryUI : MonoBehaviour
{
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
