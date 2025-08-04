using UnityEngine;
using UnityEngine.UI;

public class SimulateButton : MonoBehaviour
{
    // Categorized wire arrays
    public Drag[] breakerWires;
    public Drag[] lightWires;
    public Drag[] lightWiresB;
    public Drag[] lightWiresC;
    public Drag[] switchWires;
    public Drag[] junctionBoxWires;
    public Drag[] junctionBoxWires_B;



    public static bool canSimulate = false;

    public static bool allConnectionsCorrect_1L1SW = false;
    public static bool hasUnsafeConnections_1L1SW;

    public static bool allConnectionsCorrect_2L2GANGSW = false;
    public static bool hasUnsafeConnections_2L2GANGSW;
    public static bool hasAlwaysOn_2L2GANGSW;

    public static bool allConnectionsCorrect_3L3GANGSW = false;
    public static bool hasUnsafeConnections_3L3GANGSW;

    public Button breakerApplyConnectionBTN;
    public Button LightApplyConnectionBTN;
    public Button LightApplyConnectionBTN_B;
    public Button LightApplyConnectionBTN_C;
    public Button SwitchApplyConnectionBTN;
    public Button JunctionboxApplyConnectionBTN;
    public Button JunctionboxApplyConnectionBTN_B;

    public GameObject finalSimulateButton;

    private bool breakerClicked = false;
    private bool lightClicked = false;
    private bool lightClicked_B = false;
    private bool lightClicked_C = false;
    private bool switchClicked = false;
    private bool junctionBoxClicked = false;
    private bool junctionBoxClicked_B = false;

    public static SimulateButton instance;

    private void Awake()
    {
        instance = this;
    }


    public void CheckAllConnections_1L1SW()
    {
        bool allCorrect = true; //asssume all connections arew correct
        bool hasUnsafe = false;

        // Combine all wire categories into one array for checking
        Drag[][] allWireGroups = new Drag[][] { breakerWires, lightWires, switchWires, junctionBoxWires };

        foreach (Drag[] group in allWireGroups)
        {
            foreach (Drag wire in group)
            {
                wire.CheckConnection();

                if (wire.currentPort != wire.correctPort)
                {
                    allCorrect = false;

                    if (wire.IsWorkingButUnsafe())
                    {
                        hasUnsafe = true;
                    }
                }
            }
        }

        allConnectionsCorrect_1L1SW = allCorrect;
        hasUnsafeConnections_1L1SW = hasUnsafe;
    }

    public void CheckAllConnections_2L2GANGSW()
    {
        bool allCorrect = true;
        bool hasUnsafe = false;
        bool hasAlwaysOn = false;

        Drag[][] allWireGroups = new Drag[][] { breakerWires, lightWires, switchWires, junctionBoxWires, lightWiresB };

        foreach (Drag[] group in allWireGroups)
        {
            foreach (Drag wire in group)
            {
                wire.CheckConnection(); // Optional: for visual feedback or update

                if (!wire.IsCorrectlyConnected())
                {
                    allCorrect = false;

                    if (wire.IsWorkingButUnsafe())
                    {
                        hasUnsafe = true;

                        if (wire.isAlwaysOn())
                        {
                            hasAlwaysOn = true;
                        }
                    }
                }
            }
        }

        allConnectionsCorrect_2L2GANGSW = allCorrect && !hasUnsafe;
        hasUnsafeConnections_2L2GANGSW = hasUnsafe;
        hasAlwaysOn_2L2GANGSW= hasAlwaysOn;
    }

    public void CheckAllConnections_3L3GANGSW()
    {
        bool allCorrect = true;
        bool hasUnsafe = false;

        Drag[][] allWireGroups = new Drag[][] { breakerWires, lightWires, switchWires, junctionBoxWires, lightWiresB, lightWiresC, junctionBoxWires_B };

        foreach (Drag[] group in allWireGroups)
        {
            foreach (Drag wire in group)
            {
                wire.CheckConnection(); // Optional: for visual feedback or update

                if (!wire.IsCorrectlyConnected())
                {
                    allCorrect = false;

                    if (wire.IsWorkingButUnsafe())
                    {
                        hasUnsafe = true;
                    }
                }
            }
        }

        allConnectionsCorrect_3L3GANGSW = allCorrect && !hasUnsafe;
        hasUnsafeConnections_3L3GANGSW = hasUnsafe;
    }






    public void CheckBreakerConnection()
    {
        if (breakerWires == null || breakerWires.Length == 0) return;

        foreach (Drag wire in breakerWires)
        {
            if (wire.currentPort == null)
            {
                return; 
            }
        }

            breakerApplyConnectionBTN.interactable = true;
      
    }

