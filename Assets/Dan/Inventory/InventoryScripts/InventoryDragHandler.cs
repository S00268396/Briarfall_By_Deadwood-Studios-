using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

//Handles mouse drag-and-drop input over UI slots and delegates item moves to inventoryManager
[RequireComponent(typeof(InventoryManager))]
public class InventoryDragHandler : MonoBehaviour
{
    public Image dragIcon;

    private InventoryManager manager;
    private int dragFromIndex = -1;
    private bool isDragging;

    void Awake() => manager = GetComponent<InventoryManager>();

    void Update()
    {
        var items = manager.InventoryData?.Inventory?.Items;

        //ignore drag input when inventory is uninitialized or cursor is locked 
        if (items == null || Cursor.lockState == CursorLockMode.Locked) return;

        if (Input.GetMouseButtonDown(0)) TryBeginDrag(items);
        if (isDragging && dragIcon != null) dragIcon.transform.position = Input.mousePosition;
        if (Input.GetMouseButtonUp(0) && isDragging) TryEndDrag(items);
    }

    //Starts dragging if the player clicked a non-empty slot
    private void TryBeginDrag(List<InventoryItem> items)
    {
        Slot hovered = GetHoveredSlot();
        if (hovered == null || hovered.slotIndex < 0 || hovered.slotIndex >= items.Count) return;

        InventoryItem clicked = items[hovered.slotIndex];
        if (clicked.isEmpty || dragIcon == null) return;

        dragFromIndex = hovered.slotIndex;
        isDragging = true;
       
        //Configure semi-transparent ghost icon and bring it to the front of the canvas
        dragIcon.sprite = clicked.Item.Icon;
        dragIcon.color = new Color(1f, 1f, 1f, 0.6f);
        dragIcon.transform.SetAsLastSibling();
        dragIcon.enabled = true;
    }

    //Completes the drop if released over a valid slot, then resets drag state 
    private void TryEndDrag(List<InventoryItem> items)
    {
        Slot hovered = GetHoveredSlot();
        if (hovered != null && hovered.slotIndex >= 0 && hovered.slotIndex < items.Count)
            manager.MoveOrSwapItems(dragFromIndex, hovered.slotIndex);

        CancelDrag();
    }

    //Hides the drag icon and resets active drag tracking
    public void CancelDrag()
    {
        if (dragIcon != null) dragIcon.enabled = false;
        dragFromIndex = -1;
        isDragging = false;
    }

    //raycasts the UI at the current mouse position to find any slot under the cursor 
    private Slot GetHoveredSlot()
    {
        if (EventSystem.current == null) return null;

        var pointer = new PointerEventData(EventSystem.current) { position = Input.mousePosition };
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, results);

        foreach (var hit in results)
        {
            Slot[] slots = hit.gameObject.GetComponentsInParent<Slot>();
            if (slots.Length > 0) return slots[slots.Length - 1];
        }

        return null;
    }
}
