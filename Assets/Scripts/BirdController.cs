
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class BirdController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [Header("Movement Settings")]
    [SerializeField] private float flapVelocity = 6f;

    [Header("Screen Boundaries")]
    [SerializeField] private float topBoundary = 5f;
    [SerializeField] private float bottomBoundary = -5f;

    private Rigidbody2D rb;
    private bool flapRequested;

    public event System.Action Flapped;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.simulated = false;
    }

    private void Update()
    {
        if (gameManager.State == GameState.GameOver)
            return;

        if (gameManager.State == GameState.Playing)
        {
            CheckBoundaries();

            if (gameManager.State == GameState.GameOver)
                return;
        }

        if (!IsFlapPressed())
            return;

        if (gameManager.State == GameState.Ready)
        {
            gameManager.StartGame();
            rb.simulated = true;
        }

        flapRequested = true;
    }

    private void FixedUpdate()
    {
        if (gameManager.State != GameState.Playing)
            return;

        if (flapRequested)
        {
            Flap();
            flapRequested = false;
        }
    }

    private bool IsFlapPressed()
    {
        bool keyboardPressed =
            Keyboard.current?.spaceKey.wasPressedThisFrame
            ?? false;

        bool mousePressed =
            Mouse.current?.leftButton.wasPressedThisFrame
            ?? false;

        bool touchPressed =
            Touchscreen.current?.primaryTouch.press.wasPressedThisFrame
            ?? false;

        return keyboardPressed || mousePressed || touchPressed;
    }

    private void Flap()
    {
        rb.linearVelocity = new Vector2(0f, flapVelocity);

        Flapped?.Invoke();
    }

    private void CheckBoundaries()
    {
        if (rb.position.y >= topBoundary ||
            rb.position.y <= bottomBoundary)
        {
            gameManager.EndGame();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        gameManager.EndGame();
    }
}
