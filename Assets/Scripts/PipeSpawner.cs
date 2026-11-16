
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public float spawnInterval = 2.2f;
    public float minHeight = -1f;
    public float maxHeight = 1f;

    private float timer;
    private float spawnX;

    private void Start()
    {
        if (Camera.main == null)
        {
            Debug.LogError("PipeSpawner: Khong tim thay Main Camera!");
            return;
        }

        float rightEdge = Camera.main.ViewportToWorldPoint(
            new Vector3(1f, 0f, 0f)
        ).x;

        spawnX = rightEdge + 1f;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnPipe();
            timer = 0f;
        }
    }

    private void SpawnPipe()
    {
        if (PipePool.Instance == null)
        {
            Debug.LogError("PipeSpawner: Khong tim thay PipePool!");
            return;
        }

        float randomY = Random.Range(
            minHeight,
            maxHeight
        );

        Vector3 spawnPosition = new Vector3(
            spawnX,
            randomY,
            0f
        );

        PipePool.Instance.GetPipe(spawnPosition);
    }
}
