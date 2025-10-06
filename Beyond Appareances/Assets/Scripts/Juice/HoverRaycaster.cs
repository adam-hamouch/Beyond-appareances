using UnityEngine;

public class HoverRaycaster : MonoBehaviour
{
    #region Properties
    GameManager gameManager;

    Camera cam;
    IHoverable currentHoverable;
    #endregion

    #region Function
    private void Start()
    {
        cam = Camera.main;

        gameManager = GameManager.Instance;
        gameManager.cameraManager.OnCameraUpdated += SetMainCamera;
    }

    private void OnDisable()
    {
        gameManager.cameraManager.OnCameraUpdated -= SetMainCamera;
    }

    void Update()
    {
        if (cam == null) { cam = Camera.main; if (cam == null) return; }

        Vector3 mp = Input.mousePosition;
        if (!float.IsFinite(mp.x) || !float.IsFinite(mp.y)) { ClearHover(); return; }

        int frontWallLayer = LayerMask.NameToLayer("Front wall");
        int backWallLayer = LayerMask.NameToLayer("Backwall");

        int ignoreMask = (1 << frontWallLayer) | (1 << backWallLayer);
        int layerMask = ~ignoreMask;

        Ray ray = cam.ScreenPointToRay(mp);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
        {
            GameObject go = hit.collider.gameObject;

            if (go != null) 
            {
                TrySetHover(go);
            }
        }
        else
        {
            ClearHover(); 
        }
    }
    void SetMainCamera(Camera camera)
    {
        cam = camera; 
    }
    void TrySetHover(GameObject go)
    {
        var hoverable = go.GetComponent<IHoverable>();

        if (hoverable != null)
        {
            if (currentHoverable != hoverable)
            {
                ClearHover();

                currentHoverable = hoverable;
                currentHoverable.OnHoverEnter();
            }
        }
        else
        {
            ClearHover();
        }
    }


    void ClearHover()
    {
        if (currentHoverable != null)
        {
            currentHoverable.OnHoverExit();
            currentHoverable = null;
        }
    }
    #endregion
}
