using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyReward : MonoBehaviour
{
    [SerializeField] private int pointsOnDeath = 100;

    private Health health;
    private bool rewarded = false;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.OnDeath += HandleDeath;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.OnDeath -= HandleDeath;
        }
    }

    private void HandleDeath()
    {
        if (rewarded) return;
        rewarded = true;

        if (GameStatsManager.Instance != null)
        {
            GameStatsManager.Instance.RegisterEnemyDefeated(pointsOnDeath);
        }
    }
}
