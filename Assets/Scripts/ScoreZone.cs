
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreZone : MonoBehaviour
{
    private bool hasScored = false;

    private void OnEnable()
    {

        hasScored = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasScored)
        {
            return;
        }

        if (other.CompareTag("Bird"))
        {
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddScore(1);
                hasScored = true;
            }
        }
    }
}
