using UnityEngine;
using TMPro;

public class ClearModeDropdown : MonoBehaviour
{
    public TMP_Dropdown dropdown;

    void Start()
    {
        dropdown.ClearOptions();

        dropdown.options.Add(new TMP_Dropdown.OptionData("Layer Clears"));
        dropdown.options.Add(new TMP_Dropdown.OptionData("Line Clears"));

        if (GameSettings.clearMode == ClearMode.LayersOnly)
        {
            dropdown.value = 0;
        }
        else
        {
            dropdown.value = 1;
        }

        dropdown.RefreshShownValue();

        dropdown.onValueChanged.AddListener(ChangeClearMode);
    }

    public void ChangeClearMode(int option)
    {
        if (option == 0)
        {
            GameSettings.clearMode = ClearMode.LayersOnly;
        }
        else if (option == 1)
        {
            GameSettings.clearMode = ClearMode.LinesOnly;
        }
    }
}