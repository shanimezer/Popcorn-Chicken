using UnityEngine;

public class ExplosionForce : MonoBehaviour
{
    private Collider2D[] inExplosionRadius;
    [SerializeField] private float ExplosionorceMulti = 10f;
    public float explosionRadius = 10;
    
    [SerializeField] private GameObject ExplosionParticles;
    [SerializeField] private GameObject SmokeTrail;

    public bool ShowRadius = true;

    public void Explode()
    { 
       //Debug.Log("🐔 BOOM");
       GameObject _exp = Instantiate(ExplosionParticles, transform.position, transform.rotation);
        TimeScaleModifierScript.TriggerTimeSlow();
        //Destroy(_exp, 1.5f);
        
        inExplosionRadius = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D o in inExplosionRadius)
        {
            Rigidbody2D o_rb = o.GetComponent<Rigidbody2D>();
            if (o_rb)
            {
                Vector2 distanceVector = o.transform.position - transform.position;
                if (distanceVector.magnitude > 0)
                {
                    if (o.TryGetComponent<Fox>(out Fox fox))
                    {
                        fox.TakeExplosionForce(1);
                    }
                    SoundManager.instance.PlaySound2D("ChickenPops");
                    float explostionForce = ExplosionorceMulti / distanceVector.magnitude;
                    o_rb.AddForce(distanceVector.normalized * explostionForce, ForceMode2D.Impulse);

                    //smoke trail
                    if (SmokeTrail) 
                    {
                        GameObject smoketrailP = Instantiate(SmokeTrail);
                        smoketrailP.transform.SetParent(o.transform);
                        smoketrailP.transform.position = o.transform.position;
                    }
                    

                    

                    
                } 
            }
        }
        
        Destroy(this.gameObject);
    }

    private void OnDrawGizmos()
    {
        if (ShowRadius) 
        {
            Gizmos.DrawWireSphere(transform.position, explosionRadius);
        }
    }

    
}
