using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class InLevelManagerScript : MonoBehaviour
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
            if (EggSpawnerObject != null) 
            {
                EggSpawnerObject.SetActive(IsActive);
            }
            
        }
    }

    public void WinLevel()
    {
        WinScreenObject.SetActive(true);
        TouchManagerObject.SetActive(false);
        //hides only the fox
        AnimalEnablerScript.SetElementsActive(true, true);
        IsLevelRunning = false;
        EggSpawnerObject.SetActive(false);
    }

    public void LoseLevel()
    {
        PauseTimer(true);
        TouchManagerObject.SetActive(false);
        LoseScreenObject.SetActive(true);
        IsLevelRunning = false;
        EggSpawnerObject.SetActive(false);
    }
    public void AddLevelTime(float timeToAdd) 
    {
        
        TimerObject.GetComponent<TimerScript>().AddLevelTime(timeToAdd);
    }
}
