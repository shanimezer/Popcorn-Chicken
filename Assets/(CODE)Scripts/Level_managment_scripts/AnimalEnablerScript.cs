using UnityEngine;

public class AnimalEnablerScript : MonoBehaviour
{
    //enables all of it's child objects
    //enabling a fox with chicken enabler method causes missing refrence error
    public void SetFoxState(bool isCompEnabled)
    {
        //first collects all componets then changes their state 
        Animator[] animatorArry = transform.GetComponentsInChildren<Animator>();
        Fox[] foxArry = transform.GetComponentsInChildren<Fox>();
        CircleCollider2D[] circleCollider2DArry = transform.GetComponentsInChildren<CircleCollider2D>();

        Debug.Log("enabling Chickens");

        int foxCount = transform.childCount;
        for (int i = 0; i < foxCount; i++)
        {
            animatorArry[i].enabled = isCompEnabled;
            foxArry[i].enabled = isCompEnabled;
            circleCollider2DArry[i].enabled = isCompEnabled;
        }
        
    }
    public void SetChickenState(bool isCompEnabled)
    {
        //first collects all componets then changes their state 
        Animator[] animatorArry = transform.GetComponentsInChildren<Animator>();
        ChickenWalk[] chickenWalkArry = transform.GetComponentsInChildren<ChickenWalk>();
        ExplosionForce[] explosionForceArry = transform.GetComponentsInChildren<ExplosionForce>();
        BoxCollider2D[] boxCollider2DArry = transform.GetComponentsInChildren<BoxCollider2D>();

        Debug.Log("enabling Chickens");

        int chickenCount = transform.childCount;
        for(int i = 0; i < chickenCount;  i++)
        {
            animatorArry[i].enabled = isCompEnabled;
            chickenWalkArry[i].enabled = isCompEnabled;
            explosionForceArry[i].enabled = isCompEnabled;
            boxCollider2DArry[i].enabled = isCompEnabled;
        }
    }
}