    public void CheckLightConnection()
    {
        if (lightWires == null || lightWires.Length == 0) return;

        foreach (Drag wire in lightWires)
        {
            if (wire.currentPort == null)
            {
                return;
            }
        }

        LightApplyConnectionBTN.interactable = true;
    }

    public void CheckLightConnection_B()
    {
        if (lightWiresB == null || lightWiresB.Length == 0) return;

        foreach (Drag wire in lightWiresB)
        {
            if (wire.currentPort == null)
            {
                return;
            }
        }

        LightApplyConnectionBTN_B.interactable = true;
    }
    public void CheckLightConnection_C()
    {
        if (lightWiresC == null || lightWiresC.Length == 0) return;

        foreach (Drag wire in lightWiresC)
        {
            if (wire.currentPort == null)
            {
                return;
            }
        }

        LightApplyConnectionBTN_C.interactable = true;
    }

    public void CheckSwitchConnection()
    {
        if (switchWires == null || switchWires.Length == 0) return;

        foreach (Drag wire in switchWires)
        {
            if (wire.currentPort == null)
            {
                return;
            }
        }

        SwitchApplyConnectionBTN.interactable = true;
    }

    public void CheckJunctionboxConnection()
    {
        if (junctionBoxWires == null || junctionBoxWires.Length == 0) return;

        foreach (Drag wire in junctionBoxWires)
        {
            if (wire.currentPort == null)
            {
                return;
            }
        }

        JunctionboxApplyConnectionBTN.interactable = true;
    }

    public void CheckJunctionboxConnection_B()
    {
        if (junctionBoxWires_B == null || junctionBoxWires_B.Length == 0) return;

        foreach (Drag wire in junctionBoxWires_B)
        {
            if (wire.currentPort == null)
            {
                return;
            }
        }

        JunctionboxApplyConnectionBTN_B.interactable = true;
    }

    //to track if apply connection button have been clicked
    public void OnBreakerButtonClicked()
    {
        breakerClicked = true;
        CheckIfAllConnectionButtonsClicked();
    }

    public void OnLightButtonClicked()
    {
        lightClicked = true;
        CheckIfAllConnectionButtonsClicked();
    }

    public void OnLightButtonClicked_B()
    {
        lightClicked_B = true;
        CheckIfAllConnectionButtonsClicked();
    }
    public void OnLightButtonClicked_C()
    {
        lightClicked_C = true;
        CheckIfAllConnectionButtonsClicked();
    }

    public void OnSwitchButtonClicked()
    {
        switchClicked = true;
        CheckIfAllConnectionButtonsClicked();
    }

    public void OnJunctionBoxButtonClicked()
    {
        junctionBoxClicked = true;
        CheckIfAllConnectionButtonsClicked();
    }

    public void OnJunctionBoxButtonClicked_B()
    {
        junctionBoxClicked_B = true;
        CheckIfAllConnectionButtonsClicked();
    }

    private void CheckIfAllConnectionButtonsClicked()
    {
        if (LevelManager.instance.IsCurrentLevel(LevelManager.LevelType.Level_1L1SW))
        {
            CheckIfAllConnectionButtonsClicked_Level1();
        }
        else if (LevelManager.instance.IsCurrentLevel(LevelManager.LevelType.Level_2L2GANGSW))
        {
            CheckIfAllConnectionButtonsClicked_Level2();
        }
        else if (LevelManager.instance.IsCurrentLevel(LevelManager.LevelType.Level_3L3GANGSW))
        {
            CheckIfAllConnectionButtonsClicked_Level3();
        }
    }

    private void CheckIfAllConnectionButtonsClicked_Level1()
    {
        if (breakerClicked && lightClicked && switchClicked && junctionBoxClicked)
        {
            finalSimulateButton.SetActive(true);
        }
    }
    private void CheckIfAllConnectionButtonsClicked_Level2()
    {
        if (breakerClicked && lightClicked && lightClicked_B && switchClicked && junctionBoxClicked)
        {
            finalSimulateButton.SetActive(true);
        }
    }
    private void CheckIfAllConnectionButtonsClicked_Level3()
    {
        if (breakerClicked && lightClicked && lightClicked_B && lightClicked_C && switchClicked && junctionBoxClicked && junctionBoxClicked_B)
        {
            finalSimulateButton.SetActive(true);
        }
    }










    public void SimulateSwitch()
    {
        canSimulate = true;
    }







    // CONNECT ALL THE WIRES TO CORRECT PORT
    public void ConnectAllWires()
    {
        Drag[] allWires = Object.FindObjectsByType<Drag>(FindObjectsSortMode.None);

        foreach (Drag wire in allWires)
        {
            wire.ConnectToCorrectPortManually();
        }
    }










}
