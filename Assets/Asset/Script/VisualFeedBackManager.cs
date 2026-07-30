using DG.Tweening;
using UnityEngine;

public class VisualFeedBackManager : MonoBehaviour
{
    public static VisualFeedBackManager instance;
    [SerializeField] private float pulseScale = 1.08f;
    [SerializeField] private float pulseDuration = 0.12f;

    private void Awake()
    {
        if (instance == null) instance = this;
        else if (instance != this) Destroy(gameObject);
    }

    public void Pulse(Transform target)
    {
        if (target == null) return;
        target.DOKill();
        target.DOPunchScale(Vector3.one * (pulseScale - 1f), pulseDuration, 1, 0f);
    }

    public void Flash(SpriteRenderer renderer, Color color)
    {
        if (renderer == null) return;
        Color original = renderer.color;
        renderer.DOKill();
        renderer.DOColor(color, pulseDuration).SetLoops(2, LoopType.Yoyo)
            .OnComplete(() => renderer.color = original);
    }
}
