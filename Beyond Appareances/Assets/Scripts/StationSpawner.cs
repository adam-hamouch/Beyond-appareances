using UnityEngine;
using DG.Tweening;

public class StationSpawner : MonoBehaviour
{
    public GameObject station;
    public Transform begin;
    public Transform end;
    private Vector3 offset;

    private void Start()
    {
        Bounds bounds = new Bounds(station.transform.GetChild(0).position, Vector3.zero);
        foreach (Transform child in station.transform)
        {
            bounds.Encapsulate(child.position);
        }

        offset = station.transform.position - bounds.center;

        station.transform.position = begin.position + offset;

        Sequence seq = DOTween.Sequence();
        seq.Append(station.transform.DOMove(end.position + offset, 4f).SetEase(Ease.Linear));
        seq.AppendInterval(3f); 
        seq.AppendCallback(() => station.transform.position = begin.position + offset);
        seq.SetLoops(-1);
    }
}
