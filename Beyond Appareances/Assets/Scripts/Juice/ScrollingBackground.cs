using UnityEngine;
using DG.Tweening;

public class ScrollingBackground : MonoBehaviour
{
    public float scrollSpeed = 0.2f;
    public float rampUpDuration = 0.6f;
    public float rampDownDuration = 0.6f;

    private Renderer rend;
    private Vector2 offset;
    private float currentSpeed;
    private Tween speedTween;

    void Start()
    {
        rend = GetComponent<Renderer>();
        SetScrollTarget(scrollSpeed, rampUpDuration);
    }

    void Update()
    {
        offset.x += currentSpeed * Time.deltaTime;
        rend.material.mainTextureOffset = offset;
    }

    public void OnVictoryShown()
    {
        SetScrollTarget(0f, rampDownDuration);
    }

    public void OnVictoryHidden()
    {
        SetScrollTarget(scrollSpeed, rampUpDuration);
    }

    public void SetScrollTarget(float targetSpeed, float duration)
    {
        if (duration < 0f) duration = 0f;
        speedTween?.Kill(false);
        speedTween = DOVirtual.Float(currentSpeed, targetSpeed, duration, v => currentSpeed = v)
            .SetEase(targetSpeed > currentSpeed ? Ease.OutQuad : Ease.InQuad)
            .SetUpdate(true);
    }

    void OnDisable()
    {
        speedTween?.Kill(false);
    }
}