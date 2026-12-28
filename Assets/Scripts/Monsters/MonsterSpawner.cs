using System.Collections.Generic;
using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [Header("Management")]
    public MonsterManager monsterManager;
    [Header("Monster Settings")]
    public GameObject[] monsterPrefabs;

    [Header("Spawn Settings")]
    public Transform[] spawnPoints;
    public int spawnCount = 3;
    [Header("Spawn Safety")]
    public float minSpawnDistance = 2f;
    [Header("Target")]
    public Transform target;

    [Header("Options")]
    public bool spawnOnStart = true;

    void Start()
    {
        if (spawnOnStart)
        {
            SpawnMonsters();
        }
    }


    public void SpawnMonsters()
    {
        if (monsterPrefabs == null || monsterPrefabs.Length == 0)
        {
            Debug.LogWarning("No Monster Prefabs assigned!");
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("No Spawn Points assigned!");
            return;
        }

        // คัดลอกจุดเกิดที่ใช้งานได้
        List<Transform> availablePoints =
            new List<Transform>();

        foreach (Transform point in spawnPoints)
        {
            if (point != null)
                availablePoints.Add(point);
        }

        if (availablePoints.Count < spawnCount)
        {
            Debug.LogWarning(
                "Not enough Spawn Points! " +
                "Please add more Spawn Points."
            );
        }

        int totalToSpawn = Mathf.Min(
            spawnCount,
            availablePoints.Count
        );

        for (int i = 0; i < totalToSpawn; i++)
        {
            // สุ่ม Prefab
            GameObject prefab = monsterPrefabs[
                Random.Range(0, monsterPrefabs.Length)
            ];

            // สุ่มจุดเกิดที่ยังไม่ถูกใช้
            int randomIndex = Random.Range(
                0,
                availablePoints.Count
            );

            Transform spawnPoint = availablePoints[randomIndex];

            // นำจุดที่ใช้แล้วออก
            availablePoints.RemoveAt(randomIndex);

            // สร้าง Monster
            GameObject monster = Instantiate(
                prefab,
                spawnPoint.position,
                Quaternion.identity
            );
            // ลงทะเบียนมอนสเตอร์กับ MonsterManager
            SetupMonster(monster);

        }
    }


    public bool SpawnOne()
    {
        if (monsterPrefabs == null || monsterPrefabs.Length == 0)
        {
            Debug.LogWarning("No Monster Prefabs assigned!");
            return false;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("No Spawn Points assigned!");
            return false;
        }

        if (monsterManager == null)
        {
            Debug.LogWarning("MonsterManager is missing!");
            return false;
        }

        // ค้นหาจุดเกิดที่ปลอดภัย
        List<Transform> availablePoints = new List<Transform>();

        foreach (Transform point in spawnPoints)
        {
            if (point == null)
                continue;

            if (monsterManager.IsSpawnPositionClear(
                point.position, minSpawnDistance))
            {
                availablePoints.Add(point);
            }
        }

        if (availablePoints.Count == 0)
        {
            Debug.LogWarning("No safe spawn points available!");
            return false;
        }

        // สุ่มเฉพาะจุดที่ปลอดภัย
        Transform spawnPoint = availablePoints[
            Random.Range(0, availablePoints.Count)
        ];

        GameObject prefab = monsterPrefabs[
            Random.Range(0, monsterPrefabs.Length)
        ];

        GameObject monster = Instantiate(
            prefab,
            spawnPoint.position,
            Quaternion.identity
        );

        SetupMonster(monster);

        return true;
    }


    void SetupMonster(GameObject monster)
    {
        Health health = monster.GetComponent<Health>();

        if (health != null && monsterManager != null)
        {
            monsterManager.RegisterMonster(health);
        }
        else
        {
            Debug.LogWarning(
                "Monster Health or MonsterManager is missing!"
            );
        }

        MonoBehaviour[] behaviours =
            monster.GetComponentsInChildren<MonoBehaviour>(true);

        foreach (MonoBehaviour behaviour in behaviours)
        {
            if (behaviour is IEnemyAI enemyAI)
            {
                enemyAI.SetTarget(target);
            }
        }
    }

}
