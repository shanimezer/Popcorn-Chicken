using UnityEngine;
using System;
using System.IO;
public class FileDataHandler 
{

    private string dataDirPath = "";

    private string dataFileName = "";

    public FileDataHandler(string dataDirPath, string dataFileName) 
    {
        this.dataDirPath = dataDirPath;
        this.dataFileName = dataFileName;


    }

    public GameData Load() 
    {
        //using Path.Combine to get the file
        string fullPath = Path.Combine(dataDirPath, dataFileName);
        GameData loadedData = null;
        if (File.Exists(fullPath)) 
        {
            try 
            {
                // load the serialized data from the file
                string dataToLoad = "";
                using (FileStream stream = new FileStream(fullPath, FileMode.Open)) 
                {
                    using (StreamReader reader = new StreamReader(stream)) 
                    {
                        dataToLoad = reader.ReadToEnd();
                    }
                }

                //turn the data in the json file into one C# can read
                loadedData = JsonUtility.FromJson<GameData>(dataToLoad);
                
            }
            catch (Exception e)
            {
                Debug.LogError($"Error occured when trying to load data from file: {fullPath} n/ {e}");
            }
        }

        return loadedData;
    }

    public void Save(GameData data) 
    {
        //using Path.Combine to get the file
        string fullPath = Path.Combine(dataDirPath, dataFileName);
        try 
        {
            // create the directory for the file 
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            //serialise the C# game data object into json(the note file on the machine) 
            //turns the GameData object into text for a json file
            string dataToStore = JsonUtility.ToJson(data,true);

            //write the serialised data in the json file
            using (FileStream stream = new FileStream(fullPath, FileMode.Create)) 
            {
                using (StreamWriter writer = new StreamWriter(stream))
                    
                    writer.Write(dataToStore);

            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Error occured when trying to save data to file: {fullPath} n/ {e}");
        }

    }
}
    

