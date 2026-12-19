using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NextDisplay : MonoBehaviour
{
    public Image[] rows;
    public Sprite[] sprites;

    public void UpdateDisplay(List<int> nextIndices)
    {
        for (int i = 0; i < rows.Length; i++)
        {
            if (i < nextIndices.Count)
            {
                rows[i].sprite = sprites[nextIndices[i]];
                rows[i].enabled = true;
            }
            else
            {
                rows[i].enabled = false;
            }
        }
    }
}