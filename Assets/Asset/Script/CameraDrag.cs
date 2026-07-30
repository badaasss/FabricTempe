using UnityEngine;
using UnityEngine.InputSystem;

public class CameraDrag : MonoBehaviour
{
    private Vector3 dragOrigin;
    private Camera cam;

    public GameObject InventoryUI; // Referensi ke UI Inventory
    [SerializeField] private CameraController cameraController;

    private void Start()
    {
        cam = Camera.main;

        if (cameraController == null)
            cameraController = GetComponent<CameraController>();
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

        if (Pointer.current.press.isPressed && !InventoryUI.activeSelf)
        {
            Vector3 difference =
                dragOrigin - GetPointerWorldPosition();

            Vector3 newPosition = transform.position;

            // Ambil batas X dari lokasi aktif di CameraController.
            float targetX = newPosition.x + difference.x;
            if (cameraController != null &&
                cameraController.TryGetCurrentDragBounds(
                    out float minX,
                    out float maxX))
            {
                targetX = Mathf.Clamp(targetX, minX, maxX);
            }

            newPosition.x = targetX;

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
