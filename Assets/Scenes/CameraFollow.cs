using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float xFollow = 0.5f;
    public float smooth = 8f;

    [Header("Dynamic FOV (speed feel)")]
    public bool dynamicFOV = true;
    public float baseFOV = 60f;
    public float maxFOV = 75f;
    public float fovSpeed = 3f;

    private Vector3 offset;
    private Camera cam;
    private PlayerController pc;

    // ── Screen shake (works during slow-mo via unscaled time) ──
    private static float shakeTime;
    private static float shakeMag;

    public static void Shake(float duration, float magnitude)
    {
        shakeTime = Mathf.Max(shakeTime, duration);
        shakeMag = Mathf.Max(shakeMag, magnitude);
    }

    void Start()
    {
        if (target != null) offset = transform.position - target.position;
        cam = GetComponent<Camera>();
        if (target != null) pc = target.GetComponent<PlayerController>();
        shakeTime = 0f; shakeMag = 0f;
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 pos = transform.position;
        pos.z = target.position.z + offset.z;
        float targetX = offset.x + target.position.x * xFollow;
        pos.x = Mathf.Lerp(pos.x, targetX, smooth * Time.deltaTime);
        pos.y = target.position.y + offset.y;

        // shake offset
        if (shakeTime > 0f)
        {
            shakeTime -= Time.unscaledDeltaTime;
            float damper = Mathf.Clamp01(shakeTime / 0.3f);
            pos.x += (Mathf.PerlinNoise(Time.unscaledTime * 30f, 0f) * 2f - 1f) * shakeMag * damper;
            pos.y += (Mathf.PerlinNoise(0f, Time.unscaledTime * 30f) * 2f - 1f) * shakeMag * damper;
            if (shakeTime <= 0f) shakeMag = 0f;
        }

        transform.position = pos;

        // dynamic FOV
        if (dynamicFOV && cam != null && pc != null)
        {
            float speedNorm = Mathf.InverseLerp(8f, 22f, pc.forwardSpeed);
            float targetFOV = Mathf.Lerp(baseFOV, maxFOV, speedNorm);
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, fovSpeed * Time.deltaTime);
        }
    }
}
