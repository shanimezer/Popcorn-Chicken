using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class Fox : MonoBehaviour, IDamagable
{
    public int health { get; set; }

    [SerializeField] private Rigidbody2D _rb;  
    [SerializeField] private float speed;
   
    [SerializeField] private GameObject _target;
    private GameObject[] _chickens;
    
    private float freezeTimer;
    [SerializeField] private float stopMovingDuration = 0.5f;
    
    public bool isKnockedBac { get; set; }
    
    

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        isKnockedBac = false;
       // _chickens = GameObject.FindGameObjectsWithTag("Chicken");
        
    }
    
    // Update is called once per frame
    void Update()
    {
        _chickens = GameObject.FindGameObjectsWithTag("Chicken");
        
         if (_chickens.Length > 0)
        {
            _target = GetNearestChicken().gameObject;
            Walk();   
        }
    }
    
    public GameObject GetNearestChicken()
    {
        GameObject nearestChicken = _chickens[0];
        float distanceToNearest = Vector3.Distance(transform.position, nearestChicken.transform.position);

        for (int i = 1; i < _chickens.Length; i++)
        {
            float distanceToCurrent =  Vector3.Distance(transform.position, _chickens[i].transform.position);

            if (distanceToCurrent < distanceToNearest)
            {
                nearestChicken = _chickens[i];
                distanceToNearest = distanceToCurrent;
            }
        }
        return nearestChicken;
    }

    //Fina a Random Chicken
    void findTarget()
    {
        _target = GameObject.FindGameObjectWithTag("Chicken");
    }

    public void Walk()
    {
        if (freezeTimer > 0)
        {
            Debug.Log("freezing");
            freezeTimer -= Time.deltaTime;
            return;
        }
        
        // Vector2 dir = (_target.transform.position - transform.position).normalized;
        // _rb.linearVelocity = dir * speed;
        //
        Vector2 pos = Vector2.MoveTowards(transform.position, _target.transform.position, speed * Time.deltaTime);
        _rb.MovePosition(pos);
    }
    
    public async void OnCollisionEnter2D(Collision2D other)
    {
        Debug.Log("Collision with " + other.gameObject.tag);
        if (other.gameObject.tag == "Chicken")
        {
            _target = null; 
            Destroy(other.gameObject);
            Eat();
        }
    }
     private void Eat()
    {
        //load animation
        StopMoving(stopMovingDuration);  
        Debug.Log("Eat");
    }
     
    public void StopMoving(float duration)
    {
        freezeTimer = duration;
    }

    public void TakeExplosionForce(float freezeTime)
    {
       freezeTimer = freezeTime;
    }

    public void Die()
    {
        throw new System.NotImplementedException();
    }
}
