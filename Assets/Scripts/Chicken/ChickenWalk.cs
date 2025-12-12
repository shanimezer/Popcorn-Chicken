using UnityEngine;
using Unity.Collections;
using Unity.Mathematics;
using System.Threading.Tasks;
using System;

public class ChickenWalk : MonoBehaviour
{



    // Walking Stats
    public float WalkSpeed = 1f;
    public int[] StopDurationRange = {300,500};
    public int[] WalkDurationRange = {500,700};
    public bool IsWalking = false;

    //walking code
    private Vector2 WalkDirection = Vector2.zero;

    [SerializeField]
    private Rigidbody2D myRb;

    private void Start()
    {
        ChickenWalkCycle();
        Debug.Log("Walk Cycle Started");
    }

    private void Update()
    {
        if (IsWalking) 
        {
            WalkChickenInDirection(WalkDirection);
        }
    }

    private async void ChickenWalkCycle() 
    {
        WalkDirection = Generatedirection();
        IsWalking = true;

        await AwaitForRandomDuration(WalkDurationRange);

        IsWalking = false;

        await AwaitForRandomDuration(StopDurationRange);

        //Debug.Log("restarting cycle");
        ChickenWalkCycle();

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
