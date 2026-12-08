
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("Coin Prefab")]
    public GameObject coinPrefab;

    [Header("Spawn Settings")]
    public float spawnX = 8f;

    // Giới hạn vùng sinh Coin
    public float minY = -1f;
    public float maxY = 2f;

    [Header("Spawn Time")]
    public float spawnInterval = 5f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnCoin();
            timer = 0f;
        }
    }

    void SpawnCoin()
    {
        float randomY = Random.Range(minY, maxY);

        Vector3 spawnPosition = new Vector3(
            spawnX,
            randomY,
            0f
        );

        Instantiate(
            coinPrefab,
            spawnPosition,
            Quaternion.identity
        );
    }
}
