using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class PlayerMovement : MonoBehaviour
{
    private PlayerController playerController;

    private bool isAnimating;

    private float elapsedTime;
    private float movementDuration;

    private Vector3 startPosition;
    private Vector3 targetPosition;

    private GridCoordinate targetCoordinate;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        if (playerController == null)
            playerController = GetComponent<PlayerController>();

        if (playerController != null)
        {
            playerController.OnMoveRequested += HandleMoveRequested;
        }
    }

    private void OnDisable()
    {
        if (playerController != null)
        {
            playerController.OnMoveRequested -= HandleMoveRequested;
        }

        // Hoàn tất chuyển động đang dang dở khi component bị tắt.
        if (isAnimating)
        {
            transform.position = targetPosition;
            isAnimating = false;

            if (playerController != null)
            {
                playerController.CompleteMovement();
            }
        }
    }

    private void Update()
    {
        if (!isAnimating)
            return;

        elapsedTime += Time.deltaTime;

        float progress = Mathf.Clamp01(
            elapsedTime / movementDuration);

        float smoothProgress = Mathf.SmoothStep(
            0f,
            1f,
            progress);

        transform.position = Vector3.Lerp(
            startPosition,
            targetPosition,
            smoothProgress);

        if (progress >= 1f)
        {
            FinishMovement();
        }
    }

    private void HandleMoveRequested(
    GridCoordinate from,
    GridCoordinate to,
    Vector2 fromPosition,
    Vector2 toPosition)
    {
        startPosition = fromPosition;
        targetPosition = toPosition;

        targetCoordinate = to;

        elapsedTime = 0f;

        movementDuration =
            playerController.Config.MovementDuration;

        if (movementDuration <= 0f)
        {
            FinishMovement();
            return;
        }

        isAnimating = true;
    }

    private void HandleMoveRequested(
        GridCoordinate from,
        GridCoordinate to,
        Vector3 fromPosition,
        Vector3 toPosition)
    {
        startPosition = fromPosition;
        targetPosition = toPosition;

        targetCoordinate = to;

        elapsedTime = 0f;

        movementDuration =
            playerController.Config.MovementDuration;

        if (movementDuration <= 0f)
        {
            FinishMovement();
            return;
        }

        isAnimating = true;
    }

    private void FinishMovement()
    {
        transform.position = targetPosition;

        isAnimating = false;

        playerController.CompleteMovement();
    }
}