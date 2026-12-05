using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrackSpawner : MonoBehaviour
{
    [System.Serializable]
    public class SegmentEntry
    {
        public string label;
        public GameObject prefab;
        [Range(0f, 1f)] public float baseWeight = 0.5f;
        public int minGap = 2;
        public bool isSpecial = true;
        [HideInInspector] public int segmentsSinceLast;
    }

    [Header("Segment Catalogue")]
    public SegmentEntry[] segmentCatalogue;

    [Tooltip("Fallback normal segment")]
    public GameObject normalSegmentPrefab;
    public GameObject pondSegmentPrefab;

    [Header("Player")]
    public Transform player;

    [Header("Track Settings")]
    public int segmentsOnScreen = 7;
    public float segmentLength = 30f;

    [Header("Pond Mixing")]
    [Range(0f, 1f)] public float pondChance = 0.25f;
    public int minPondRun = 2;
    public int maxPondRun = 4;

    [Header("Height Recovery")]
    public float recoveryPerSegment = 0.5f;

    [Header("Start Settings")]
    public int safeSegmentsAtStart = 4;

    [Header("Transition Smoothing")]
    [Tooltip("Extra Z overlap between segments to prevent gap flicker")]
    public float segmentOverlap = 0.3f;

    // object pool
    private Dictionary<string, Queue<GameObject>> pool = new Dictionary<string, Queue<GameObject>>();

    // state
    private List<GameObject> activeSegments = new List<GameObject>();
    private float nextSpawnZ;
    private float currentGroundY;
    private int safeRemaining;
    private bool inPondRun;
    private int pondRunLeft;
    private bool lastWasPond;
    private GameObject lastSegment;

    void Awake()
    {
        MatchCameraToGround();
        PreloadPool(normalSegmentPrefab, 5);
        if (pondSegmentPrefab != null) PreloadPool(pondSegmentPrefab, 4);
        if (segmentCatalogue != null)
            foreach (var e in segmentCatalogue)
                if (e.prefab != null) PreloadPool(e.prefab, 2);
    }

    void MatchCameraToGround()
    {
        var cam = Camera.main;
        if (cam == null) return;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.35f, 0.22f, 0.12f);
    }

    void Start()
    {
        safeRemaining = safeSegmentsAtStart;
        currentGroundY = 0f;
        nextSpawnZ = 0f;
        if (segmentCatalogue != null)
            foreach (var e in segmentCatalogue)
                e.segmentsSinceLast = e.minGap;

        StartCoroutine(DeactivateNextFrame());

        for (int i = 0; i < segmentsOnScreen; i++)
            SpawnSegment(i >= 2);
    }

    void Update()
    {
        if (activeSegments.Count == 0 || player == null) return;
        while (activeSegments.Count > 0 &&
               player.position.z - activeSegments[0].transform.position.z > segmentLength * 1.5f)
        {
            ReturnToPool(activeSegments[0]);
            activeSegments.RemoveAt(0);
            SpawnSegment(true);
        }
    }

    // ── Pool ──
    void PreloadPool(GameObject prefab, int count)
    {
        string key = prefab.name;
        if (!pool.ContainsKey(key)) pool[key] = new Queue<GameObject>();
        for (int i = 0; i < count; i++)
        {
            var obj = Instantiate(prefab, transform);
            obj.transform.position = new Vector3(0f, -500f, 0f);
            pool[key].Enqueue(obj);
        }
    }

    IEnumerator DeactivateNextFrame()
    {
        yield return null;
        foreach (var kv in pool)
            foreach (var obj in kv.Value)
                if (obj.transform.position.y < -100f)
                    obj.SetActive(false);
    }

    GameObject GetFromPool(GameObject prefab, Vector3 pos)
    {
        string key = prefab.name;
        if (pool.ContainsKey(key) && pool[key].Count > 0)
        {
            var obj = pool[key].Dequeue();
            obj.transform.position = pos;
            obj.transform.rotation = Quaternion.identity;
            obj.SetActive(true);
            return obj;
        }
        return Instantiate(prefab, pos, Quaternion.identity, transform);
    }

    void ReturnToPool(GameObject obj)
    {
        string key = obj.name.Replace("(Clone)", "").Trim();
        if (!pool.ContainsKey(key)) pool[key] = new Queue<GameObject>();
        obj.GetComponent<SegmentObstacles>()?.ClearSpawned();
        obj.GetComponent<CoinPattern>()?.ClearSpawned();
        obj.SetActive(false);
        pool[key].Enqueue(obj);
    }

    // ── Picking ──
    GameObject PickPrefab()
    {
        if (safeRemaining > 0) { safeRemaining--; return normalSegmentPrefab; }

        if (inPondRun)
        {
            pondRunLeft--;
            if (pondRunLeft <= 0) inPondRun = false;
            return pondSegmentPrefab;
        }

        if (segmentCatalogue != null)
            foreach (var e in segmentCatalogue) e.segmentsSinceLast++;

        float diff = DifficultyManager.Instance != null
            ? DifficultyManager.Instance.DifficultyMultiplier : 1f;

        var picked = PickWeightedSpecial(diff);
        if (picked != null) { picked.segmentsSinceLast = 0; return picked.prefab; }

        if (Random.value < pondChance)
        {
            inPondRun = true;
            pondRunLeft = Random.Range(minPondRun, maxPondRun + 1) - 1;
            return pondSegmentPrefab;
        }

        return normalSegmentPrefab;
    }

    SegmentEntry PickWeightedSpecial(float mult)
    {
        if (segmentCatalogue == null || segmentCatalogue.Length == 0) return null;

        float total = 0f;
        for (int i = 0; i < segmentCatalogue.Length; i++)
        {
            var e = segmentCatalogue[i];
            if (e.prefab == null) continue;
            if (e.isSpecial && e.segmentsSinceLast < e.minGap) continue;
            total += e.baseWeight * mult;
        }
        if (total <= 0f) return null;
        if (Random.value > Mathf.Clamp01(total)) return null;

        float roll = Random.value * total;
        float cum = 0f;
        for (int i = 0; i < segmentCatalogue.Length; i++)
        {
            var e = segmentCatalogue[i];
            if (e.prefab == null) continue;
            if (e.isSpecial && e.segmentsSinceLast < e.minGap) continue;
            cum += e.baseWeight * mult;
            if (roll <= cum) return e;
        }
        return null;
    }

    // ── Spawn ──
    void SpawnSegment(bool withObstacles)
    {
        var prefab = PickPrefab();
        bool isPond = (prefab == pondSegmentPrefab);
        bool typeChanged = (isPond != lastWasPond);

        var seg = GetFromPool(prefab, new Vector3(0, currentGroundY, nextSpawnZ - segmentOverlap));
        activeSegments.Add(seg);
        nextSpawnZ += segmentLength;

        ApplyHeight(seg);
        seg.GetComponent<SegmentTransition>()?.SetTransition(typeChanged);

        if (typeChanged && lastSegment != null)
        {
            var prev = lastSegment.GetComponent<SegmentTransition>();
            if (prev != null)
                prev.SetTransition(prev.startWall != null && prev.startWall.activeSelf, true);
        }

        if (withObstacles) seg.GetComponent<SegmentObstacles>()?.Populate();
        seg.GetComponent<SegmentScenery>()?.Randomize();
        EnsureGroundFog(seg);
        seg.GetComponent<CoinPattern>()?.SpawnPattern();
        seg.GetComponent<SegmentSlowZone>()?.ResetZone();
        seg.GetComponent<SegmentDarkness>()?.ApplyEffect();

        lastWasPond = isPond;
        lastSegment = seg;
    }

    void EnsureGroundFog(GameObject seg)
    {
        if (seg.GetComponent<GroundFog>() == null)
        {
            var gf = seg.AddComponent<GroundFog>();
            gf.segmentLength = segmentLength;
        }
    }

    void ApplyHeight(GameObject seg)
    {
        var h = seg.GetComponent<SegmentHeight>();
        if (h != null)
        {
            currentGroundY += h.heightChange;
        }
        else
        {
            if (currentGroundY < -0.01f)
            {
                float gain = Mathf.Min(recoveryPerSegment, -currentGroundY);
                seg.GetComponent<SegmentTilt>()?.ApplyTilt(gain, segmentLength);
                currentGroundY += gain;
                if (currentGroundY > -0.01f) currentGroundY = 0f;
            }
            else
            {
                seg.transform.eulerAngles = Vector3.zero;
            }
        }
    }
}
