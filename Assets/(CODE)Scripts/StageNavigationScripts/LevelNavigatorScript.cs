using System.Collections.Generic;
using NUnit.Framework;
//using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelNavigatorScript : MonoBehaviour
{
    //public static LevelNavigatorScript instance;

    private static int _currentLevel = 0;
    public string MainMenuSceneName;
    public List<string> LevelNameList = new List<string>();


    //private void Awake()
    //{
    //    if (instance != null)
    //    {
    //        Destroy(gameObject);
    //    }
    //    else
    //    {
    //        instance = this;
    //        DontDestroyOnLoad(gameObject);
    //    }
    //}

    public void LoadLevelByIndex(int levelIndex)
    {

        if (levelIndex < LevelNameList.Count)
        {
            _currentLevel = levelIndex;
            SoundManager.instance.PlaySound2D("Button");
            MusicManager.instance.StopMusic();
            SceneManager.LoadScene(LevelNameList[_currentLevel]);
        }
        else
        {
            Debug.LogError("Level index out of scope");
        }
    }

    public void LoadNextLevel()
    {
        int nextLevelIndex = _currentLevel + 1;
        if (nextLevelIndex < LevelNameList.Count)
        {
            _currentLevel++;
            SoundManager.instance.PlaySound2D("Button");
            MusicManager.instance.StopMusic();
            SceneManager.LoadScene(LevelNameList[_currentLevel]);

        }
        else
        {
            Debug.Log("Last level index reached, returning to menu...");
            SceneManager.LoadScene(MainMenuSceneName);
        }
    }

    public void RestartLevel()
    {
        Debug.Log("restarting...");

        string currentlevel = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentlevel);

    }

    public void ExitToMenu() 
    {
        SoundManager.instance.PlaySound2D("Button");
        MusicManager.instance.StopMusic();
        SceneManager.LoadScene(MainMenuSceneName);
    }
}
