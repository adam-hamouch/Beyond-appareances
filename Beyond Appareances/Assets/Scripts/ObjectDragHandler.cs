using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ObjectDragHandler : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    #region Properties
    GameManager gameManager;
    SoundManager soundManager;

    private GameObject dragObject;
    public GameObjectData characterObject; 

    [Header("Fake Physique Drag")]
    [Tooltip("Fréquence naturelle du ressort (Hz)")]
    public float springFrequency = 10f;
    [Tooltip("Taux d'amortissement (0=pas d'amortissement, 1=amorti critique, >1=sur-amorti)")]
    [Range(0f, 2f)] public float dampingRatio = 0.6f;
    [Tooltip("Rotation max en degrés selon la vitesse de la souris")]
    public float maxTiltDegrees = 20f;
    [Tooltip("Facteur de rotation en fonction de la vitesse (px/s -> deg)")]
    public float tiltPerSpeed = 0.05f;
    [Tooltip("Facteur d'échelle dynamique selon la vitesse")]
    public float speedScaleFactor = 0.0012f;

    private RectTransform dragRect;
    private Vector2 simulatedPos;
    private Vector2 simulatedVel;
    private Vector2 targetPos;
    private Coroutine dragSimLoop;
    #endregion

    #region Function
    private void Start()
    {
        gameManager = GameManager.Instance;
        soundManager = SoundManager.Instance;
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (gameManager.canAct)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;

            soundManager.PlayOneShot("event:/SFX/SFX_Grab");

            Image uiImage = GetComponent<Image>();

            if (characterObject == null ) return;

            dragObject = new GameObject("DragSprite", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            dragObject.transform.SetParent(uiImage.canvas.transform, false);

            Image dragImage = dragObject.GetComponent<Image>();

            if (characterObject != null)
            {
                dragImage.sprite = characterObject.sprite;
            }
            else
                Debug.Log("CharacterObject null"); 

                dragImage.raycastTarget = false;

            dragRect = dragObject.GetComponent<RectTransform>(); 

            targetPos = eventData.position;
            simulatedPos = targetPos;
            simulatedVel = Vector2.zero;

            if (dragSimLoop != null) StopCoroutine(dragSimLoop);
            dragSimLoop = StartCoroutine(DragPhysicsLoop());


            if (gameManager != null)
                gameManager.isHoldingItem = true;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dragObject != null)
        {
            UpdateDragPosition(eventData);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        soundManager.PlayOneShot("event:/SFX/SFX_Drop");

        if (dragObject != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(eventData.position);

            int frontWallLayer = LayerMask.NameToLayer("Front wall");
            int backWallLayer = LayerMask.NameToLayer("Backwall");

            int ignoreMask = (1 << frontWallLayer) | (1 << backWallLayer);
            int layerMask = ~ignoreMask;

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
            {
                if (hit.rigidbody != null)
                {
                    GameObject suspect = hit.rigidbody.gameObject;
                    Character character = suspect.GetComponent<Character>();

                    if (character != null && gameManager != null)
                    {
                        gameManager.VictoryCheck(characterObject, character);
                    }
                }
            }

            if (dragSimLoop != null)
            {
                StopCoroutine(dragSimLoop);
                dragSimLoop = null;
            }


            if (dragRect != null)
            {
                dragRect.rotation = Quaternion.identity;
                dragRect.localScale = Vector3.one;
            }

            Destroy(dragObject);


            if (gameManager != null)
                gameManager.isHoldingItem = false;
        }
    }

    private void UpdateDragPosition(PointerEventData eventData)
    {
        targetPos = eventData.position;
    }

    private IEnumerator DragPhysicsLoop()
    {

        while (dragObject != null)
        {
            float dt = Time.unscaledDeltaTime;
            float w = 2f * Mathf.PI * Mathf.Max(0.01f, springFrequency);
            float z = Mathf.Clamp01(dampingRatio);

            Vector2 displacement = targetPos - simulatedPos;
            Vector2 accel = (w * w) * displacement - (2f * z * w) * simulatedVel;
            simulatedVel += accel * dt;
            simulatedPos += simulatedVel * dt;

            if (dragRect != null)
            {
                dragRect.position = simulatedPos;


                float speed = simulatedVel.magnitude;
                float tiltZ = Mathf.Clamp(-simulatedVel.x * tiltPerSpeed, -maxTiltDegrees, maxTiltDegrees);
                float tiltX = Mathf.Clamp(simulatedVel.y * tiltPerSpeed, -maxTiltDegrees, maxTiltDegrees) * 0.5f;
                dragRect.rotation = Quaternion.Euler(tiltX, 0f, tiltZ);

                float extraScale = 1f + Mathf.Clamp(speed * speedScaleFactor, 0f, 0.06f);
                dragRect.localScale = new Vector3(extraScale, extraScale, 1f);
            }

            yield return null;
        }
    }
    #endregion
}
