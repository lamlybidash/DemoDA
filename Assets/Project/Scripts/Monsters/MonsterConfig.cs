
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewMonsterConfig",
    menuName = "Game/Monsters/Monster Config")]
public class MonsterConfig : ScriptableObject
{
    [Header("Health")]
    [Min(1)]
    [SerializeField] private int maxHealth = 3;

    [Header("Movement")]
    [Min(0.1f)]
    [SerializeField] private float movementSpeed = 1.5f;

    [Min(0.1f)]
    [SerializeField] private float laneChangeSpeed = 3f;

    [Header("Pathfinding")]
    [Min(0.1f)]
    [SerializeField] private float repathInterval = 0.5f;

    public int MaxHealth => maxHealth;

    public float MovementSpeed => movementSpeed;

    public float LaneChangeSpeed => laneChangeSpeed;

    public float RepathInterval => repathInterval;

    private void OnValidate()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        movementSpeed = Mathf.Max(0.1f, movementSpeed);
        laneChangeSpeed = Mathf.Max(0.1f, laneChangeSpeed);
        repathInterval = Mathf.Max(0.1f, repathInterval);
    }
}
