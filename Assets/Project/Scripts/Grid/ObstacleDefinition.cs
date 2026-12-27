
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewObstacle",
    menuName = "Game/Grid/Obstacle Definition")]
public class ObstacleDefinition : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string obstacleId;
    [SerializeField] private string displayName;

    [Header("Visual")]
    [SerializeField] private Sprite sprite;

    [Header("Placement")]
    [SerializeField] private bool blocksPlayer = true;
    [SerializeField] private bool blocksMonster = true;
    [SerializeField] private bool blocksProjectile = true;

    public string ObstacleId => obstacleId;
    public string DisplayName => displayName;
    public Sprite Sprite => sprite;

    public bool BlocksPlayer => blocksPlayer;
    public bool BlocksMonster => blocksMonster;
    public bool BlocksProjectile => blocksProjectile;
}
