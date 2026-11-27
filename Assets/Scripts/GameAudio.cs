
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class GameAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private BirdController bird;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip flapSound;
    [SerializeField] private AudioClip scoreSound;
    [SerializeField] private AudioClip deathSound;

    private AudioSource audioSource;
    private int previousScore;
    private GameState previousState;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        previousScore = gameManager.Score;
        previousState = gameManager.State;

        bird.Flapped += PlayFlap;
        gameManager.Changed += HandleGameChanged;
    }

    private void OnDisable()
    {
        bird.Flapped -= PlayFlap;
        gameManager.Changed -= HandleGameChanged;
    }

    private void PlayFlap()
    {
        PlaySound(flapSound);
    }

    private void HandleGameChanged()
    {
        if (gameManager.State == GameState.GameOver &&
            previousState != GameState.GameOver)
        {
            PlaySound(deathSound);
        }
        else if (gameManager.Score > previousScore)
        {
            PlaySound(scoreSound);
        }

        previousScore = gameManager.Score;
        previousState = gameManager.State;
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
