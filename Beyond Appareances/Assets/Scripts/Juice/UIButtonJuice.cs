using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

/// <summary>
/// Script de juice pour les boutons UI utilisant DOTween.
/// Ajoute des animations de respiration (idle) et des effets de hover sans Animator.
/// S'intègre avec l'interface IHoverable existante du projet.
/// </summary>
public class UIButtonJuice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IHoverable
{
    #region Inspector Fields
    
    [Header("Target")]
    [SerializeField] private RectTransform target;
    
    [Header("Idle Animation (Respiration)")]
    [SerializeField] private float breatheScaleX = 1.02f;
    [SerializeField] private float breatheScaleY = 1.01f;
    [SerializeField] private float breatheDuration = 2f;
    [SerializeField] private Ease breatheEase = Ease.InOutSine;
    
    [Header("Hover Animation")]
    [SerializeField] private float hoverScaleX = 1.15f;
    [SerializeField] private float hoverDuration = 0.3f;
    [SerializeField] private Ease hoverEase = Ease.OutBack;
    [SerializeField] private bool applyYOnHover = false; // Bonus: option pour scale Y sur hover
    
    [Header("Unhover Animation")]
    [SerializeField] private float unhoverDuration = 0.2f;
    [SerializeField] private Ease unhoverEase = Ease.InOutQuad;
    
    [Header("Disappear Animation")]
    [SerializeField] private float disappearDuration = 0.5f;
    [SerializeField] private Ease disappearEase = Ease.InBack;
    
    #endregion
    
    #region Private Fields
    
    private Vector3 originalScale;
    private Vector2 originalPivot;
    private Sequence breathingSequence;
    private Tween hoverTween;
    private bool isHovered = false;
    private bool isInitialized = false;
    private bool hoverAnimationsEnabled = true;
    
    #endregion
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        // Auto-assign target si null
        if (target == null)
            target = transform as RectTransform;
            
