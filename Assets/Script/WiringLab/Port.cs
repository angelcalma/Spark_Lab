using UnityEngine;

public class Port : MonoBehaviour
{
    public Drag connectedWire; // The wire currently connected to this port

    public bool isOccupied = false;


    public string GetConnectedWireName()
    {
        if (connectedWire != null)
        {
            return connectedWire.gameObject.name;
        }
        else
        {
            return null;
        }

    }


}
