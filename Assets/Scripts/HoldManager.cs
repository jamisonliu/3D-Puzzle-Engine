using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoldManager : MonoBehaviour
{
    public HoldDisplay holdDisplay;

    int heldIndex = -1;
    bool usedThisTurn = false;

    public bool CanHold()
    {
        return usedThisTurn == false;
    }

    public int HoldPiece(int currentIndex)
    {
        if (usedThisTurn == true)
        {
            return -2;
        }

        usedThisTurn = true;

        if (heldIndex == -1)
        {
            heldIndex = currentIndex;
            holdDisplay.ShowPiece(heldIndex);
            return -1;
        }

        int swapIndex = heldIndex;
        heldIndex = currentIndex;
        holdDisplay.ShowPiece(heldIndex);
        return swapIndex;
    }

    public void ResetUsed()
    {
        usedThisTurn = false;
    }
}