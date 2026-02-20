using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuNavigatorScript : MonoBehaviour
{
    private void Start()
    {
        MusicManager.instance.PlayMusic("MainTheme");
    }
    public void QuitGame() 
    {
        Debug.Log("Quitting...");

        Application.Quit();
    }
}
