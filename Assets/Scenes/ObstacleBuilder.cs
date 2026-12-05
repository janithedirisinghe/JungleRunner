using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Builds interactive path features using existing nature prefabs when available,
/// with enhanced code-built fallbacks:
///  - SlideBar  → fallen tree arch you must SLIDE under
///  - JumpLog   → rock / log barrier you must JUMP over
///  - WaterCrossing → water strip you must JUMP (touch = death)
///  - VineArch  → decorative overhead canopy (jungle atmosphere)
/// </summary>
public static class ObstacleBuilder
{
    static Material matWood, matWoodDark, matLeaf, matWater, matMoss;

    static Material Mat(ref Material cache, Color c)
    {
        if (cache != null) return cache;
        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        if (sh == null) sh = Shader.Find("Standard");
        if (sh == null) sh = Shader.Find("Sprites/Default");
        cache = new Material(sh);
        if (cache.HasProperty("_BaseColor")) cache.SetColor("_BaseColor", c);
        else if (cache.HasProperty("_Color")) cache.color = c;
        return cache;
    }

    static GameObject Cyl(Transform parent, Vector3 pos, Vector3 euler,
        float radius, float halfLength, Material m, bool collider, string tag = null)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localEulerAngles = euler;
        go.transform.localScale = new Vector3(radius * 2f, halfLength, radius * 2f);
        go.GetComponent<Renderer>().material = m;
        if (!collider) Object.Destroy(go.GetComponent<Collider>());
        else if (tag != null) { try { go.tag = tag; } catch { } }
        return go;
    }

    static void StripColliders(GameObject go)
    {
        foreach (var c in go.GetComponentsInChildren<Collider>())
            Object.Destroy(c);
    }

    static GameObject PickPrefab(GameObject[] prefabs, string keyword)
    {
        if (prefabs == null || prefabs.Length == 0) return null;
        var matches = new List<GameObject>();
        foreach (var p in prefabs)
            if (p != null && p.name.IndexOf(keyword, System.StringComparison.OrdinalIgnoreCase) >= 0)
                matches.Add(p);
        return matches.Count > 0 ? matches[Random.Range(0, matches.Count)] : null;
    }

    static GameObject PickAny(GameObject[] prefabs)
    {
        if (prefabs == null || prefabs.Length == 0) return null;
        return prefabs[Random.Range(0, prefabs.Length)];
    }

    static GameObject PlaceVisual(GameObject prefab, Transform parent, Vector3 pos,
        Vector3 euler, Vector3 scale)
    {
        var inst = Object.Instantiate(prefab, parent);
        inst.transform.localPosition = pos;
        inst.transform.localEulerAngles = euler;
        inst.transform.localScale = scale;
        StripColliders(inst);
        return inst;
    }

    static void AddGameplayCollider(GameObject root, Vector3 center, Vector3 size)
    {
        var col = root.AddComponent<BoxCollider>();
        col.center = center;
        col.size = size;
        try { root.tag = "Obstacle"; } catch { }
    }

    static void AddHangingVines(Transform parent, float anchorY, float xMin, float xMax,
        int minCount, int maxCount)
    {
    }

    /// <summary>Fallen tree arch across all lanes — slide under it.</summary>
    public static GameObject BuildSlideBar(Transform parent, float z, GameObject[] prefabs = null)
    {
        var root = new GameObject("SlideBar");
        root.transform.SetParent(parent, false);
        root.transform.localPosition = new Vector3(0f, 0f, z);

        var treePrefab = PickPrefab(prefabs, "Tree");

        if (treePrefab != null)
        {
            PlaceVisual(treePrefab, root.transform,
                new Vector3(0f, 1.6f, 0f),
                new Vector3(0f, Random.Range(-10f, 10f), 90f),
                new Vector3(0.9f, 1.3f, 0.9f));

            var stumpPrefab = PickPrefab(prefabs, "Tree") ?? treePrefab;
            PlaceVisual(stumpPrefab, root.transform,
                new Vector3(-2.9f, 0f, Random.Range(-0.2f, 0.2f)),
                new Vector3(0f, Random.Range(0f, 360f), Random.Range(-5f, 5f)),
                Vector3.one * 0.55f);
            PlaceVisual(stumpPrefab, root.transform,
                new Vector3(2.9f, 0f, Random.Range(-0.2f, 0.2f)),
                new Vector3(0f, Random.Range(0f, 360f), Random.Range(-5f, 5f)),
                Vector3.one * 0.55f);
        }
        else
        {
            var wood = Mat(ref matWood, new Color(0.45f, 0.30f, 0.15f));
            var darkWood = Mat(ref matWoodDark, new Color(0.35f, 0.22f, 0.10f));

            Cyl(root.transform, new Vector3(0f, 1.55f, 0f), new Vector3(0f, 0f, 90f),
                0.25f, 3.2f, wood, false);
            Cyl(root.transform, new Vector3(-1.5f, 1.55f, 0f), new Vector3(0f, 0f, 90f),
                0.28f, 0.08f, darkWood, false);
            Cyl(root.transform, new Vector3(1.2f, 1.55f, 0f), new Vector3(0f, 0f, 90f),
                0.27f, 0.06f, darkWood, false);

            Cyl(root.transform, new Vector3(-3.1f, 0.78f, 0f), Vector3.zero,
                0.18f, 0.78f, wood, false);
            Cyl(root.transform, new Vector3(3.1f, 0.78f, 0f), Vector3.zero,
                0.18f, 0.78f, wood, false);
            Cyl(root.transform, new Vector3(-3.1f, 0.08f, 0f), Vector3.zero,
                0.32f, 0.08f, darkWood, false);
            Cyl(root.transform, new Vector3(3.1f, 0.08f, 0f), Vector3.zero,
                0.32f, 0.08f, darkWood, false);

            Cyl(root.transform, new Vector3(-1.8f, 1.8f, 0.1f), new Vector3(0f, 0f, 25f),
                0.06f, 0.3f, wood, false);
            Cyl(root.transform, new Vector3(1.5f, 1.8f, -0.08f), new Vector3(0f, 0f, -18f),
                0.05f, 0.25f, wood, false);
        }

        AddHangingVines(root.transform, 1.55f, -2.5f, 2.5f, 3, 6);
        AddGameplayCollider(root, new Vector3(0f, 1.55f, 0f), new Vector3(6.4f, 0.5f, 0.5f));
        return root;
    }

    /// <summary>Rock/log barrier across all lanes — jump over it.</summary>
    public static GameObject BuildJumpLog(Transform parent, float z, GameObject[] prefabs = null)
    {
        var root = new GameObject("JumpLog");
        root.transform.SetParent(parent, false);
        root.transform.localPosition = new Vector3(0f, 0f, z);

        var rockPrefab = PickPrefab(prefabs, "Rock");
        var treePrefab = PickPrefab(prefabs, "Tree");

        if (rockPrefab != null && (treePrefab == null || Random.value < 0.5f))
        {
            PlaceVisual(rockPrefab, root.transform,
                new Vector3(0f, 0f, 0f),
                new Vector3(0f, Random.Range(0f, 360f), 0f),
                new Vector3(1.8f, 0.9f, 1.0f));

            if (Random.value > 0.35f)
            {
                PlaceVisual(rockPrefab, root.transform,
                    new Vector3(Random.Range(-1.8f, 1.8f), 0f, Random.Range(-0.3f, 0.3f)),
                    new Vector3(0f, Random.Range(0f, 360f), 0f),
                    Vector3.one * Random.Range(0.35f, 0.6f));
            }
        }
        else if (treePrefab != null)
        {
            PlaceVisual(treePrefab, root.transform,
                new Vector3(0f, 0.15f, 0f),
                new Vector3(0f, Random.Range(-15f, 15f), 90f),
                new Vector3(0.6f, 1.1f, 0.6f));

            if (rockPrefab != null && Random.value > 0.5f)
            {
                PlaceVisual(rockPrefab, root.transform,
                    new Vector3(Random.Range(-2f, 2f), 0f, Random.Range(-0.4f, 0.4f)),
                    new Vector3(0f, Random.Range(0f, 360f), 0f),
                    Vector3.one * Random.Range(0.3f, 0.5f));
            }
        }
        else
        {
            var wood = Mat(ref matWoodDark, new Color(0.35f, 0.22f, 0.10f));
            var moss = Mat(ref matMoss, new Color(0.22f, 0.38f, 0.15f));

            Cyl(root.transform, new Vector3(0f, 0.4f, 0f), new Vector3(0f, 0f, 90f),
                0.42f, 3.2f, wood, false);
            Cyl(root.transform, new Vector3(-0.8f, 0.4f, 0f), new Vector3(0f, 0f, 90f),
                0.44f, 0.06f, moss, false);
            Cyl(root.transform, new Vector3(1.3f, 0.4f, 0f), new Vector3(0f, 0f, 90f),
                0.45f, 0.05f, moss, false);

            Cyl(root.transform, new Vector3(-1.0f, 0.65f, 0.15f), new Vector3(0f, 0f, 15f),
                0.08f, 0.25f, wood, false);
            Cyl(root.transform, new Vector3(0.7f, 0.7f, -0.1f), new Vector3(0f, 0f, -20f),
                0.07f, 0.2f, wood, false);

            Cyl(root.transform, new Vector3(-2.8f, 0.3f, 0f), new Vector3(10f, 0f, 90f),
                0.6f, 0.3f, wood, false);
        }

        AddGameplayCollider(root, new Vector3(0f, 0.4f, 0f), new Vector3(6.4f, 0.85f, 0.85f));
        return root;
    }

    /// <summary>Water strip across the path — jump it or die.</summary>
    public static GameObject BuildWaterCrossing(Transform parent, float z)
    {
        var root = new GameObject("WaterCrossing");
        root.transform.SetParent(parent, false);
        root.transform.localPosition = new Vector3(0f, 0f, z);

        var water = GameObject.CreatePrimitive(PrimitiveType.Plane);
        water.transform.SetParent(root.transform, false);
        water.transform.localPosition = new Vector3(0f, 0.06f, 0f);
        water.transform.localScale = new Vector3(0.64f, 1f, 0.24f);
        water.GetComponent<Renderer>().material = Mat(ref matWater, new Color(0.15f, 0.45f, 0.55f));
        Object.Destroy(water.GetComponent<Collider>());

        var logs = Mat(ref matWoodDark, new Color(0.35f, 0.22f, 0.10f));
        Cyl(root.transform, new Vector3(0f, 0.12f, -1.25f), new Vector3(0f, 0f, 90f), 0.12f, 3.2f, logs, false);
        Cyl(root.transform, new Vector3(0f, 0.12f, 1.25f),  new Vector3(0f, 0f, 90f), 0.12f, 3.2f, logs, false);

        var trig = root.AddComponent<BoxCollider>();
        trig.isTrigger = true;
        trig.size = new Vector3(6.4f, 0.7f, 1.8f);
        trig.center = new Vector3(0f, 0.35f, 0f);
        root.AddComponent<WaterDeathZone>();
        return root;
    }

    /// <summary>Overhead canopy with hanging vines — pure jungle atmosphere.</summary>
    public static GameObject BuildVineArch(Transform parent, float z, GameObject[] prefabs = null)
    {
        var root = new GameObject("VineArch");
        root.transform.SetParent(parent, false);
        root.transform.localPosition = new Vector3(0f, 0f, z);

        var treePrefab = PickPrefab(prefabs, "Tree");
        if (treePrefab != null)
        {
            PlaceVisual(treePrefab, root.transform,
                new Vector3(0f, 3.2f, 0f),
                new Vector3(0f, Random.Range(0f, 360f), 90f),
                new Vector3(0.5f, 1.0f, 0.5f));
        }
        else
        {
            var wood = Mat(ref matWood, new Color(0.45f, 0.30f, 0.15f));
            Cyl(root.transform, new Vector3(0f, 3.4f, 0f), new Vector3(0f, 0f, 90f),
                0.22f, 3.3f, wood, false);

            var darkWood = Mat(ref matWoodDark, new Color(0.35f, 0.22f, 0.10f));
            Cyl(root.transform, new Vector3(-1.0f, 3.6f, 0.1f), new Vector3(0f, 0f, 30f),
                0.08f, 0.4f, darkWood, false);
            Cyl(root.transform, new Vector3(1.5f, 3.6f, -0.05f), new Vector3(0f, 0f, -25f),
                0.07f, 0.35f, darkWood, false);
        }

        AddHangingVines(root.transform, 3.4f, -2.9f, 2.9f, 4, 7);
        return root;
    }
}
