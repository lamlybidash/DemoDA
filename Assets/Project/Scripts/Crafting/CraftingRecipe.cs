using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RecipeIngredient
{
    [SerializeField] private ResourceDefinition resource;
    [Min(1)]
    [SerializeField] private int amount = 1;

    public ResourceDefinition Resource => resource;
    public int Amount => amount;

    private void OnValidate()
    {
        amount = Mathf.Max(1, amount);
    }
}

[CreateAssetMenu(
    fileName = "NewCraftingRecipe",
    menuName = "Game/Crafting/Crafting Recipe")]
public class CraftingRecipe : ScriptableObject
{
    [Header("Output")]
    [SerializeField] private ItemDefinition outputItem;

    [Min(1)]
    [SerializeField] private int outputAmount = 1;

    [Header("Ingredients")]
    [SerializeField]
    private List<RecipeIngredient> ingredients =
        new List<RecipeIngredient>();

    public ItemDefinition OutputItem => outputItem;
    public int OutputAmount => outputAmount;
    public IReadOnlyList<RecipeIngredient> Ingredients => ingredients;

    private void OnValidate()
    {
        outputAmount = Mathf.Max(1, outputAmount);
    }
}