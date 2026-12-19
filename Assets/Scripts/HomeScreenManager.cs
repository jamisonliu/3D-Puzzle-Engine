using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HomeScreenManager : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject instructionsPanel;
    public GameObject settingsPanel;

    public Toggle iToggle;
    public Toggle jToggle;
    public Toggle lToggle;
    public Toggle oToggle;
    public Toggle sToggle;
    public Toggle tToggle;
    public Toggle zToggle;

    void Start()
    {
        mainMenuPanel.SetActive(true);
        instructionsPanel.SetActive(false);
        settingsPanel.SetActive(false);

        iToggle.isOn = GameSettings.spawnI;
        jToggle.isOn = GameSettings.spawnJ;
        lToggle.isOn = GameSettings.spawnL;
        oToggle.isOn = GameSettings.spawnO;
        sToggle.isOn = GameSettings.spawnS;
        tToggle.isOn = GameSettings.spawnT;
        zToggle.isOn = GameSettings.spawnZ;
    }

    public void StartGame()
    {
        SaveSettings();
        SceneManager.LoadScene("Tetris");
    }

    public void ShowInstructions()
    {
        mainMenuPanel.SetActive(false);
        instructionsPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }

    public void HideInstructions()
    {
        instructionsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void ShowSettings()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
        instructionsPanel.SetActive(false);
    }

    public void HideSettings()
    {
        SaveSettings();
        settingsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void SaveSettings()
    {
        GameSettings.spawnI = iToggle.isOn;
        GameSettings.spawnJ = jToggle.isOn;
        GameSettings.spawnL = lToggle.isOn;
        GameSettings.spawnO = oToggle.isOn;
        GameSettings.spawnS = sToggle.isOn;
        GameSettings.spawnT = tToggle.isOn;
        GameSettings.spawnZ = zToggle.isOn;
    }
}