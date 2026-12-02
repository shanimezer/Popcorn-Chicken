using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class WaveManger : MonoBehaviour
{

    [Header("Waves")]
    [SerializeField] private List<GameObject> WaveList = new List<GameObject>();


    private void Start()
    {
        UpdateWaveUI();
    }
    public bool SetUpNewWave() 
    {
        if (WaveList.Count <= 0) 
        {
            return false;
        }
        else 
        {
            Debug.Log("spawning new wave");
            ClearWave();
            SpawnNewWave();
            return true;
        }
    }

    private void ClearWave() 
    {
        int childNum = transform.childCount;
        GameObject TrashObject = Instantiate(new GameObject());
        
        for (int i = 0; i < childNum; i++) 
        {
            UnityEngine.Transform child = transform.GetChild(0);
            child.SetParent(TrashObject.transform);

        }
        
        Destroy(TrashObject);
        
    }

    private void SpawnNewWave() 
    {

        int childNum = WaveList[0].transform.childCount;
        for (int i = 0; i < childNum; i++)
        {
            UnityEngine.Transform child = WaveList[0].transform.GetChild(0);
            child.SetParent(transform);
        }

        Destroy(WaveList[0]);
        WaveList.RemoveAt(0);

        UpdateWaveUI();
    }

    private void UpdateWaveUI() 
    {
        
        GameObject waveUI = GameObject.FindGameObjectWithTag("WaveUI");
        if (waveUI != null) 
        {
            TextMeshProUGUI waveUIText = waveUI.GetComponent<TextMeshProUGUI>();
            if (waveUIText != null) 
            {
                waveUIText.text = $"x{WaveList.Count}";
                if (WaveList.Count <=  0) 
                {
                    waveUIText.text = "";
                }
            }
        }
    }

}
