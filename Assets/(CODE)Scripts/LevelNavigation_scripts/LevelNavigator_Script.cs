using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelNavigator_Script : MonoBehaviour
{
    public static LevelNavigator_Script instance;

    private int _currentLevel = 0;
    public List<string> LevelListName = new List<string>();


    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void LoadLevelByIndex(int levelIndex) 
    {
        _currentLevel = levelIndex;
        SceneManager.LoadScene(LevelListName[_currentLevel]);
    }

    public void LoadNextLevel() 
    {
        _currentLevel++;
        SceneManager.LoadScene(LevelListName[_currentLevel]);
    }
}
