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

    private int PreviousChickenNumber;

    private void Start()
    {
        GameObject[] ChickenNumber = GameObject.FindGameObjectsWithTag("Chicken");
        PreviousChickenNumber = ChickenNumber.Length;
    }

    private void FixedUpdate()
    {
        if (GetChickenCount() < 1)
        {
            Debug.Log("You have lost all your chickens :(");
            LevelManager.GetComponent<InLevelManagerScript>().LoseLevel();
            //this.enabled = false;
        }
    }
    public int GetChickenCount()
    {
        GameObject[] ChickenNumber = GameObject.FindGameObjectsWithTag("Chicken");
        int CurrentChickenNumber = ChickenNumber.Length;
        CheckIfChickenNumChanged(CurrentChickenNumber);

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
        GetComponentInChildren<Animator>().SetBool("LastChicken", IsUIActive);

    
    }

    private void TriggerChickenLossUI() 
    {
        GetComponentInChildren<Animator>().PlayInFixedTime("Lost Chicken",0,0f);
    }

    private void TriggerChickenGainUI()
    {
        GetComponentInChildren<Animator>().PlayInFixedTime("Gain Chicken", 0, 0f);
    }

    private void CheckIfChickenNumChanged(int CurrentChickenNumber) 
    {
        if (PreviousChickenNumber > CurrentChickenNumber)
        {
            TriggerChickenLossUI();
            PreviousChickenNumber = CurrentChickenNumber;
        }
        else
        if (PreviousChickenNumber < CurrentChickenNumber)
        {
            TriggerChickenGainUI();
            PreviousChickenNumber = CurrentChickenNumber;
        }
    }
}
