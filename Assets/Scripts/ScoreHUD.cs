using TMPro;
using UnityEngine;

    public class ScoreHUD : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private string scoreFormat = "Puntos: {0}";

        private void OnEnable()
        {
            if (GameStatsManager.Instance != null)
            {
                GameStatsManager.Instance.OnScoreChanged += UpdateScoreText;
                UpdateScoreText(GameStatsManager.Instance.CurrentScore);
            }
            else
            {
                UpdateScoreText(0);
            }
        }

        private void OnDisable()
        {
            if (GameStatsManager.Instance != null)
            {
                GameStatsManager.Instance.OnScoreChanged -= UpdateScoreText;
            }
        }

        private void UpdateScoreText(int score)
        {
            if (scoreText != null)
            {
                scoreText.text = string.Format(scoreFormat, score);
            }
        }
    }
