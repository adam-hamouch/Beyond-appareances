using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    #region Properties
    [Header("Liste des cam�ras")]
    public List<Camera> cameras;
    private Dictionary<string, Camera> cameraDict = new Dictionary<string, Camera>();

    [Header("Camera actuelle")]
    public GameObject activeCam;

    public event Action<Camera> OnCameraUpdated;
    #endregion

    #region Functions
    private void Awake()
    {
        foreach (Camera cam in cameras)
        {
            cameraDict[cam.name] = cam;
            
            if (cam.name == activeCam.name)
                activeCam.SetActive(true);
            else 
                cam.gameObject.SetActive(false);
        }

    }
    public void SetActiveCamera(string camName)
    {
        if (!cameraDict.ContainsKey(camName))
        {
            Debug.LogWarning("Camera introuvable : " + camName);
            return;
        }

        foreach (var cam in cameraDict.Values)
            cam.gameObject.SetActive(false);

        cameraDict[camName].gameObject.SetActive(true);
        activeCam = cameraDict[camName].gameObject;

        OnCameraUpdated?.Invoke(activeCam.GetComponent<Camera>());
    }

    public void CameraShakeDamage()
    {
        if (activeCam == null) return;

        var t = activeCam.transform;
        t.DOKill(false);
        t.DOShakePosition(0.3f, 0.15f, 13, 60f, false, true)
        .SetUpdate(true);
    }
    #endregion
}
