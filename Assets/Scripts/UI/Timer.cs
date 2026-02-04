using System;
using UnityEngine;
using Unity.Collections;
using TMPro;
using UnityEngine.Rendering;
using System.Collections.Generic;

public class Timer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float remainingTime;
    [SerializeField] bool isPaused = false;

    public GameObject NextLevelObject;
    public GameObject TouchManager;
    public GameObject ChickenManager;


    private void Update()
    {
        if (remainingTime > 1 && !isPaused)
        {
            remainingTime -= Time.deltaTime;
        }
        else if (remainingTime < 1)
        {
            isPaused = true;
            remainingTime = 0;
            Debug.Log("You ran out of time!");
            if (this != null) 
            {
                DisableObjectsForLevelWin();
            }
        }
        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
    
    public void IsPausedTrue ()
    {
        isPaused = true;
    }
    public void IsPausedFalse()
    {
        isPaused = false;
    }
    private void DisableObjectsForLevelWin() 
    {
        NextLevelObject.SetActive(true);
        TouchManager.SetActive(false);
        ChickenManager.SetActive(false);
        List<GameObject> foxlist = new List<GameObject>();
        GameObject.FindGameObjectsWithTag("fox", foxlist);
        foreach(GameObject fox in foxlist) 
        { 
            fox.SetActive(false);
        }
    }
}
