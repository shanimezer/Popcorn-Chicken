using UnityEngine;

public class DataCollectorScript : MonoBehaviour, IDataPersistenceManager
{
    //this collects level data like eggs collected or chickens popped
    public int EggsCollected;

    private void Start()
    {
        if (DataPersistenceManager.Instance != null)
        {
            DataPersistenceManager.Instance.StartInNewScene();
        }
        else 
        {
            Debug.Log("Running Test Level, No DataPersistence");
        }
        
    }

    public void SaveData(GameData gamedata)
    {
        gamedata.EggsCollected = this.EggsCollected;
        Debug.Log("DataCollector transferring savedata");
        
    }

    public void LoadData(GameData gamedata)
    {
        this.EggsCollected = gamedata.EggsCollected;
        Debug.Log("DataCollector taking loadeddata");
    }
}
