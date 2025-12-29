using UnityEngine;

public class CoupSpawnerScript : MonoBehaviour
{
    // space is pressed - chicken spawned

    // checks if chicken list is not empty, then goes through the list of chickens
    // sets it's transfrom to it's own transform posion
    // sets it to enabled

    public GameObject Chicken;


    public void OnMouseDown()
    {
        Chicken.SetActive(true);
    }





}
