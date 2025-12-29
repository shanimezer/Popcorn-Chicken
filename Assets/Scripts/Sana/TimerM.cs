using System;
using UnityEngine;
using Unity.Collections;
using TMPro;
using UnityEngine.Rendering;

public class TimerM : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float remainingTime;
    
    [SerializeField]  LevelManeger levelManager;
    private void Update()
    {
        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
        }
        else if (remainingTime < 0)
        {
            remainingTime = 0;
            //add Game Over method here -->
            levelManager.Win();
            Debug.Log("Time is Up!");
        }
        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
