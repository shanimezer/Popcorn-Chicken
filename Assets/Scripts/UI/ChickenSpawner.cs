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
    private void SpawnChicken(int InitialChickenCount)
    {
        Instantiate(ChickenChar);
    }

    public void SpawnBatch()
    {
        for (int i = 0; i < ChickensToSpawn; i++)
        {
            SpawnChicken(ChickensToSpawn);
            Vector3 ChickenDispersePos = new Vector3(i/10, i/10, 0);
            ChickenChar.transform.position = transform.position + ChickenDispersePos;
            Instantiate(SpawnParticles);
            SpawnParticles.transform.position = transform.position;

        }
        
        Uses--;
        if (Uses < 1) 
        { 
            boxCollider.enabled = false;
            spriteRenderer.color = clrOutOfUse;
        }

    }
}
