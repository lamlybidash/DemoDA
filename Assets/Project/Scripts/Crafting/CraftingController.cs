using System;
using System.Collections.Generic;
using UnityEngine;

public class CraftingController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InventoryController resourceInventory;
    [SerializeField] private ItemInventoryController itemInventory;

    [Header("Recipes")]
    [SerializeField]
    private List<CraftingRecipe> recipes =
        new List<CraftingRecipe>();

    [Header("Settings")]
    [SerializeField] private bool autoCraft = true;

    private readonly Dictionary<CraftingRecipe, bool> recipeAvailability =
        new Dictionary<CraftingRecipe, bool>();

    private bool isProcessing;
    private bool evaluationRequested;

    public event Action<CraftingRecipe, bool> OnRecipeAvailabilityChanged;
    public event Action<ItemDefinition, int> OnItemCrafted;

    public InventoryController ResourceInventory => resourceInventory;
    public ItemInventoryController ItemInventory => itemInventory;

    private void OnEnable()
    {
        SubscribeToInventory();
    }

    private void Start()
    {
        ProcessAllRecipes();
    }

    private void OnDisable()
    {
        UnsubscribeFromInventory();
    }

    private void SubscribeToInventory()
    {
        if (resourceInventory == null)
        {
            Debug.LogError(
                "CraftingController: Resource Inventory is missing.",
                this);
            return;
        }

        resourceInventory.OnInventoryChanged -= HandleInventoryChanged;
        resourceInventory.OnInventoryChanged += HandleInventoryChanged;
    }

    private void UnsubscribeFromInventory()
    {
        if (resourceInventory == null)
            return;

        resourceInventory.OnInventoryChanged -= HandleInventoryChanged;
    }

    private void HandleInventoryChanged(
        ResourceDefinition definition,
        int previousAmount,
        int newAmount)
    {
        ProcessAllRecipes();
    }

    /// <summary>
    /// Evaluates all recipes and automatically crafts while possible.
    /// </summary>
    public void ProcessAllRecipes()
    {
        if (!isActiveAndEnabled)
            return;

        if (resourceInventory == null || itemInventory == null)
            return;

        if (isProcessing)
        {
            evaluationRequested = true;
            return;
        }

        isProcessing = true;

        try
        {
            do
            {
                evaluationRequested = false;

                if (autoCraft)
                {
                    for (int i = 0; i < recipes.Count; i++)
                    {
                        CraftingRecipe recipe = recipes[i];

                        if (recipe == null)
                            continue;

                        while (TryCraftOnce(recipe))
                        {
                            // Continue while this recipe has enough ingredients.
                        }
                    }
                }

                UpdateRecipeAvailability();

            } while (evaluationRequested);
        }
        finally
        {
            isProcessing = false;
        }
    }

    /// <summary>
    /// Checks whether the current resource inventory can craft a recipe.
    /// </summary>
    public bool CanCraft(CraftingRecipe recipe)
    {
        if (recipe == null || resourceInventory == null)
            return false;

        if (!TryBuildIngredientCosts(recipe, out Dictionary<ResourceDefinition, int> costs))
            return false;

        foreach (KeyValuePair<ResourceDefinition, int> cost in costs)
        {
            if (!resourceInventory.HasResource(cost.Key, cost.Value))
                return false;
        }

        return true;
    }

    private bool TryCraftOnce(CraftingRecipe recipe)
    {
        if (recipe == null)
            return false;

        if (recipe.OutputItem == null || recipe.OutputAmount <= 0)
            return false;

        if (!TryBuildIngredientCosts(
                recipe,
                out Dictionary<ResourceDefinition, int> costs))
        {
            return false;
        }

        if (!resourceInventory.TryRemoveResources(costs))
            return false;

        bool itemAdded = itemInventory.TryAddItem(
            recipe.OutputItem,
            recipe.OutputAmount);

        if (!itemAdded)
        {
            Debug.LogError(
                $"Crafting failed to add output item: {recipe.name}",
                this);

            return false;
        }

        OnItemCrafted?.Invoke(
            recipe.OutputItem,
            recipe.OutputAmount);

        Debug.Log(
            $"Crafted {recipe.OutputItem.DisplayName} x{recipe.OutputAmount}",
            this);

        return true;
    }

    private bool TryBuildIngredientCosts(
        CraftingRecipe recipe,
        out Dictionary<ResourceDefinition, int> costs)
    {
        costs = new Dictionary<ResourceDefinition, int>();

        if (recipe == null || recipe.Ingredients == null)
            return false;

        if (recipe.Ingredients.Count == 0)
            return false;

        for (int i = 0; i < recipe.Ingredients.Count; i++)
        {
            RecipeIngredient ingredient = recipe.Ingredients[i];

            if (ingredient == null || ingredient.Resource == null)
                return false;

            if (ingredient.Amount <= 0)
                return false;

            ResourceDefinition definition = ingredient.Resource;

            if (costs.ContainsKey(definition))
            {
                costs[definition] += ingredient.Amount;
            }
            else
            {
                costs.Add(definition, ingredient.Amount);
            }
        }

        return costs.Count > 0;
    }

    private void UpdateRecipeAvailability()
    {
        for (int i = 0; i < recipes.Count; i++)
        {
            CraftingRecipe recipe = recipes[i];

            if (recipe == null)
                continue;

            bool canCraft = CanCraft(recipe);

            if (!recipeAvailability.TryGetValue(
                    recipe,
                    out bool previousAvailability))
            {
                recipeAvailability.Add(recipe, canCraft);

                OnRecipeAvailabilityChanged?.Invoke(
                    recipe,
                    canCraft);

                continue;
            }

            if (previousAvailability == canCraft)
                continue;

            recipeAvailability[recipe] = canCraft;

            OnRecipeAvailabilityChanged?.Invoke(
                recipe,
                canCraft);
        }
    }

    [ContextMenu("Debug/Process All Recipes")]
    private void DebugProcessAllRecipes()
    {
        ProcessAllRecipes();
    }

    [ContextMenu("Debug/Print Recipe Availability")]
    private void DebugPrintRecipeAvailability()
    {
        for (int i = 0; i < recipes.Count; i++)
        {
            CraftingRecipe recipe = recipes[i];

            if (recipe == null)
                continue;

            Debug.Log(
                $"{recipe.name}: Can Craft = {CanCraft(recipe)}",
                this);
        }
    }
}