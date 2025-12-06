using UnityEngine;

public class ChickenWalk : MonoBehaviour
{



    // Walking Stats
    public float WalkSpeed = 1f;
    public float WalkCooldown = 1f;
    public float WalkDuration = 1f;
    public bool Walking = true;

    [SerializeField]
    private Rigidbody2D myRb;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Walking) 
        {
            Vector2 moveVector = new Vector2(1,1);
            myRb.AddForce (moveVector);
        
        }
    }

    //pick direction,(pick direction)
    //make vector
    //
}
