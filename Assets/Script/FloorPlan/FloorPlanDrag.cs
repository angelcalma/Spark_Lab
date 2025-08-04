using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class FloorPlanDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    private Vector3 originalPosition;
    private Canvas canvas;

    public Transform currentPort;

    public List<Transform> correctPort;

    public static FloorPlanDrag selectedSymbol;
    public bool isPlaced = false; // Prevent placing the same symbol multiple times


    void Start()
    {

        canvas = GetComponentInParent<Canvas>();
    }


    public void OnBeginDrag(PointerEventData eventData)
    {

        if (currentPort != null)
        {
            return;
        }

        originalPosition = transform.position;

        // Free the port
        if (currentPort != null)
        {
            Port portScript = currentPort.GetComponent<Port>();
            if (portScript != null)
            {
                portScript.isOccupied = false;
            }
            currentPort = null;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        GameObject portObject = GetUIElementUnderPointer(eventData, "Port");

        if (portObject != null)
        {
            Port port = portObject.GetComponent<Port>();
            if (port != null && !port.isOccupied)
            {
                transform.position = port.transform.position;
                port.isOccupied = true;
                currentPort = port.transform;
            }
            else
            {
                transform.position = originalPosition;
            }
        }
        else
        {
            transform.position = originalPosition;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // If already placed in a port
        if (currentPort != null)
        {
            // Free the port
            Port portScript = currentPort.GetComponent<Port>();
            if (portScript != null)
            {
                portScript.isOccupied = false;
            }

            // Reset symbol
            transform.position = originalPosition;

            currentPort = null;
            isPlaced = false;

            // Also deselect if this symbol was selected
            if (selectedSymbol == this)
            {
                selectedSymbol = null;
            }

            Debug.Log("Symbol returned to inventory.");
            return;
        }

        // If symbol is not placed, just select it
        if (selectedSymbol == this)
        {
            selectedSymbol = null; // Deselect if already selected
            Debug.Log("Deselected.");
        }
        else
        {
            if (originalPosition == Vector3.zero)
            {
                originalPosition = transform.position;
            }

            selectedSymbol = this;
            Debug.Log("Symbol selected.");

        }
    }


    private GameObject GetUIElementUnderPointer(PointerEventData eventData, string tag)
    {
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (var result in results)
        {
            if (result.gameObject.CompareTag(tag))
                return result.gameObject;
        }

        return null;
    }



    public void CheckFloorPlan()
    {
        if (correctPort.Contains(currentPort))
        {
            Debug.Log("Congratsz");
        }
        else {
            Debug.Log("Try again");
        }
    
    
    
    }


    





}
