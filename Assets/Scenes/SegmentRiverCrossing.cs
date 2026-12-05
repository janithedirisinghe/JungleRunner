using UnityEngine;

public class SegmentRiverCrossing : MonoBehaviour
{
    [Header("Safe Path")]
    public GameObject[] logPositions;
    public bool randomizeSafeLanes = true;

    void OnEnable()
    {
        if (randomizeSafeLanes && logPositions != null)
        {
            foreach (var log in logPositions)
                if (log != null) log.SetActive(Random.value > 0.3f);
            if (logPositions.Length >= 1 && logPositions[0] != null)
                logPositions[0].SetActive(true);
        }
    }
}
