using System;
using UnityEngine;

public class Fox : MonoBehaviour, IDamagable
{
    public int health { get; set; }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Walk();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Walk()
    {
        //Walk to the nearest chicken
    }

    public void OnCollisionEnter(Collision other)
    {
        throw new NotImplementedException();
        
        //If other == chicken
        //Stop walk
        Eat(other.gameObject);
        //Wait until finish eating 
        Walk();
    }

    private void Eat(GameObject otherGameObject)
    {
        throw new NotImplementedException(); 
        //load animation
    }
    
    public void TakeExplosionForce(int amount)
    {
        throw new System.NotImplementedException();
    }

    public void Die()
    {
        throw new System.NotImplementedException();
    }
}
