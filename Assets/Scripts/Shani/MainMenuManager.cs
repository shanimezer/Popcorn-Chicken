using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] string levelToLoad;
    void Start()
    {
        MusicManager.instance.PlayMusic("MainTheme");
    }
    public void Play()
    {
        SoundManager.instance.PlaySound2D("Button");
        MusicManager.instance.StopMusic();
        SceneManager.LoadScene(levelToLoad);
    }

    public void QuitGame()
    {
        SoundManager.instance.PlaySound2D("Button");
        Application.Quit();
    }
    
}
