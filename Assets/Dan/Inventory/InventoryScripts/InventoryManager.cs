using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public InventoryData InventoryData;

    [Header("Capacity")]
    public int hotbarSize = 6;
    public int mainBagSize = 12;

    public int TotalSlotCount => hotbarSize + mainBagSize;

    //Observer event: InventoryUI and any external listeners subscribe to this 
    public event Action OnInventoryChanged;

    private InventorySaveSystem saveSystem;

    void Awake() => saveSystem = GetComponent<InventorySaveSystem>();

    void Start()
    {
        if (InventoryData == null) return;

        //Ensure the ScriptableObject container and item list exist
        InventoryData.Inventory ??= new Inventory(new List<InventoryItem>());
        InventoryData.Inventory.Items ??= new List<InventoryItem>();

        //Wipe any leftover data from previous editor play sessions and pad out empty slots
        InventoryData.Inventory.Items.Clear();
        EnsureFixedSlotCount();

        //Load saved items (or wipe old save if startFresh is enabled) and draw initial UI
        saveSystem?.Initialize(this);
        NotifyChanged(autoSave: false);
    }

    //Pads the item list with empty slots so its count always matches TotalSlotCount.
    public void EnsureFixedSlotCount()
    {
        var items = InventoryData?.Inventory?.Items;
        if (items == null) return;

        while (items.Count < TotalSlotCount)
            items.Add(new InventoryItem(null, 0));
    }

    //Routes picked-up items: tools prioritize the hotbar, which regular items prioritize the main bag
    public void AddItem(BaseTemData itemToAdd, int amount)
    {
        if (itemToAdd == null || amount <= 0 || InventoryData?.Inventory == null) return;

        EnsureFixedSlotCount();

        //Pick primary and fallback slot index ranges based on whether the item is a tool
        var (firstStart, firstEnd, secondStart, secondEnd) = itemToAdd.isTool
            ? (0, hotbarSize, hotbarSize, TotalSlotCount)
            : (hotbarSize, TotalSlotCount, 0, hotbarSize);

        //try preferred storage area first, then spill over into the secondary area
        int remaining = TryFillRange(itemToAdd, amount, firstStart, firstEnd);
        remaining = TryFillRange(itemToAdd, remaining, secondStart, secondEnd);

        if (remaining > 0) Debug.Log("Inventory is Full!");
        if (remaining < amount) NotifyChanged();
    }

    //two-pass fill: tops up existing stacks before claiming empty slots
    private int TryFillRange(BaseTemData itemToAdd, int remaining, int startIndex, int endIndex)
    {
        if (remaining <= 0) return 0;
        var items = InventoryData.Inventory.Items;

        // 1. Top up existing stacks
        for (int i = startIndex; i < endIndex && remaining > 0; i++)
        {
            if (items[i].isEmpty || items[i].Item != itemToAdd) continue;

            int add = Mathf.Min(itemToAdd.MaxStackSize - items[i].CurrentStackSize, remaining);
            items[i].CurrentStackSize += add;
            remaining -= add;
        }

        // 2. Place into empty slots
        for (int i = startIndex; i < endIndex && remaining > 0; i++)
        {
            if (!items[i].isEmpty) continue;

            int stack = Mathf.Min(Mathf.Max(1, itemToAdd.MaxStackSize), remaining);
            items[i] = new InventoryItem(itemToAdd, stack);
            remaining -= stack;
        }

        return remaining;
    }

    //Moves, swaps or merge two inventory slots by index.
    public void MoveOrSwapItems(int fromIndex, int toIndex)
    {
        var items = InventoryData?.Inventory?.Items;
        bool invalid = items == null || fromIndex == toIndex
            || fromIndex < 0 || fromIndex >= items.Count
            || toIndex < 0 || toIndex >= items.Count;

        if (invalid) return;

        //merged stacks if items match: otherwise swap slots 
        if (!items[toIndex].isEmpty && items[toIndex].Item == items[fromIndex].Item)
            StackItems(items, fromIndex, toIndex);
        else
            (items[toIndex], items[fromIndex]) = (items[fromIndex], items[toIndex]);

        NotifyChanged();
    }

    //Transfers as much of fromIndex's stack into toIndex as MaxStackSize allows
    private void StackItems(List<InventoryItem> items, int fromIndex, int toIndex)
    {
        int moveAmount = Mathf.Min(
            items[toIndex].Item.MaxStackSize - items[toIndex].CurrentStackSize,
            items[fromIndex].CurrentStackSize
        );

        items[toIndex].CurrentStackSize += moveAmount;
        items[fromIndex].CurrentStackSize -= moveAmount;

        //clear the source slot if its entire stack moved over
        if (items[fromIndex].CurrentStackSize <= 0)
            items[fromIndex] = new InventoryItem(null, 0);
    }

    //notifies UI listeners to redraw and optionally writes the current state to disk.
    public void NotifyChanged(bool autoSave = true)
    {
        OnInventoryChanged?.Invoke();
        if (autoSave) saveSystem?.Save(InventoryData);
    }
}