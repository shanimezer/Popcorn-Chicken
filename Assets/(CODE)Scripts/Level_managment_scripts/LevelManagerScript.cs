using System.Collections.Generic;
using UnityEngine;

public class LevelManagerScript : MonoBehaviour
{
    //timer properties
    public float TimeInLevel;
    public GameObject TimerObject;
    private TimerScript TimerScript;
    //chicken counter properties
    public GameObject ChickenCountDisplay;


    public GameObject NextLevelObject;
    public GameObject TouchManager;
    public GameObject ChickenManager;

    private void Start()
    {
        SetTimerTime();
    }

    private void SetTimerTime()
    {
        TimerScript TimerScript = TimerObject.GetComponent<TimerScript>();
        TimerScript.TimeInLevel = TimeInLevel;
    }

    public void PauseGame(bool PauseState) 
    {
        TimerScript TimerScript = TimerObject.GetComponent<TimerScript>();
        TimerScript.PauseTimer(PauseState);
        //element enabler code
    }

    public void WinLevel()
    {
        NextLevelObject.SetActive(true);
        TouchManager.SetActive(false);
        //disable all fox objects
    }

    public void LoseLevel() 
    { 
    
    }
    
}
