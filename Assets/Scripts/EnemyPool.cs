using UnityEngine;
using UnityEngine.Pool;

public class EnemyPool : MonoBehaviour
{
    public static EnemyPool Instance;

    public Enemy enemyPrefab;
    public int defaultCapacity = 10;
    public int maxSize = 50;

    private ObjectPool<Enemy> pool;

    void Awake()
    {
        Instance = this;

        pool = new ObjectPool<Enemy>(CreateEnemy, OnGet, OnRelease, OnDestroyEnemy, collectionCheck: false, defaultCapacity: defaultCapacity, maxSize: maxSize);
    }

    private Enemy CreateEnemy()
    {
        Enemy enemy = Instantiate(enemyPrefab, transform);
        enemy.gameObject.SetActive(false);
        return enemy;
    }

    private void OnGet(Enemy enemy)
    {
        enemy.gameObject.SetActive(true);
    }

    private void OnRelease(Enemy enemy)
    {
        enemy.gameObject.SetActive(false);
    }

    private void OnDestroyEnemy(Enemy enemy)
    {
        Destroy(enemy.gameObject);
    }

    public Enemy Spawn(Vector3 position, Quaternion rotation)
    {
        Enemy enemy = pool.Get();
        enemy.transform.SetPositionAndRotation(position, rotation);
        enemy.ResetEnemy(this);
        return enemy;
    }

    public void Despawn(Enemy enemy)
    {
        pool.Release(enemy);
    }
}