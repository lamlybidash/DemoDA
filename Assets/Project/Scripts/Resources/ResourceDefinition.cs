using UnityEngine;

[CreateAssetMenu(
    fileName = "NewResource",
    menuName = "Game/Resources/Resource Definition")]
public class ResourceDefinition : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string resourceId;
    [SerializeField] private string displayName;

    [Header("Visual")]
    [SerializeField] private Sprite icon;

    [Header("Amount")]
    [Min(1)]
    [SerializeField] private int minAmount = 1;

    [Min(1)]
    [SerializeField] private int maxAmount = 3;

    public string ResourceId => resourceId;
    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public int MinAmount => minAmount;
    public int MaxAmount => maxAmount;

    public int GetRandomAmount()
    {
        return Random.Range(minAmount, maxAmount + 1);
    }

    private void OnValidate()
    {
        minAmount = Mathf.Max(1, minAmount);
        maxAmount = Mathf.Max(minAmount, maxAmount);
    }
}