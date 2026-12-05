using UnityEngine;

/// <summary>
/// Cave / tunnel segment. Marks itself Active while the player is inside;
/// SkyCycler smoothly blends fog and lighting toward these settings.
/// </summary>
public class SegmentDarkness : MonoBehaviour
{
    [Header("Dark Settings")]
    public Color darkFogColor = new Color(0.1f, 0.12f, 0.08f);
    public float darkFogStart = 5f;
    public float darkFogEnd = 25f;
    public float ambientDimFactor = 0.3f;

    public static SegmentDarkness Active { get; private set; }
    public static bool PlayerInCave => Active != null;

    private bool playerInside;

    public void ApplyEffect() { }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInside = true;
        Active = this;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) Leave();
    }

    void OnDisable()
    {
        if (playerInside) Leave();
    }

    void Leave()
    {
        playerInside = false;
        if (Active == this) Active = null;
    }
}
