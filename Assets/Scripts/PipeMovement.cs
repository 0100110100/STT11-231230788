
using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 2f;

    private Camera mainCamera;
    private float destroyX;

    private void Start()
    {
        mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogError("PipeMovement: Khong tim thay Main Camera!");
            return;
        }

        float leftEdge = mainCamera.ViewportToWorldPoint(
            new Vector3(0f, 0f, 0f)
        ).x;

        destroyX = leftEdge - 2f;
    }

    private void Update()
    {
        if (mainCamera == null)
        {
            return;
        }

        transform.position +=
            Vector3.left * moveSpeed * Time.deltaTime;

        if (transform.position.x < destroyX)
        {
            if (PipePool.Instance != null)
            {
                PipePool.Instance.ReturnPipe(gameObject);
            }
        }
    }
}
