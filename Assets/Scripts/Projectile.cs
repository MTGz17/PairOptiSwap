using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 15f;
    public float lifeTime = 1f;
    public int damage = 1;

    private ProjectilePool pool;
    private float timer;

    public void SetPool(ProjectilePool projectilePool)
    {
        pool = projectilePool;
    }

    void OnEnable()
    {
        timer = lifeTime;
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            ReturnToPool();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }

        ReturnToPool();
    }

    void ReturnToPool()
    {
        pool.Despawn(this);
    }
}