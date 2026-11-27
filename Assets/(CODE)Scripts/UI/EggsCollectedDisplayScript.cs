using TMPro;
using UnityEngine;

public class EggsCollectedDisplayScript : MonoBehaviour,IDataPersistenceManager
{
    [SerializeField] private TextMeshProUGUI textMeshProUI;
    
    public void SaveData(GameData gamedata)
    {
        

    }

    public void LoadData(GameData gamedata)
    {
        if (textMeshProUI == null) 
        {
            return;
        }

        textMeshProUI.text = $"{GetSimplifiedNumbers(gamedata.EggsCollected)}";

    }

    private string GetSimplifiedNumbers(int num)
    {
        //consider making this a static method to use it in other numbers

        if (num >= 100000)
            return GetSimplifiedNumbers(num / 1000) + "K";

        if (num >= 10000)
            return (num / 1000D).ToString("0.#") + "K";

        return num.ToString("#,0");
    }
    
}
