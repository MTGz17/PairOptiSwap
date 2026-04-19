using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int speed = 3;
    [SerializeField] private float stopDistance = 1.5f;
    [SerializeField] private int maxHealth = 2;
    [SerializeField] private int contactDamage = 1;
    [SerializeField] private int scoreValue = 100;

    private int currentHealth;
    private Transform player;
    private Rigidbody rb;
    private EnemyPool pool;

    private bool hasHitPlayer;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        currentHealth = maxHealth;
        hasHitPlayer = false;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    public void ResetEnemy(EnemyPool enemyPool)
    {
        pool = enemyPool;
        currentHealth = maxHealth;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        hasHitPlayer = false;
    }

    void FixedUpdate()
    {
        if (player == null || hasHitPlayer) return;

        FacePlayer();

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > stopDistance)
        {
            Vector3 dir = (player.position - transform.position).normalized;
            rb.MovePosition(rb.position + dir * speed * Time.fixedDeltaTime);
        }
    }

    void FacePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            rb.MoveRotation(targetRotation);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasHitPlayer) return;

        if (other.CompareTag("Player"))
        {
            PlayerScript playerScript = other.GetComponent<PlayerScript>();

            if (playerScript != null)
            {
                playerScript.TakeDamage(contactDamage);
            }

            hasHitPlayer = true;

            pool.Despawn(this);
        }
    }

    public void TakeDamage(int damage)
    {
        if (hasHitPlayer) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (ScoreTracker.Instance != null)
        {
            ScoreTracker.Instance.AddScore(scoreValue);
        }

        pool.Despawn(this);
    }
}