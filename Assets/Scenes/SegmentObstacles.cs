using System.Collections.Generic;
using UnityEngine;

public class SegmentObstacles : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;
    public float laneDistance = 2f;
    public int rows = 3;
    public float firstRowZ = 8f;
    public float rowSpacing = 8f;
    public float rowChance = 0.7f;
    public GameObject coinPrefab;

    [Header("Interactive Rows (built in code — no prefabs needed)")]
    [Range(0f, 1f)] public float specialRowChance = 0f;
    public bool enableSlideBars = false;
    public bool enableJumpLogs = false;
    public bool enableWaterCrossings = false;
    public bool enableVineArches = false;

    [Header("Power-Up Spawning")]
    public GameObject[] powerUpPrefabs;
    [Range(0f, 1f)] public float powerUpChance = 0.08f;

    private readonly List<GameObject> spawned = new List<GameObject>();

    void Awake()
    {
        specialRowChance = 0f;
        enableSlideBars = false;
        enableJumpLogs = false;
        enableWaterCrossings = false;
        enableVineArches = false;
    }

    public void Populate()
    {
        ClearSpawned();
        float chance = (DifficultyManager.Instance != null)
            ? DifficultyManager.Instance.CurrentRowChance : rowChance;
        bool usedWater = false;

        for (int r = 0; r < rows; r++)
        {
            if (Random.value > chance) continue;
            float z = firstRowZ + r * rowSpacing;

            // sometimes replace a normal row with an interactive feature
            if (specialRowChance > 0f && Random.value < specialRowChance && SpawnSpecialRow(z, ref usedWater))
                continue;

            // normal row — one lane guaranteed clear
            int clearLane = Random.Range(0, 3);
            if (coinPrefab != null) PlaceCoin(clearLane, z);
            for (int lane = 0; lane < 3; lane++)
            {
                if (lane == clearLane) continue;
                if (Random.value < 0.5f) continue;
                PlaceObstacle(lane, z);
            }
        }

        // decorative vine arch somewhere along the segment (disabled by default)
        if (enableVineArches && specialRowChance > 0f && Random.value < 0.45f)
        {
            float az = firstRowZ + Random.Range(0f, Mathf.Max(1, rows - 1) * rowSpacing) + rowSpacing * 0.4f;
            spawned.Add(ObstacleBuilder.BuildVineArch(transform, az, obstaclePrefabs));
        }

        // power-up
        if (powerUpPrefabs != null && powerUpPrefabs.Length > 0 && Random.value < powerUpChance)
        {
            int lane = Random.Range(0, 3);
            float z = firstRowZ + Random.Range(0, rows) * rowSpacing;
            var prefab = powerUpPrefabs[Random.Range(0, powerUpPrefabs.Length)];
            var obj = Instantiate(prefab, transform);
            obj.transform.localPosition = new Vector3((lane - 1) * laneDistance, 1.5f, z);
            spawned.Add(obj);
        }
    }

    bool SpawnSpecialRow(float z, ref bool usedWater)
    {
        int pick = Random.Range(0, 3);
        for (int attempt = 0; attempt < 3; attempt++, pick = (pick + 1) % 3)
        {
            if (pick == 0 && enableSlideBars)
            {
                spawned.Add(ObstacleBuilder.BuildSlideBar(transform, z, obstaclePrefabs));
                CoinLineLow(z);          // low coins reward the slide
                return true;
            }
            if (pick == 1 && enableJumpLogs)
            {
                spawned.Add(ObstacleBuilder.BuildJumpLog(transform, z, obstaclePrefabs));
                CoinArc(z);              // arc of coins over the jump
                return true;
            }
            if (pick == 2 && enableWaterCrossings && !usedWater)
            {
                usedWater = true;        // max one water crossing per segment
                spawned.Add(ObstacleBuilder.BuildWaterCrossing(transform, z));
                CoinArc(z);
                return true;
            }
        }
        return false;
    }

    void CoinArc(float z)
    {
        if (coinPrefab == null) return;
        for (int i = 0; i < 5; i++)
        {
            float t = i / 4f;
            float zz = z - 2.5f + 5f * t;
            float y = 1f + 2.2f * Mathf.Sin(t * Mathf.PI);
            var c = Instantiate(coinPrefab, transform);
            c.transform.localPosition = new Vector3(0f, y, zz);
            spawned.Add(c);
        }
    }

    void CoinLineLow(float z)
    {
        if (coinPrefab == null) return;
        for (int i = 0; i < 3; i++)
        {
            var c = Instantiate(coinPrefab, transform);
            c.transform.localPosition = new Vector3(0f, 0.7f, z - 1.2f + i * 1.2f);
            spawned.Add(c);
        }
    }

    void PlaceObstacle(int lane, float localZ)
    {
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0) return;
        var prefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
        var obj = Instantiate(prefab, transform);
        obj.transform.localPosition = new Vector3((lane - 1) * laneDistance, 0f, localZ);
        NearMissZone.AttachTo(obj);
        spawned.Add(obj);
    }

    void PlaceCoin(int lane, float localZ)
    {
        if (coinPrefab == null) return;
        var c = Instantiate(coinPrefab, transform);
        c.transform.localPosition = new Vector3((lane - 1) * laneDistance, 1f, localZ);
        spawned.Add(c);
    }

    public void ClearSpawned()
    {
        foreach (var o in spawned)
            if (o != null) Destroy(o);
        spawned.Clear();
    }
}
