using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HoldDisplay : MonoBehaviour
{
    public Sprite emptySprite;
    public Sprite spriteI;
    public Sprite spriteJ;
    public Sprite spriteL;
    public Sprite spriteO;
    public Sprite spriteS;
    public Sprite spriteT;
    public Sprite spriteZ;

    Image img;

    void Awake()
    {
        img = GetComponent<Image>();
        img.sprite = emptySprite;
    }

    public void ShowEmpty()
    {
        img.sprite = emptySprite;
    }

    public void ShowPiece(int index)
    {
        if (index == 0) img.sprite = spriteI;
        if (index == 1) img.sprite = spriteJ;
        if (index == 2) img.sprite = spriteL;
        if (index == 3) img.sprite = spriteO;
        if (index == 4) img.sprite = spriteS;
        if (index == 5) img.sprite = spriteT;
        if (index == 6) img.sprite = spriteZ;
    }
}