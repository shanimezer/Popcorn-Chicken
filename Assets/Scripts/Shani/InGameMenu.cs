using UnityEngine;
using UnityEngine.SceneManagement;

public class InGameMenu : MonoBehaviour
{
    public string mainMenuScene;
    
    public void QuitToMainMenu()
    {
        SceneManager.LoadScene(mainMenuScene);
        MusicManager.instance.StopMusic();
        MusicManager.instance.PlayMusic("Menu");
    }
}