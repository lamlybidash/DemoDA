using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemInventoryController : MonoBehaviour
{
    private readonly Dictionary<ItemDefinition, int> items =
        new Dictionary<ItemDefinition, int>();

    public event Action<ItemDefinition, int, int> OnItemInventoryChanged;

    public int GetAmount(ItemDefinition definition)
    {
        if (definition == null)
            return 0;

        return items.TryGetValue(definition, out int amount)
            ? amount
            : 0;
    }

    public bool HasItem(ItemDefinition definition, int requiredAmount = 1)
    {
        if (definition == null || requiredAmount < 0)
            return false;

        return GetAmount(definition) >= requiredAmount;
    }

    public bool TryAddItem(ItemDefinition definition, int amount)
    {
        if (definition == null || amount <= 0)
            return false;

        int previousAmount = GetAmount(definition);
        int newAmount = previousAmount + amount;

        items[definition] = newAmount;

        OnItemInventoryChanged?.Invoke(
            definition,
            previousAmount,
            newAmount);

        return true;
    }

    public bool TryRemoveItem(ItemDefinition definition, int amount)
    {
        if (definition == null || amount <= 0)
            return false;

        int previousAmount = GetAmount(definition);

        if (previousAmount < amount)
            return false;

        int newAmount = previousAmount - amount;

        if (newAmount <= 0)
            items.Remove(definition);
        else
            items[definition] = newAmount;

        OnItemInventoryChanged?.Invoke(
            definition,
            previousAmount,
            newAmount);

        return true;
    }

    public List<ItemInventoryEntry> GetAllItems()
    {
        List<ItemInventoryEntry> result =
            new List<ItemInventoryEntry>(items.Count);

        foreach (KeyValuePair<ItemDefinition, int> pair in items)
        {
            if (pair.Key == null || pair.Value <= 0)
                continue;

            result.Add(new ItemInventoryEntry(pair.Key, pair.Value));
        }

        return result;
    }

    public void ClearInventory()
    {
        List<ItemDefinition> definitions =
            new List<ItemDefinition>(items.Keys);

        foreach (ItemDefinition definition in definitions)
        {
            int previousAmount = items[definition];

            OnItemInventoryChanged?.Invoke(
                definition,
                previousAmount,
                0);
        }

        items.Clear();
    }

    [ContextMenu("Debug/Print Item Inventory")]
    private void DebugPrintInventory()
    {
        if (items.Count == 0)
        {
            Debug.Log("Item Inventory is empty.", this);
            return;
        }

        foreach (KeyValuePair<ItemDefinition, int> pair in items)
        {
            Debug.Log(
                $"{pair.Key.DisplayName}: {pair.Value}",
                this);
        }
    }
}

[Serializable]
public struct ItemInventoryEntry
{
    public ItemDefinition Definition { get; }
    public int Amount { get; }

    public ItemInventoryEntry(ItemDefinition definition, int amount)
    {
        Definition = definition;
        Amount = amount;
    }
}