using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ChickenManagerM : MonoBehaviour
{
    public int ChickenNumber = 1;
    public GameObject ChickenCounterDisplay;
    public int collectedCount;
    public TextMeshProUGUI ChickenCountDisplayNumber;
    public TextMeshProUGUI TextMeshPro;
    
    [SerializeField] LevelManeger levelManeger;

    void Update()
    {
        GameObject[] ChickenNumber = GameObject.FindGameObjectsWithTag("Chicken");
        int CurrentChickenNumber = ChickenNumber.Length;
        Debug.Log(CurrentChickenNumber);

        ChickenCountDisplayNumber.text = $"{CurrentChickenNumber}";
        
        if (CurrentChickenNumber < 1)
        {
            //add Game Over method here -->
            levelManeger.Lose();
            Debug.Log("You have lost all your chickens :(");
        }
    }

}
