using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using NUnit.Framework;
using System.Diagnostics.Metrics;
public class DataPersistenceManager : MonoBehaviour 
{
    [Header("File Storage Config")]
    [SerializeField] private string fileName;

    public GameData gameData;
    public static DataPersistenceManager Instance { get; private set; }

    private List<IDataPersistenceManager> dataPersistenceObjects;
    private FileDataHandler dataHandler;


    private void Awake()
    {
        if(Instance != null) 
        {
            Debug.LogError("found more than one Data Persistance Manager in scene");
        }
        Instance = this;
    }

    private void Start()
    {
        //this only works if start is activated each scene transition and not object creation(i think)
        //cuz it will need to recollect the Idatapersistence objects
        this.dataHandler = new FileDataHandler(Application.persistentDataPath, fileName);
        //StartInNewScene();

    }

    public void NewGame() 
    {
        this.gameData = new GameData();
    }

    public void SaveGame()
    {
        // tell other scripts to update gamedata
        foreach (IDataPersistenceManager dataPersistenceObj in dataPersistenceObjects)
        {
            dataPersistenceObj.SaveData(gameData);
        }

        // save that data with the data handler
        this.dataHandler.Save(gameData);
        Debug.Log($"GameSaved: eggNumber{gameData.EggsCollected}");
    }

    public void LoadGame()
    {
        // load any saved data from a file using the data handler
        this.gameData = dataHandler.Load();
        
        // if no data can be loaded, make a new game
        if(this.gameData == null) 
        {
            Debug.Log("no data found, starting new game");
            NewGame();
        }

        Debug.Log($"GameLoaded: eggNumber{gameData.EggsCollected}, LevelsCompleted{gameData.LevelsCompleted}");

        //update the current run of the game to match the stored data
        foreach (IDataPersistenceManager dataPersistenceObj in dataPersistenceObjects) 
        {
            dataPersistenceObj.LoadData(gameData);
        }

    }

    private List<IDataPersistenceManager> FindAllDataPersistenceObjects() 
    {
        IEnumerable<IDataPersistenceManager> datapersistenceObjects = FindObjectsByType<MonoBehaviour>()
            .OfType<IDataPersistenceManager>();

        return new List<IDataPersistenceManager>(datapersistenceObjects);
    }

    public void StartInNewScene() 
    {
        this.dataPersistenceObjects = FindAllDataPersistenceObjects();
        LoadGame();
    }
}
