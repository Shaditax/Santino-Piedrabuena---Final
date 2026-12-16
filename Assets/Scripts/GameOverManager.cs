using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Health playerHealth;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI enemiesDefeatedText;
    [SerializeField] private TextMeshProUGUI finalScoreText;

    [Header("Formatos")]
    [SerializeField] private string enemiesFormat = "Enemigos derrotados: {0}";
    [SerializeField] private string scoreFormat = "Puntaje final: {0}";

    [Header("Opciones")]
    [SerializeField] private bool autoFindPlayerHealth = true;
    [SerializeField] private bool pauseGameOnDeath = true;

    private void Awake()
    {
        if (autoFindPlayerHealth && playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerHealth = player.GetComponent<Health>();
            }
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDeath += HandlePlayerDeath;
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDeath -= HandlePlayerDeath;
        }
    }

    private void HandlePlayerDeath()
    {
        if (GameStatsManager.Instance != null)
        {
            if (enemiesDefeatedText != null)
            {
                enemiesDefeatedText.text = string.Format(
                    enemiesFormat,
                    GameStatsManager.Instance.EnemiesDefeated
                );
            }

            if (finalScoreText != null)
            {
                finalScoreText.text = string.Format(
                    scoreFormat,
                    GameStatsManager.Instance.CurrentScore
                );
            }
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (pauseGameOnDeath)
        {
            Time.timeScale = 0f;
        }
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;

        if (GameStatsManager.Instance != null)
        {
            GameStatsManager.Instance.ResetCurrentRunStats();
        }

        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }
}