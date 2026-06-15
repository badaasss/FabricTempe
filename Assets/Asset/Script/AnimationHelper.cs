using Unity;
using UnityEngine;
 using DG.Tweening;     


public static class AnimationHelper
{
    public static void FadeIn(SpriteRenderer sr, float duration)
    {
        Color c = sr.color;
        c.a = 0;
        sr.color = c;

        sr.DOFade(1f, duration);
    }

    public static void FadeOut(SpriteRenderer sr, float duration)
    {
        sr.DOFade(0f, duration);
    }
}
