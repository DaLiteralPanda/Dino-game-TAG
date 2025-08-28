using UnityEngine;
using UnityEngine.UI;
using TMPro; // Needed for TextMeshPro
using UnityEngine.SceneManagement; // Needed for restarting the game

public class GameManager : MonoBehaviour
{
    // A reference to our UI score text object
    public TextMeshProUGUI scoreText;

    // A reference to our Game Over UI panel
    public GameObject gameOverPanel;

    // The score variable
    public float score = 0f;

    void Update()
    {
        // Increase the score over time
        score += Time.deltaTime;
        scoreText.text = "Score: " + Mathf.Round(score).ToString();
    }

    public void GameOver()
    {
        // Stop the game
        Time.timeScale = 0f;
        // Show the game over panel
        gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        // Reload the current scene to restart the game
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        // Reset the time scale
        Time.timeScale = 1f;
    }
}