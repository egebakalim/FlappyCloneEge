
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [Header("HUD")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text bestScoreText;

    [Header("Ready Screen")]
    [SerializeField] private GameObject readyText;

    [Header("Game Over Screen")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalScoreText;

    private void OnEnable()
    {
        gameManager.Changed += RefreshUI;

        RefreshUI();
    }

    private void Start()
    {
        RefreshUI();
    }

    private void OnDisable()
    {
        gameManager.Changed -= RefreshUI;
    }

    private void RefreshUI()
    {
        scoreText.text = gameManager.Score.ToString();

        bestScoreText.text =
            $"Best: {gameManager.BestScore}";

        bool isReady =
            gameManager.State == GameState.Ready;

        bool isGameOver =
            gameManager.State == GameState.GameOver;

        readyText.SetActive(isReady);
        gameOverPanel.SetActive(isGameOver);

        if (isGameOver)
        {
            finalScoreText.text =
                $"Score: {gameManager.Score}\n" +
                $"Best: {gameManager.BestScore}";
        }
    }
}
