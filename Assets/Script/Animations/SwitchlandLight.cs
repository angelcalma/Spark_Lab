using System.Collections.Generic;
using UnityEngine;

public class SwitchAnimation : MonoBehaviour
{
    private Animator m_Animator;

    public bool SwitchIsOn = false;


    public Renderer bulb_A;
    public Renderer bulb_B;
    public Renderer bulb_C;
    public Material offMaterial;
    public Material onMaterial;

    public GameObject junctionBoxYELLOW_B_1;

  
    public Port port; //attach the port of the switch ---atach the port script in port first


    public static List<SwitchAnimation> allSwitches = new List<SwitchAnimation>();


    public static bool isBreakerOn = false;

    public Drag SwitchLine; //attach the correct wire for the switch


    public static bool isBulbBLocked = false;






    public LevelManager LevelManager;

    [Header("only for breaker switch to determine a always ON mistake")]
    public Drag BulbWireA; //for bulb wires 
    public Drag BulbWireB;

    void Start()
    {
        m_Animator = GetComponent<Animator>();

        allSwitches.Add(this); // register this switch
    }

    void Update()
    {
        if (!SimulateButton.canSimulate) return;
        if (Input.touchCount <= 0) return;

        Touch touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Ended) return;

        Ray ray = Camera.main.ScreenPointToRay(touch.position);
        if (!Physics.Raycast(ray, out RaycastHit hit) || hit.transform != transform) return;

        // Toggle switch state
        SwitchIsOn = !SwitchIsOn;
        m_Animator.SetTrigger(SwitchIsOn ? "TrOn" : "TrOff");

        // Handle Breaker
        if (CompareTag("BreakerSwitch"))
        {
            if (LevelManager.instance.currentLevel == LevelManager.LevelType.Level_2L2GANGSW || LevelManager.instance.currentLevel == LevelManager.LevelType.Level_3L3GANGSW)   // for always on wrong connection 
            {

                
                if (BulbWireA.isAlwaysOn() || BulbWireB.isAlwaysOn())
                {
                    SetBulbMaterial(bulb_B);
                    isBulbBLocked = true; // Lock the bulb  
                    Debug.Log("Always ON condition met bulb_b locked.");
                }


            }

            bool isAnyConfigConnected =
                SimulateButton.allConnectionsCorrect_1L1SW || SimulateButton.hasUnsafeConnections_1L1SW ||
                SimulateButton.allConnectionsCorrect_2L2GANGSW || SimulateButton.hasUnsafeConnections_2L2GANGSW || LevelManager.instance.currentLevel == LevelManager.LevelType.Level_2L2GANGSW ||
                SimulateButton.allConnectionsCorrect_3L3GANGSW || SimulateButton.hasUnsafeConnections_3L3GANGSW;

            if (isAnyConfigConnected)
            {
                isBreakerOn = SwitchIsOn;
                ToggleBreakerAndControlAllBulbs();
            }

            return;
        }

        // Handle 1L1GSW
        if (CompareTag("LightSwitch") &&
            (SimulateButton.allConnectionsCorrect_1L1SW || SimulateButton.hasUnsafeConnections_1L1SW))
        {
            SetBulbMaterial(bulb_A);
            return;
        }

        // Handle 2L2GANGSW
        if (SimulateButton.allConnectionsCorrect_2L2GANGSW || SimulateButton.hasUnsafeConnections_2L2GANGSW)
        {
            // Check if the object is a switch
            if (CompareTag("LightSwitch_1B"))
            {
                if (SwitchLine.bulbtoswitch_CORRECTCONNECTION())
                {
                    SetBulbMaterial(bulb_A);
                }
                else if (SwitchLine.bulbtoswitch_ADDITIONCORRECT1())
                {
                    if (isBulbBLocked)
                    {
                        return;
                    }
                    SetBulbMaterial(bulb_B);
                    Debug.Log("turning bulb_B on");
                }
            }
            else if (CompareTag("LightSwitch_2B"))
            {
                if (SwitchLine.bulbtoswitch_CORRECTCONNECTION())
                {
                    if (isBulbBLocked)
                    {
                        return;
                    }
                    SetBulbMaterial(bulb_B);
                    Debug.Log("turning bulb_B on");
                }
                else if (SwitchLine.bulbtoswitch_ADDITIONCORRECT1())
                {
                    SetBulbMaterial(bulb_A);
                }
            }
            return;
        }


