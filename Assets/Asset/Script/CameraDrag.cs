using UnityEngine;
using UnityEngine.InputSystem;

public class CameraDrag : MonoBehaviour
{
    private Vector3 dragOrigin;
    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
    }

    private void Update()
    {
        if (Pointer.current == null)
            return;

        if (Pointer.current.press.wasPressedThisFrame)
        {
            dragOrigin = GetPointerWorldPosition();

            // Debug.Log("Mulai drag");
        }

        if (Pointer.current.press.isPressed)
        {
            Vector3 difference =
                dragOrigin - GetPointerWorldPosition();

            Vector3 newPosition = transform.position;

            // Hanya geser X
            newPosition.x += difference.x;

            // Y dan Z tetap
            newPosition.y = transform.position.y;
            newPosition.z = transform.position.z;

            transform.position = newPosition;

            // Debug.Log("Dragging");
        }
    }

    Vector3 GetPointerWorldPosition()
    {
        Vector2 screenPosition =
            Pointer.current.position.ReadValue();

        return cam.ScreenToWorldPoint(screenPosition);
    }
}