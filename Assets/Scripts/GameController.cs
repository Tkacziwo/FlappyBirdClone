using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI ScoreText;

    [SerializeField] private TextMeshProUGUI gameOverText;

    private int score = 0;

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
    }
}