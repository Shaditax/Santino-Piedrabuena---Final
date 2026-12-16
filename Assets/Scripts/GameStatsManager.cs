using System;
using UnityEngine;

    public class GameStatsManager : MonoBehaviour
    {
        public static GameStatsManager Instance { get; private set; }

        private const string HighScoreKey = "HighScore";

        public int CurrentScore { get; private set; }
        public int EnemiesDefeated { get; private set; }
        public int HighScore { get; private set; }

        public event Action<int> OnScoreChanged;
        public event Action<int> OnEnemiesDefeatedChanged;
        public event Action<int> OnHighScoreChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        }

        public void RegisterEnemyDefeated(int points)
        {
            EnemiesDefeated++;
            OnEnemiesDefeatedChanged?.Invoke(EnemiesDefeated);

            if (points > 0)
            {
                CurrentScore += points;
                OnScoreChanged?.Invoke(CurrentScore);

                if (CurrentScore > HighScore)
                {
                    HighScore = CurrentScore;
                    PlayerPrefs.SetInt(HighScoreKey, HighScore);
                    PlayerPrefs.Save();
                    OnHighScoreChanged?.Invoke(HighScore);
                }
            }
        }

        public void ResetCurrentRunStats()
        {
            CurrentScore = 0;
            EnemiesDefeated = 0;
            OnScoreChanged?.Invoke(CurrentScore);
            OnEnemiesDefeatedChanged?.Invoke(EnemiesDefeated);
        }
    }
