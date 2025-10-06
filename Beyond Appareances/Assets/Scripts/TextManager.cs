using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class TextManager : MonoBehaviour
{
    #region Properties
    [SerializeField] private float speed = 1f;

    private Coroutine textCoroutine;
    private Queue<(string, TextMeshProUGUI, Action)> textQueue = new Queue<(string, TextMeshProUGUI, Action)>();
    private bool isWriting = false;
    #endregion

    #region Functions
    public void EnqueueText(string text, TextMeshProUGUI uiText, Action onFinished = null)
    {
        textQueue.Enqueue((text, uiText, onFinished));

        if (!isWriting) 
            StartNext();
    }

    private void StartNext()
    {
        if (textQueue.Count > 0)
        {
            var (text, uiText, onFinished) = textQueue.Dequeue();
            textCoroutine = StartCoroutine(TextCoroutine(text, uiText, onFinished));
        }
        else
        {
            isWriting = false; 
        }
    }

    public void StopText()
    {
        if (textCoroutine != null)
        {
            StopCoroutine(textCoroutine);
            textCoroutine = null;
        }

        textQueue.Clear();
        isWriting = false;
    }

    private IEnumerator TextCoroutine(string fullText, TextMeshProUGUI uiText, Action onFinished)
    {
        isWriting = true;
        string tempText = "";
        uiText.text = "";

        foreach (char c in fullText)
        {
            tempText += c;
            uiText.text = tempText;
            yield return new WaitForSeconds(speed);
        }

        onFinished?.Invoke(); 
        textCoroutine = null;

        StartNext(); 
    }
    #endregion
}
