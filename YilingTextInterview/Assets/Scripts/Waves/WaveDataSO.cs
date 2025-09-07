using UnityEngine;

[CreateAssetMenu(menuName = "Waves/Wave Data", fileName = "WaveData")]
public class WaveDataSO : ScriptableObject
{
    [System.Serializable]
    public class EnemySpawnInfo
    {
        public GameObject enemyPrefab;
        public int count = 5;

        [Header("Spawn Rate")]
        public AnimationCurve spawnCurve = AnimationCurve.Linear(0, 1f, 1, 1f);
        // X = normalized time (0 → 1 across the wave)
        // Y = spawn interval at that moment (seconds)
    }

    [Header("Wave Settings")]
    public string waveName;
    public EnemySpawnInfo[] enemies;
    public float timeBeforeNextWave = 5f;
    
}
