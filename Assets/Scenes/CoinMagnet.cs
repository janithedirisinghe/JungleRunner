using UnityEngine;

/// <summary>
/// Pulls nearby coins to the player while the Magnet power-up is active.
/// Added to the Player automatically by PlayerController.
/// </summary>
public class CoinMagnet : MonoBehaviour
{
    public float magnetSpeed = 18f;
    public float collectDistance = 0.6f;

    private readonly Collider[] buffer = new Collider[32];   // no per-frame allocation

    void Update()
    {
        if (PowerUpManager.Instance == null || !PowerUpManager.Instance.HasMagnet)
            return;

        float range = PowerUpManager.Instance.magnetRange;
        int count = Physics.OverlapSphereNonAlloc(transform.position, range, buffer);

        for (int i = 0; i < count; i++)
        {
            var col = buffer[i];
            if (col == null || !col.CompareTag("Coin")) continue;

            Vector3 toPlayer = transform.position - col.transform.position;
            col.transform.position += toPlayer.normalized * magnetSpeed * Time.deltaTime;

            if (toPlayer.sqrMagnitude < collectDistance * collectDistance)
            {
                var coin = col.GetComponent<Coin>();
                if (coin != null && GameManager.Instance != null)
                {
                    GameManager.Instance.CollectCoin(coin.value, col.transform.position);
                    col.gameObject.SetActive(false);
                }
            }
        }
    }
}
