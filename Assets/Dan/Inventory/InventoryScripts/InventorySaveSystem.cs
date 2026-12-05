using System.Collections.Generic;
using System.IO;
using UnityEngine;

//Handles JSON serialization, loading, and fresh-rin resets for the inventory.
public class InventorySaveSystem : MonoBehaviour
{
    public ItemTable itemDatabase;

    [Tooltip("ON: delete saved inventory on start. OFF: keep progress between runs.")]
    public bool startFresh = true;

    //Either wipes the previous save file or loads it into the InventoryManager.
    public void Initialize(InventoryManager manager)
    {
        if (manager.InventoryData == null) return;

        if (!startFresh)
        {
            Load(manager);
            return;
        }

        string path = GetSavePath(manager.InventoryData);
        if (File.Exists(path)) File.Delete(path);
    }

    //Serializes the current inventory items to a JSON file in persistentDataPath.
    public void Save(InventoryData data)
    {
        if (data?.Inventory == null) return;

        string json = JsonUtility.ToJson(data.Inventory.GetSave(), true);
        File.WriteAllText(GetSavePath(data), json);
    }

    //Reads saved item IDs from JSON and rebuilds the inventroy usings itemTable lookups.
    public void Load(InventoryManager manager)
    {
        string path = GetSavePath(manager.InventoryData);
        if (itemDatabase == null || !File.Exists(path)) return;

        Inventory.Save save = JsonUtility.FromJson<Inventory.Save>(File.ReadAllText(path));
        if (save?.Items == null) return;

        var items = new List<InventoryItem>(save.Items.Count);
        foreach (var savedItem in save.Items)
        {
            BaseTemData data = string.IsNullOrEmpty(savedItem.ID) ? null : itemDatabase.Find(savedItem.ID);
            items.Add(new InventoryItem(data, data != null ? savedItem.CurrentStackSize : 0));
        }

        manager.InventoryData.Inventory = new Inventory(items);
        manager.EnsureFixedSlotCount();
    }

    private string GetSavePath(InventoryData data) =>
        Path.Combine(Application.persistentDataPath, $"{data.name}.json");
}