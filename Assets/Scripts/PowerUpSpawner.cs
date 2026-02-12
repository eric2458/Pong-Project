using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    [Header("Prefabs (index 0 will spawn first)")]
    public GameObject[] powerUpPrefabs;

    [Header("Spawn after N rounds")]
    public int roundsToSpawn = 2;
    [Tooltip("If true, alternate prefabs in order (0,1,0,1...).")]
    public bool alternateOrder = true;

    [Header("Spawn area (world coords)")]
    public float xMin = -4f, xMax = 4f, yMin = -3f, yMax = 3f;
    public float spawnZ = 0f;
    public float spawnCheckRadius = 0.6f;
    public int maxSpawnAttempts = 10;

    // internal
    private int roundCounter = 0;
    private int nextIndex = 0;
    
    public void NotifyRoundComplete()
    {
        roundCounter++;
        if (roundCounter >= roundsToSpawn)
        {
            SpawnNext();
            roundCounter = 0;
        }
    }

    void SpawnNext()
    {
        if (powerUpPrefabs == null || powerUpPrefabs.Length == 0) return;

        int idx;
        if (alternateOrder)
        {
            idx = nextIndex % powerUpPrefabs.Length;
            nextIndex = (nextIndex + 1) % powerUpPrefabs.Length;
        }
        else
        {
            idx = Random.Range(0, powerUpPrefabs.Length);
        }

        TrySpawnAtRandomPosition(powerUpPrefabs[idx]);
    }

    void TrySpawnAtRandomPosition(GameObject prefab)
    {
        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            Vector3 pos = new Vector3(
                Random.Range(xMin, xMax),
                Random.Range(yMin, yMax),
                spawnZ
            );

            Collider[] hits = Physics.OverlapSphere(pos, spawnCheckRadius);
            bool blocked = false;
            foreach (var c in hits)
            {
                if (c.GetComponent<PowerUp>() != null) { blocked = true; break; }
                if (c.CompareTag("Paddle") || c.CompareTag("Ball") || c.CompareTag("Wall")) { blocked = true; break; }
            }
            if (blocked) continue;

            Instantiate(prefab, pos, Quaternion.identity);
            return;
        }
        
        Instantiate(prefab, new Vector3(0f, 0f, spawnZ), Quaternion.identity);
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector3 center = new Vector3((xMin + xMax) * 0.5f, (yMin + yMax) * 0.5f, spawnZ);
        Vector3 size = new Vector3(Mathf.Abs(xMax - xMin), Mathf.Abs(yMax - yMin), 0.1f);
        Gizmos.DrawWireCube(center, size);
    }
}

