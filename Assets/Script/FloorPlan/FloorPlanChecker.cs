using System.Collections.Generic;
using UnityEngine;

public class FloorPlanChecker : MonoBehaviour
{
    public List<FloorPlanDrag> allSymbols; // Assign all draggable symbols via Inspector

    public bool AreAllSymbolsCorrect()
    {
        foreach (FloorPlanDrag symbol in allSymbols)
        {
            if (symbol.currentPort == null)
                return false;

            if (!symbol.correctPort.Contains(symbol.currentPort)) //If the symbol's currentPort is NOT in the list of correct ports 
                return false;
        }

        return true; 
    }


    public void CheckFloorPlan()
    {
        if (AreAllSymbolsCorrect())
        {
            Debug.Log("All connections are correct!");
        }
        else
        {
            Debug.Log("Some connections are wrong.");
        }
    }

}
