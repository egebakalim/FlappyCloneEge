
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class ScoreTrigger : MonoBehaviour
{
    private GameManager gameManager;
    private bool hasScored;

    public void Initialize(GameManager manager)
    {
        gameManager = manager;
        hasScored = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasScored || gameManager == null)
            return;

        BirdController bird =
            other.GetComponentInParent<BirdController>();

        if (bird == null)
            return;

        hasScored = gameManager.TryAddScore();
    }
}
