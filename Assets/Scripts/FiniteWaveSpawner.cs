using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FiniteWaveSpawner : MonoBehaviour
{
    [Header("Enemigos y puntos de aparición")]
    [SerializeField] private List<GameObject> enemyPrefabs = new List<GameObject>();
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Transform spawnCenter;
    [SerializeField] private float spawnRadius = 14f;
    [SerializeField] private float spawnHeightY = 0f;

    [Header("Configuración de oleadas")]
    [SerializeField] private int totalWaves = 3;
    [SerializeField] private int baseEnemiesPerWave = 5;
    [SerializeField] private int enemiesIncreasePerWave = 3;
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private float timeBetweenWaves = 3f;
    [SerializeField] private bool startAutomatically = true;

    public int CurrentWave { get; private set; }
    public int TotalWaves => totalWaves;

    public event Action<int> OnWaveStarted;
    public event Action<int> OnWaveCleared;
    public event Action OnAllWavesCompleted;

    private readonly List<Health> spawnedEnemies = new List<Health>();
    private Coroutine waveRoutine;

    private void Start()
    {
        if (spawnCenter == null)
        {
            spawnCenter = transform;
        }

        if (startAutomatically)
        {
            StartWaves();
        }
    }

    public void StartWaves()
    {
        if (waveRoutine == null)
        {
            waveRoutine = StartCoroutine(RunWavesRoutine());
        }
    }

    private IEnumerator RunWavesRoutine()
    {
        for (int wave = 1; wave <= totalWaves; wave++)
        {
            CurrentWave = wave;
            OnWaveStarted?.Invoke(CurrentWave);

            int enemiesCount = baseEnemiesPerWave + (wave - 1) * enemiesIncreasePerWave;

            for (int i = 0; i < enemiesCount; i++)
            {
                SpawnEnemy();
                yield return new WaitForSeconds(spawnInterval);
            }


            while (HasAliveEnemies())
            {
                yield return new WaitForSeconds(0.25f);
            }

            OnWaveCleared?.Invoke(CurrentWave);

            if (wave < totalWaves && timeBetweenWaves > 0f)
            {
                yield return new WaitForSeconds(timeBetweenWaves);
            }
        }

        waveRoutine = null;
        OnAllWavesCompleted?.Invoke();
    }

    private void SpawnEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Count == 0) return;

        GameObject prefab = enemyPrefabs[UnityEngine.Random.Range(0, enemyPrefabs.Count)];
        if (prefab == null) return;

        GameObject instance = Instantiate(prefab, GetSpawnPosition(), Quaternion.identity);
        Health enemyHealth = instance.GetComponentInChildren<Health>();
        if (enemyHealth != null)
        {
            spawnedEnemies.Add(enemyHealth);
        }
    }

    private bool HasAliveEnemies()
    {
        spawnedEnemies.RemoveAll(e => e == null || e.IsDead || !e.gameObject.activeInHierarchy);
        return spawnedEnemies.Count > 0;
    }

    private Vector3 GetSpawnPosition()
    {
        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            Transform point = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];
            if (point != null) return point.position;
        }

        float angle = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
        Vector3 center = spawnCenter.position;
        float x = center.x + Mathf.Cos(angle) * spawnRadius;
        float z = center.z + Mathf.Sin(angle) * spawnRadius;
        float y = spawnHeightY != 0f ? spawnHeightY : center.y;

        return new Vector3(x, y, z);
    }
}