        // Handle 3L3GANGSW
        if (SimulateButton.allConnectionsCorrect_3L3GANGSW || SimulateButton.hasUnsafeConnections_3L3GANGSW)
        {
            GameObject junctionBox = null;

            if (CompareTag("LightSwitch_1C"))
                junctionBox = GameObject.FindWithTag("junctionboxYELLOW B 1");
            else if (CompareTag("LightSwitch_2C"))
                junctionBox = GameObject.FindWithTag("junctionboxYELLOW B 2");
            else if (CompareTag("LightSwitch_3C"))
                junctionBox = GameObject.FindWithTag("junctionboxYELLOW B 3");

            if (junctionBox == null) return;

            Drag drag = junctionBox.GetComponent<Drag>();
            if (drag == null) return;

            string wireName = port.GetConnectedWireName();

            if (CompareTag("LightSwitch_1C"))                   //IF THE FIRST SWITCH IS CLICKED
            {
                if (drag.SWITCHALLCORRECT(junctionBox))
                {
                    if (SwitchLine.bulbtoswitch_CORRECTCONNECTION())
                        SetBulbMaterial(bulb_A);
                    else if (wireName == "YELLOWWIRE(switch) B")
                    {
                        if (isBulbBLocked)
                        {
                            return;
                        }
                        SetBulbMaterial(bulb_B);
                    }
                    else if (wireName == "YELLOWWIRE(switch) C")
                        SetBulbMaterial(bulb_C);
                }
                else if (drag.SWITCHADDITIONALCORRECT(junctionBox))
                {
                    if (SwitchLine.bulbtoswitch_CORRECTCONNECTION())
                        SetBulbMaterial(bulb_C);
                    else if (wireName == "YELLOWWIRE(switch) C")
                        SetBulbMaterial(bulb_A);
                    else if (wireName == "YELLOWWIRE(switch) B")
                    {
                        if (isBulbBLocked)
                        {
                            return;
                        }
                        SetBulbMaterial(bulb_B);
                    }
                }
            }
            else if (CompareTag("LightSwitch_2C"))               //IF THE SECOND SWITCH IS CLICKED
            {
                GameObject junctionBox1 = GameObject.FindWithTag("junctionboxYELLOW B 1");
                GameObject junctionBox3 = GameObject.FindWithTag("junctionboxYELLOW B 3");

                Drag drag1 = junctionBox1?.GetComponent<Drag>();
                Drag drag3 = junctionBox3?.GetComponent<Drag>();

                if (drag1 != null && drag1.SWITCHADDITIONALCORRECT(junctionBox1) && wireName == "YELLOWWIRE(switch) A")
                {
                        SetBulbMaterial(bulb_C);
                }
                else if (drag3 != null && drag3.SWITCHADDITIONALCORRECT(junctionBox3) && wireName == "YELLOWWIRE(switch) C")
                {
                        SetBulbMaterial(bulb_A);
                }
                else
                {
                    if (SwitchLine.bulbtoswitch_CORRECTCONNECTION())
                    {
                        if (isBulbBLocked)
                        {
                            return;
                        }
                        SetBulbMaterial(bulb_B);
                    }
                    else if (wireName == "YELLOWWIRE(switch) A")
                        SetBulbMaterial(bulb_A);
                    else if (wireName == "YELLOWWIRE(switch) C")
                        SetBulbMaterial(bulb_C);
                }
            }
            else if (CompareTag("LightSwitch_3C"))                      //IF THE THIRD SWITCH IS CLICKED
            {
                if (drag.SWITCHALLCORRECT(junctionBox))
                {
                    if (SwitchLine.bulbtoswitch_CORRECTCONNECTION())
                        SetBulbMaterial(bulb_C);
                    else if (wireName == "YELLOWWIRE(switch) A")
                        SetBulbMaterial(bulb_A);
                    else if (wireName == "YELLOWWIRE(switch) B")
                    {
                        if (isBulbBLocked)
                        {
                            return;
                        }
                        SetBulbMaterial(bulb_B);
                    }
                }
                else if (drag.SWITCHADDITIONALCORRECT(junctionBox))
                {
                    if (SwitchLine.bulbtoswitch_CORRECTCONNECTION())
                        SetBulbMaterial(bulb_A);
                    else if (wireName == "YELLOWWIRE(switch) A")
                        SetBulbMaterial(bulb_C);
                    else if (wireName == "YELLOWWIRE(switch) B")
                    {
                        if (isBulbBLocked)
                        {
                            return;
                        }
                        SetBulbMaterial(bulb_B);
                    }
                }
            }
        }
    }







    // Applies correct material based on breaker and switch state

    void SetBulbMaterial(Renderer bulb)
    {
        if (bulb == null || onMaterial == null || offMaterial == null) return;

        bool lightShouldBeOn;

        if (bulb == bulb_B && isBulbBLocked)
        {
            lightShouldBeOn = isBreakerOn; // breaker must be ON
        }
        else
        {
            lightShouldBeOn = (isBreakerOn && SwitchIsOn);
        }

        Material targetMaterial = lightShouldBeOn ? onMaterial : offMaterial;

        if (bulb.material != targetMaterial)
        {
            bulb.material = targetMaterial;

            if (lightShouldBeOn)
                VictoryManager.Instance?.BulbTurnedOn();
            else
                VictoryManager.Instance?.BulbTurnedOff();
        }
    }




    void ToggleBreakerAndControlAllBulbs()
    {
        foreach (var sw in allSwitches)
        {
            if (sw == null) continue; // Skip destroyed switches

            if (sw.CompareTag("LightSwitch") || sw.CompareTag("LightSwitch_1B") ||
                sw.CompareTag("LightSwitch_2B") || sw.CompareTag("LightSwitch_1C") ||
                sw.CompareTag("LightSwitch_2C") || sw.CompareTag("LightSwitch_3C"))
            {
                sw.ForceUpdateBulbs();
            }
        }
    }


    public void ForceUpdateBulbs()
    {
        if (!SimulateButton.canSimulate) return;

        if (SimulateButton.allConnectionsCorrect_1L1SW || SimulateButton.hasUnsafeConnections_1L1SW)
        {
            SetBulbMaterial(bulb_A);
            return;
        }
        if (SimulateButton.allConnectionsCorrect_2L2GANGSW || SimulateButton.hasUnsafeConnections_2L2GANGSW)
        {
            Handle2GangSwitch();
            return;
        }
        if (SimulateButton.allConnectionsCorrect_3L3GANGSW || SimulateButton.hasUnsafeConnections_3L3GANGSW)
        {
            Handle3GangSwitch();
        }
    }

    private void Handle2GangSwitch()
    {
        if (CompareTag("LightSwitch_1B"))
        {
            if (SwitchLine.bulbtoswitch_CORRECTCONNECTION())
            {
                SetBulbMaterial(bulb_A);
            }
            else if (SwitchLine.bulbtoswitch_ADDITIONCORRECT1())
            {
                SetBulbMaterial(bulb_B);
            }
        }
        else if (CompareTag("LightSwitch_2B"))
        {
            if (SwitchLine.bulbtoswitch_CORRECTCONNECTION())
            {
                SetBulbMaterial(bulb_B);
            }
            else if (SwitchLine.bulbtoswitch_ADDITIONCORRECT1())
            {
                SetBulbMaterial(bulb_A);
            }
        }

    }

    private void Handle3GangSwitch()
    {
        GameObject junctionBox = null;

        if (tag == "LightSwitch_1C")
            junctionBox = GameObject.FindWithTag("junctionboxYELLOW B 1");
        else if (tag == "LightSwitch_2C")
            junctionBox = GameObject.FindWithTag("junctionboxYELLOW B 2");
        else if (tag == "LightSwitch_3C")
            junctionBox = GameObject.FindWithTag("junctionboxYELLOW B 3");

        if (junctionBox == null) return;

        Drag drag = junctionBox.GetComponent<Drag>();
        string wireName = port.GetConnectedWireName();

        switch (tag)
        {
            case "LightSwitch_1C":
                if (drag.SWITCHALLCORRECT(junctionBox))
                {
                    if (SwitchLine.bulbtoswitch_CORRECTCONNECTION())
                        SetBulbMaterial(bulb_A);
                    else if (wireName == "YELLOWWIRE(switch) B")
                        SetBulbMaterial(bulb_B);
                    else if (wireName == "YELLOWWIRE(switch) C")
                        SetBulbMaterial(bulb_C);
                }
                else if (drag.SWITCHADDITIONALCORRECT(junctionBox))
                {
                    if (SwitchLine.bulbtoswitch_CORRECTCONNECTION())
                        SetBulbMaterial(bulb_C);
                    else if (wireName == "YELLOWWIRE(switch) C")
                        SetBulbMaterial(bulb_A);
                    else if (wireName == "YELLOWWIRE(switch) B")
                        SetBulbMaterial(bulb_B);
                }
                break;

            case "LightSwitch_2C":
                GameObject junctionBox1 = GameObject.FindWithTag("junctionboxYELLOW B 1");
                GameObject junctionBox3 = GameObject.FindWithTag("junctionboxYELLOW B 3");

                Drag drag1 = junctionBox1?.GetComponent<Drag>();
                Drag drag3 = junctionBox3?.GetComponent<Drag>();

                if (drag1 != null && drag1.SWITCHADDITIONALCORRECT(junctionBox1) && wireName == "YELLOWWIRE(switch) A")
                {
                    SetBulbMaterial(bulb_C);
                }
                else if (drag3 != null && drag3.SWITCHADDITIONALCORRECT(junctionBox3) && wireName == "YELLOWWIRE(switch) C")
                {
                    SetBulbMaterial(bulb_A);
                }
                else
                {
                    if (SwitchLine.bulbtoswitch_CORRECTCONNECTION())
                        SetBulbMaterial(bulb_B);
                    else if (wireName == "YELLOWWIRE(switch) A")
                        SetBulbMaterial(bulb_A);
                    else if (wireName == "YELLOWWIRE(switch) C")
                        SetBulbMaterial(bulb_C);
                }
                break;

            case "LightSwitch_3C":
                if (drag.SWITCHALLCORRECT(junctionBox))
                {
                    if (SwitchLine.bulbtoswitch_CORRECTCONNECTION())
                        SetBulbMaterial(bulb_C);
                    else if (wireName == "YELLOWWIRE(switch) A")
                        SetBulbMaterial(bulb_A);
                    else if (wireName == "YELLOWWIRE(switch) B")
                        SetBulbMaterial(bulb_B);
                }
                else if (drag.SWITCHADDITIONALCORRECT(junctionBox))
                {
                    if (SwitchLine.bulbtoswitch_CORRECTCONNECTION())
                        SetBulbMaterial(bulb_A);
                    else if (wireName == "YELLOWWIRE(switch) A")
                        SetBulbMaterial(bulb_C);
                    else if (wireName == "YELLOWWIRE(switch) B")
                        SetBulbMaterial(bulb_B);
                }
                break;
        }
    }





}
