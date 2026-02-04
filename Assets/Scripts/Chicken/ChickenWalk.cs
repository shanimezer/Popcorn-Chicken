using UnityEngine;
using Unity.Collections;
using Unity.Mathematics;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using System;
using Unity.VisualScripting;
//temp removal for export
// using UnityEditor.Experimental.GraphView;


public class ChickenWalk : MonoBehaviour
{
    //code is causing issues due to pure async, switch to uniTask


    // Walking Stats
    public float WalkSpeed = 1f;
    public int[] StopDurationRange = {300,500};
    public int[] WalkDurationRange = {500,700};
    public bool IsWalking = false;

    //walking code
    private Vector2 WalkDirection = Vector2.zero;
    
    //animation code (make sure works with prefabs)
    public Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [SerializeField]
    private Rigidbody2D myRb;
    private GameObject ThisObject;

    //feathertype
    public bool IsChicken;

    private void Start()
    {
        ChickenWalkCycle();
    }

    private void FixedUpdate()
    {
        if (IsWalking) 
        {
            WalkChickenInDirection(WalkDirection);
        }
    }

    private void FlipSpriteToDirection(Vector2 Direction) 
    { 
        if(Direction.x > 0) 
        {
            spriteRenderer.flipX = false;
        }
        else 
        {
            spriteRenderer.flipX = true;
        }
    }

    private async UniTask ChickenWalkCycle() 
    {
        WalkDirection = Generatedirection();
        IsWalking = true;

        if (animator != null) 
        {
            animator.SetBool("IsWalking", IsWalking);
            FlipSpriteToDirection(WalkDirection);
        }

        await AwaitForRandomDuration(WalkDurationRange);
        IsWalking = false;

        if (animator != null) 
        {
            animator.SetBool("IsWalking", IsWalking);
        }

        await AwaitForRandomDuration(StopDurationRange);
        if (this != null) 
        { 
            ResetChickenWalkCycle();
        }
        
    }
    private void ResetChickenWalkCycle() 
    {
        if (this)
        {
            if (this.enabled)
            {
                Debug.Log("restarting cycle");
                ChickenWalkCycle();
            }
        }
    }

    private Vector2 Generatedirection() 
    { 
        float randomDegree = UnityEngine.Random.Range(0f, 360f);

        float newVectorX = math.cos(randomDegree) * WalkSpeed;
        float newVectorY = math.sin(randomDegree) * WalkSpeed;

        Vector2 directionVector = new Vector2(newVectorX, newVectorY);

        //Debug.Log($"returning {directionVector}");
        return directionVector;
    }

    private void WalkChickenInDirection(Vector2 walkDirection) 
    { 
        myRb.AddForce(walkDirection);
    }

    private async Task AwaitForRandomDuration(int[] timeRange) 
    {
        int time = UnityEngine.Random.Range(timeRange[0], timeRange[1]);
        await Task.Delay(time);
    }
}
