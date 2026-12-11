using System;
using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("Wave Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private int[] enemiesPerWave = { 3, 5, 7 };
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private float timeBetweenWaves = 2f;

    public int CurrentWave => currentWaveIndex + 1;
    public int TotalWaves => enemiesPerWave.Length;

    public event Action<int, int> OnWaveChanged;
    public event Action OnAllWavesCleared;

    private Health playerHealth;
    private int currentWaveIndex;
    private int enemiesRemaining;

    private void Start()
    {
        PlayerController playerController = FindFirstObjectByType<PlayerController>();
        if (playerController != null)
        {
            playerHealth = playerController.GetComponent<Health>();
            if (playerHealth != null) playerHealth.OnDied += StopWaves;
        }

        StartCoroutine(RunWave(0));
    }

    private void OnDestroy()
    {
        if (playerHealth != null) playerHealth.OnDied -= StopWaves;
    }

    private IEnumerator RunWave(int waveIndex)
    {
        currentWaveIndex = waveIndex;
        int totalToSpawn = enemiesPerWave[waveIndex];
        enemiesRemaining = totalToSpawn;

        OnWaveChanged?.Invoke(waveIndex + 1, enemiesPerWave.Length);

        for (int i = 0; i < totalToSpawn; i++)
        {
            SpawnEnemy();
            if (i < totalToSpawn - 1)
            {
                yield return new WaitForSeconds(spawnInterval);
            }
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null || spawnPoints.Length == 0) return;

        Transform point = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];
        GameObject enemy = Instantiate(enemyPrefab, point.position, point.rotation);

        Health enemyHealth = enemy.GetComponent<Health>();
        if (enemyHealth != null)
        {
            enemyHealth.OnDied += HandleEnemyDied;
        }
    }

    private void HandleEnemyDied()
    {
        enemiesRemaining--;
        if (enemiesRemaining > 0) return;

        int nextWave = currentWaveIndex + 1;
        if (nextWave < enemiesPerWave.Length)
        {
            StartCoroutine(StartNextWaveAfterDelay(nextWave));
        }
        else
        {
            OnAllWavesCleared?.Invoke();
        }
    }

    private IEnumerator StartNextWaveAfterDelay(int nextWave)
    {
        yield return new WaitForSeconds(timeBetweenWaves);
        StartCoroutine(RunWave(nextWave));
    }

    private void StopWaves()
    {
        StopAllCoroutines();
    }
}
