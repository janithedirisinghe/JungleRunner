using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 5;

    private Transform cachedTransform;

    void Awake()
    {
        cachedTransform = transform;
        // tag for magnet detection — safe even if the "Coin" tag isn't defined yet
        try { if (!gameObject.CompareTag("Coin")) gameObject.tag = "Coin"; }
        catch { /* add a "Coin" tag in Tags & Layers for magnet support */ }
    }

    void Update()
    {
        cachedTransform.Rotate(0f, 90f * Time.deltaTime, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (GameManager.Instance != null)
            GameManager.Instance.CollectCoin(value, cachedTransform.position);
        gameObject.SetActive(false);
    }
}
