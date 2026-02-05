using UnityEngine;

public class TapExplode : MonoBehaviour
{

    [SerializeField]
    private BoxCollider2D ChickenHitBox;

    public float ExplosionRange;

    void Update()
    {
        
    }

    private void OnTap() 
    {
        Debug.Log("chicken tapped");

    
    }
}
