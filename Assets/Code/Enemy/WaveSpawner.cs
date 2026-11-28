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
        public int orcCount = 5;
        public int tulkunCount = 0;
        public float spawnInterval = 1.2f;
        [Tooltip("Indeks Spawn Points yang aktif pada wave ini (misal: 0 = Utara, 1 = Timur)")]
        public int[] activeSpawnPointIndices = { 0 };
    }

    [Header("Referensi Prefab Musuh")]
    [SerializeField] private EnemyController orcPrefab;
    [SerializeField] private EnemyController tulkunPrefab;

    [Header("Titik Spawn & Target")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Transform coreTarget;

    [Header("Konfigurasi Gelombang (Minimal 3-4 Siklus)")]
    [SerializeField] private List<WaveConfig> waves = new List<WaveConfig>();

    public int CurrentWaveNumber => currentWaveIndex + 1;
    public int TotalWaves => waves.Count;
    public bool IsWaveActive { get; private set; }

    // Event untuk UI, GameManager, dan Solar Node
    public event Action<int, int> OnWaveStarted;   // (waveSaatIni, totalWave)
    public event Action<int> OnWaveCompleted;      // (waveYangSelesai)
    public event Action OnAllWavesCompleted;       // Kondisi Menang (Win)

    private int currentWaveIndex = 0;
    private int aliveEnemies = 0;
    private bool isSpawning = false;

    private void Start()
    {
        if (coreTarget == null)
        {
            GameObject coreObj = GameObject.FindGameObjectWithTag("Core");
            if (coreObj != null) coreTarget = coreObj.transform;
        }
    }

    // Hubungkan fungsi ini ke tombol UI "Start Wave"
    public void StartNextWave()
    {
        if (IsWaveActive || currentWaveIndex >= waves.Count) return;

        StartCoroutine(SpawnWaveRoutine(waves[currentWaveIndex]));
    }

    private IEnumerator SpawnWaveRoutine(WaveConfig wave)
    {
        IsWaveActive = true;
        isSpawning = true;
        OnWaveStarted?.Invoke(CurrentWaveNumber, TotalWaves);

        // Susun daftar musuh yang akan muncul pada wave ini
        List<EnemyController> spawnQueue = new List<EnemyController>();
        for (int i = 0; i < wave.orcCount; i++) spawnQueue.Add(orcPrefab);
        for (int i = 0; i < wave.tulkunCount; i++) spawnQueue.Add(tulkunPrefab);

        // Acak urutan kemunculan agar Orc dan Tulkun bercampur alami
        for (int i = 0; i < spawnQueue.Count; i++)
        {
            int randomIndex = UnityEngine.Random.Range(i, spawnQueue.Count);
            (spawnQueue[i], spawnQueue[randomIndex]) = (spawnQueue[randomIndex], spawnQueue[i]);
        }

        // Munculkan musuh satu per satu
        foreach (EnemyController prefabToSpawn in spawnQueue)
        {
            SpawnEnemy(prefabToSpawn, wave.activeSpawnPointIndices);
            yield return new WaitForSeconds(wave.spawnInterval);
        }

        isSpawning = false;
        CheckWaveCompletion();
    }

    private void SpawnEnemy(EnemyController prefab, int[] allowedIndices)
    {
        if (prefab == null || spawnPoints.Length == 0) return;

        // Pilih titik spawn secara acak dari indeks yang diizinkan pada wave ini
        int chosenIndex = 0;
        if (allowedIndices != null && allowedIndices.Length > 0)
        {
            int rawIndex = allowedIndices[UnityEngine.Random.Range(0, allowedIndices.Length)];
            chosenIndex = Mathf.Clamp(rawIndex, 0, spawnPoints.Length - 1);
        }

        Transform point = spawnPoints[chosenIndex];
        EnemyController enemyInstance = Instantiate(prefab, point.position, Quaternion.identity);
        enemyInstance.SetTarget(coreTarget);

        aliveEnemies++;
        enemyInstance.OnEnemyDied += HandleEnemyDied;
    }

    private void HandleEnemyDied(EnemyController enemy)
    {
        enemy.OnEnemyDied -= HandleEnemyDied;
        aliveEnemies = Mathf.Max(0, aliveEnemies - 1);
        CheckWaveCompletion();
    }

    private void CheckWaveCompletion()
    {
        // Wave selesai jika semua musuh sudah selesai di-spawn DAN semuanya sudah mati
        if (!isSpawning && aliveEnemies <= 0 && IsWaveActive)
        {
            IsWaveActive = false;
            int finishedWave = CurrentWaveNumber;
            currentWaveIndex++;

            OnWaveCompleted?.Invoke(finishedWave);

            if (currentWaveIndex >= waves.Count)
            {
                OnAllWavesCompleted?.Invoke();
            }
        }
    }
}