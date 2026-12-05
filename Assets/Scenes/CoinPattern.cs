using System.Collections.Generic;
using UnityEngine;

public class CoinPattern : MonoBehaviour
{
    public GameObject coinPrefab;
    public float laneDistance = 2f;
    public float coinHeight = 1f;
    public float startZ = 5f;
    public float coinSpacing = 3f;

    public enum Pattern { None, StraightLine, Zigzag, Arc, Diamond, Scatter }

    [Header("Pattern Settings")]
    public bool autoPickPattern = true;
    public Pattern forcedPattern = Pattern.None;

    private List<GameObject> spawned = new List<GameObject>();

    public void SpawnPattern()
    {
        ClearSpawned();
        Pattern pat = autoPickPattern ? (Pattern)Random.Range(1, 6) : forcedPattern;
        if (pat == Pattern.None) return;

        switch (pat)
        {
            case Pattern.StraightLine: SpawnLine(); break;
            case Pattern.Zigzag:       SpawnZigzag(); break;
            case Pattern.Arc:          SpawnArc(); break;
            case Pattern.Diamond:      SpawnDiamond(); break;
            case Pattern.Scatter:      SpawnScatter(); break;
        }
    }

    void SpawnLine()
    {
        int lane = Random.Range(0, 3);
        float x = (lane - 1) * laneDistance;
        for (int i = 0; i < 8; i++)
            Place(x, coinHeight, startZ + i * coinSpacing);
    }

    void SpawnZigzag()
    {
        int lane = 0; int dir = 1;
        for (int i = 0; i < 8; i++)
        {
            Place((lane - 1) * laneDistance, coinHeight, startZ + i * coinSpacing);
            lane += dir;
            if (lane > 2 || lane < 0) { dir *= -1; lane += dir * 2; }
        }
    }

    void SpawnArc()
    {
        for (int i = 0; i < 7; i++)
        {
            float t = i / 6f;
            float h = coinHeight + 2.5f * Mathf.Sin(t * Mathf.PI);
            Place(0f, h, startZ + i * coinSpacing);
        }
    }

    void SpawnDiamond()
    {
        float z = startZ;
        Place(0f, coinHeight, z); z += coinSpacing;
        Place(-laneDistance, coinHeight, z);
        Place(laneDistance, coinHeight, z); z += coinSpacing;
        Place(0f, coinHeight, z); z += coinSpacing;
        Place(-laneDistance, coinHeight, z);
        Place(laneDistance, coinHeight, z); z += coinSpacing;
        Place(0f, coinHeight, z);
    }

    void SpawnScatter()
    {
        for (int i = 0; i < 6; i++)
        {
            int lane = Random.Range(0, 3);
            Place((lane - 1) * laneDistance, coinHeight, startZ + Random.Range(0f, 24f));
        }
    }

    void Place(float x, float y, float z)
    {
        if (coinPrefab == null) return;
        var c = Instantiate(coinPrefab, transform);
        c.transform.localPosition = new Vector3(x, y, z);
        spawned.Add(c);
    }

    public void ClearSpawned()
    {
        foreach (var o in spawned) if (o != null) Destroy(o);
        spawned.Clear();
    }

    void OnDisable() { ClearSpawned(); }
}
