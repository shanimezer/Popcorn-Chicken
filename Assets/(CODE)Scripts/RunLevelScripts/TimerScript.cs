using System;
using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

public class TimerScript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;

    public float TimeInLevel = 10;
    private bool isPaused = true;
    public bool IsClockRunning = true;

    public GameObject LevelManager;


    private void Update()
    {
        if (TimeInLevel > 1 && !isPaused)
        {
            TimeInLevel -= Time.deltaTime;
        }
        else if (TimeInLevel < 1)
        {
            isPaused = true;
            TimeInLevel = 0;
            Debug.Log("You ran out of time! :)");
            if (this != null) 
            {
                LevelManager.GetComponent<InLevelManagerScript>().WinLevel();
            }
        }
        int minutes = Mathf.FloorToInt(TimeInLevel / 60);
        int seconds = Mathf.FloorToInt(TimeInLevel % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
    
    public void PauseTimer (bool IsPaused)
    {
        if (!IsClockRunning) 
        {
            return;
        }

        isPaused = IsPaused;
    }

    public void AddLevelTime(float timeToAdd) 
    {
        
        if (TimeInLevel >= 1) 
        {
            PingReduceTimeUI(timeToAdd);
            TimeInLevel += timeToAdd;
            return;
        }
        
    }

    private void PingReduceTimeUI(float timeToDisplay) 
    {
        transform.GetChild(0).gameObject.SetActive(false);
        transform.GetChild(0).gameObject.SetActive(true);

        TextMeshProUGUI reduceTimeUIScript = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        

        string plusOrMinus = null;
        if(timeToDisplay > 0) 
        {
            plusOrMinus = "+";
        }else if(timeToDisplay < 0) 
        {
            plusOrMinus = "-";
        }

        reduceTimeUIScript.text = $"{plusOrMinus}{Mathf.Abs(timeToDisplay)}s";
        
        Animator timeAnimator = GetComponent<Animator>();
        timeAnimator.PlayInFixedTime("TimeChanged", 0,0f);
    }
    
}
