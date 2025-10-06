using DG.Tweening.Core.Easing;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.Localization.Settings;

public class GameManager : MonoBehaviour
{
    #region Properties
    public static GameManager Instance { get; private set; }

    public LevelsManager levelManager;
    public GameObject endCanvas;
    public UiManager uiManager;
    public CameraManager cameraManager; 
    public TextManager textManager;
    public SpriteOutline spriteRenderer;    
    public TMP_Text text;

    [HideInInspector] public bool isHoldingItem;
    public bool canAct = true;

    SoundManager soundManager;

    public List<Character> suspectCharacters = new List<Character>();

    public int life = 3;
    public event Action<float> OnHealthUpdated;
    private bool activeLangage = false;
    [HideInInspector] public bool isEnglish = false;

    #endregion
    
    #region Function
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); 
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        soundManager = SoundManager.Instance;
    }

    public void ChangeLocale(int localeID)
    {
        if (activeLangage == true)
            return;

        if (localeID == 0)
            isEnglish = true;
        else
            isEnglish = false;

        StartCoroutine(SetLocale(localeID));
    }

    IEnumerator SetLocale(int _localeID)
    {
        activeLangage = true;
        yield return LocalizationSettings.InitializationOperation;
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[_localeID];
        activeLangage = false;
    }

    public void SuspectList()
    {
        List<Character> characters;
        characters = FindObjectsByType<Character>(FindObjectsSortMode.None).ToList();

        foreach (Character character in characters) 
        {
            if (character.ownedObject != null) 
            {
                suspectCharacters.Add(character);
            }
        }
    }
    
    public void VictoryCheck(GameObjectData suspectObject, Character suspect)
    {
        bool found = false;

        if (suspect.ownedObject == suspectObject) 
        {
            soundManager.PlayOneShot("event:/SFX/SFX_True");

            uiManager.UpdateUIGoodAnswer();
            suspect.isOwner = true; 
            found = true;
        }

        if (!found)
        {
            soundManager.PlayOneShot("event:/SFX/SFX_False"); 

            life -= 1;
            OnHealthUpdated?.Invoke(life);
            uiManager.UpdateUIDamage();
            cameraManager.CameraShakeDamage();

            if (life <= 0)
            {
                suspectCharacters.Clear();
                levelManager.currentLevelCount = 0;
                levelManager.LoadLevel(levelManager.easyLevels[0]);
                uiManager.DefeatHUD();
                return;
            }
        }

        foreach (var character in suspectCharacters)
        {
            if (character.ownedObject != null)
                if (character.isOwner == false)
                    return;
        }

        ++levelManager.currentLevelCount;

        if (levelManager.currentLevelCount < levelManager.runCount)
        {
            if (levelManager.currentLevelCount == levelManager.runCount - 1)
                text.text = "Restore these objects to their owners";
            else 
                text.text = "Restore this object to its owner";
            suspectCharacters.Clear();
            levelManager.LoadLevel(levelManager.run[levelManager.currentLevelCount]);
            uiManager.UpdateUIGoodAnswer();
            uiManager.VictoryHUD();
        }
        else 
        {
            uiManager.endGameCanvas.SetActive(true);
        }
    }

    public void RestartGame()
    {
        life = 3;
        OnHealthUpdated?.Invoke(life);

        Animator fade = levelManager.currentLevel.objectFade;
        fade.Play("ObjectFade", 0, 0f);
        StartCoroutine(BlockActionsWhileAnimating(fade, "ObjectFade"));
    }

    private IEnumerator BlockActionsWhileAnimating(Animator animator, string stateName)
    {
        canAct = false;
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        float animLength = stateInfo.length;
        yield return new WaitForSeconds(animLength);
        canAct = true; 
    }
    #endregion
}
