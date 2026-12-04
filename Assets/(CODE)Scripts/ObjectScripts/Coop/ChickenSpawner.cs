using System;
using UnityEngine;

public class ChickenSpawner : MonoBehaviour
{
    [SerializeField]
    public int ChickensToSpawn = 10;
    public int Uses;
    public Color clrOutOfUse;

    //[SerializeField]
    //private int CurrentChickens = ChickenNumber;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private BoxCollider2D boxCollider;

    public GameObject SpawnParticles;
    public GameObject ChickenChar;

    //public GameObject ChickenEnabler; 

    private GameObject SpawnChicken(int InitialChickenCount)
    {
        AnimalEnablerScript animalEnabler = FindAnyObjectByType<AnimalEnablerScript>();
        return Instantiate(ChickenChar, animalEnabler.gameObject.transform);
    }

    public void SpawnBatch()
    {
        for (int i = 0; i < ChickensToSpawn; i++)
        {
            GameObject spawnedChicken = SpawnChicken(ChickensToSpawn);
            Vector3 ChickenDispersePos = new Vector3(0,0,0);
            spawnedChicken.transform.position = transform.position + ChickenDispersePos;
            if (spawnedChicken.tag == "Chicken") 
            {
                spawnedChicken.GetComponent<Animator>().enabled = true;
                spawnedChicken.GetComponent<ChickenWalk>().enabled = true;
                spawnedChicken.GetComponent<BoxCollider2D>().enabled = true;
                if (spawnedChicken.GetComponent<ExplosionForce>()) 
                {
                    spawnedChicken.GetComponent<ExplosionForce>().enabled = true;
                }
            }
            

            GameObject spawnedParticle = Instantiate(SpawnParticles);
            spawnedParticle.transform.position = spawnedChicken.transform.position;

        }
        
        Uses--;
        if (Uses < 1) 
        { 
            boxCollider.enabled = false;
            spriteRenderer.color = clrOutOfUse;
        }

    }
}
