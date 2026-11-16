using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI Panels")]
    public GameObject gameStartPanel;
    public GameObject gameOverPanel;

    [Header("Scoring UI")]
    public TMP_Text scoreText;
    public TMP_Text highScoreText;

    [Header("Audio Settings")]
    public AudioSource sfxSource;
    public AudioClip scoreClip;
    public AudioClip deadClip;

    private int score = 0;
    private int highScore = 0;
    private bool isGameStarted = false;
    private bool isGameOver = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 0f;
    }

    private void Start()
    {
        if (gameStartPanel != null) gameStartPanel.SetActive(true);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        highScore = PlayerPrefs.GetInt("HighScore", 0);
        UpdateScoreUI();
    }

    public void StartGame()
    {
        isGameStarted = true;

        if (gameStartPanel != null)
        {
            gameStartPanel.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    public void AddScore()
    {
        if (isGameOver || !isGameStarted) return;

        score++;
        UpdateScoreUI();

        // PHÁT ÂM THANH ĂN ĐIỂM
        if (sfxSource != null && scoreClip != null)
        {
            sfxSource.PlayOneShot(scoreClip);
        }

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != scoreText) // Giữ nguyên hoặc gán text
        {

        }
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;


        if (deadClip != null)
        {
            AudioSource.PlayClipAtPoint(deadClip, Camera.main.transform.position);
        }

        if (highScoreText != null)
        {
            highScoreText.text = "HighScore: " + highScore;
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        Time.timeScale = 0f;
        Debug.Log("GAME OVER!");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}