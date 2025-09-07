using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    [System.Serializable]
    public class Pool
    {
        public string tag;
        public GameObject prefab;
        public int size;
    }

    public static PoolManager Instance;
    private void Awake() 
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
            InitializePools();
            Debug.Log("✅ PoolManager Instance created");
        }
        else
        {
            Debug.LogWarning("⚠️ Multiple PoolManagers detected, destroying duplicate");
            Destroy(gameObject);
        }
    }

    public List<Pool> pools;
    private Dictionary<string, Queue<GameObject>> poolDictionary;
    private Dictionary<string, Transform> poolParents;

    void InitializePools()
    {
        poolDictionary = new Dictionary<string, Queue<GameObject>>();
        poolParents = new Dictionary<string, Transform>();

        foreach (var pool in pools)
        {
            // Create parent container for this pool
            GameObject poolParent = new GameObject($"Pool_{pool.tag}");
            poolParent.transform.SetParent(transform);
            poolParents.Add(pool.tag, poolParent.transform);

            Queue<GameObject> objectPool = new Queue<GameObject>();

            for (int i = 0; i < pool.size; i++)
            {
                GameObject obj = Instantiate(pool.prefab, poolParent.transform);
                obj.name = $"{pool.prefab.name}_{i:00}";
                obj.SetActive(false);
                objectPool.Enqueue(obj);
            }

            poolDictionary.Add(pool.tag, objectPool);
        }
    }

    public GameObject SpawnFromPool(string tag, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogWarning($"Pool with tag {tag} doesn't exist.");
            return null;
        }

        Queue<GameObject> objectQueue = poolDictionary[tag];
        
        if (objectQueue.Count == 0)
        {
            Debug.LogWarning($"Pool with tag {tag} is empty! Consider increasing pool size.");
            return null;
        }

        GameObject obj = objectQueue.Dequeue();
        
        // Set position/rotation BEFORE activating to avoid NavMeshAgent issues
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);

        // Keep object under pool parent to maintain organization
        // Don't move to scene root unless specifically needed

        if (obj.TryGetComponent<IPooledObject>(out var pooledObj))
            pooledObj.OnSpawnFromPool();

        return obj;
    }

    public void ReturnToPool(string tag, GameObject obj)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogWarning($"Pool with tag {tag} doesn't exist.");
            return;
        }

        if (obj.TryGetComponent<IPooledObject>(out var pooledObj))
            pooledObj.OnReturnToPool();

        obj.SetActive(false);

        // Ensure object is back under its pool parent
        if (poolParents.ContainsKey(tag))
        {
            obj.transform.SetParent(poolParents[tag]);
        }

        poolDictionary[tag].Enqueue(obj);
    }

    // Enhanced spawn method that allows keeping objects under pool parent
    public GameObject SpawnFromPoolUnderParent(string tag, Vector3 position, Quaternion rotation, bool keepUnderPoolParent = true)
    {
        GameObject obj = SpawnFromPool(tag, position, rotation);
        
        if (obj != null && !keepUnderPoolParent)
        {
            obj.transform.SetParent(null); // Move to scene root if needed
        }
        
        return obj;
    }

    // Method to expand pool size if needed
    public void ExpandPool(string tag, int additionalSize)
    {
        if (!poolDictionary.ContainsKey(tag) || !poolParents.ContainsKey(tag))
        {
            Debug.LogWarning($"Pool with tag {tag} doesn't exist.");
            return;
        }

        // Find the original prefab
        GameObject prefab = null;
        foreach (var pool in pools)
        {
            if (pool.tag == tag)
            {
                prefab = pool.prefab;
                pool.size += additionalSize; // Update the size
                break;
            }
        }

        if (prefab == null) return;

        Queue<GameObject> objectQueue = poolDictionary[tag];
        Transform poolParent = poolParents[tag];

        for (int i = 0; i < additionalSize; i++)
        {
            GameObject obj = Instantiate(prefab, poolParent);
            obj.name = $"{prefab.name}_{objectQueue.Count + i:00}";
            obj.SetActive(false);
            objectQueue.Enqueue(obj);
        }

        Debug.Log($"Expanded pool '{tag}' by {additionalSize} objects.");
    }

    [ContextMenu("Debug Pool Status")]
    public void DebugPoolStatus()
    {
        Debug.Log("=== POOL STATUS DEBUG ===");
        
        foreach (var kvp in poolDictionary)
        {
            Debug.Log($"Pool '{kvp.Key}': {kvp.Value.Count} available objects");
            
            if (poolParents.ContainsKey(kvp.Key))
            {
                Transform parent = poolParents[kvp.Key];
                int activeChildren = 0;
                int inactiveChildren = 0;
                
                foreach (Transform child in parent)
                {
                    if (child.gameObject.activeInHierarchy)
                        activeChildren++;
                    else
                        inactiveChildren++;
                }
                
                Debug.Log($"  - Parent: {parent.name}, Active: {activeChildren}, Inactive: {inactiveChildren}");
            }
        }
        
        Debug.Log("========================");
    }

    public Transform GetPoolParent(string tag)
    {
        return poolParents.ContainsKey(tag) ? poolParents[tag] : null;
    }
}

public interface IPooledObject
{
    void OnSpawnFromPool();
    void OnReturnToPool();
}