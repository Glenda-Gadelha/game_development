using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    [SerializeField] private int scoreValue = 10;
    [SerializeField] private int itemCount = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(scoreValue);
            GameManager.Instance.AddCollectedItem(itemCount);
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayCollect();
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.TriggerCollectPulse();
        }

        Destroy(gameObject);
    }
}
