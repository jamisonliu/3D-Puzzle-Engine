using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int score = 0;
    public TMP_Text scoreText;

    void Start()
    {
        UpdateScoreText();
    }

    public void AddSoftDropScore()
    {
        score += 10;
        UpdateScoreText();
    }

    public void AddHardDropScore()
    {
        score += 50;
        UpdateScoreText();
    }

    public void AddLayerClearScore(int layersCleared)
    {
        if (layersCleared == 1)
        {
            score += 100;
        }
        else if (layersCleared == 2)
        {
            score += 300;
        }
        else if (layersCleared >= 3)
        {
            score += 500;
        }

        UpdateScoreText();
    }

    public void AddLineClearScore(int linesCleared)
    {
        if (linesCleared == 1)
        {
            score += 50;
        }
        else if (linesCleared == 2)
        {
            score += 150;
        }
        else if (linesCleared == 3)
        {
            score += 300;
        }
        else if (linesCleared >= 4)
        {
            score += 500;
        }

        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "SCORE: " + score;
        }
    }
}