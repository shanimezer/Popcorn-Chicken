using System.Collections.Generic;
using UnityEngine;

public class LevelManagerScript : MonoBehaviour
{
    private bool LevelStarted = false;

    //timer properties
    public float TimeInLevel;
    public GameObject TimerObject;
    private TimerScript TimerScript;
    //chicken counter properties
    public GameObject ChickenCountDisplay;

    public GameObject TouchManager;
    public GameObject ChickenCounter;

    //end level proprties
    public GameObject GameOverScreenObject;
    public GameObject WinScreenObject;

    private void Start()
    {
        SetTimerTime();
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
    public void PauseGame(bool PauseState) 
    {
        if (LevelStarted) 
        {
            TimerScript TimerScript = TimerObject.GetComponent<TimerScript>();
            TimerScript.PauseTimer(PauseState);

            TouchManager.SetActive(PauseState);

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
        GameOverScreenObject.SetActive(true);
    }
    
}
