using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class CharacterShakeOnClick : MonoBehaviour
{
	[Header("Cible (optionnel)")]
	public Transform characterRoot; 

	[Header("Filtre")]
	public string requiredTag = "Character";
	public LayerMask raycastMask; 

	[Header("Anti-spam")]
	public float clickCooldown = 0.25f;
	float _nextAllowed;

	[Header("Punch Position X")]
	public float punchPosX = 0.2f;
	public float posDuration = 0.2f;
	public int posVibrato = 10;
	[Range(0f,1f)] public float posElasticity = 0.9f;

	[Header("Punch Rotation Z")]
	public float punchRotZ = 10f;
	public float rotDuration = 0.3f;
	public int rotVibrato = 12;
	[Range(0f,1f)] public float rotElasticity = 1f;

	void Awake()
	{
		if (characterRoot == null) characterRoot = transform;
	}

	void Update()
	{
		if (!Input.GetMouseButtonDown(0)) return;
		if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

		Camera cam = Camera.main;
		if (cam == null) return;

		Ray ray = cam.ScreenPointToRay(Input.mousePosition);
		RaycastHit hit;

        bool ok = (raycastMask.value != 0)
			? Physics.Raycast(ray, out hit, Mathf.Infinity, raycastMask)
			: Physics.Raycast(ray, out hit);
		if (!ok || hit.transform == null) return;

		if (!string.IsNullOrEmpty(requiredTag) && !hit.transform.CompareTag(requiredTag)) return;

		
		if (hit.transform == transform || hit.transform.IsChildOf(transform))
		{
			TriggerShake();
		}
	}

	void TriggerShake()
	{
		if (Time.unscaledTime < _nextAllowed) return;
		_nextAllowed = Time.unscaledTime + clickCooldown;

		DOTween.Kill(characterRoot, false);

		Vector3 posPunch = new Vector3(Mathf.Sign(Random.Range(-1f,1f)) * punchPosX, 0f, 0f);
		characterRoot.DOPunchPosition(posPunch, posDuration, posVibrato, posElasticity)
			.SetRelative(true)
			.SetUpdate(true)
			.SetEase(Ease.OutQuad)
			.SetTarget(characterRoot);

		Vector3 rotPunch = new Vector3(0f, 0f, Mathf.Sign(Random.Range(-1f,1f)) * punchRotZ);
		characterRoot.DOPunchRotation(rotPunch, rotDuration, rotVibrato, rotElasticity)
			.SetUpdate(true)
			.SetEase(Ease.OutElastic)
			.SetTarget(characterRoot);
	}
}
