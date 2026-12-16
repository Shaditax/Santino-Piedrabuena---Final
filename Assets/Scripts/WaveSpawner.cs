using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [Header("Prefabs y puntos de aparición")]
    [SerializeField] private List<GameObject> enemyPrefabs = new List<GameObject>();
    [SerializeField] private Transform[] spawnPoints; 
    [SerializeField] private Transform spawnCenter;   
    [SerializeField] private float spawnRadius = 14f;
    [SerializeField] private float spawnHeightY = 0f;

    [Header("Configuración de oleadas")]
    [SerializeField] private int startingEnemyCount = 4;
    [SerializeField] private int enemiesPerWaveIncrease = 2;
    [SerializeField] private float timeBetweenSpawns = 0.8f;
    [SerializeField] private float timeBetweenWaves = 3f;
    [SerializeField] private bool autoStart = true;

    [Header("Escalado de dificultad")]
    [SerializeField] private float healthMultiplierPerWave = 0.15f; // +15% de vida por oleada

    private readonly List<Health> activeEnemies = new List<Health>();
    private int currentWave = 0;
    private bool isSpawningWave = false;

    public int CurrentWave => currentWave;
    public int AliveEnemiesCount => activeEnemies.Count;

    public event Action<int> OnWaveStarted;
    public event Action<int> OnWaveCleared;

    private void Start()
    {
        if (spawnCenter == null)
        {
            spawnCenter = transform;
        }

        if (autoStart)
        {
            StartNextWave();
        }
    }

    public void StartNextWave()
    {
        if (!isSpawningWave)
        {
            StartCoroutine(SpawnWaveRoutine());
        }
    }

    private IEnumerator SpawnWaveRoutine()
    {
        isSpawningWave = true;
        currentWave++;
        OnWaveStarted?.Invoke(currentWave);

        int enemiesToSpawn = startingEnemyCount + (currentWave - 1) * enemiesPerWaveIncrease;
        float healthScale = 1f + (currentWave - 1) * healthMultiplierPerWave;

        for (int i = 0; i < enemiesToSpawn; i++)
        {
            SpawnSingleEnemy(healthScale);
            yield return new WaitForSeconds(timeBetweenSpawns);
        }

        isSpawningWave = false;

   
        while (activeEnemies.Count > 0)
        {
            activeEnemies.RemoveAll(e => e == null || e.IsDead);
            yield return new WaitForSeconds(0.5f);
        }

        OnWaveCleared?.Invoke(currentWave);

        if (timeBetweenWaves > 0f)
        {
            yield return new WaitForSeconds(timeBetweenWaves);
            StartNextWave();
        }
    }

    private void SpawnSingleEnemy(float healthScale)
    {
        if (enemyPrefabs == null || enemyPrefabs.Count == 0) return;

        GameObject prefab = enemyPrefabs[UnityEngine.Random.Range(0, enemyPrefabs.Count)];
        Vector3 position = GetSpawnPosition();

        GameObject enemyInstance = Instantiate(prefab, position, Quaternion.identity);

        Health enemyHealth = enemyInstance.GetComponentInChildren<Health>();
        if (enemyHealth != null)
        {
            float scaledMaxHealth = enemyHealth.MaxHealth * healthScale;
           
            enemyHealth.Heal(scaledMaxHealth - enemyHealth.CurrentHealth);
            activeEnemies.Add(enemyHealth);
        }
    }

    private Vector3 GetSpawnPosition()
    {
        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            Transform chosenPoint = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];
            return chosenPoint.position;
        }

        float angle = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
        Vector3 center = spawnCenter.position;

        float x = center.x + Mathf.Cos(angle) * spawnRadius;
        float z = center.z + Mathf.Sin(angle) * spawnRadius;
        float y = spawnHeightY != 0f ? spawnHeightY : center.y;

        return new Vector3(x, y, z);
    }

    private void OnDrawGizmosSelected()
    {
        Transform center = spawnCenter != null ? spawnCenter : transform;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(center.position, spawnRadius);
    }
}
