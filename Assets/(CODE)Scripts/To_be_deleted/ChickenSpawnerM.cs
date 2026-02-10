using System;
using UnityEngine;

public class ChickenSpawnerM : ChickenCounter
{
    [SerializeField]
    public int InitialChickenCount = 10;

    //[SerializeField]
    //private int CurrentChickens = ChickenNumber;

    public GameObject ChickenChar;
    private void SpawnChickens(int InitialChickenCount)
    {
        Instantiate(ChickenChar);
    }

    void Start()
    {
        for (int i = 0; i < InitialChickenCount; i++)
        {
            SpawnChickens(InitialChickenCount);
            ChickenChar.transform.position = Vector3.zero;
        }
    }
}
