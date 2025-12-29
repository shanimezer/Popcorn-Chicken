using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    void Start()
    {
        MusicManager.instance.PlayMusic("MainTheme");
    }
    public void Play()
    {
        SoundManager.instance.PlaySound2D("Button");
        MusicManager.instance.StopMusic();
        MusicManager.instance.PlayMusic("GameLoop");
    }

    public void QuitGame()
    {
        SoundManager.instance.PlaySound2D("Button");
        Application.Quit();
    }
    
}
