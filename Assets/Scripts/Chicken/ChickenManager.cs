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

    void Update()
    {
        GameObject[] ChickenNumber = GameObject.FindGameObjectsWithTag("Chicken");
        int CurrentChickenNumber = ChickenNumber.Length;
        Debug.Log(CurrentChickenNumber);

        ChickenCountDisplayNumber.text = $"{CurrentChickenNumber}";
        
        if (CurrentChickenNumber < 1)
        {
            //add Game Over method here -->
            //GameOver();
            Debug.Log("You have lost all your chickens :(");
            if (GameOverScreenObject  != null) 
            { 
                GameOverScreenObject.SetActive(true);
            }
            
        }
    }

}
