using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManeger : MonoBehaviour
{
    [SerializeField] private static string nextLevel;
    [SerializeField] private static string currentLevel;
    
    [SerializeField] private static GameObject winPopUp;
    [SerializeField] private static GameObject losePopUp;
    
    [SerializeField] private TimerM timer;

    void Start()
    {
        MusicManager.instance.PlayMusic("GameLoop");
    }

    public void Win()
    {
        MusicManager.instance.StopMusic();
        
        if (nextLevel != null)
        {
            SceneManager.LoadScene(nextLevel);
        }
        else
        {
            winPopUp?.SetActive(true);
            SoundManager.instance.PlaySound2D("Win"); 
        }
    }
    public void Lose()
    {
        MusicManager.instance.StopMusic();
        
        if (currentLevel != null)
        {
            SceneManager.LoadScene(currentLevel);
        }
        else
        {
            losePopUp?.SetActive(true);
            SoundManager.instance.PlaySound2D("Lose"); 
        }
    }
}