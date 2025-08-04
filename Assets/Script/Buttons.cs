using UnityEngine;

public class ToggleVisibility : MonoBehaviour
{
    [Header("Single Object Toggle")]
    public GameObject singleTarget;
    private bool isVisible = false;

    public void ToggleSingleObject()
    {
        isVisible = !isVisible;
        singleTarget.SetActive(isVisible);
    }

    [Header("Dual Object Toggle")]
    public GameObject object1; // Hidden by default
    public GameObject object2; // Visible by default

    public void ToggleTwoObjects()
    {
        if (!object1.activeSelf)
        {
            // object1 is hidden show it, hide object2
            object1.SetActive(true);
            object2.SetActive(false);
        }
        else
        {
            // object1 is visible  hide it, show object2
            object1.SetActive(false);
            object2.SetActive(true);
        }
    }
}
