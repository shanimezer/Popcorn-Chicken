using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ChickenCounter : MonoBehaviour
{
    public TextMeshProUGUI ChickenCountDisplayNumber;

    public GameObject LevelManager;

    private void FixedUpdate()
    {
        if (GetChickenCount() < 1)
        {
            Debug.Log("You have lost all your chickens :(");
            LevelManager.GetComponent<InLevelManagerScript>().LoseLevel();
            this.enabled = false;
        }
    }
    public int GetChickenCount()
    {
        GameObject[] ChickenNumber = GameObject.FindGameObjectsWithTag("Chicken");
        int CurrentChickenNumber = ChickenNumber.Length;

        ChickenCountDisplayNumber.text = $"{CurrentChickenNumber}";

        if(CurrentChickenNumber == 1) 
        {
            TriggerLowChickenUI(true);
        }
        else 
        {
            TriggerLowChickenUI(false);
        }

        return CurrentChickenNumber;
    }

    private void TriggerLowChickenUI(bool IsUIActive) 
    {
        GetComponentInChildren<Animator>().enabled = IsUIActive;

    
    }

}
