using UnityEngine;
using UnityEngine.SceneManagement;

public class InGameMenu : MonoBehaviour
{
    public string mainMenuScene;
    
    public void QuitToMainMenu()
    {
        MusicManager.instance.StopMusic();
        //MusicManager.instance.PlayMusic("Menu");
        SceneManager.LoadScene(mainMenuScene);
    }
}