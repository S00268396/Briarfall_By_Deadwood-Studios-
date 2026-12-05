using System.Collections.Generic;
using UnityEngine;

//Manages hotbar and main inventory UI slots.
//Listens to InventoryManager.OnIventoryChanged to redraw slots automatically
[RequireComponent(typeof(InventoryManager))]
public class InventoryUI : MonoBehaviour
{
    public Slot[] hotbarSlots;
    public Slot[] inventorySlots;

    private InventoryManager manager;

    void Awake()
    {
        manager = GetComponent<InventoryManager>();
        ValidateAndIndexSlots();
    }

    //Subscribe/unsubscribe to inventory data changes
    void OnEnable() => manager.OnInventoryChanged += UpdateInventoryUI;
    void OnDisable() => manager.OnInventoryChanged -= UpdateInventoryUI;

    //Verifies Inpsector slot references and assigns each slot its matching list index 
    private void ValidateAndIndexSlots()
    {
        var seen = new HashSet<Slot>();
        SetupSlotGroup(hotbarSlots, "hotbarSlots", 0, seen);
        SetupSlotGroup(inventorySlots, "inventorySlots", hotbarSlots?.Length ?? 0, seen);
    }

    private void SetupSlotGroup(Slot[] slots, string label, int offset, HashSet<Slot> seen)
    {
        if (slots == null || slots.Length == 0)
        {
            Debug.LogError($"{label} is empty on {name}.", this);
            return;
        }

        for (int i = 0; i < slots.Length; i++)
        {
            //catch missing or duplicate slot assignments early in the console
            if (slots[i] == null || !seen.Add(slots[i]))
            {
                Debug.LogError($"{label}[{i}] is null or assigned twice.", this);
                continue;
            }
            slots[i].slotIndex = offset + i;
        }
    }

    //Redraws all hotbar and main inventory UI slots from current InventoryData
    public void UpdateInventoryUI()
    {
        var items = manager.InventoryData?.Inventory?.Items;
        if (items == null) return;

        RefreshSlots(hotbarSlots, items, 0);
        RefreshSlots(inventorySlots, items, hotbarSlots?.Length ?? 0);
    }

    //Pushes each InventoryItem(or null if empty) into its corresponding UI Slot
    private void RefreshSlots(Slot[] slots, List<InventoryItem> items, int offset)
    {
        if (slots == null) return;

        for (int i = 0; i < slots.Length; i++)
        {
            int index = offset + i;
            InventoryItem item = (index < items.Count && !items[index].isEmpty) ? items[index] : null;
            slots[i]?.UpdateSlot(item);
        }
    }
}