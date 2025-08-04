using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Drag : MonoBehaviour
{
    private bool isDragging = false;
    private Vector3 offset;
    private Vector3 originalPosition;
    private bool returningToOrigin = false;
    public float returnSpeed = 5f;



    public Animator wireAnimator; //gameobject that have the animator
    public Animator secondaryAnimator; // additional animator for lightsocket,switch


    public GameObject Lines; //attach breakerlines, lightlines, switchlines etc
    public GameObject button; //attach button to hide

    public Transform correctPort;
    public List<Transform> workingButWrongPort;
    public List<Transform> alwaysOnPort;
    public List<Transform> additionalCorrectPorts;
    public List<Transform> additionalCorrectPorts2;

    public Transform currentPort; // to track the current port





    void Start()
    {
        originalPosition = transform.position;
       

    }

    void Update()
    {
        if (returningToOrigin)
        {
            transform.position = Vector3.Lerp(transform.position, originalPosition, Time.deltaTime * returnSpeed);
            if (Vector3.Distance(transform.position, originalPosition) < 0.01f)
            {
                transform.position = originalPosition;
                returningToOrigin = false;
            }
        }

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Vector3 touchWorldPos = Camera.main.ScreenToWorldPoint(touch.position);
            touchWorldPos.z = transform.position.z;

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    Collider2D col = Physics2D.OverlapPoint(touchWorldPos);
                    if (col != null && col.transform == transform)
                    {
                        isDragging = true;
                        offset = transform.position - touchWorldPos;
                        returningToOrigin = false;

                        // Clear previous port's wire reference
                        if (currentPort != null)
                        {
                            Port prevPortScript = currentPort.GetComponent<Port>();
                            if (prevPortScript != null && prevPortScript.connectedWire == this)
                            {
                                prevPortScript.connectedWire = null;
                            }
                            currentPort = null;
                        }

                    }
                    break;

                case TouchPhase.Moved:
                    if (isDragging)
                    {
                        transform.position = touchWorldPos + offset;
                    }
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (isDragging)
                    {
                        isDragging = false;

                        // Get all objects at the touch point
                        Collider2D[] hits = Physics2D.OverlapPointAll(touchWorldPos);
                        Transform validPort = null;

                        // Find the first object with the tag "port"
                        foreach (var hit in hits)
                        {
                            if (hit.CompareTag("Port"))
                            {
                                validPort = hit.transform;
                                break;
                            }
                        }

                        if (validPort != null)
                        {
                            transform.position = validPort.position;
                            currentPort = validPort;

                            Port portScript = validPort.GetComponent<Port>();//  Tell the port that this specific wire is now connected
                            if (portScript != null)
                            {
                                portScript.connectedWire = this;
                            }


                            // Trigger connection checks
                            SimulateButton.instance.CheckBreakerConnection();
                            SimulateButton.instance.CheckSwitchConnection();
                            SimulateButton.instance.CheckLightConnection();
                            SimulateButton.instance.CheckLightConnection_B();
                            SimulateButton.instance.CheckLightConnection_C();
                            SimulateButton.instance.CheckJunctionboxConnection();

                        }
                        else
                        {
                            returningToOrigin = true;
                            currentPort = null;
                        }
                    }
                    break;


            }
        }
    }
    public static void UndoAllConnections()
    {
        // Get all wires (Drag scripts) in the scene
        Drag[] allDrags = GameObject.FindObjectsByType<Drag>(FindObjectsSortMode.None);

        foreach (Drag drag in allDrags)
        {
            drag.UndoConnection();
        }

        Debug.Log("🔁 All wire connections have been reset.");
    }

    public void UndoConnection()
    {
        currentPort = null;
        returningToOrigin = true;
    }

    public static void UndoConnectionByPortName(string portName)
    {
        GameObject targetPort = GameObject.Find(portName);

        if (targetPort != null)
        {
            Transform portTransform = targetPort.transform;

            // Find all Drag instances in the scene
            Drag[] allDrags = GameObject.FindObjectsByType<Drag>(FindObjectsSortMode.None);
            foreach (Drag drag in allDrags)
            {
                if (drag.currentPort == portTransform)
                {
                    drag.UndoConnection();
                    Debug.Log($" Undid connection to port: {portName}");
                    return;
                }
            }

            Debug.LogWarning($"No wire is currently connected to port: {portName}");
        }
    }

    public void Undo_BreakerWires()
    {
        UndoConnectionByPortName("breaker port 1");
        UndoConnectionByPortName("breaker port 2");
    }
    public void Undo_BULB_A_Wires()
    {
        UndoConnectionByPortName("port1 (light)A");
        UndoConnectionByPortName("port2 (light)A");
    }
    public void Undo_BULB_B_Wires()
    {
        UndoConnectionByPortName("port1 (light)B");
        UndoConnectionByPortName("port2 (light)B");
    }
    public void Undo_BULB_C_Wires()
    {
        UndoConnectionByPortName("port1 (light)C");
        UndoConnectionByPortName("port2 (light)C");
    }
    public void Undo_SwtichWires()
    {
        UndoConnectionByPortName("port(switch) A");
        UndoConnectionByPortName("port(switch) B");
        UndoConnectionByPortName("port(switch) C");
        UndoConnectionByPortName("port5 (switch)");

    }
    public void Undo_JunctionBox_A_wires()
    {
        UndoConnectionByPortName("redport");
        UndoConnectionByPortName("yellowport");
        UndoConnectionByPortName("whiteport");
        UndoConnectionByPortName("yellowport B");
    }
    public void Undo_JunctionBox_B_wires()
    {
        UndoConnectionByPortName("3redport");
        UndoConnectionByPortName("3yellowport");
        UndoConnectionByPortName("3whiteport");
        UndoConnectionByPortName("3yellowport B");
        UndoConnectionByPortName("3yellowport C");
    }









    public bool IsCorrectlyConnected() //CheckAllConnections_2L2GANGSW()
    {
        if (currentPort == correctPort)
            return true;

        if (additionalCorrectPorts != null && additionalCorrectPorts.Contains(currentPort))
            return true;

        if (additionalCorrectPorts2 != null && additionalCorrectPorts2.Contains(currentPort))
            return true;

        return false;
    }

    public bool IsWorkingButUnsafe()
    {
        if (workingButWrongPort != null && workingButWrongPort.Contains(currentPort))
            return true;

        return false;
    }

    public bool isAlwaysOn()
    {
        if (alwaysOnPort != null && alwaysOnPort.Contains(currentPort))
            return true;

        return false;
    }



    public bool bulbtoswitch_CORRECTCONNECTION()
    {
        if (currentPort == correctPort)
            return true;

        return false;
    }
    public bool bulbtoswitch_ADDITIONCORRECT1()
    {
        if (additionalCorrectPorts.Contains(currentPort))
            return true;

        return false;
    }

    public bool bulbtoswitch_ADDITIONCORRECT2()
    {
        if (additionalCorrectPorts2.Contains(currentPort))
            return true;

        return false;

    }


    //FOR 3L3GANGSW
    public bool SWITCHALLCORRECT(GameObject junctionBox)
    {
        if (junctionBox.CompareTag("junctionboxYELLOW B 1") ||
            junctionBox.CompareTag("junctionboxYELLOW B 2") ||
            junctionBox.CompareTag("junctionboxYELLOW B 3"))
        {
            Drag drag = junctionBox.GetComponent<Drag>();
            if (drag != null)
            {
                if (drag.currentPort == drag.correctPort)
                {
                    return true;
                }
            }
        }

        return false;
    }

    public bool SWITCHADDITIONALCORRECT(GameObject junctionBox)
    {
        if (junctionBox.CompareTag("junctionboxYELLOW B 1") ||
            junctionBox.CompareTag("junctionboxYELLOW B 2") ||
            junctionBox.CompareTag("junctionboxYELLOW B 3"))
        {
            Drag drag = junctionBox.GetComponent<Drag>();
            if (drag != null)
            {
                foreach (var port in drag.additionalCorrectPorts)
                {
                    if (port != null && port.name == drag.currentPort.name)
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }



















    // This is the function you can call from the simulate button
    public bool isBreakerCorrect = false;
    public bool isLightSocketA_Correct = false;
    public bool isLightSocketB_Correct = false;
    public bool isLightSocketC_Correct = false;
    public bool isSwitchCorrect = false;
    public bool isJunctionBoxCorrect = false;

    public void CheckConnection()
    {
        bool isCorrect = false;
        bool hasUnsafe = false;

        // Reset all booleans before checking
        isBreakerCorrect = false;
        isLightSocketA_Correct = false;
        isLightSocketB_Correct = false;
        isLightSocketC_Correct = false;
        isSwitchCorrect = false;
        isJunctionBoxCorrect = false;

        if (currentPort == null)
        {
            Debug.Log($"{name} has no connection. Slot is empty.");
            return;
        }

        // Check for correct connection
        if (currentPort == correctPort ||
            (additionalCorrectPorts != null && additionalCorrectPorts.Contains(currentPort)))
        {
            isCorrect = true;
        }

        // Check for unsafe connection
        if (workingButWrongPort != null && workingButWrongPort.Contains(currentPort))
        {
            hasUnsafe = true;
        }

        if (isCorrect)
        {
            if (CompareTag("breakerRED") || CompareTag("breakerWHITE"))
            {
                isBreakerCorrect = true;
                Debug.Log($"{name} BREAKER CORRECT.");
            }
            else if (CompareTag("lightWHITE") || CompareTag("lightYELLOW"))
            {
                isLightSocketA_Correct = true;
                Debug.Log($"{name} LIGHTSOCKET_A CORRECT.");
            }
            else if (CompareTag("lightWHITE_B") || CompareTag("lightYELLOW_B"))
            {
                isLightSocketB_Correct = true;
                Debug.Log($"{name} LIGHTSOCKET_B CORRECT.");
            }
            else if (CompareTag("lightWHITE_C") || CompareTag("lightYELLOW_C"))
            {
                isLightSocketC_Correct = true;
                Debug.Log($"{name} LIGHTSOCKET_C CORRECT.");
            }
            else if (CompareTag("switchRED") || CompareTag("switchYELLOW"))
            {
                isSwitchCorrect = true;
                Debug.Log($"{name} SWITCH CORRECT.");
            }
            else if (CompareTag("junctionboxRED") || CompareTag("junctionboxYELLOW") || CompareTag("junctionboxWHITE") ||
                     CompareTag("junctionboxYELLOW B") || CompareTag("junctionboxWHITE B"))
            {
                isJunctionBoxCorrect = true;
                Debug.Log($"{name} JUNCTIONBOX CORRECT.");
            }
        }
        else if (hasUnsafe)
        {
            Debug.Log($"{name} unsafe connection.");
        }
        else
        {
            Debug.Log($"{tag} wrong connection.");
        }
    }









    bool HasParameter(Animator animator, string paramName) //check if there is exsisting trigger/parameter
    {
        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.name == paramName)
                return true;
        }
        return false;
    }

    public void AnimateConnection()
    {
        Debug.Log(wireAnimator.runtimeAnimatorController.name);
        if (currentPort == null)
        {
            Debug.Log("No port connected.");
            return;
        }

        else if (currentPort == correctPort)
        {
            // Correct Connection
            wireAnimator.SetTrigger("connect");

        }
        else if (additionalCorrectPorts.Contains(currentPort)) 
        {
            wireAnimator.SetTrigger("connect2");
        }
        else if (additionalCorrectPorts2.Contains(currentPort))
        {
            wireAnimator.SetTrigger("connect3");
        }
        else
        {
            // Default wrong
            if (HasParameter(wireAnimator, "connectwrong"))
            {
                wireAnimator.SetTrigger("connectwrong");
            }


            string portName = currentPort.name;

            // Wire: junctionboxYELLOW
            if (gameObject.CompareTag("junctionboxYELLOW"))
            {
                if (portName == "whiteport") wireAnimator.SetTrigger("whitewrong");
                else if (portName == "redport") wireAnimator.SetTrigger("redwrong");
                // for 2L2GANGSW 
                else if (portName == "yellowport B") wireAnimator.SetTrigger("yellowwrong");
            }

            // Wire: junctionboxRED
            else if (gameObject.CompareTag("junctionboxRED"))
            {
                if (portName == "yellowport") wireAnimator.SetTrigger("yellowwrong(red)");
                else if (portName == "whiteport") wireAnimator.SetTrigger("whitewrong(red)");
                // for 2L2GANGSW 
                else if (portName == "yellowport B") wireAnimator.SetTrigger("yellowwrongB(red)");
            }

            // Wire: junctionboxWHITE
            else if (gameObject.CompareTag("junctionboxWHITE"))
            {
                if (portName == "yellowport") wireAnimator.SetTrigger("yellowwrong(white)");
                else if (portName == "redport") wireAnimator.SetTrigger("redwrong(white)");
                // for 2L2GANGSW 
                else if (portName == "yellowport B") wireAnimator.SetTrigger("yellowwrongB(white)");
            }

            // for 2L2GANGSW 
            else if (gameObject.CompareTag("junctionboxYELLOW B"))
            {
                if (portName == "whiteport") wireAnimator.SetTrigger("whitewrong(yellow)");
                else if (portName == "redport") wireAnimator.SetTrigger("redwrong(yellow)");
                else if (portName == "yellowport") wireAnimator.SetTrigger("yellowwrong(yellow)");
            }
            else if (gameObject.CompareTag("junctionboxWHITE B"))
            {
                if (portName == "yellowport B") wireAnimator.SetTrigger("yellowBwrong(white)");
                else if (portName == "redport") wireAnimator.SetTrigger("redwrong(white)");
                else if (portName == "yellowport") wireAnimator.SetTrigger("yellowwrong(white)");

            }
            // for 3L3GANGSW
            else if (gameObject.CompareTag("junctionboxWHITE C"))
            {
                if (portName == "yellowport B") wireAnimator.SetTrigger("yellowBwrong(white3)");
                else if (portName == "redport") wireAnimator.SetTrigger("redwrong(white3)");
                else if (portName == "yellowport") wireAnimator.SetTrigger("yellowwrong(white3)");

            }

            //fow switch in 
            else if (gameObject.CompareTag("switchRED"))
            {
                if (portName == "port(switch) B") wireAnimator.SetTrigger("connectwrong2");
                else if (portName == "port(switch) A") wireAnimator.SetTrigger("connectwrong1");
                else if (portName == "port(switch) C") wireAnimator.SetTrigger("connectwrong3");
            }
   



        }

        if (secondaryAnimator != null)
        {
            secondaryAnimator.SetTrigger("connect");
        }
        Lines.SetActive(false);
        Destroy(button);
    }




    // CONNECT ALL THE WIRES TO CORRECT PORT
    public void ConnectToCorrectPortManually()
    {
        if (correctPort != null)
        {
            currentPort = correctPort;
            transform.position = correctPort.position;
            Debug.Log($"{name} connected manually to {correctPort.name}");
        }
        else
        {
            Debug.LogWarning($"{name} has no correctPort assigned.");
        }
    }












}