using UnityEngine;
using UnityEngine.SceneManagement;

public class InLevelButtonScript : MonoBehaviour
{
    
    public string NextLevel;
    
    public void OnRestart() 
    {
        Debug.Log("restarting...");

        string currentlevel = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentlevel);

        
    
    }

    public void OnNextLevel()
    {
        Debug.Log($"Entering {NextLevel}...");

        SceneManager.LoadScene(NextLevel);

    }
}
