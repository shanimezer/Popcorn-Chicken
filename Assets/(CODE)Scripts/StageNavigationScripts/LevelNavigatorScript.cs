using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelNavigatorScript : MonoBehaviour
{
    public static LevelNavigatorScript instance;

    private int _currentLevel = 0;
    public List<string> LevelNameList = new List<string>();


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
        SoundManager.instance.PlaySound2D("Button");
        MusicManager.instance.StopMusic();
        SceneManager.LoadScene(LevelNameList[_currentLevel]);
    }

    public void LoadNextLevel() 
    {
        _currentLevel++;
        SoundManager.instance.PlaySound2D("Button");
        MusicManager.instance.StopMusic();
        SceneManager.LoadScene(LevelNameList[_currentLevel]);
    }
}
