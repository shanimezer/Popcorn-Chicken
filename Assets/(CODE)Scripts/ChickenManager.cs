using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ChickenManager : MonoBehaviour
{
    public int ChickenNumber = 1;
    public GameObject ChickenCounterDisplay;
    public int collectedCount;
    public TextMeshProUGUI ChickenCountDisplayNumber;
    public TextMeshProUGUI TextMeshPro;



    public GameObject GameOverScreenObject;
    public GameObject TimerObject;
    public GameObject TouchManager;

    void Update()
    {
        GameObject[] ChickenNumber = GameObject.FindGameObjectsWithTag("Chicken");
        int CurrentChickenNumber = ChickenNumber.Length;
        Debug.Log(CurrentChickenNumber);

        ChickenCountDisplayNumber.text = $"{CurrentChickenNumber}";
        
        if (CurrentChickenNumber < 1)
        {
            Debug.Log("You have lost all your chickens :(");
            if (GameOverScreenObject  != null) 
            { 
                //open loss screen
                GameOverScreenObject.SetActive(true);
                //stop timer
                TimerScript timerScript = TimerObject.GetComponent<TimerScript>();
                //timerScript.IsPausedTrue();
                TouchManager.SetActive(false);
            }
            
        }
    }

}
