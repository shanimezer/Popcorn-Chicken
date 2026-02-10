using UnityEngine;

public class AnimalEnablerScript : MonoBehaviour
{
    //enables all of it's child objects
    //enabling a fox with chicken enabler method causes missing refrence error
    public void SetFoxState(bool isCompEnabled)
    {
        //first collects all componets then changes their state 
        Animator[] animatorArray = transform.GetComponentsInChildren<Animator>();
        Fox[] foxArray = transform.GetComponentsInChildren<Fox>();
        CircleCollider2D[] circleCollider2DArray = transform.GetComponentsInChildren<CircleCollider2D>();

        Debug.Log("enabling Chickens");

        int foxCount = transform.childCount;
        for (int i = 0; i < foxCount; i++)
        {
            animatorArray[i].enabled = isCompEnabled;
            foxArray[i].enabled = isCompEnabled;
            circleCollider2DArray[i].enabled = isCompEnabled;
        }
        
    }
    public void SetChickenState(bool isCompEnabled)
    {
        //first collects all componets then changes their state 
        Animator[] animatorArray = transform.GetComponentsInChildren<Animator>();
        ChickenWalk[] chickenWalkArray = transform.GetComponentsInChildren<ChickenWalk>();
        ExplosionForce[] explosionForceArray = transform.GetComponentsInChildren<ExplosionForce>();
        BoxCollider2D[] boxCollider2DArray = transform.GetComponentsInChildren<BoxCollider2D>();

        Debug.Log("enabling Chickens");

        int chickenCount = transform.childCount;
        for(int i = 0; i < chickenCount;  i++)
        {
            animatorArray[i].enabled = isCompEnabled;
            chickenWalkArray[i].enabled = isCompEnabled;
            explosionForceArray[i].enabled = isCompEnabled;
            boxCollider2DArray[i].enabled = isCompEnabled;
        }
    }
}
