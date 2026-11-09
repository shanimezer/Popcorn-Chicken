using UnityEngine;

public class boxCasterTest : MonoBehaviour
{
    //public int ExplodeRepeatNumber;
    public bool DoExplodeAll = false;
    public int castsMissedCounter = 0;
    public bool ShowRadius;
    private int TapableLayerMask = 7;


    private void Start()
    {
        TapableLayerMask = 1 << TapableLayerMask;
    }
    void FixedUpdate()
    {
        if (DoExplodeAll) 
        {
            OnExplodeAll();
        }
    }

    // Update is called once per frame
    [ContextMenu("Explode All")]
    private void OnExplodeAll()
    {
        
        Vector2 origin = transform.position;
        //Vector2 size = transform.localScale;
        float Radius = transform.localScale.x;
        //float angle = 0f;
        Vector2 direction = Vector2.zero;
        //Collider2D hit = Physics2D.OverlapBox(origin, size, angle, TapableLayerMask);
        Collider2D hit = Physics2D.OverlapCircle(origin, Radius, TapableLayerMask);

        if (hit != null && hit.CompareTag("Chicken"))
        {
            //this play sound should probably go to the chickens
            SoundManager.instance.PlaySound2D("ChickenSound");
            hit.GetComponent<ExplosionForce>().Explode();
            return;
        }
        Debug.Log("attack missed");
        castsMissedCounter++;
        //DoExplodeAll = false;


    }

    public void OnDrawGizmos()
    {
        if (ShowRadius)
        {
            //Vector2 mousePos1 = mousePos;

            Gizmos.DrawWireSphere(transform.position, transform.localScale.x);
        }
    }
}
