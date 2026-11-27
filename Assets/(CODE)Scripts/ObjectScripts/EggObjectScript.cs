using UnityEngine;

public class EggObjectScript : MonoBehaviour
{
    private int _eggTick;
    public bool isGrowing = true;
    private bool isIdle = true;
    [Header ("Egg lifespan")]
    public int EggGrowingTime;
    public int EggIdleTime;
    public int EggSweetSpotTime;
    [Header("Egg time reduction")]
    private float _eggValue;
    public float EggIdleValue;
    public float EggSweetSpotValue;
    public GameObject EggParticleObject;
    [Header("Econmy values")]
    public int eggMoneyValue = 1;
    public int eggSweetSpotMoneyValue = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        ResetEggLifeSpan();
    }

   

    private void FixedUpdate()
    {
        _eggTick--;

        if (_eggTick <= 0) 
        {
            if (isGrowing) 
            {
                _eggTick = EggIdleTime;
                isGrowing = false;
                GetComponent<Animator>().SetTrigger("Spawned");
                GetComponentInParent<BoxCollider2D>().enabled = true;
                return;
            }
            if (isIdle) 
            {
                isIdle = false;
                GetComponent<Animator>().SetBool("isIdle", false);
                _eggTick = EggSweetSpotTime;
                _eggValue = EggSweetSpotValue;
                eggMoneyValue = eggSweetSpotMoneyValue;
                return;
            }
            else 
            {
                //Debug.Log("egg is done");
                
                Destroy(transform.parent.gameObject);
                return;
            }
            
        }
    }

    public void ResetEggLifeSpan()
    {
        _eggTick = EggGrowingTime;
        _eggValue = EggIdleValue;
    }

    public float GetEggValue() 
    {
        return _eggValue;
    }
}
