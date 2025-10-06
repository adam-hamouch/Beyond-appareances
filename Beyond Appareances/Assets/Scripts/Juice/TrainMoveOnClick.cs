using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class TrainMoveOnClick : MonoBehaviour
{
	[Header("Cible du tremblement")]
	public Transform trainTransform; // si null, utilisera ce GameObject

	[Header("Paramètres de secousse (punch)")]
	public float punchDuration = 0.35f;        // durée de la secousse
	public Vector3 rotationPunchStrength = new Vector3(8f, 0f, 0f); // intensité (deg) X,Y,Z
	public int vibrato = 8;                    // oscillations
	[Range(0f, 1f)] public float elasticity = 1f; // rebond

	[Header("Anti-spam")]
	public float clickCooldown = 0.5f;         // délai entre deux clics

	private float _nextAllowedTime;

	[Header("UI")]
	public bool blockAnyUIUnderPointer = true; // bloque si n'importe quel élément UI est sous le curseur
	[Tooltip("Si activé, effectue quand même le raycast 3D et LOG même si l'UI bloque, mais ne déclenche pas le punch.")]
	public bool debugAlsoRaycastWhenUIBlocked = true;

	[Header("Raycast")]
	public LayerMask trainLayerMask;            // laisser à 0 pour tout

	private void Awake()
	{
		if (trainTransform == null) trainTransform = transform;
	}

	private void Update()
	{
		if (!Input.GetMouseButtonDown(0)) return;


		bool uiBlocking = IsPointerOverUiInteractive();
		if (uiBlocking)
		{
			if (!debugAlsoRaycastWhenUIBlocked)
			{
				return;
			}
		}

		var cam = Camera.main;
		if (cam == null)
		{
			return;
		}

		Ray ray = cam.ScreenPointToRay(Input.mousePosition);
		bool hitFound;
		RaycastHit hit;


		int effectiveMask = (trainLayerMask.value != 0) ? trainLayerMask.value : Physics.DefaultRaycastLayers;
		int frontLayer = LayerMask.NameToLayer("Front wall");
		int backLayer = LayerMask.NameToLayer("Backwall");
		var gm = GameManager.Instance;
		var camMgr = gm != null ? gm.cameraManager : null;
		if (camMgr != null && camMgr.activeCam != null)
		{
			string activeName = camMgr.activeCam.name;
			if (!string.IsNullOrEmpty(activeName))
			{
				if (activeName.IndexOf("Front", System.StringComparison.OrdinalIgnoreCase) >= 0 && frontLayer >= 0)
				{
					effectiveMask &= ~(1 << frontLayer);
				}
				else if (activeName.IndexOf("Back", System.StringComparison.OrdinalIgnoreCase) >= 0 && backLayer >= 0)
				{
					effectiveMask &= ~(1 << backLayer);
				}
			}
		}

		hitFound = Physics.Raycast(ray, out hit, Mathf.Infinity, effectiveMask);

		if (hitFound)
		{
			var hitGo = hit.transform != null ? hit.transform.gameObject : null;

			// Si on clique un objet 3D taggé "UI", on ne secoue pas le train
			if (hit.transform != null && hit.transform.CompareTag("UI"))
			{
				return;
			}

			// Vérifie le tag train et que le hit appartient bien à CE train
			if (hit.transform != null && hit.transform.CompareTag("train") && IsHitThisTrain(hit.transform))
			{
				if (uiBlocking && debugAlsoRaycastWhenUIBlocked)
				{
					return;
				}

				frontLayer = LayerMask.NameToLayer("Front wall");
				backLayer = LayerMask.NameToLayer("Backwall");
				Vector3 strength = rotationPunchStrength;
				if (hit.transform.gameObject.layer == backLayer)
				{
					strength.x = -Mathf.Abs(strength.x);
				}
				else if (hit.transform.gameObject.layer == frontLayer)
				{
					strength.x = Mathf.Abs(strength.x);
				}

				TriggerPunch(strength);
			}
			else
			{
			}
		}
		else
		{
		}
	}

	private bool IsHitThisTrain(Transform hit)
	{
		if (hit == null) return false;
		if (trainTransform == null) trainTransform = transform;
		return hit == trainTransform || hit.IsChildOf(trainTransform);
	}

	private bool IsPointerOverUiInteractive()
	{
		if (EventSystem.current == null) return false;

		// Souris
		if (EventSystem.current.IsPointerOverGameObject())
		{
			var eventData = new PointerEventData(EventSystem.current)
			{
				position = Input.mousePosition
			};
			List<RaycastResult> results = new List<RaycastResult>();
			EventSystem.current.RaycastAll(eventData, results);
			if (blockAnyUIUnderPointer && results.Count > 0)
			{
				return true;
			}
			foreach (var r in results)
			{
				if (r.gameObject == null) continue;
				if (r.gameObject.GetComponent<Button>() != null)
				{
					return true;
				}
				var selectable = r.gameObject.GetComponent<Selectable>();
				if (selectable != null && selectable.IsActive() && selectable.interactable)
				{
					return true;
				}
			}
		}

		// Tactile
		if (Input.touchCount > 0)
		{
			var touch = Input.GetTouch(0);
			if (EventSystem.current.IsPointerOverGameObject(touch.fingerId))
			{
				var eventData = new PointerEventData(EventSystem.current)
				{
					position = touch.position
				};
				List<RaycastResult> results = new List<RaycastResult>();
				EventSystem.current.RaycastAll(eventData, results);
				if (blockAnyUIUnderPointer && results.Count > 0)
				{
					return true;
				}
				foreach (var r in results)
				{
					if (r.gameObject == null) continue;
					if (r.gameObject.GetComponent<Button>() != null)
					{
						return true;
					}
					var selectable = r.gameObject.GetComponent<Selectable>();
					if (selectable != null && selectable.IsActive() && selectable.interactable)
					{
						return true;
					}
				}
			}
		}

		return false;
	}

	private void TriggerPunch(Vector3 rotationStrength)
	{
		if (Time.time < _nextAllowedTime)
		{
			return;
		}
		_nextAllowedTime = Time.time + clickCooldown;

		trainTransform.DOKill(false);
		trainTransform.DOPunchRotation(rotationStrength, punchDuration, vibrato, elasticity)
			.SetEase(Ease.OutElastic)
			.SetUpdate(true);
	}
}
