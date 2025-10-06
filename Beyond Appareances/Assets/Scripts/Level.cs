using UnityEngine;
using System.Collections.Generic;
using DG.Tweening; 

public class Level : MonoBehaviour
{
    GameManager gameManager;
    public List<string> englishClues;
    public List<string> frenchClues;
    public Animator objectFade;

    public float amplitude = 0.1f;  
    public float speed = 1f;        

    // Paramètres du "train movement" additionnel (secousses verticales légères)
    [Header("Train Movement Shake (DOTween)")]
    public Vector2 shockEvery = new Vector2(1.4f, 2.4f); // intervalle aléatoire entre secousses
    public float shockDuration = 0.14f;                  // durée d'une secousse
    public float shockStrengthY = 0.05f;                 // amplitude verticale de la secousse
    
    [Header("Train Stop Cartoon FX")]
    public float stopOvershootY = 0.22f;                 // dépassement vertical avant rebond
    public float stopWobbleDeg = 6f;                      // petite oscillation de rotation
    public float stopSquash = 0.12f;                      // squash & stretch

    [Header("Train Start FX")]
    public Transform trainTransform;                      // Transform du train (optionnel)
    public float startBumpDistanceY = 0.15f;              // distance de secousse verticale
    public float startDuration = 0.5f;                    // durée totale de l'anim de départ
    public Ease startEase = Ease.InBounce;                // ease de la secousse

    private float randomOffset;
    private float initialAmplitude;
    private float baseY;
    private float shakeOffsetY;                          // offset vertical ajouté par DOTween
    private Sequence shockSequence;

    void Start()
    {
        if (trainTransform == null) trainTransform = transform;
        baseY = trainTransform.position.y;
        initialAmplitude = amplitude; // garde la valeur de référence
        randomOffset = Random.Range(0f, 100f);
        PlayTrainStartAnimation();
    }

    void Update()
    {
        float yOffset = Mathf.Sin(Time.time * speed + randomOffset) * amplitude;
        // Ajoute l'offset de secousse sans casser le mouvement existant
        trainTransform.position = new Vector3(trainTransform.position.x, baseY + yOffset + shakeOffsetY, trainTransform.position.z);
    }

    private void OnEnable()
    {
        gameManager = GameManager.Instance;
        gameManager.SuspectList();
        gameManager.uiManager.SuspectsFramework();
    }

    void OnDisable()
    {
        // Arrêt propre des tweens
        if (shockSequence != null && shockSequence.IsActive()) shockSequence.Kill(false);
        shakeOffsetY = 0f;
    }
    public void PlayTrainMoveAnimation()
    {
          // Restaure progressivement l'amplitude si elle avait été réduite à 0 par l'arrêt
        DOVirtual.Float(amplitude, initialAmplitude, 0.4f, v => amplitude = v)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true);

        // Réinitialise légèrement le décalage de phase pour éviter un mouvement figé
        randomOffset = Random.Range(0f, 100f);

          // Sequence de secousses verticales périodiques (ajoutée au mouvement existant)
        shockSequence = DOTween.Sequence()
            .AppendInterval(Random.Range(shockEvery.x, shockEvery.y))
            .Append(DOVirtual.Float(0f, shockStrengthY, shockDuration * 0.5f, v => shakeOffsetY = v)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true))
            .Append(DOVirtual.Float(shockStrengthY, 0f, shockDuration * 0.5f, v => shakeOffsetY = v)
                .SetEase(Ease.InQuad)
                .SetUpdate(true))
            .SetLoops(-1, LoopType.Restart);
    }
    // Animation d'arrêt du train: coupe les secousses, atténue le balancement, et revient à baseY avec un rebond
    public void PlayTrainStopAnimation(float duration = 0.6f)
    {
        // Stoppe les secousses périodiques
        if (shockSequence != null && shockSequence.IsActive()) shockSequence.Kill(false);

        // Réduit en douceur l'amplitude du balancement sinus
        DOVirtual.Float(amplitude, 0f, duration * 0.6f, v => amplitude = v)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true);

        // Ramène l'offset de shake à 0
        DOVirtual.Float(shakeOffsetY, 0f, duration * 0.4f, v => shakeOffsetY = v)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true);

        // Sequence "cartoon": overshoot + rebond + wobble + squash/stretch parfaitement synchronisés
        var seq = DOTween.Sequence();

        float tOvershoot = duration * 0.35f;
        float tRebond   = duration * 0.65f;

        // 1) Overshoot (montée) — base du timing
        seq.Append(trainTransform.DOMoveY(baseY + stopOvershootY, tOvershoot)
            .SetEase(Ease.OutBack)
            .SetUpdate(true));

        // 2) Rebond vers la base
        seq.Append(trainTransform.DOMoveY(baseY, tRebond)
            .SetEase(Ease.OutBounce)
            .SetUpdate(true));

        // Wobble et Squash démarrent EXACTEMENT avec l'overshoot (Insert à t=0)
        Vector3 baseScale = trainTransform.localScale;
        Vector3 squashScale = new Vector3(baseScale.x + stopSquash, baseScale.y - stopSquash, baseScale.z);

        // Wobble sur toute la durée de l'overshoot
        seq.Insert(0f, trainTransform.DOLocalRotate(new Vector3(0f, 0f, stopWobbleDeg), tOvershoot)
            .SetEase(Ease.OutQuad)
            .SetLoops(2, LoopType.Yoyo)
            .SetRelative(true)
            .SetUpdate(true));

        // Squash & Stretch synchronisé avec l'overshoot (aller/retour pendant tOvershoot)
        seq.Insert(0f, trainTransform.DOScale(squashScale, tOvershoot * 0.5f)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true));
        seq.Insert(tOvershoot * 0.5f, trainTransform.DOScale(baseScale, tOvershoot * 0.5f)
            .SetEase(Ease.OutBack)
            .SetUpdate(true));

        // met à jour baseY au cas où la position ait été forcée
        baseY = trainTransform.position.y;
    }

    // Animation de départ: petite secousse cartoon puis démarrage du mouvement
    public void PlayTrainStartAnimation()
    {
        if (trainTransform == null) trainTransform = transform;

        float startBaseLocalY = trainTransform.localPosition.y;

        DOTween.Sequence()
            .Append(trainTransform.DOLocalMoveY(startBaseLocalY - startBumpDistanceY, startDuration * 0.5f)
                .SetEase(startEase)
                .SetUpdate(true))
            .Append(trainTransform.DOLocalMoveY(startBaseLocalY, startDuration * 0.5f)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true))
            .OnComplete(() =>
            {
                baseY = trainTransform.position.y;
                PlayTrainMoveAnimation();
            });
    }
}