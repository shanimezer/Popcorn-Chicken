using System.Collections.Generic;
using UnityEngine;

[System.Serializable]

public class GameData
{
    public int EggsCollected;
    public int LevelsCompleted;

    //public Dictionary<string,bool> LevelsCompleted;
    
    public GameData() 
    {
        this.EggsCollected = 0;
        this.LevelsCompleted = 0;
    }
}
