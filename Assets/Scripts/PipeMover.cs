
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PipeMover : MonoBehaviour
{
    private Rigidbody2D rb;
    private GameManager gameManager;

    private float destroyX = -5f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(
        GameManager manager,
        float cleanupPosition
    )
    {
        gameManager = manager;
        destroyX = cleanupPosition;
    }

    private void FixedUpdate()
    {
        if (gameManager == null ||
            gameManager.State != GameState.Playing)
        {
            return;
        }

        if (rb.position.x <= destroyX)
        {
            Destroy(gameObject);
            return;
        }

        Vector2 movement =
            Vector2.left *
            gameManager.PipeSpeed *
            Time.fixedDeltaTime;

        rb.MovePosition(rb.position + movement);
    }
}
