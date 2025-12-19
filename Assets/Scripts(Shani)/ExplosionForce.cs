using UnityEngine;

public class ExplosionForce : MonoBehaviour
{
    private Collider2D[] inExplosionRadius;
    [SerializeField] private float ExplosionorceMulti =10f;
    public float explosionRadius = 10;
    
    public GameObject explosion;

    private void OnCollisionEnter2D(Collision2D other)
    {
        Explode();
    }

    void Explode()
    { Debug.Log("Explosion");
       GameObject _exp = Instantiate(explosion, transform.position, transform.rotation);
        Destroy(_exp, 1.5f);
        
        inExplosionRadius = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D o in inExplosionRadius)
        {
            Rigidbody2D o_rb = o.GetComponent<Rigidbody2D>();
            if (o_rb)
            {
                Vector2 distanceVector = o.transform.position - transform.position;
                if (distanceVector.magnitude > 0)
                {
                    float explostionForce = ExplosionorceMulti / distanceVector.magnitude;
                    o_rb.AddForce(distanceVector.normalized * explostionForce, ForceMode2D.Impulse);
                } 
            }
        }
        
        Destroy(this.gameObject);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
