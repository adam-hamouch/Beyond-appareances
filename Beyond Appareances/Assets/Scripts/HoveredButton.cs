using UnityEngine;
using UnityEngine.UI;

public class HoveredButton : MonoBehaviour
{
    Sprite button;
    public Sprite hoveredButton;

    private void Start()
    {
        button = GetComponent<Image>().sprite;
    }

    public void InHovered()
    {
        gameObject.GetComponent<Image>().sprite = hoveredButton;
    }

    public void offHovered()
    {
        gameObject.GetComponent<Image>().sprite = button;
    }
}
