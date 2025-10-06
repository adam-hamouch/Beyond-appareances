using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{
    #region Properties
    GameManager gameManager;
    SoundManager soundManager;

    public GameObject gameOverCanvas;
    public GameObject victoryCanvas;
    public GameObject uiInGame;
    public DamageCanva damageCanvas;
    public GameObject optionsButton;
    public GameObject optionsMenu;
    public GameObject lifeIcon;
    public GameObject endGameCanvas;
    public GameObject backPrefab;

    public bool VictoryCanvasActive = false;
    public ScrollingBackground[] scrollingBackgrounds;

    [Header("UI Elements")]
    [SerializeField] private RectTransform imagesZone1;
    [SerializeField] private RectTransform imagesZone2; 
    [SerializeField] private RectTransform lifeRect;
    [SerializeField] private GameObject imagePrefab;

    [Header("UI Slider")]
    public Slider musicSlider;
    public Slider sfxSlider; 

    private bool isCamAActive = true;

    private int imageIndex = 0;
    #endregion

    #region Function
    private void Awake()
    {
        gameManager = GameManager.Instance;
        soundManager = SoundManager.Instance;

    }
    private void Start()
    {
        UpdateUIHealth(gameManager.life);
        gameManager.OnHealthUpdated += UpdateUIHealth;

        musicSlider.value = soundManager.GetMusicVolume();
        sfxSlider.value = soundManager.GetSFXVolume();
    }
    private void OnDisable()
    {
        gameManager.OnHealthUpdated -= UpdateUIHealth;
    }
    private void UpdateUIHealth(float health)
    {
        foreach (Transform child in lifeRect)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < health; i++)
        {
            GameObject life = Instantiate(lifeIcon, lifeRect);
        }
    }
    public void UpdateUIDamage()
    {
        damageCanvas.PlayDamageFlash();
    }
    public void DefeatHUD()
    {
        gameOverCanvas.SetActive(true);
        uiInGame.gameObject.SetActive(false);
    }
    public void UpdateUIGoodAnswer()
    {
        damageCanvas.PlayGoodAnswerFlash();
    }
    public void VictoryHUD()
    {
        victoryCanvas.SetActive(true);
        uiInGame.gameObject.SetActive(false);
        if (scrollingBackgrounds != null)
        foreach (var bg in scrollingBackgrounds) bg?.OnVictoryShown();
    }
    public void RestartGameButton()
    {
        gameManager.RestartGame();
        victoryCanvas.SetActive(false);

        gameManager.levelManager.currentLevel.PlayTrainMoveAnimation();

        uiInGame.gameObject.SetActive(true);
        foreach (var bg in scrollingBackgrounds) bg?.OnVictoryHidden();
    }

    public void Retry()
    {
        SceneManager.LoadScene("TitleScreen");
    }

    public void SuspectsFramework()
    {
        imageIndex = 0;

        foreach (Transform child in imagesZone1)
        {
            Destroy(child.gameObject);
        }

        foreach (Transform child in imagesZone2)
        {
            Destroy(child.gameObject);
        }

        if (gameManager.suspectCharacters.Count > 0)
        {
            foreach (var character in gameManager.suspectCharacters)
            {
                if (character.ownedObject != null)
                {
                    CreateImage(character.ownedObject, imagesZone1, true);
                    CreateImage(character.ownedObject, imagesZone2, false);
                }
            }
        }
    }
    public void CreateImage(GameObjectData objectData, RectTransform imagesZone, bool isInteractable)
    {
        GameObject backGround = Instantiate(backPrefab, imagesZone);

        GameObject newImage = Instantiate(imagePrefab, backGround.transform);
        Image img = newImage.GetComponent<Image>();
        img.sprite = objectData.sprite;

        if (isInteractable)
        {
            ObjectDragHandler objectDragHandler = newImage.AddComponent<ObjectDragHandler>();
            objectDragHandler.characterObject = objectData;
        }

        RectTransform rect = backGround.GetComponent<RectTransform>();
        float spacing = 100f;
        rect.anchoredPosition = new Vector2(imageIndex * spacing, 0);
    }

    public void ReturnMenu()
    {
        SceneManager.LoadScene("TitleScreen");
    }
    public void OpenMenu()
    {
        soundManager.PlayOneShot("event:/SFX/SFX_Click_Confirm"); 

        optionsMenu.SetActive(true);
        uiInGame.SetActive(false);
    }

    public void ResumeGame()
    {
        soundManager.PlayOneShot("event:/SFX/SFX_Switch_Return");

        optionsMenu.SetActive(false);
        uiInGame.SetActive(true);
    }
    public void SliderVolumeSfx(Slider slider)
    {
        soundManager.SetSFXVolume(slider.value);
    }
    public void SliderVolumeMusic(Slider slider)
    {
        soundManager.SetMusicVolume(slider.value);
    }
    
    #endregion
}