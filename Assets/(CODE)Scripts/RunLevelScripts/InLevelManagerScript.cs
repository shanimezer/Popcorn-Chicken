using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class InLevelManagerScript : MonoBehaviour, IDataPersistenceManager
{
    private bool IsLevelRunning = false;

    [Header("Time Properties")]
    public float TimeInLevel;
    public GameObject TimerObject;
    private TimerScript TimerScript;

    [Header("Pause Properties")]
    public GameObject TouchManagerObject;
    private AnimalEnablerScript AnimalEnablerScript;
    public GameObject EggSpawnerObject;

    [Header("End Level Objects")]
    public GameObject LoseScreenObject;
    public GameObject WinScreenObject;

    private bool IsLevelWon = false;
    [SerializeField] private bool IsClockRunning = true;

    private void Start()
    {
        SetTimerTime();
        AnimalEnablerScript = GetComponent<AnimalEnablerScript>();

        //subscribe to egg
        MouseTouch reduceTimeEvent = FindAnyObjectByType<MouseTouch>().GetComponent<MouseTouch>();

        reduceTimeEvent.ReduceLevelTime.AddListener((num) =>
        {

        });

        reduceTimeEvent.ReduceLevelTime.AddListener(AddLevelTime);

        SetClockActive(IsClockRunning);

    }

    private void SetTimerTime()
    {
        TimerScript TimerScript = TimerObject.GetComponent<TimerScript>();
        TimerScript.TimeInLevel = TimeInLevel;
    }

    private void PauseTimer(bool IsPaused)
    {
        TimerScript TimerScript = TimerObject.GetComponent<TimerScript>();
        TimerScript.PauseTimer(IsPaused);
    }
    public void StartLevel()
    {
        IsLevelRunning = true;
        PauseGame(false);
    }
    public void PauseGame(bool IsPaused)
    {
        bool IsActive = !IsPaused;
        if (IsLevelRunning)
        {
            PauseTimer(IsPaused);
            TouchManagerObject.SetActive(IsActive);
            AnimalEnablerScript.SetElementsActive(IsActive);
            //consider adding chicken counter here
            if (EggSpawnerObject != null)
            {
                EggSpawnerObject.SetActive(IsActive);
            }
        }
    }

    public void WinLevel()
    {
        EndLevel(true);
    }

    public void LoseLevel()
    {
        WaveManger waveManager = GetComponent<WaveManger>();
        if (waveManager != null)
        {
            if (waveManager.SetUpNewWave())
            {
                PauseGame(true);
                IsLevelRunning = false;
                Transform startButton = GameObject.FindGameObjectWithTag("StartButton").transform.GetChild(0);
                startButton.gameObject.SetActive(true);
                return;
            }
        }

        EndLevel(false);
    }
    public void AddLevelTime(float timeToAdd)
    {

        TimerObject.GetComponent<TimerScript>().AddLevelTime(timeToAdd);
    }

    private void EndLevel(bool isLevelWon)
    {
        PauseTimer(true);
        TouchManagerObject.SetActive(false);
        LoseScreenObject.SetActive(!isLevelWon);
        WinScreenObject.SetActive(isLevelWon);
        IsLevelRunning = false;
        if (EggSpawnerObject != null)
        {
            EggSpawnerObject.SetActive(false);
        }

        //hides only the fox
        if (isLevelWon)
        {
            AnimalEnablerScript.SetElementsActive(true, true);
        }

        IsLevelWon = isLevelWon;
        if (DataPersistenceManager.Instance != null)
        {
            DataPersistenceManager.Instance.SaveGame();
        }
        else
        {
            Debug.Log("Running in test mode, Saving disabled");
        }


    }

    private void SetClockActive(bool doActivateClock) 
    {
        if (doActivateClock) 
        {
            return;
        }

        TimerScript timescript = TimerObject.GetComponent<TimerScript>();

        timescript.IsClockRunning = false;

    
    }
        

    public void SaveData(GameData gamedata)
    {
        if (!IsLevelWon) 
        {
            return;
        }

        if (LevelNavigatorScript.CurrentLevel > gamedata.LevelsCompleted)
        {
            gamedata.LevelsCompleted = LevelNavigatorScript.CurrentLevel;
        }
    }

    public void LoadData(GameData gamedata) 
    {
        return;
    }

}
