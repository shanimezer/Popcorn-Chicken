using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScipt : MonoBehaviour
{
    public string LevelToEnter;
    public void StartGame()
    {
        Debug.Log("StartingGame");
        SceneManager.LoadScene(LevelToEnter);
    }

    public void QuitGame() 
    {
        Debug.Log("Quitting...");

        Application.Quit();
    }
}
