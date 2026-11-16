
using System.Collections.Generic;
using UnityEngine;

public class PipePool : MonoBehaviour
{
    public static PipePool Instance { get; private set; }

    [Header("Pool Settings")]
    public GameObject pipePrefab;
    public int initialSize = 5;

    private Queue<GameObject> pipeQueue =
        new Queue<GameObject>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (pipePrefab == null)
        {
            Debug.LogError("PipePool: Chua gan Pipe Prefab!");
            return;
        }

        for (int i = 0; i < initialSize; i++)
        {
            CreatePipe();
        }

        Debug.Log("PipePool: Da tao " + initialSize + " cap ong.");
    }

    private void CreatePipe()
    {
        GameObject pipe = Instantiate(pipePrefab, transform);

        pipe.SetActive(false);

        pipeQueue.Enqueue(pipe);
    }

    public GameObject GetPipe(Vector3 position)
    {
        if (pipeQueue.Count == 0)
        {
            CreatePipe();
        }

        GameObject pipe = pipeQueue.Dequeue();

        pipe.transform.position = position;
        pipe.transform.rotation = Quaternion.identity;

        pipe.SetActive(true);

        return pipe;
    }

    public void ReturnPipe(GameObject pipe)
    {
        if (pipe == null || !pipe.activeSelf)
        {
            return;
        }

        pipe.SetActive(false);

        pipeQueue.Enqueue(pipe);
    }
}
