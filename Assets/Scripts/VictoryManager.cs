using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private FiniteWaveSpawner waveSpawner;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI enemiesDefeatedText;

    [Header("Formatos")]
    [SerializeField] private string scoreFormat = "Puntaje final: {0}";
    [SerializeField] private string enemiesFormat = "Enemigos derrotados: {0}";

    [Header("Opciones")]
    [SerializeField] private bool pauseGameOnVictory = true;

    private bool hasWon = false;

    private void Awake()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    private void OnEnable()
    {
        if (waveSpawner != null)
        {
            waveSpawner.OnAllWavesCompleted += HandleVictory;
        }
    }

    private void OnDisable()
    {
        if (waveSpawner != null)
        {
            waveSpawner.OnAllWavesCompleted -= HandleVictory;
        }
    }

    private void HandleVictory()
    {
        if (hasWon) return;

        // Si el jugador ya murió en el mismo frame, no sobrescribe el Game Over
        Health playerHealth = GetPlayerHealth();
        if (playerHealth != null && playerHealth.IsDead) return;

        hasWon = true;

        if (GameStatsManager.Instance != null)
        {
            if (finalScoreText != null)
            {
                finalScoreText.text = string.Format(scoreFormat, GameStatsManager.Instance.CurrentScore);
            }

            if (enemiesDefeatedText != null)
            {
                enemiesDefeatedText.text = string.Format(enemiesFormat, GameStatsManager.Instance.EnemiesDefeated);
            }
        }

        DisablePlayerControls();

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }

        if (pauseGameOnVictory)
        {
            Time.timeScale = 0f;
        }
    }

    private Health GetPlayerHealth()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        return player != null ? player.GetComponent<Health>() : null;
    }

    private void DisablePlayerControls()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        PlayerController controller = player.GetComponent<PlayerController>();
        if (controller != null) controller.enabled = false;

        PlayerShooter shooter = player.GetComponent<PlayerShooter>();
        if (shooter != null) shooter.enabled = false;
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

    public void LoadMainMenu(string mainMenuSceneName)
    {
        Time.timeScale = 1f;

        if (GameStatsManager.Instance != null)
        {
            GameStatsManager.Instance.ResetCurrentRunStats();
        }

        SceneManager.LoadScene(mainMenuSceneName);
    }
}
