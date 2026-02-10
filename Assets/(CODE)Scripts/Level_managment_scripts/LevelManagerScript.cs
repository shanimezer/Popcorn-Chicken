using System.Collections.Generic;
using UnityEngine;

public class LevelManagerScript : MonoBehaviour
{
    private bool LevelStarted = false;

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
    public void StartLevel() 
    {
        LevelStarted = true;
        PauseGame(false);
    }
    public void PauseGame(bool IsPaused) 
    {
        bool IsActive = !IsPaused;
        if (LevelStarted) 
        {
            TimerScript TimerScript = TimerObject.GetComponent<TimerScript>();
            TimerScript.PauseTimer(IsPaused);

            TouchManagerObject.SetActive(IsActive);

            AnimalEnablerScript.SetElementsActive(IsActive);
            //element enabler code
        }
    }

    public void WinLevel()
    {
        PauseGame(true);
        WinScreenObject.SetActive(true);
        
        //disable all fox objects
    }

    public void LoseLevel() 
    {
        PauseGame(true);
        LoseScreenObject.SetActive(true);
    }
    
}
