using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    private readonly Dictionary<ResourceDefinition, int> resources =
        new Dictionary<ResourceDefinition, int>();

    [Header("References")]
    [SerializeField] private ResourceSpawner resourceSpawner;

    public event Action<ResourceDefinition, int, int> OnInventoryChanged;
    public event Action OnInventoryInitialized;

    public bool IsInitialized { get; private set; }

    private void OnEnable()
    {
        SubscribeToResourceSpawner();
    }

    private void Start()
    {
        IsInitialized = true;
        OnInventoryInitialized?.Invoke();
    }

    private void OnDisable()
    {
        UnsubscribeFromResourceSpawner();
    }

    private void OnDestroy()
    {
        UnsubscribeFromResourceSpawner();
    }

    private void SubscribeToResourceSpawner()
    {
        if (resourceSpawner == null)
        {
            Debug.LogError(
                "InventoryController: ResourceSpawner reference is missing.",
                this);
            return;
        }

        resourceSpawner.OnResourceCollected -= HandleResourceCollected;
        resourceSpawner.OnResourceCollected += HandleResourceCollected;
    }

    private void UnsubscribeFromResourceSpawner()
    {
        if (resourceSpawner == null)
            return;

        resourceSpawner.OnResourceCollected -= HandleResourceCollected;
    }

    private void HandleResourceCollected(
        ResourceDefinition definition,
        int amount)
    {
        TryAddResource(definition, amount);
    }

    public bool TryAddResource(
        ResourceDefinition definition,
        int amount)
    {
        if (definition == null || amount <= 0)
            return false;

        int previousAmount = GetAmount(definition);
        int newAmount = previousAmount + amount;

        resources[definition] = newAmount;

        OnInventoryChanged?.Invoke(
            definition,
            previousAmount,
            newAmount);

        return true;
    }

    public bool TryRemoveResource(
        ResourceDefinition definition,
        int amount)
    {
        if (definition == null || amount <= 0)
            return false;

        int previousAmount = GetAmount(definition);

        if (previousAmount < amount)
            return false;

        int newAmount = previousAmount - amount;

        if (newAmount <= 0)
            resources.Remove(definition);
        else
            resources[definition] = newAmount;

        OnInventoryChanged?.Invoke(
            definition,
            previousAmount,
            newAmount);

        return true;
    }

    /// <summary>
    /// Removes multiple resource types atomically.
    /// Nothing is removed if any requirement cannot be met.
    /// </summary>
    public bool TryRemoveResources(
        IReadOnlyDictionary<ResourceDefinition, int> costs)
    {
        if (costs == null || costs.Count == 0)
            return false;

        // Validate every requirement before changing anything.
        foreach (KeyValuePair<ResourceDefinition, int> cost in costs)
        {
            if (cost.Key == null || cost.Value <= 0)
                return false;

            if (GetAmount(cost.Key) < cost.Value)
                return false;
        }

        // Keep previous amounts so events can be published afterward.
        Dictionary<ResourceDefinition, int> previousAmounts =
            new Dictionary<ResourceDefinition, int>();

        foreach (KeyValuePair<ResourceDefinition, int> cost in costs)
        {
            ResourceDefinition definition = cost.Key;
            int previousAmount = GetAmount(definition);

            previousAmounts.Add(definition, previousAmount);

            int newAmount = previousAmount - cost.Value;

            if (newAmount <= 0)
                resources.Remove(definition);
            else
                resources[definition] = newAmount;
        }

        // All changes are applied before any listener is notified.
        foreach (KeyValuePair<ResourceDefinition, int> pair in previousAmounts)
        {
            int newAmount = GetAmount(pair.Key);

            OnInventoryChanged?.Invoke(
                pair.Key,
                pair.Value,
                newAmount);
        }

        return true;
    }

    public int GetAmount(ResourceDefinition definition)
    {
        if (definition == null)
            return 0;

        return resources.TryGetValue(definition, out int amount)
            ? amount
            : 0;
    }

    public bool HasResource(
        ResourceDefinition definition,
        int requiredAmount)
    {
        if (definition == null || requiredAmount < 0)
            return false;

        return GetAmount(definition) >= requiredAmount;
    }

    public List<InventoryEntry> GetAllResources()
    {
        List<InventoryEntry> entries =
            new List<InventoryEntry>(resources.Count);

        foreach (KeyValuePair<ResourceDefinition, int> pair in resources)
        {
            if (pair.Key == null || pair.Value <= 0)
                continue;

            entries.Add(new InventoryEntry(pair.Key, pair.Value));
        }

        return entries;
    }

    public void ClearInventory()
    {
        List<ResourceDefinition> definitions =
            new List<ResourceDefinition>(resources.Keys);

        foreach (ResourceDefinition definition in definitions)
        {
            int previousAmount = resources[definition];

            OnInventoryChanged?.Invoke(
                definition,
                previousAmount,
                0);
        }

        resources.Clear();
    }

    [ContextMenu("Debug/Print Inventory")]
    private void DebugPrintInventory()
    {
        if (resources.Count == 0)
        {
            Debug.Log("Inventory is empty.", this);
            return;
        }

        foreach (KeyValuePair<ResourceDefinition, int> pair in resources)
        {
            string resourceName = pair.Key != null
                ? pair.Key.DisplayName
                : "Unknown";

            Debug.Log($"{resourceName}: {pair.Value}", this);
        }
    }

    [ContextMenu("Debug/Clear Inventory")]
    private void DebugClearInventory()
    {
        ClearInventory();
    }
}

[Serializable]
public struct InventoryEntry
{
    public ResourceDefinition Definition { get; }
    public int Amount { get; }

    public InventoryEntry(ResourceDefinition definition, int amount)
    {
        Definition = definition;
        Amount = amount;
    }
}