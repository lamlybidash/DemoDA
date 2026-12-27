using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class ResourceController : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private BoxCollider2D boxCollider;

    public ResourceDefinition Definition { get; private set; }
    public int Amount { get; private set; }
    public GridCoordinate Coordinate { get; private set; }
    public bool IsInitialized { get; private set; }
    public bool IsCollected { get; private set; }

    public event Action<ResourceController, ResourceDefinition, int>
        OnCollected;

    public event Action<ResourceController> OnDestroyed;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (boxCollider == null)
            boxCollider = GetComponent<BoxCollider2D>();
    }

    public void Initialize(
        ResourceDefinition definition,
        GridCoordinate coordinate,
        int amount)
    {
        if (definition == null)
        {
            Debug.LogError(
                "ResourceController: Resource Definition is missing.",
                this);
            return;
        }

        if (amount <= 0)
        {
            Debug.LogError(
                "ResourceController: Amount must be greater than zero.",
                this);
            return;
        }

        Definition = definition;
        Coordinate = coordinate;
        Amount = amount;

        if (spriteRenderer != null)
            spriteRenderer.sprite = definition.Icon;

        IsCollected = false;
        IsInitialized = true;
    }

    private void OnMouseDown()
    {
        Collect();
    }

    public void Collect()
    {
        if (!IsInitialized || IsCollected)
            return;

        IsCollected = true;

        OnCollected?.Invoke(this, Definition, Amount);

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        OnDestroyed?.Invoke(this);
    }
}