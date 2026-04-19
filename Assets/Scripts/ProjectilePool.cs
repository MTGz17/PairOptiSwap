using UnityEngine;
using UnityEngine.Pool;

public class ProjectilePool : MonoBehaviour
{
    public static ProjectilePool Instance;

    public Projectile projectilePrefab;
    public int defaultCapacity = 10;
    public int maxSize = 50;

    private ObjectPool<Projectile> pool;

    void Awake()
    {
        Instance = this;

        pool = new ObjectPool<Projectile>(CreateProjectile, OnGet, OnRelease, OnDestroyProjectile, collectionCheck: false, defaultCapacity: defaultCapacity, maxSize: maxSize);
    }

    private Projectile CreateProjectile()
    {
        Projectile proj = Instantiate(projectilePrefab, transform);
        proj.gameObject.SetActive(false);
        proj.SetPool(this);
        return proj;
    }

    private void OnGet(Projectile proj)
    {
        proj.gameObject.SetActive(true);
    }

    private void OnRelease(Projectile proj)
    {
        proj.gameObject.SetActive(false);
    }

    private void OnDestroyProjectile(Projectile proj)
    {
        Destroy(proj.gameObject);
    }

    public Projectile Spawn(Vector3 position, Quaternion rotation)
    {
        Projectile proj = pool.Get();
        proj.transform.SetPositionAndRotation(position, rotation);
        return proj;
    }

    public void Despawn(Projectile proj)
    {
        pool.Release(proj);
    }
}