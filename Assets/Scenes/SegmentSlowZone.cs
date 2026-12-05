using UnityEngine;

public class SegmentSlowZone : MonoBehaviour
{
    [Header("Slow Effect")]
    public float speedMultiplier = 0.6f;

    private bool playerInside;

    public void ResetZone() { playerInside = false; }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInside = true;
        var pc = other.GetComponent<PlayerController>();
        if (pc != null) pc.forwardSpeed *= speedMultiplier;
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInside = false;
    }
}
