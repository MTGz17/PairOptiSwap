using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerScript : MonoBehaviour
{
    [Header("Move Caps")]
    [SerializeField] private int moveSpeed = 5;
    [SerializeField] private int minX = -15;
    [SerializeField] private int maxX = 15;
    [SerializeField] private int minZ = -15;
    [SerializeField] private int maxZ = 15;

    [Header("Health")]
    [SerializeField] public int health = 3;
    [SerializeField] public int maxHealth = 3;
    [SerializeField] private TextMeshProUGUI healthText;

    [Header("Attack")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private float attackCooldown = 0.2f;


    private bool isDead = false;

    private Rigidbody rb;
    private Camera cam;

    private Vector2 moveInput;
    private float attackTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cam = Camera.main;

        maxHealth = health;

        UpdateHealthUI();
    }

    void Update()
    {
        HandleRotation();
        attackTimer -= Time.deltaTime;
    }

    void FixedUpdate()
    {
        HandleMovement();
    }

    void HandleMovement()
    {
        Vector3 moveDir = new Vector3(moveInput.x, 0f, moveInput.y);
        Vector3 newVelocity = moveDir * moveSpeed;

        Vector3 nextPosition = rb.position + newVelocity * Time.fixedDeltaTime;

        if (nextPosition.x < minX && newVelocity.x < 0) newVelocity.x = 0;
        if (nextPosition.x > maxX && newVelocity.x > 0) newVelocity.x = 0;

        if (nextPosition.z < minZ && newVelocity.z < 0) newVelocity.z = 0;
        if (nextPosition.z > maxZ && newVelocity.z > 0) newVelocity.z = 0;

        rb.linearVelocity = new Vector3(newVelocity.x, rb.linearVelocity.y, newVelocity.z);
    }

    void HandleRotation()
    {
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());

        Plane plane = new Plane(Vector3.up, transform.position);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 mouseWorldPos = ray.GetPoint(distance);

            Vector3 direction = mouseWorldPos - transform.position;
            direction.y = 0f;

            if (direction != Vector3.zero)
            {
                Quaternion targetRot = Quaternion.LookRotation(direction);
                rb.MoveRotation(targetRot);
            }
        }
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnAttack(InputValue value)
    {
        if (attackTimer > 0f) return;

        Shoot();
        attackTimer = attackCooldown;
    }

    void Shoot()
    {
        if (ProjectilePool.Instance == null) return;
        if (firePoint == null) return;

        ProjectilePool.Instance.Spawn(firePoint.position, transform.rotation);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        health -= damage;

        if (health <= 0)
        {
            health = 0;
        }

        UpdateHealthUI();

        if (health <= 0)
        {
            Die();
        }
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = "Health: " + health;
        }
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;
        SceneManager.LoadSceneAsync(2);
    }
}