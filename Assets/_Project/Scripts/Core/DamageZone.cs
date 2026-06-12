using UnityEngine;

public class DamageZone : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private bool scaleWithLevelDifficulty = true;

    private int EffectiveDamage
    {
        get
        {
            if (!scaleWithLevelDifficulty || SceneController.Instance == null)
            {
                return damage;
            }

            float multiplier = SceneController.Instance.CurrentDifficultyMultiplier;
            return Mathf.Max(1, Mathf.RoundToInt(damage * multiplier));
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(EffectiveDamage);
        }
    }
}
