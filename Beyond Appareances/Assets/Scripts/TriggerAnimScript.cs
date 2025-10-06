using UnityEngine;
using DG.Tweening;   // ok

public class TriggerAnimScript : MonoBehaviour
{
    [SerializeField] private float delay = 4.7f;
    [SerializeField] private float duration = 3.9f; 
    [SerializeField] private float slowMotion = 0.02f;
    void Start()
    {
        CallSlowMotion();
    }

    void CallSlowMotion()
    {
        
        DOVirtual.DelayedCall(delay, () =>
        {
            // Puis ralenti jusqu'à 0 en 0.2s (temps non-scalé dans TimeManager)
            StartCoroutine(TimeManager.Instance.SlowMotion(slowMotion, duration));
        })
        .SetUpdate(true); 
    }
}

