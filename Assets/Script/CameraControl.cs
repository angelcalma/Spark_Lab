using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private Vector3 initialOffset = new Vector3(0, 3, -5);
    [SerializeField] private float sensitivity = 50f;
    [SerializeField] private float returnSpeed = 5f;

    private float yaw = 0f;
    private float pitch = 0f;
    private bool isInteracting = false;

    void Update()
    {
        HandleInput();

        if (!isInteracting)
        {
            yaw = Mathf.Lerp(yaw, 0f, Time.deltaTime * returnSpeed);
            pitch = Mathf.Lerp(pitch, 0f, Time.deltaTime * returnSpeed);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 offsetRotated = rotation * initialOffset;

        transform.position = Vector3.zero + offsetRotated; 
        transform.rotation = rotation;
    }

    private void HandleInput()
    {
        Vector2 inputDelta = Vector2.zero;
        isInteracting = false;

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            inputDelta = touch.deltaPosition;
            isInteracting = true;
        }
        else if (Input.GetMouseButton(0))
        {
            inputDelta = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
            isInteracting = true;
        }

        if (isInteracting)
        {
            yaw += inputDelta.x * sensitivity * Time.deltaTime;
            pitch -= inputDelta.y * sensitivity * Time.deltaTime;
            pitch = Mathf.Clamp(pitch, -89f, 89f);
        }
    }
}
