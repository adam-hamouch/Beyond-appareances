using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    private EventInstance musicInstance;
    private EventInstance ambianceInstance; 

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); 
    }

    public void PlayOneShot(string eventPath)
    {
        RuntimeManager.PlayOneShot(eventPath);
    }

    public void PlayMusic(string eventPath)
    {
        if (musicInstance.isValid())
        {
            musicInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            musicInstance.release();
        }

        musicInstance = RuntimeManager.CreateInstance(eventPath);
        musicInstance.start();
    }

    public void PlayAmbiance(string eventPath)
    {
        if (ambianceInstance.isValid())
        {
            ambianceInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            ambianceInstance.release();
        }

        ambianceInstance = RuntimeManager.CreateInstance(eventPath);
        ambianceInstance.start();
    }

    public void StopAmbiance()
    {
        if (musicInstance.isValid())
        {
            musicInstance.release();
        }
    }
    public void StopMusic()
    {
        if (musicInstance.isValid())
        {
            musicInstance.release();
        }
    }

    public void SetMusicVolume(float volume)
    {
        RuntimeManager.GetBus("bus:/Music Bus").setVolume(volume); 
    }
    public float GetMusicVolume()
    {
        RuntimeManager.GetBus("bus:/Music Bus").getVolume(out float volume, out float finalVolume);
        return volume;
    }

    public float GetSFXVolume()
    {
        RuntimeManager.GetBus("bus:/SFX Bus").getVolume(out float volume, out float finalVolume);
        return volume;
    }

    public void SetSFXVolume(float volume)
    {
        RuntimeManager.GetBus("bus:/SFX Bus").setVolume(volume);
    }
    public void SetMusicState(int state)
    {
        RuntimeManager.StudioSystem.setParameterByName("MusicState", state);
    }
}
