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

    private void Update()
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

        return CurrentChickenNumber;
    }

}
