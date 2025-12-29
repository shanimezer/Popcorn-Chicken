using System;
using UnityEngine;
using Unity.Collections;
using TMPro;
using UnityEngine.Rendering;

public class Timer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float remainingTime;

    public GameObject NextLevelObject;

    private void Update()
    {
        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
        }
        else if (remainingTime < 1)
        {
            remainingTime = 0;
            //add Game Over method here -->
            //GameOver();
            Debug.Log("You ran out of time!");
            if (this != null) 
            {
                NextLevelObject.SetActive(true);
            }
        }
        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
