using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyPatrol : MonoBehaviour
{
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float stoppingDistance = 0.1f;
    [SerializeField] private int contactDamage = 1;
    [SerializeField] private bool scaleSpeedWithLevelDifficulty = true;

    private int currentPointIndex;
    private Rigidbody2D rb;
    private float effectiveMoveSpeed;

    public void ConfigurePatrolPoints(params Transform[] points)
    {
        patrolPoints = points;
        currentPointIndex = 0;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (!scaleSpeedWithLevelDifficulty || SceneController.Instance == null)
        {
            effectiveMoveSpeed = moveSpeed;
            return;
        }

        effectiveMoveSpeed = moveSpeed * SceneController.Instance.CurrentDifficultyMultiplier;
    }

    private void FixedUpdate()
    {
        if (patrolPoints == null || patrolPoints.Length < 2)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            return;
        }

        Transform target = patrolPoints[currentPointIndex];
        Vector2 direction = (target.position - transform.position).normalized;

        rb.velocity = new Vector2(direction.x * effectiveMoveSpeed, rb.velocity.y);

        if (Vector2.Distance(transform.position, target.position) <= stoppingDistance)
        {
            currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
        }

        if (Mathf.Abs(rb.velocity.x) > 0.01f)
        {
            Vector3 localScale = transform.localScale;
            localScale.x = Mathf.Sign(rb.velocity.x) * Mathf.Abs(localScale.x);
            transform.localScale = localScale;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(contactDamage);
        }
    }
}
