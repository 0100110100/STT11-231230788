using UnityEngine;

public class BirdController : MonoBehaviour
{
    [Header("Bird Settings")]
    public float flapForce = 5f;

    [Header("Audio Settings")]
    public AudioClip flapClip;          
    private AudioSource birdAudio;

    private Rigidbody2D rb;
    private bool isDead = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        birdAudio = GetComponent<AudioSource>();
        if (birdAudio == null)
        {
            birdAudio = gameObject.AddComponent<AudioSource>();
        }
    }

    private void Update()
    {
        if (isDead) return;


        if (Time.timeScale > 0)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
            {
                Fly();
            }
        }
    }

    private void Fly()
    {

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, flapForce);

        if (birdAudio != null && flapClip != null)
        {
            birdAudio.PlayOneShot(flapClip);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        isDead = true;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }
}