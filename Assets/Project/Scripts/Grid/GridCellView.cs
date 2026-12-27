using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class GridCellView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    public GridCoordinate Coordinate { get; private set; }

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    public void Initialize(
        GridCoordinate coordinate,
        Vector2 cellSize,
        Color color)
    {
        Coordinate = coordinate;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        transform.localScale = new Vector3(
            cellSize.x,
            cellSize.y,
            1f);

        spriteRenderer.color = color;
    }

    public void SetColor(Color color)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = color;
        }
    }
}