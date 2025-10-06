using System.Collections.Generic;
using UnityEngine;

public class LevelsManager : MonoBehaviour
{
    public List<Level> easyLevels;
    public List<Level> mediumLevels;
    public List<Level> hardLevels;

    [HideInInspector] public int currentLevelCount = 1;
    public int runCount = 9;

    [HideInInspector] public Level currentLevel;
    public List<Level> run;

    void Start()
    {
        LoadRun();
        LoadLevel(run[0]);
    }

    public void LoadRun()
    {
        run.Clear();

        AddRandomUniqueLevels(easyLevels, 3);
        AddRandomUniqueLevels(mediumLevels, 3);
        AddRandomUniqueLevels(hardLevels, 3);
    }

    private void AddRandomUniqueLevels(List<Level> pool, int count)
    {
        List<Level> temp = new List<Level>(pool);

        for (int i = 0; i < count && temp.Count > 0; i++)
        {
            int index = Random.Range(0, temp.Count);
            run.Add(temp[index]);
            temp.RemoveAt(index); 
        }
    }

    public void LoadLevel(Level levelToLoad)
    {
       // StartCoroutine(BlockActionsWhileAnimating());

        if (currentLevel)
            currentLevel.gameObject.SetActive(false);

        currentLevel = levelToLoad;
        levelToLoad.gameObject.SetActive(true);
    }
}
