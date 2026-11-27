
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Ready,
    Playing,
    GameOver
}

public class GameManager : MonoBehaviour
{
    private const string BestScoreKey =
        "FlappyFlight_BestScore";

    public GameState State { get; private set; }
        = GameState.Ready;

    public int Score { get; private set; }

    public int BestScore { get; private set; }

    [Header("Difficulty Settings")]
    [SerializeField] private float basePipeSpeed = 2.5f;
    [SerializeField] private float speedIncreasePerPoint = 0.08f;
    [SerializeField] private float maxPipeSpeed = 4.5f;

    public float PipeSpeed =>
        Mathf.Min(
            basePipeSpeed + Score * speedIncreasePerPoint,
            maxPipeSpeed
        );
    
    public event Action Changed;

    private bool isRestarting;

    private void Awake()
    {
        Application.targetFrameRate = 60;

        Time.timeScale = 1f;

        State = GameState.Ready;
        Score = 0;

        BestScore = PlayerPrefs.GetInt(
            BestScoreKey, 0
        );
    }

    public void StartGame()
    {
        if (State != GameState.Ready)
            return;

        State = GameState.Playing;

        Changed?.Invoke();
    }

    public bool TryAddScore()
    {
        if (State != GameState.Playing)
            return false;

        Score++;

        Changed?.Invoke();

        return true;
    }

    public void EndGame()
    {
        if (State != GameState.Playing)
            return;

        State = GameState.GameOver;

        if (Score > BestScore)
        {
            BestScore = Score;

            PlayerPrefs.SetInt(
                BestScoreKey, BestScore
            );

            PlayerPrefs.Save();
        }

        Time.timeScale = 0f;

        Changed?.Invoke();
    }

    public void RestartGame()
    {
        if (State != GameState.GameOver || isRestarting)
            return;

        isRestarting = true;

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
