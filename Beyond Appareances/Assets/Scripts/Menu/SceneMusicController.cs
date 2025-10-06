using FMODUnity;
using UnityEngine;

public enum MusicState
{
    Menu = 0,   
    InGame = 1, 
}

public class SceneMusicController : MonoBehaviour
{
    #region Properties
    public string musicEventPath;
    public MusicState musicState;
    #endregion

    #region Unity Function
    void Start()
    {
        RuntimeManager.StudioSystem.setParameterByName("MusicState", (int)musicState);
        SoundManager.Instance.PlayMusic(musicEventPath);

        if (musicState == MusicState.InGame)
            SoundManager.Instance.PlayAmbiance("event:/SFX_Ambiance");

    }
    #endregion
}
