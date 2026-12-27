
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ObstacleController : MonoBehaviour
{
    [SerializeField] private ObstacleDefinition definition;
    [SerializeField] private ObstacleManager obstacleManager;
    private GridCoordinate coordinate;
    private GridManager gridManager;
    private bool isInitialized;

    public ObstacleDefinition Definition => definition;
    public GridCoordinate Coordinate => coordinate;
    public bool IsInitialized => isInitialized;

    public bool BlocksPlayer =>
        definition != null && definition.BlocksPlayer;

    public bool BlocksMonster =>
        definition != null && definition.BlocksMonster;

    public bool BlocksProjectile =>
        definition != null && definition.BlocksProjectile;

    public bool Initialize(GridManager manager, GridCoordinate gridCoordinate)
    {
        if (manager == null || definition == null)
            return false;

        if (!manager.IsValidCoordinate(gridCoordinate))
            return false;

        if (obstacleManager == null)
            obstacleManager = FindObjectOfType<ObstacleManager>();

        if (obstacleManager == null)
        {
            Debug.LogError(
                "ObstacleController: Không tìm thấy ObstacleManager!",
                this
            );
            return false;
        }

        gridManager = manager;
        coordinate = gridCoordinate;

        transform.position = gridManager.GridToWorld(coordinate);

        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            spriteRenderer.sprite = definition.Sprite;

        isInitialized = true;

        if (!obstacleManager.RegisterObstacle(this))
        {
            isInitialized = false;
            Debug.LogError(
                $"Không thể đăng ký Obstacle tại {coordinate}.",
                this
            );
            return false;
        }

        return true;
    }

    public bool Occupies(GridCoordinate target)
    {
        return isInitialized && coordinate == target;
    }
}
