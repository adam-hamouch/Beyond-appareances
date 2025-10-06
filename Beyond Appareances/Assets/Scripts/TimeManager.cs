using UnityEngine;
using System.Collections;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }
    private float baseFixedDeltaTime;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        baseFixedDeltaTime = Time.fixedDeltaTime;
    }

    private void SetScale(float scale)
    {
        Time.timeScale = scale;
        Time.fixedDeltaTime = baseFixedDeltaTime * Mathf.Max(scale, 0.0001f);
    }

    public IEnumerator SlowMotion(float target = 0.05f, float duration = 0.5f)
    {
        float start = Time.timeScale;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / duration;
            float s = Mathf.Lerp(start, target, t);
            SetScale(s);
            yield return null;
        }
        SetScale(target);
    }
        

        public void ResumeTimeWithDuration(float duration)
{
    StartCoroutine(NormalMotion(duration));
}

    public IEnumerator NormalMotion(float duration = 0.5f)
    {
        float start = Time.timeScale;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / duration;
            float s = Mathf.Lerp(start, 1f, t);
            SetScale(s);
            yield return null;
        }
        SetScale(1f);
    }

    private void Update()
    {
        // Si on appuie sur Espace -> on relance le temps normal
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(NormalMotion(0.5f));
        }
    }
}
