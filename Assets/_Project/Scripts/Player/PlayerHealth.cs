using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float invulnerabilityDuration = 0.75f;
    [SerializeField] private Transform initialSpawnPoint;

    private float invulnerabilityTimer;
    private Vector3 currentRespawnPosition;

    public void SetInitialSpawn(Transform spawnPoint)
    {
        initialSpawnPoint = spawnPoint;
        currentRespawnPosition = initialSpawnPoint != null ? initialSpawnPoint.position : transform.position;
    }

    private void Start()
    {
        currentRespawnPosition = initialSpawnPoint != null ? initialSpawnPoint.position : transform.position;
    }

    private void Update()
    {
        if (invulnerabilityTimer > 0f)
        {
            invulnerabilityTimer -= Time.deltaTime;
        }
    }

    public void SetRespawnPoint(Vector3 point)
    {
        currentRespawnPosition = point;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || invulnerabilityTimer > 0f)
        {
            return;
        }

        invulnerabilityTimer = invulnerabilityDuration;

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayDamage();
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.TriggerDamageFlash();
        }

        bool gameOver = false;
        if (GameManager.Instance != null)
        {
            gameOver = GameManager.Instance.LoseLife();
        }

        if (!gameOver)
        {
            Respawn();
        }
    }

    public void ForceLoseLife()
    {
        invulnerabilityTimer = 0f;
        TakeDamage(1);
    }

    private void Respawn()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RespawnPlayer(transform, currentRespawnPosition);
            return;
        }

        transform.position = currentRespawnPosition;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }
    }
}
