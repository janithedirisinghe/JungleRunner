using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum PowerUpType { Magnet, Shield, Multiplier, SpeedBoost }

    public PowerUpType type;
    public float duration = 5f;
    public float spinSpeed = 120f;
    public float bobHeight = 0.3f;
    public float bobSpeed = 2f;

    private Vector3 startPos;

    void Start() { startPos = transform.localPosition; }

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
        Vector3 pos = startPos;
        pos.y += Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.localPosition = pos;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (PowerUpManager.Instance != null)
            PowerUpManager.Instance.ActivatePowerUp(type, duration);
        gameObject.SetActive(false);
    }
}
