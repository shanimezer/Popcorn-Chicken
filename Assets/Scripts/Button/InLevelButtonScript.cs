using UnityEngine;
using UnityEngine.SceneManagement;

public class InLevelButtonScript : MonoBehaviour
{
    public string LevelToReset;
    public string NextLevel;
    
    public void OnRestart() 
    {
        Debug.Log("restarting...");

        SceneManager.LoadScene(LevelToReset);
        
    
    }

    public void OnNextLevel()
    {
        Debug.Log($"Entering {NextLevel}...");

        SceneManager.LoadScene(NextLevel);
    }
}
