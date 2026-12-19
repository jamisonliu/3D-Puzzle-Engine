using UnityEngine;
using UnityEngine.SceneManagement;

public class TetrisUIManager : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetGame();
        }
    }

    public void GoHome()
    {
        SceneManager.LoadScene("HomeScreen");
    }

    public void ResetGame()
    {
        SceneManager.LoadScene("Tetris");
    }
}