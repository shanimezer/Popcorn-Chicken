using Unity.VisualScripting;
using UnityEngine;

public class WinGateScript : MonoBehaviour
{
    //[SerializeField] private BoxCollider2D hitBox;

    [SerializeField] private float TimeToReduce = -999999f;

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Chicken")) 
        {

            //MouseTouch mouseTouch = new MouseTouch();
            MouseTouch mouseTouch = FindAnyObjectByType<MouseTouch>();

            if (mouseTouch)
            {
                mouseTouch.ReduceLevelTime.Invoke(TimeToReduce);
            }
            this.gameObject.SetActive(false);
        }
        
    }
}
