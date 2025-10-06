using TMPro;
using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

public class Clue : MonoBehaviour
{
    [HideInInspector] public string text;
    public GameObject popupPrefab;
    GameObject newPopUp;

    public void ShowPopUp()
    {
        Canvas canvas = FindObjectOfType<Canvas>();

        newPopUp = Instantiate(popupPrefab, canvas.transform);

        RectTransform rect = newPopUp.GetComponent<RectTransform>();

        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            Input.mousePosition,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
            out localPoint
        );

        rect.anchoredPosition = localPoint + new Vector2(80, 80);

        TextMeshProUGUI indice = newPopUp.GetComponentInChildren<TextMeshProUGUI>();
        if (text != null) indice.text = text;
    }

    public void ClosePopUp()
    {
        Destroy(newPopUp);
    }
}
