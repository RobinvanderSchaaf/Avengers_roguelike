using UnityEngine;
using UnityEngine.AI;

public class DebugEnemySpawner : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject enemyPrefab;

    [Header("Target")]
    public GameObject player;

    [Header("Keys")]
    public KeyCode spawnKey = KeyCode.E;
    public KeyCode killNearestKey = KeyCode.K;
    public KeyCode killAllKey = KeyCode.X;

    [Header("Spawning")]
    public float spawnRadius = 4f;
    public float spawnRingJitter = 0.5f;
    public float sampleRadius = 3f;
    public int maxEnemies = 30;


    void Start()
    {
        player = GameObject.FindWithTag("Player");
    }

    void Update()
    {
        if (Input.GetKeyDown(spawnKey)) SpawnAroundPlayer();
        if (Input.GetKeyDown(killNearestKey)) KillNearestToPlayer();
        if (Input.GetKeyDown(killAllKey)) KillAll();
    }

    void SpawnAroundPlayer()
    {
        if (enemyPrefab == null || player == null)
        {
            Debug.LogWarning("[DebugEnemySpawner] Enemy prefab or player not assigned.");
            return;
        }

        var existing = FindObjectsByType<EnemyAI>();
        if (existing.Length >= maxEnemies)
        {
            Debug.Log($"[DebugEnemySpawner] Cap reached ({maxEnemies}).");
            return;
        }

        float angle = Random.Range(0f, Mathf.PI * 2f);
        float dist = spawnRadius + Random.Range(-spawnRingJitter, spawnRingJitter);

        Vector2 playerPos = player.transform.position;
        Vector2 spawnPos = playerPos + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * dist;

        NavMeshHit hit;
        if (!NavMesh.SamplePosition(spawnPos, out hit, sampleRadius, NavMesh.AllAreas))
        {
            Debug.LogWarning("[DebugEnemySpawner] No NavMesh near the spawn ring.");
            return;
        }

        Instantiate(enemyPrefab, hit.position, Quaternion.identity);
    }

    void KillNearestToPlayer()
    {
        if (player == null) return;

        var enemies = FindObjectsByType<EnemyAI>();
        if (enemies.Length == 0) return;

        Vector2 playerPos = player.transform.position;

        EnemyAI nearest = null;
        float bestDist = float.MaxValue;

        foreach (var e in enemies)
        {
            float d = ((Vector2)e.transform.position - playerPos).sqrMagnitude;
            if (d < bestDist) { bestDist = d; nearest = e; }
        }

        if (nearest != null) Destroy(nearest.gameObject);
    }

    void KillAll()
    {
        var enemies = FindObjectsByType<EnemyAI>();
        foreach (var e in enemies) Destroy(e.gameObject);
        Debug.Log($"[DebugEnemySpawner] Killed {enemies.Length} enemies.");
    }
}