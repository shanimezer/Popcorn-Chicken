using System;
using UnityEngine;
using Unity.Collections;
using TMPro;
using UnityEngine.Rendering;
using System.Collections.Generic;

public class TimerScript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;

    public float TimeInLevel = 10;
    private bool isPaused = true;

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
        isPaused = IsPaused;
    }

    public void AddLevelTime(float timeToAdd) 
    {
        
        if (TimeInLevel >= 1) 
        {
            TimeInLevel += timeToAdd;
            return;
        }
        
    }
    
}
