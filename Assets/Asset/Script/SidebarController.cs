using UnityEngine;
using DG.Tweening;

public class SidebarController : MonoBehaviour
{
    [Header("Sidebar Panel")]
    public RectTransform sidebarPanel;
    public RectTransform ToogleButton;
    public bool startOpened = false;
    public bool slideFromLeft = true;
    public float animationDuration = 0.25f;
    public float closedOffset = 20f;

    [Header("Camera Control")]
    public CameraController cameraController;

    private Vector2 openPosition;
    private Vector2 openPositionButton;
    public Vector2 closePositionButton;
    private Vector2 closedPosition;
    private bool isOpen;

    private void Start()
    {
        if (sidebarPanel == null)
        {
            Debug.LogWarning("SidebarController: sidebarPanel belum diatur.");
            return;
        }

        openPosition = sidebarPanel.anchoredPosition;
        openPositionButton = ToogleButton.anchoredPosition;

        float width = sidebarPanel.rect.width;
        float hiddenX = slideFromLeft ? -(width - closedOffset) : width - closedOffset;
        closedPosition = new Vector2(hiddenX, openPosition.y);

        if (startOpened)
            Open(false);
        else
            Close(false);
    }

    public void ToggleSidebar()
    {
        if (isOpen)
            Close();
        else
            Open();
    }

    public void Open(bool animate = true)
    {
        if (sidebarPanel == null) return;
        isOpen = true;
        AnimatePanel(openPosition, openPositionButton , animate);
    }

    public void Close(bool animate = true)
    {
        if (sidebarPanel == null) return;
        isOpen = false;
        AnimatePanel(closedPosition,closePositionButton, animate);
    }

    private void AnimatePanel(Vector2 target,Vector2 targetButton, bool animate)
    {
        if (!animate)
        {
            sidebarPanel.anchoredPosition = target;
            ToogleButton.anchoredPosition = targetButton; // Pastikan tombol tetap di tempat yang benar
            return;
        }

        sidebarPanel.DOAnchorPos(target, animationDuration).SetEase(Ease.OutCubic);
        ToogleButton.DOAnchorPos(targetButton, animationDuration).SetEase(Ease.OutCubic);
    }

    public void MoveToDapur()
    {
        Debug.Log("moving to dapur " + LocationCamera.Dapur);
        MoveToLocation(LocationCamera.Dapur);
    }

    public void MoveToRak()
    {
        MoveToLocation(LocationCamera.Rak);
    }

    public void MoveToOrder()
    {
        MoveToLocation(LocationCamera.Order);
    }

    public void MoveToLocation(LocationCamera location)
    {
        if (cameraController != null)
        {
            cameraController.MoveToLocation(location);
        }

        Debug.Log($"SidebarController: MoveToLocation"+ cameraController.currentLocationIndex);
        Close();
    }
}
