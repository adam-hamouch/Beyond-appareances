using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class UiManagerTitle : MonoBehaviour
{
    public GameObject train;
    public GameObject checkpoint;

    public GameObject optionMenu;
    public GameObject buttons;

    public Slider musicSlider;
    public Slider sfxSlider;

    public Transform begin;
    public Transform end;
    private Vector3 offset;

    SoundManager soundManager;

    private void Start()
    {
        soundManager = SoundManager.Instance;

        if (soundManager != null)
        {
            musicSlider.value = soundManager.GetMusicVolume();
            sfxSlider.value = soundManager.GetSFXVolume();
        }
    }

    public void OpenGame()
    {
        SceneManager.LoadScene("MainMap");
    }
    public void StartGame()
    {
        Bounds bounds = new Bounds(train.transform.GetChild(0).position, Vector3.zero);
        foreach (Transform child in train.transform)
        {
            bounds.Encapsulate(child.position);
        }

        offset = train.transform.position - bounds.center;

        train.transform.position = begin.position + offset;

        Sequence seq = DOTween.Sequence();
        seq.Append(train.transform.DOMove(end.position + offset, 4f).SetEase(Ease.Linear));
        seq.AppendCallback(() =>
        {
            OpenGame();
        });

        soundManager.PlayOneShot("event:/SFX_Metro_Move");
    }
    public void QuitGame()
    {
        Application.Quit();
    }

    public void OpenOptions()
    {
        optionMenu.SetActive(true);
        buttons.SetActive(false);
    }

    public void CloseOptions()
    {
        optionMenu.SetActive(false);
        buttons.SetActive(true);
    }
    public void SliderVolumeSfx(Slider slider)
    {
        soundManager.SetSFXVolume(slider.value);
    }
    public void SliderVolumeMusic(Slider slider)
    {
        soundManager.SetMusicVolume(slider.value);
    }
}