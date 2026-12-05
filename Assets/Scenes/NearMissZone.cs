using UnityEngine;

/// <summary>
/// Awards a "Close!" bonus when the player passes right beside an obstacle
/// without hitting it. Attached automatically to obstacles by SegmentObstacles.
/// </summary>
public class NearMissZone : MonoBehaviour
{
    private bool playerEntered;
    private static float lastAwardTime;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) playerEntered = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player") || !playerEntered) return;
        playerEntered = false;

        var gm = GameManager.Instance;
        if (gm == null || gm.IsGameOver || gm.IsDying) return;
        if (Time.time - lastAwardTime < 1.2f) return;   // don't spam

        lastAwardTime = Time.time;
        gm.NearMiss(transform.position + Vector3.up * 1.5f);
    }

    /// <summary>Adds a near-miss trigger volume around an obstacle.</summary>
    public static void AttachTo(GameObject obstacle)
    {
        if (obstacle.transform.Find("NearMiss") != null) return;
        var go = new GameObject("NearMiss");
        go.transform.SetParent(obstacle.transform, false);
        var col = go.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = new Vector3(4.4f, 2.6f, 2.2f);
        col.center = new Vector3(0f, 1.2f, 0f);
        go.AddComponent<NearMissZone>();
    }
}
