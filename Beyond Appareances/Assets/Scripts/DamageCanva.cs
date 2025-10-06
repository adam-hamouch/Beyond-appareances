using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class DamageCanva : MonoBehaviour
{
    [Header("Damage Flash")]
    [SerializeField] private Image damageFlashImage;
    [SerializeField] private Image GoodAnswerImage;
    [SerializeField, Range(0f, 1f)] private float maxAlpha = 0.35f;
    [SerializeField] private float fadeInDuration = 0.08f;
    [SerializeField] private float fadeOutDuration = 0.15f;
    [SerializeField] private Ease easeIn = Ease.OutQuad;
    [SerializeField] private Ease easeOut = Ease.InQuad;

    private Tween damageFlashTween;
    private Tween goodAnswerTween;

    private void Awake()
    {
        if (damageFlashImage != null)
        {
            var c = damageFlashImage.color;
            c.a = 0f;
            damageFlashImage.color = c;
            damageFlashImage.raycastTarget = false; // optionnel
        }
    }

    public void PlayDamageFlash()
    {
        if (damageFlashImage == null) return;

        damageFlashTween?.Kill();
        damageFlashTween = DOTween.Sequence()
            .Append(damageFlashImage.DOFade(maxAlpha, fadeInDuration).SetEase(easeIn))
            .Append(damageFlashImage.DOFade(0f, fadeOutDuration).SetEase(easeOut))
            .SetUpdate(true);
    }
    public void PlayGoodAnswerFlash()
    {
        if (GoodAnswerImage == null) return;

        goodAnswerTween?.Kill();
        goodAnswerTween = DOTween.Sequence()
            .Append(GoodAnswerImage.DOFade(maxAlpha, fadeInDuration).SetEase(easeIn))
            .Append(GoodAnswerImage.DOFade(0f, fadeOutDuration).SetEase(easeOut))
            .SetUpdate(true);
        
    }
}