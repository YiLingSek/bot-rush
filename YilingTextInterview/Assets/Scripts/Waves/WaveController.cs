using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveController : MonoBehaviour
{
    [Header("Wave Setup")]
    public WaveDataSO[] waves;  
    public Transform[] spawnPoints;  

    private int currentWaveIndex = -1;
    private bool waveInProgress = false;
    private int enemiesAliveInCurrentWave = 0;
    private bool allEnemiesSpawned = false;
    
    private HashSet<Enemy> activeEnemies = new HashSet<Enemy>();

    void Start()
    {
        // Subscribe to enemy death events
        Enemy.OnAnyEnemyDied += OnEnemyDied;
        
        StartNextWave();
    }
    
    void OnDestroy()
    {
        // Unsubscribe to prevent memory leaks
        Enemy.OnAnyEnemyDied -= OnEnemyDied;
    }

    public void StartNextWave()
    {
        if (waveInProgress) return;

        currentWaveIndex++;
        if (currentWaveIndex < waves.Length)
        {
            Debug.Log($"WaveController: Starting wave {currentWaveIndex + 1}/{waves.Length}");
            StartCoroutine(HandleWave(waves[currentWaveIndex]));
        }
        else
        {
            Debug.Log("WaveController: All waves completed! Victory!");
            StartCoroutine(HandleVictory());
        }
    }

    private IEnumerator HandleWave(WaveDataSO wave)
    {
        waveInProgress = true;
        allEnemiesSpawned = false;
        enemiesAliveInCurrentWave = 0;
        activeEnemies.Clear(); // Clear any leftover references

        Debug.Log($"WaveController: Spawning enemies for wave {currentWaveIndex + 1}");

        // Spawn all enemies in the wave
        foreach (var enemyInfo in wave.enemies)
        {
            for (int i = 0; i < enemyInfo.count; i++)
            {
                string enemyTag = enemyInfo.enemyPrefab.tag;
                Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

                GameObject enemyObj = PoolManager.Instance.SpawnFromPool(enemyTag, spawnPoint.position, Quaternion.identity);
                
                if (enemyObj != null)
                {
                    Enemy enemyComponent = enemyObj.GetComponent<Enemy>();
                    if (enemyComponent != null)
                    {
                        activeEnemies.Add(enemyComponent);
                        enemiesAliveInCurrentWave++;
                        Debug.Log($"WaveController: Spawned enemy. Total alive: {enemiesAliveInCurrentWave}");
                    }
                    else
                    {
                        Debug.LogError($"WaveController: Spawned object {enemyObj.name} doesn't have Enemy component!");
                    }
                }
                else
                {
                    Debug.LogWarning($"WaveController: Failed to spawn enemy with tag {enemyTag}");
                }

                // Calculate spawn interval using curve
                if (i < enemyInfo.count - 1) // Don't wait after last enemy
                {
                    float t = (float)i / Mathf.Max(1, enemyInfo.count - 1);
                    float interval = enemyInfo.spawnCurve.Evaluate(t);
                    yield return new WaitForSeconds(interval);
                }
            }
        }

        allEnemiesSpawned = true;
        Debug.Log($"WaveController: All enemies spawned for wave {currentWaveIndex + 1}. Waiting for elimination...");

        // Wait for all enemies to be killed
        yield return StartCoroutine(WaitForAllEnemiesKilled());

        Debug.Log($"WaveController: Wave {currentWaveIndex + 1} completed!");
        waveInProgress = false;

        // Wait before starting next wave
        yield return StartCoroutine(CountdownToNextWave(wave));


        StartNextWave();
    }

    private void OnEnemyDied(Enemy enemy)
    {
        if (activeEnemies.Contains(enemy))
        {
            activeEnemies.Remove(enemy);
            enemiesAliveInCurrentWave--;
            
            Debug.Log($"WaveController: Enemy died. Remaining: {enemiesAliveInCurrentWave}");
            
            // Optional: Check if wave is complete here for immediate feedback
            if (allEnemiesSpawned && enemiesAliveInCurrentWave <= 0)
            {
                Debug.Log($"WaveController: All enemies eliminated for wave {currentWaveIndex + 1}!");
            }
        }
    }
    
    private IEnumerator WaitForAllEnemiesKilled()
    {
        Debug.Log("WaveController: Waiting for all enemies to be killed...");
        
        while (enemiesAliveInCurrentWave > 0)
        {
            yield return new WaitForSeconds(0.1f);
        }
        
        Debug.Log("WaveController: All enemies eliminated!");
    }

    private IEnumerator CountdownToNextWave(WaveDataSO wave)
    {
        float currentTimer = wave.timeBeforeNextWave;

        while (currentTimer >= 0)
        {
            currentTimer -= Time.deltaTime;
            if (GameManager.Instance)
            {
                GameManager.Instance.UpdateWaveTimer(currentTimer);
            }

            yield return null;
        }

        if (GameManager.Instance)
        {
            GameManager.Instance.NextWave();
        }
    }
    
    private IEnumerator HandleVictory()
    {
        Debug.Log("WaveController: Player victory! Loading victory screen...");

        // Wait a moment for any final effects/celebrations
        yield return new WaitForSeconds(2f);

        // Load victory/game over screen (but as a victory, not defeat)
        if (GameManager.Instance != null)
        {
            // Optional: Set victory flag
            // GameManager.Instance.SetGameResult(true);
            GameManager.Instance.LoadGameOver();
        }
        else
        {
            Debug.LogError("WaveController: GameManager instance not found!");
        }
    }

    // Public getters for other systems
    public int GetCurrentWave() => currentWaveIndex + 1;
    public int GetTotalWaves() => waves.Length;
    public int GetEnemiesAlive() => enemiesAliveInCurrentWave;
    public bool IsWaveInProgress() => waveInProgress;
    public bool IsLastWave() => currentWaveIndex >= waves.Length - 1;
}