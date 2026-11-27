using UnityEngine;

public class IndividualLevelSelectButtonScript : MonoBehaviour
{
    public int levelNumber;

    

    private void Start()
    {
        
        if (DataPersistenceManager.Instance.gameData.LevelsCompleted + 1 < levelNumber) 
        {
            gameObject.SetActive(false);
            
        }
    }

    

}
