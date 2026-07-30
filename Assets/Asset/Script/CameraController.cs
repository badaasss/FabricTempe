using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;

[System.Serializable]
public class LocationData
{
    public LocationCamera locationCamera;
    public Transform locationTransform;
    [SerializeField] private float minX;
    [SerializeField] private float maxX;

    public float MinX => minX;
    public float MaxX => maxX;
}

public class CameraController : MonoBehaviour
{
    [Tooltip("Daftar lokasi kamera dengan label LocationCamera.")]
    public List<LocationData> locationDatas = new List<LocationData>();

    [Tooltip("Durasi perpindahan kamera menggunakan fade.")]
    public float fadeDuration = 0.3f;

    [Tooltip("CanvasGroup overlay untuk efek fade in/fade out.")]
    public CanvasGroup fadeCanvasGroup;

    public int currentLocationIndex = 0;
    private Coroutine currentMoveCoroutine;

    public bool TryGetCurrentDragBounds(out float minX, out float maxX)
    {
        if (currentLocationIndex >= 0 &&
            currentLocationIndex < locationDatas.Count)
        {
            LocationData currentLocation = locationDatas[currentLocationIndex];
            if (currentLocation != null)
            {
                minX = Mathf.Min(currentLocation.MinX, currentLocation.MaxX);
                maxX = Mathf.Max(currentLocation.MinX, currentLocation.MaxX);
                return true;
            }
        }

        minX = 0f;
        maxX = 0f;
        return false;
    }

    private void Start()
    {
        if (locationDatas.Count > 0)
        {
            SetCameraToLocation(currentLocationIndex);
        }

        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 0f;
            fadeCanvasGroup.blocksRaycasts = false;
        }
    }

    public void MoveToNextLocation()
    {
        if (locationDatas.Count <= 0) return;
        int nextIndex = Mathf.Clamp(currentLocationIndex + 1, 0, locationDatas.Count - 1);
        MoveToLocation(nextIndex);
    }

    public void MoveToPreviousLocation()
    {
        if (locationDatas.Count <= 0) return;
        int previousIndex = Mathf.Clamp(currentLocationIndex - 1, 0, locationDatas.Count - 1);
        MoveToLocation(previousIndex);
    }

    public void MoveToLocation(int index)
    {
        if (locationDatas.Count <= 0) return;
        index = Mathf.Clamp(index, 0, locationDatas.Count - 1);
        currentLocationIndex = index;
        Transform targetTransform = locationDatas[index].locationTransform;
        if (targetTransform == null) return;

        // Vector3 targetPosition = new Vector3(targetTransform.position.x, transform.position.y, transform.position.z);

        if (fadeCanvasGroup != null)
        {
            StartFadeTransition(targetTransform.position);
        }
        else
        {
            if (currentMoveCoroutine != null)
            {
                StopCoroutine(currentMoveCoroutine);
            }
            currentMoveCoroutine = StartCoroutine(SmoothMove(targetTransform.position));
        }
    }

    public void MoveToLocation(LocationCamera locationCamera)
    {
        int index = locationDatas.FindIndex(data => data.locationCamera == locationCamera);
        if (index >= 0)
        {
            MoveToLocation(index);
        }
        else
        {
            Debug.LogWarning($"LocationCamera {locationCamera} tidak ditemukan di CameraController.");
        }
    }

    private void StartFadeTransition(Vector3 targetPosition)
    {
        fadeCanvasGroup.blocksRaycasts = true;
        Sequence sequence = DOTween.Sequence();
        sequence.Append(fadeCanvasGroup.DOFade(1f, fadeDuration).SetEase(Ease.Linear));
        sequence.AppendCallback(() => transform.position = targetPosition);
        sequence.Append(fadeCanvasGroup.DOFade(0f, fadeDuration).SetEase(Ease.Linear));
        sequence.OnComplete(() => fadeCanvasGroup.blocksRaycasts = false);
    }

    public void SetCameraToLocation(int index)
    {
        if (locationDatas.Count <= 0) return;
        index = Mathf.Clamp(index, 0, locationDatas.Count - 1);
        currentLocationIndex = index;
        Transform targetTransform = locationDatas[index].locationTransform;
        if (targetTransform == null) return;
        transform.position = new Vector3(targetTransform.position.x, transform.position.y, transform.position.z);
    }

    public void NextLocation(Transform nextLocation)
    {
        transform.position = new Vector3(nextLocation.position.x, transform.position.y, transform.position.z);
    }

    public void PreviousLocation(Transform previousLocation)
    {
        transform.position = new Vector3(previousLocation.position.x, transform.position.y, transform.position.z);
    }

    private IEnumerator SmoothMove(Vector3 targetPosition)
    {
        Vector3 startPosition = transform.position;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / fadeDuration);
            transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            yield return null;
        }

        transform.position = targetPosition;
        currentMoveCoroutine = null;
    }
}