        // Sauvegarder le pivot original et forcer pivot à gauche
        if (target != null)
        {
            originalPivot = target.pivot;
            target.pivot = new Vector2(0f, 0.5f); // Pivot à gauche pour grossir vers la droite
        }
    }
    
    private void Start()
    {
        InitializeJuice();
    }
    
    private void OnEnable()
    {
        if (isInitialized)
        {
            StartBreathing();
        }
    }
    
    private void OnDisable()
    {
        StopBreathing();
        KillAllTweens();
    }
    
    private void OnDestroy()
    {
        KillAllTweens();
        
        // Restaurer le pivot original si possible
        if (target != null)
        {
            target.pivot = originalPivot;
        }
    }
    
    #endregion
    
    #region Public Methods (IHoverable Interface)
    
    /// <summary>
    /// Appelé par le système de hover existant du projet
    /// </summary>
    public void OnHoverEnter()
    {
        if (!isInitialized || !hoverAnimationsEnabled) return;
        
        isHovered = true;
        PlayHover();
    }
    
    /// <summary>
    /// Appelé par le système de hover existant du projet
    /// </summary>
    public void OnHoverExit()
    {
        if (!isInitialized || !hoverAnimationsEnabled) return;
        
        isHovered = false;
        PlayUnhover();
    }
    
    /// <summary>
    /// Anime la disparition du bouton de droite à gauche (inverse de l'hover)
    /// </summary>
    public void Disappear()
    {
        if (!isInitialized || target == null) return;
        
        // Désactiver les animations d'hover pour éviter les conflits
        DisableHoverAnimations();
        
        // Tuer tous les tweens existants (hover, respiration, etc.)
        KillAllTweens();
        
        // Sauvegarder le pivot original
        Vector2 currentPivot = target.pivot;
        
        // S'assurer que le pivot est à gauche pour l'animation
        target.pivot = new Vector2(0f, 0.5f);
        
        // Animation de scale X vers 0 (disparition de droite à gauche)
        Vector3 targetScale = new Vector3(0f, originalScale.y, originalScale.z);
        
        target.DOScale(targetScale, disappearDuration).SetEase(disappearEase)
            .OnComplete(() => {
                // Garder la scale à 0 (bouton disparaît de l'écran)
                target.localScale = targetScale;
                // Restaurer le pivot original
                target.pivot = currentPivot;
            });
    }
    
    /// <summary>
    /// Désactive les animations d'hover pour éviter les conflits
    /// </summary>
    public void DisableHoverAnimations()
    {
        hoverAnimationsEnabled = false;
        // Arrêter immédiatement toute animation de hover en cours
        if (isHovered)
        {
            isHovered = false;
            KillAllTweens();
        }
    }
    
    /// <summary>
    /// Réactive les animations d'hover
    /// </summary>
    public void EnableHoverAnimations()
    {
        hoverAnimationsEnabled = true;
    }
    
    #endregion
    
    #region UI Event Handlers
    
    /// <summary>
    /// Gestionnaire d'événement UI pour le hover (compatibilité UI)
    /// </summary>
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverAnimationsEnabled)
        {
            OnHoverEnter();
        }
    }
    
    /// <summary>
    /// Gestionnaire d'événement UI pour le unhover (compatibilité UI)
    /// </summary>
    public void OnPointerExit(PointerEventData eventData)
    {
        if (hoverAnimationsEnabled)
        {
            OnHoverExit();
        }
    }
    
    #endregion
    
    #region Private Methods
    
    /// <summary>
    /// Initialise le système de juice
    /// </summary>
    private void InitializeJuice()
    {
        if (target == null)
        {
            Debug.LogWarning($"[UIButtonJuice] Target RectTransform is null on {gameObject.name}");
            return;
        }
        
        originalScale = target.localScale;
        isInitialized = true;
        
        // Démarrer l'animation de respiration
        StartBreathing();
    }
    
    /// <summary>
    /// Démarre l'animation de respiration (idle)
    /// </summary>
    private void StartBreathing()
    {
        if (target == null || isHovered) return;
        
        StopBreathing(); // S'assurer qu'aucune animation de respiration n'est en cours
        
        // Créer la séquence de respiration
        breathingSequence = DOTween.Sequence();
        
        // Animation vers la scale de respiration
        Vector3 breatheScale = new Vector3(
            originalScale.x * breatheScaleX,
            originalScale.y * breatheScaleY,
            originalScale.z
        );
        
        breathingSequence.Append(target.DOScale(breatheScale, breatheDuration * 0.5f).SetEase(breatheEase));
        breathingSequence.Append(target.DOScale(originalScale, breatheDuration * 0.5f).SetEase(breatheEase));
        breathingSequence.SetLoops(-1, LoopType.Restart); // Boucle infinie
    }
    
    /// <summary>
    /// Arrête l'animation de respiration
    /// </summary>
    private void StopBreathing()
    {
        if (breathingSequence != null)
        {
            breathingSequence.Kill();
            breathingSequence = null;
        }
    }
    
    /// <summary>
    /// Joue l'animation de hover
    /// </summary>
    private void PlayHover()
    {
        if (target == null) return;
        
        // Arrêter la respiration pendant le hover
        StopBreathing();
        
        // Tuer tout tween existant sur le target pour éviter les conflits
        DOTween.Kill(target, false);
        
        // Calculer la nouvelle scale pour le hover
        Vector3 hoverScale = new Vector3(
            originalScale.x * hoverScaleX,
            applyYOnHover ? originalScale.y * hoverScaleX : originalScale.y,
            originalScale.z
        );
        
        // Créer le tween de hover
        hoverTween = target.DOScale(hoverScale, hoverDuration).SetEase(hoverEase);
    }
    
    /// <summary>
    /// Joue l'animation de unhover
    /// </summary>
    private void PlayUnhover()
    {
        if (target == null) return;
        
        // Tuer le tween de hover
        if (hoverTween != null)
        {
            hoverTween.Kill();
            hoverTween = null;
        }
        
        // Retour à la scale originale
        target.DOScale(originalScale, unhoverDuration).SetEase(unhoverEase)
            .OnComplete(() => {
                // Redémarrer la respiration seulement si on n'est plus en hover
                if (!isHovered)
                {
                    StartBreathing();
                }
            });
    }
    
    /// <summary>
    /// Tue tous les tweens liés au target
    /// </summary>
    private void KillAllTweens()
    {
        if (target != null)
        {
            DOTween.Kill(target, false);
        }
        
        if (breathingSequence != null)
        {
            breathingSequence.Kill();
            breathingSequence = null;
        }
        
        if (hoverTween != null)
        {
            hoverTween.Kill();
            hoverTween = null;
        }
    }
    
    #endregion
    
    #region Editor Helpers
    
    #if UNITY_EDITOR
    /// <summary>
    /// Méthode pour tester les animations dans l'éditeur
    /// </summary>
    [ContextMenu("Test Hover")]
    private void TestHover()
    {
        if (Application.isPlaying)
        {
            OnHoverEnter();
        }
    }
    
    [ContextMenu("Test Unhover")]
    private void TestUnhover()
    {
        if (Application.isPlaying)
        {
            OnHoverExit();
        }
    }
    #endif
    
    #endregion
}
