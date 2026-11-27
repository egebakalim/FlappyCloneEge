
using UnityEngine;

public class BirdVisuals : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D birdRb;
    [SerializeField] private GameManager gameManager;

    [Header("Rotation Settings")]
    [SerializeField] private float rotationMultiplier = 8f;
    [SerializeField] private float maxUpAngle = 25f;
    [SerializeField] private float maxDownAngle = -75f;
    [SerializeField] private float rotationSpeed = 300f;

    private void LateUpdate()
    {
        if (gameManager.State != GameState.Playing)
            return;

        float verticalVelocity = birdRb.linearVelocity.y;

        float targetAngle = Mathf.Clamp(
            verticalVelocity * rotationMultiplier,
            maxDownAngle,
            maxUpAngle
        );

        Quaternion targetRotation =
            Quaternion.Euler(0f, 0f, targetAngle);

        transform.localRotation =
            Quaternion.RotateTowards(
                transform.localRotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
    }
}
