using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private bool oneUse = false;
    private bool consumed;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (consumed || !other.CompareTag("Player"))
        {
            return;
        }

        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health == null)
        {
            return;
        }

        health.SetRespawnPoint(transform.position);

        if (UIManager.Instance != null)
        {
            UIManager.Instance.TriggerCollectPulse();
        }

        if (oneUse)
        {
            consumed = true;
        }
    }
}
