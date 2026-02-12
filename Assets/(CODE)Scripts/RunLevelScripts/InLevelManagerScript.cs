using System.Collections.Generic;
using UnityEngine;

public class InLevelManagerScript : MonoBehaviour
{
    private bool IsLevelRunning = false;

    //timer properties
    public float TimeInLevel;
    public GameObject TimerObject;
    private TimerScript TimerScript;
    
    //pause properties
    public GameObject TouchManagerObject;
    private AnimalEnablerScript AnimalEnablerScript;
    
    //end level proprties
    public GameObject LoseScreenObject;
    public GameObject WinScreenObject;

    private void Start()
    {
        SetTimerTime();
        AnimalEnablerScript = GetComponent<AnimalEnablerScript>();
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
        }
    }

    public void WinLevel()
    {
        WinScreenObject.SetActive(true);
        TouchManagerObject.SetActive(false);
        //hides only the fox
        AnimalEnablerScript.SetElementsActive(true, true);
        IsLevelRunning = false;
    }

    public void LoseLevel()
    {
        PauseTimer(true);
        TouchManagerObject.SetActive(false);
        LoseScreenObject.SetActive(true);
        IsLevelRunning = false;
    }

}
