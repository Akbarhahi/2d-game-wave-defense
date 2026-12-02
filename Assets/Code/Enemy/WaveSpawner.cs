using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [Serializable]
    public class WaveConfig
    {
        public string waveName = "Cycle 1";
        public int orcCount = 10;
        public int tulkunCount = 0;
        public float spawnInterval = 1.2f;
        [Tooltip("Isi 0, 1, 2 untuk 3 portal depan. Jika Size 0, otomatis acak dari semua Spawn Points.")]
        public int[] activeSpawnPointIndices = { 0, 1, 2 };
    }

    [Header("Referensi Prefab Musuh")]
    [SerializeField] private EnemyController orcPrefab;
    [SerializeField] private EnemyController tulkunPrefab;

    [Header("Titik Spawn & Target")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Transform coreTarget;
    [Tooltip("Jarak sebar acak di sekitar titik spawn agar musuh tidak menumpuk")]
    [SerializeField] private float spawnSpreadRadius = 1.0f;

    [Header("Konfigurasi Gelombang")]
    [SerializeField] private List<WaveConfig> waves = new List<WaveConfig>();

    public int CurrentWaveNumber => currentWaveIndex + 1;
    public int TotalWaves => waves.Count;
    public bool IsWaveActive { get; private set; }

    public event Action<int, int> OnWaveStarted;
    public event Action<int> OnWaveCompleted;
    public event Action OnAllWavesCompleted;

    private int currentWaveIndex = 0;
    private bool isSpawning = false;
    private readonly List<EnemyController> activeEnemies = new List<EnemyController>();

    private void Start()
    {
        Time.timeScale = 1f;

        if (coreTarget == null)
        {
            GameObject coreObj = GameObject.FindGameObjectWithTag("Core");
            if (coreObj != null) coreTarget = coreObj.transform;
        }
    }

    private void Update()
    {
        // Pantau musuh yang sudah hancur (termasuk yang Destroy saat menabrak Core)
        if (IsWaveActive && !isSpawning)
        {
            activeEnemies.RemoveAll(enemy => enemy == null);
            if (activeEnemies.Count == 0)
            {
                CompleteCurrentWave();
            }
        }
    }

    public void StartNextWave()
    {
        if (IsWaveActive)
        {
            Debug.LogWarning($"[WaveSpawner] Tidak bisa mulai: Wave {CurrentWaveNumber} masih berjalan (sisa musuh: {activeEnemies.Count}).");
            return;
        }

        if (waves == null || currentWaveIndex >= waves.Count)
        {
            Debug.LogWarning($"[WaveSpawner] Semua wave sudah selesai! (Total wave di Inspector: {waves?.Count ?? 0})");
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("[WaveSpawner] Spawn Points kosong di Inspector!");
            return;
        }

        Debug.Log($"[WaveSpawner] Memulai Wave {CurrentWaveNumber} dari {TotalWaves}...");
        StartCoroutine(SpawnWaveRoutine(waves[currentWaveIndex]));
    }

    private IEnumerator SpawnWaveRoutine(WaveConfig wave)
    {
        IsWaveActive = true;
        isSpawning = true;
        activeEnemies.Clear();
        OnWaveStarted?.Invoke(CurrentWaveNumber, TotalWaves);

        List<EnemyController> spawnQueue = new List<EnemyController>();
        if (orcPrefab != null)
            for (int i = 0; i < wave.orcCount; i++) spawnQueue.Add(orcPrefab);
        if (tulkunPrefab != null)
            for (int i = 0; i < wave.tulkunCount; i++) spawnQueue.Add(tulkunPrefab);

        for (int i = 0; i < spawnQueue.Count; i++)
        {
            int randomIndex = UnityEngine.Random.Range(i, spawnQueue.Count);
            (spawnQueue[i], spawnQueue[randomIndex]) = (spawnQueue[randomIndex], spawnQueue[i]);
        }

        float interval = Mathf.Max(0.1f, wave.spawnInterval);

        foreach (EnemyController prefabToSpawn in spawnQueue)
        {
            SpawnEnemy(prefabToSpawn, wave.activeSpawnPointIndices);
            yield return new WaitForSeconds(interval);
        }

        isSpawning = false;
    }

    private void SpawnEnemy(EnemyController prefab, int[] allowedIndices)
    {
        if (prefab == null || spawnPoints == null || spawnPoints.Length == 0) return;

        int chosenIndex;
        if (allowedIndices != null && allowedIndices.Length > 0)
        {
            int rawIndex = allowedIndices[UnityEngine.Random.Range(0, allowedIndices.Length)];
            chosenIndex = Mathf.Clamp(rawIndex, 0, spawnPoints.Length - 1);
        }
        else
        {
            chosenIndex = UnityEngine.Random.Range(0, spawnPoints.Length);
        }

        Transform point = spawnPoints[chosenIndex];
        if (point == null) return;

        Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * spawnSpreadRadius;
        Vector3 spawnPos = point.position + new Vector3(randomOffset.x, randomOffset.y, 0f);

        EnemyController enemyInstance = Instantiate(prefab, spawnPos, Quaternion.identity);
        enemyInstance.SetTarget(coreTarget);
        enemyInstance.ApplyWaveScaling(CurrentWaveNumber);

        activeEnemies.Add(enemyInstance);
        enemyInstance.OnEnemyDied += HandleEnemyDied;
    }

    private void HandleEnemyDied(EnemyController enemy)
    {
        if (enemy != null)
        {
            enemy.OnEnemyDied -= HandleEnemyDied;
            activeEnemies.Remove(enemy);
        }
    }

    private void CompleteCurrentWave()
    {
        IsWaveActive = false;
        int finishedWave = CurrentWaveNumber;
        currentWaveIndex++;

        Debug.Log($"[WaveSpawner] Wave {finishedWave} selesai! Siap untuk Wave berikutnya.");
        OnWaveCompleted?.Invoke(finishedWave);

        if (currentWaveIndex >= waves.Count)
        {
            Debug.Log("[WaveSpawner] Seluruh wave telah selesai (MENANG)!");
            OnAllWavesCompleted?.Invoke();
        }
    }
}