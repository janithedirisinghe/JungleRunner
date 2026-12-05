using System.Collections.Generic;
using UnityEngine;

public class SegmentRuins : MonoBehaviour
{
    [Header("Ruin Obstacles")]
    public GameObject[] ruinObstaclePrefabs;
    public float laneDistance = 2f;
    public int rows = 4;
    public float firstRowZ = 6f;
    public float rowSpacing = 6f;

    [Header("Bonus Coins")]
    public GameObject gemCoinPrefab;
    public int gemsPerSegment = 3;

    private List<GameObject> spawned = new List<GameObject>();

    void OnEnable() { Populate(); }

    public void Populate()
    {
        Clear();
        for (int r = 0; r < rows; r++)
        {
            float z = firstRowZ + r * rowSpacing;
            int clearLane = Random.Range(0, 3);
            for (int lane = 0; lane < 3; lane++)
            {
                if (lane == clearLane) continue;
                if (Random.value < 0.4f) continue;
                PlaceRuinObstacle(lane, z);
            }
        }
        if (gemCoinPrefab != null)
        {
            for (int i = 0; i < gemsPerSegment; i++)
            {
                float z = firstRowZ + Random.Range(0f, rows * rowSpacing);
                int lane = Random.Range(0, 3);
                var gem = Instantiate(gemCoinPrefab, transform);
                gem.transform.localPosition = new Vector3((lane - 1) * laneDistance, 1.2f, z);
                spawned.Add(gem);
            }
        }
    }

    void PlaceRuinObstacle(int lane, float z)
    {
        if (ruinObstaclePrefabs == null || ruinObstaclePrefabs.Length == 0) return;
        var prefab = ruinObstaclePrefabs[Random.Range(0, ruinObstaclePrefabs.Length)];
        var obj = Instantiate(prefab, transform);
        obj.transform.localPosition = new Vector3((lane - 1) * laneDistance, 0f, z);
        obj.transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        spawned.Add(obj);
    }

    void Clear()
    {
        foreach (var o in spawned) if (o != null) Destroy(o);
        spawned.Clear();
    }

    void OnDisable() { Clear(); }
}
