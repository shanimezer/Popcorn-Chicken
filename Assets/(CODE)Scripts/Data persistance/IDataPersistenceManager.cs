using UnityEngine;

public interface IDataPersistenceManager
{
    void LoadData(GameData data);

    void SaveData(GameData data);
}
