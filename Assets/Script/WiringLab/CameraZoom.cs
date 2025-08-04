using UnityEngine;
using System.Collections;
using UnityEditor.Rendering;
public class CameraZoom : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float zoomSpeed = 5f;
    public float zoomSize = 2f; 

    public float defaultHoldTime = 3f;


    private Camera cam;
    private Vector3 originalPosition;
    private float originalSize;


    private Vector3 targetPosition;
    private float targetSize;

    public GameObject[] uiButtonsToShow; // UI that will be visible when zoom out cliicked
   
    public GameObject canvasUI; //for UI to hide

    public Camera cameraForSW;

    public Animator connectAnimator;


    private bool isZooming = false;



    void Start()
    {
        cam = Camera.main;
        originalPosition = cam.transform.position;
        originalSize = cam.orthographicSize;
    }

    void Update()
    {
        if (isZooming)
        {
            cam.transform.position = Vector3.Lerp(cam.transform.position, targetPosition, Time.deltaTime * moveSpeed);
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetSize, Time.deltaTime * zoomSpeed);

            if (Vector3.Distance(cam.transform.position, targetPosition) < 0.01f &&
                Mathf.Abs(cam.orthographicSize - targetSize) < 0.01f)
            {
                isZooming = false;
            }
        }
    }

    //  Zoom to target (center it on screen and zoom in)
    public void ZoomTo(Transform target)
    {
        targetPosition = new Vector3(target.position.x, target.position.y, cam.transform.position.z); // Keep Z
        targetSize = zoomSize;
        isZooming = true;
        foreach (GameObject button in uiButtonsToShow)
        {
            button.SetActive(false);
        }
    }


    //  Reset zoom
    public void ResetZoom()
    {
        targetPosition = originalPosition;
        targetSize = originalSize;
        isZooming = true;
        StartCoroutine(WaitForZoomOutToComplete());
        canvasUI.SetActive(true);

    }


    private IEnumerator WaitForZoomOutToComplete()
    {
        // Wait until zoom is complete
        while (Vector3.Distance(cam.transform.position, targetPosition) > 0.01f ||
               Mathf.Abs(cam.orthographicSize - targetSize) > 0.01f)
        {
            yield return null;
        }

        // Zoom completed, now show buttons
        foreach (GameObject button in uiButtonsToShow)
        {
            button.SetActive(true);
        }
    }


    public void ZoomToAutoReset(Transform target) //3 sec hold time for breaker
    {
        ZoomAndReset(target, defaultHoldTime);
        canvasUI.SetActive(false);
    }

    public void ZoomToAutoReset4(Transform target) //4sec hold time for lights
    {
        ZoomAndReset(target, 4f);
        canvasUI.SetActive(false);
    }


    //  You can also call this directly from scripts with a custom delay
    public void ZoomAndReset(Transform target, float holdTime)
    {
        targetPosition = new Vector3(target.position.x, target.position.y, cam.transform.position.z); // Keep Z
        targetSize = zoomSize;
        isZooming = true;

        StopCoroutine(nameof(AutoResetZoom)); // Optional: cancel previous zoom resets
        StartCoroutine(AutoResetZoom(holdTime));
    }

    //  Coroutine that waits then resets the zoom
    private IEnumerator AutoResetZoom(float delay)
    {
        yield return new WaitForSeconds(delay);
        connectAnimator.SetTrigger("idle");
        yield return new WaitForSeconds(0.5f);
        ResetZoom();

    }










    private bool isSwitching = false;


    public void SWcameraswitch()    //switch camera to light switch
    {
        if (isSwitching) return;
        canvasUI.SetActive(false);
        StartCoroutine(CameraSwitchCoroutine());

    }

    private IEnumerator CameraSwitchCoroutine()
    {
        isSwitching = true;

        if (cameraForSW != null)
        {
            cameraForSW.gameObject.SetActive(true);
            cameraForSW.enabled = true;
        }
        yield return new WaitForSeconds(5f);
        if (cameraForSW != null)
        {
            cameraForSW.enabled = false;
            canvasUI.SetActive(true);

        }

        isSwitching = false;
    }




}
