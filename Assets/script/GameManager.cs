using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI References")]
    public TMP_Text timerText;
    public TMP_Text scoreText;

    [Header("Game Over Panel")]
    public GameObject gameOverPanel;

    [Header("Game Settings")]
    public float gameDuration = 90f;
    public int pointsPerKill = 10;

    private float timeRemaining;
    private int score;
    private bool gameOver;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        timeRemaining = gameDuration;
        score = 0;
        gameOver = false;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        RefreshUI();
    }

    private void Update()
    {
        if (gameOver) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            gameOver = true;
            OnGameOver("Time's Up!");
        }

        RefreshUI();
    }

    public void AddScore(int points = -1)
    {
        if (gameOver) return;
        score += (points < 0) ? pointsPerKill : points;
        RefreshUI();
    }

    public int GetScore() => score;

    // NEW: Called when car gets surrounded
    public void OnCarSurrounded()
    {
        if (gameOver) return;
        gameOver = true;
        OnGameOver("Surrounded by Zombies!");
    }

    private void RefreshUI()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
            timerText.color = (timeRemaining <= 10f) ? Color.red : Color.white;
        }

        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    private void OnGameOver(string reason)
    {
        Debug.Log($"Game Over: {reason}");

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            GameOverMenu menu = gameOverPanel.GetComponent<GameOverMenu>();
            if (menu != null)
                menu.ShowFinalScore(score, reason);
        }

        // Stop all audio
        StopAllAudio();

        // Pause the game
        Time.timeScale = 0f;
    }

    private void StopAllAudio()
    {
        // Stop all AudioSources in the scene
        AudioSource[] allAudioSources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach (AudioSource audioSource in allAudioSources)
        {
            audioSource.Stop();
        }

        // Also stop any music/ambient audio listener
        AudioListener.pause = true;
    }
}