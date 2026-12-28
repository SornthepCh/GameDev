
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterManager : MonoBehaviour
{
    public static MonsterManager Instance { get; private set; }

    [Header("Monster Statistics")]
    [SerializeField] private int aliveMonsterCount;

    [Header("Respawn Settings")]
    [SerializeField] private MonsterSpawner monsterSpawner;
    [SerializeField] private int maxAliveMonsters = 5;
    [SerializeField] private float respawnDelay = 5f;

    private HashSet<Health> activeMonsters =
        new HashSet<Health>();

    private Coroutine respawnCoroutine;

    public int AliveMonsterCount => activeMonsters.Count;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("Multiple MonsterManagers detected!");
            return;
        }

        Instance = this;
    }

    public void RegisterMonster(Health monster)
    {
        if (monster == null)
            return;

        if (activeMonsters.Add(monster))
        {
            aliveMonsterCount = activeMonsters.Count;

            Debug.Log(
                "Monster Registered: " + monster.name +
                " | Alive: " + aliveMonsterCount
            );
        }
    }

    public void UnregisterMonster(Health monster)
    {
        if (monster == null)
            return;

        if (activeMonsters.Remove(monster))
        {
            aliveMonsterCount = activeMonsters.Count;

            Debug.Log(
                "Monster Removed: " + monster.name +
                " | Alive: " + aliveMonsterCount
            );

            // เริ่มระบบ Respawn
            if (respawnCoroutine == null)
            {
                respawnCoroutine =
                    StartCoroutine(RespawnRoutine());
            }
        }
    }

    IEnumerator RespawnRoutine()
    {
        while (activeMonsters.Count < maxAliveMonsters)
        {
            yield return new WaitForSeconds(respawnDelay);

            if (activeMonsters.Count >= maxAliveMonsters)
                break;

            if (monsterSpawner == null)
            {
                Debug.LogWarning("MonsterSpawner is missing!");
                break;
            }

            bool spawned = monsterSpawner.SpawnOne();

            if (!spawned)
            {
                Debug.LogWarning("Monster Respawn failed!");
                break;
            }
        }

        respawnCoroutine = null;
    }
    public bool IsSpawnPositionClear(Vector2 position, float minDistance)
    {
        foreach (Health monster in activeMonsters)
        {
            if (monster == null)
                continue;

            float distance = Vector2.Distance(
                position,
                monster.transform.position
            );

            if (distance < minDistance)
                return false;
        }

        return true;
    }
    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
