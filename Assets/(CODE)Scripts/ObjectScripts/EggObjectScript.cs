using UnityEngine;

public class EggObjectScript : MonoBehaviour
{
    private int _eggTick;
    private bool isIdle = true;
    [Header ("Egg lifespan")]
    public int EggLifeTime;
    public int EggSweetSpotTime;
    [Header("Egg time reduction")]
    private float _eggValue;
    public float EggIdleValue;
    public float EggSweetSpotValue;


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
            if (isIdle) 
            {
                isIdle = false;
                GetComponent<Animator>().SetBool("isIdle", false);
                _eggTick = EggSweetSpotTime;
                _eggValue = EggSweetSpotValue;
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
        _eggTick = EggLifeTime;
        _eggValue = EggIdleValue;
        isIdle = true;
        GetComponent<Animator>().SetBool("isIdle", true);
    }

    public float GetEggValue() 
    {
        return _eggValue;
    }

}
