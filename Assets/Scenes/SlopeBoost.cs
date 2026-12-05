using UnityEngine;

public class SlopeBoost : MonoBehaviour
{
    public float speedBoost = 5f;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null)
                pc.forwardSpeed += speedBoost;
        }
    }
}