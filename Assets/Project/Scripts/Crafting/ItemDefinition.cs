
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewItem",
    menuName = "Game/Crafting/Item Definition")]
public class ItemDefinition : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string itemId;
    [SerializeField] private string displayName;

    [Header("Visual")]
    [SerializeField] private Sprite icon;

    [Header("Combat")]
    [Min(1)]
    [SerializeField] private int damage = 1;

    [Min(0.1f)]
    [SerializeField] private float projectileSpeed = 8f;

    [Min(0.1f)]
    [SerializeField] private float projectileLifetime = 3f;

    public string ItemId => itemId;
    public string DisplayName => displayName;
    public Sprite Icon => icon;

    public int Damage => damage;
    public float ProjectileSpeed => projectileSpeed;
    public float ProjectileLifetime => projectileLifetime;

    private void OnValidate()
    {
        damage = Mathf.Max(1, damage);
        projectileSpeed = Mathf.Max(0.1f, projectileSpeed);
        projectileLifetime = Mathf.Max(0.1f, projectileLifetime);
    }
}
