using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI ScoreText;

    [SerializeField] private TextMeshProUGUI gameOverText;

    [SerializeField] private Button RestartButton;

    private int score = 0;

    public static Action OnGameRestart;

    private void OnEnable()
    {
        BirdController.IncreaseScore += OnScoreIncrease;
        BirdController.OnHit += OnObstacleHit;
    }

    private void OnDisable()
    {
        BirdController.IncreaseScore -= OnScoreIncrease;
        BirdController.OnHit -= OnObstacleHit;
    }

    void Start()
    {
        ScoreText.text = $"Score: 0";
    }

    private void OnScoreIncrease()
    {
        score++;
        ScoreText.text = $"Score: {score.ToString()}";
    }

    private void OnObstacleHit()
    {
        Time.timeScale = 0;
        gameOverText.gameObject.SetActive(true);
        RestartButton.gameObject.SetActive(true);
    }

    public void RestartGame()
    {
        ScoreText.text = $"Score: 0";
        Time.timeScale = 1;
        score = 0;
        RestartButton.gameObject.SetActive(false);
        gameOverText.gameObject.SetActive(false);
        OnGameRestart.Invoke();
    }
}