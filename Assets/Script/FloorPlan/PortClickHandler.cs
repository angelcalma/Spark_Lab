using UnityEngine;
using UnityEngine.EventSystems;

public class PortClickHandler : MonoBehaviour, IPointerClickHandler
{
    private Port port;

    void Awake()
    {
        port = GetComponent<Port>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (FloorPlanDrag.selectedSymbol == null) return;
        if (port == null || port.isOccupied) return;

        FloorPlanDrag symbol = FloorPlanDrag.selectedSymbol;

        // Place the symbol here
        symbol.transform.position = transform.position;
        symbol.currentPort = transform;
        port.isOccupied = true;
        symbol.isPlaced = true;

        FloorPlanDrag.selectedSymbol = null;

        Debug.Log("Symbol placed on: " + name);
    }
}
