using UnityEngine;

[CreateAssetMenu(
    fileName = "PlayerConfig",
    menuName = "Game/Player/Player Config")]
public class PlayerConfig : ScriptableObject
{
    [Header("Starting Position")]
    [Min(0)]
    [SerializeField] private int startingRow = 2;

    [Min(0)]
    [SerializeField] private int startingColumn = 4;

    [Header("Movement")]
    [Min(0.01f)]
    [SerializeField] private float movementDuration = 0.2f;

    public int StartingRow => startingRow;
    public int StartingColumn => startingColumn;

    public float MovementDuration => movementDuration;

    public GridCoordinate StartingCoordinate =>
        new GridCoordinate(startingRow, startingColumn);

    private void OnValidate()
    {
        startingRow = Mathf.Max(0, startingRow);
        startingColumn = Mathf.Max(0, startingColumn);
        movementDuration = Mathf.Max(0.01f, movementDuration);
    }
}