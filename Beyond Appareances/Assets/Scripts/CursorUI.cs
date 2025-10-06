using UnityEngine;

public class CustomCursor : MonoBehaviour
{
    public Texture2D defaultCursor;
    public Texture2D grabCursor;

    private Vector2 hotSpot = Vector2.zero;

    void Start()
    {
        SetDefaultCursor();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
            SetGrabCursor();

        if (Input.GetMouseButtonUp(0))
            SetDefaultCursor();
    }

    public void SetDefaultCursor()
    {
        Cursor.SetCursor(defaultCursor, hotSpot, CursorMode.Auto);
    }

    public void SetGrabCursor()
    {
        Cursor.SetCursor(grabCursor, hotSpot, CursorMode.Auto);
    }
}