using System.Collections.Generic;
using TMPro; 
using UnityEngine;
using UnityEngine.UI;

public class CluesManager : MonoBehaviour
{
    GameManager gameManager;
    
    public int baseClues = 3;
    int numClues = 3;

    [Header("UI")]
    public RectTransform cluesContainer;   
    public GameObject clueBoxPrefab;     

    void Start()
    {
        gameManager = GameManager.Instance;
        gameManager.OnHealthUpdated += UpdateClues;

        if (gameManager.levelManager != null)
        {
            ShowClues(3);
        }
    }

    private void UpdateClues(float health)
    {
        if (health != 0 && health < 3)
        {
            numClues += 1;
            ShowClues(numClues);
        }
        else 
        {
            numClues = baseClues;
            ShowClues(numClues);
        }
    }

    public void ShowClues(int cluesToShow)
    {
        foreach (Transform child in cluesContainer)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < cluesToShow; ++i)
        {
            GameObject newBox = Instantiate(clueBoxPrefab, cluesContainer);

            Clue clue = newBox.GetComponent<Clue>();
            if (gameManager.isEnglish) 
                clue.text = gameManager.levelManager.currentLevel.englishClues[i];
            else
                clue.text = gameManager.levelManager.currentLevel.frenchClues[i];
        }
    }
}