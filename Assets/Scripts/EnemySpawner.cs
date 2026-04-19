using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private int spawnHeight = 1;
    [SerializeField] private int edgePadding = 7;

    private Vector3 min;
    private Vector3 max;

    void Start()
    {
        Bounds bounds = GetComponent<Renderer>().bounds;
        min = bounds.min;
        max = bounds.max;

        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(5f);
        }
    }

    public void SpawnEnemy()
    {
        Vector3 spawnPos = GetEdgePosition();
        EnemyPool.Instance.Spawn(spawnPos, Quaternion.identity);
    }

    Vector3 GetEdgePosition()
    {
        int edge = Random.Range(0, 4);

        float x = 0f;
        float z = 0f;

        switch (edge)
        {
            case 0:
                x = min.x + edgePadding;
                z = Random.Range(min.z + edgePadding, max.z - edgePadding);
                break;

            case 1:
                x = max.x - edgePadding;
                z = Random.Range(min.z + edgePadding, max.z - edgePadding);
                break;

            case 2:
                x = Random.Range(min.x + edgePadding, max.x - edgePadding);
                z = min.z + edgePadding;
                break;

            case 3:
                x = Random.Range(min.x + edgePadding, max.x - edgePadding);
                z = max.z - edgePadding;
                break;
        }

        return new Vector3(x, spawnHeight, z);
    }
}