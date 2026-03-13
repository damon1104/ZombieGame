using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private void Start()
    {
        // Make sure we're at normal time scale
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    public void StartGame()
    {
        // Load the game scene
        SceneManager.LoadScene("GameScene"); // Change "GameScene" to your actual game scene name
    }
}