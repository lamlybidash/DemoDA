using System;
using UnityEngine;

public class CombatController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private ItemInventoryController itemInventory;
    [SerializeField] private ProjectileController projectilePrefab;

    [Header("Projectile Spawn")]
    [SerializeField] private Vector2 spawnOffset = new Vector2(0f, 0.5f);

    [Header("Debug")]
    [SerializeField] private ItemDefinition debugItem;

    public event Action<ItemDefinition> OnItemUsed;

    public event Action<
        ItemDefinition,
        MonsterController,
        int> OnMonsterDamaged;

    public bool TryUseItem(ItemDefinition item)
    {
        if (item == null)
            return false;

        if (!ValidateReferences())
            return false;

        if (!playerController.IsInitialized)
        {
            Debug.LogWarning(
                "CombatController: Player is not initialized.",
                this);

            return false;
        }

        if (!itemInventory.HasItem(item, 1))
        {
            Debug.LogWarning(
                $"Not enough items: {item.DisplayName}",
                this);

            return false;
        }

        Vector3 spawnPosition =
            playerController.transform.position +
            new Vector3(spawnOffset.x, spawnOffset.y, 0f);

        ProjectileController projectile = Instantiate(
            projectilePrefab,
            spawnPosition,
            Quaternion.identity);

        if (projectile == null)
            return false;

        bool initialized = projectile.Initialize(Vector2.up, item.ProjectileSpeed, item.Damage,item.ProjectileLifetime);

        if (!initialized)
        {
            Destroy(projectile.gameObject);
            return false;
        }

        if (!itemInventory.TryRemoveItem(item, 1))
        {
            Destroy(projectile.gameObject);
            return false;
        }

        // Capture the item used by this particular projectile.
        projectile.OnMonsterHit +=
            (source, monster, damage) =>
                HandleProjectileMonsterHit(item, monster, damage);

        OnItemUsed?.Invoke(item);

        return true;
    }

    private void HandleProjectileMonsterHit(
        ItemDefinition item,
        MonsterController monster,
        int damage)
    {
        OnMonsterDamaged?.Invoke(item, monster, damage);
    }

    private bool ValidateReferences()
    {
        if (playerController == null)
        {
            Debug.LogError(
                "CombatController: PlayerController is missing.",
                this);

            return false;
        }

        if (itemInventory == null)
        {
            Debug.LogError(
                "CombatController: ItemInventoryController is missing.",
                this);

            return false;
        }

        if (projectilePrefab == null)
        {
            Debug.LogError(
                "CombatController: Projectile Prefab is missing.",
                this);

            return false;
        }

        return true;
    }

    [ContextMenu("Debug/Use Debug Item")]
    private void DebugUseItem()
    {
        if (debugItem == null)
        {
            Debug.LogWarning(
                "CombatController: Assign a Debug Item first.",
                this);

            return;
        }

        bool success = TryUseItem(debugItem);

        Debug.Log(
            success
                ? $"Used {debugItem.DisplayName}"
                : $"Could not use {debugItem.DisplayName}",
            this);
    }
}