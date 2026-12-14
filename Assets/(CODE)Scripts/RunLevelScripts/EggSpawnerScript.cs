using System.CodeDom.Compiler;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
//using Unity.Mathematics;


public class EggSpawnerScript : MonoBehaviour
{
    [Header("spawnrate")]
    private int _eggTick;
    public int EggSpawnRateMin;
    public int EggSpawnRateMax;

    [Header("Egg Spawn Location Range")]
    public GameObject AchorObject;

    private GameObject LevelManager;

    [Header("Egg Stats")]

    public GameObject EggObject;
    [Header("Egg lifespan")]
    public int EggGrowingTime;
    public int EggIdleTime;
    public int EggSweetSpotTime;
    [Header("Egg time reduction")]
    public float EggIdleValue;
    public float EggSweetSpotValue;
    [Header("Egg time reduction")]
    public int EggSweetSpotMoneyValue = 2;

    [Header ("Gizmos")]
    public bool DrawGizmos;


    void Start()
    {
        _eggTick = EggSpawnRateMax;
        int rngnum = UnityEngine.Random.Range(EggSpawnRateMin, EggSpawnRateMax);

        LevelManager = FindAnyObjectByType<InLevelManagerScript>().gameObject;

        
    }

    void FixedUpdate()
    {
        _eggTick--;
        if (_eggTick <= 0)
        {
            SpawnEgg();
            _eggTick = UnityEngine.Random.Range(EggSpawnRateMin, EggSpawnRateMax);
            Debug.Log($"Next egg will spawn at {_eggTick}");
        }
    }

    private Vector2 GenerateEggLocation()
    {

        float xLocation = UnityEngine.Random.Range(transform.position.x, AchorObject.transform.position.x);
        float yLocation = UnityEngine.Random.Range(transform.position.y, AchorObject.transform.position.y);

        return new Vector2(xLocation, yLocation);
    }


    private void SpawnEgg() 
    {
        GameObject spawnedEgg = Instantiate<GameObject>(EggObject,LevelManager.transform);
        spawnedEgg.transform.position = GenerateEggLocation();
        EggObjectScript spawnedEggScript = spawnedEgg.GetComponentInChildren<EggObjectScript>();
        //eggvalue
        spawnedEggScript.EggIdleValue = EggIdleValue;
        spawnedEggScript.EggSweetSpotValue = EggSweetSpotValue;
        //lifespan
        spawnedEggScript.EggGrowingTime = EggGrowingTime;
        spawnedEggScript.EggIdleTime = EggIdleTime;
        spawnedEggScript.EggSweetSpotTime = EggSweetSpotTime;
        //economy
        spawnedEggScript.eggMoneyValue = 1;
        spawnedEggScript.eggSweetSpotMoneyValue = EggSweetSpotMoneyValue;

    }

    private void OnDrawGizmos()
    {
        if (DrawGizmos) 
        {
            Vector2 point1 = new Vector2(transform.position.x, AchorObject.transform.position.y);
            Vector2 point2 = new Vector2(AchorObject.transform.position.x, transform.position.y);


            Gizmos.DrawLine(transform.position, point2);
            Gizmos.DrawLine(point1, AchorObject.transform.position);

        }
        
    }
}


/*
private void SpawnEgg() 
{
    if (_egglist != null && _egglist.Count >= 1)
    {
        if (_egglist[0].activeInHierarchy) 
        {
            _egglist[0].SetActive(true);
            _egglist[0].GetComponent<EggObjectScript>().ResetEggLifeSpan();
            _egglist.RemoveAt(0);


        }

    }
    else 
    {
        _egglist = GetEggList();
        if (_egglist != null && _egglist.Count >= 1) 
        {
            SpawnEgg();
        }

    }
}

private List<GameObject> GetEggList() 
{
    GameObject[] eggArray = GameObject.FindGameObjectsWithTag("Egg");

    List<GameObject> eggList = new List<GameObject>();

    for(int i = 0; i <= eggArray.Length; i++) 
    {
        eggList.Add(eggArray[i]);
    }


    return eggList;
}
*/

