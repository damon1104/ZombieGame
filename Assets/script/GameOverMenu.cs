using UnityEngine;
using TMPro;

public class GameOverMenu : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text finalScoreText;
    public TMP_Text gameOverReasonText; // NEW: shows why game ended

    public void ShowFinalScore(int score, string reason = "Time's Up!")
    {
        if (finalScoreText != null)
            finalScoreText.text = "Final Score: " + score;

        if (gameOverReasonText != null)
            gameOverReasonText.text = reason;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false; // Resume audio
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false; // Resume audio
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}