using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverScene : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    void Start()
    {
        Time.timeScale = 1f;

        if (scoreText != null)
            scoreText.text = "SCORE: " + GameSettings.finalScore;
    }

    public void Retry()
    {
        SceneManager.LoadScene("Tetris");
    }

    public void GoHome()
    {
        SceneManager.LoadScene("HomeScreen");
    }
}