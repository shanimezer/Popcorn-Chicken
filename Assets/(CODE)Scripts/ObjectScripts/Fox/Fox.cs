using UnityEngine;
using UnityEngine.InputSystem.XR;
using static UnityEngine.GraphicsBuffer;
//using static UnityEditor.PlayerSettings;

public class Fox : MonoBehaviour, IDamagable
{
    public int health { get; set; }
    [SerializeField] private Rigidbody2D rb;


    [SerializeField] private GameObject target;
    private GameObject[] _chickens;

    private float _freezeTimer;
    [SerializeField] private float speed;
    [SerializeField] private float ChewingDuration = 0.5f;
    [SerializeField] private float ExplosionStunDuration = 0.5f;

    //animation code
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    //particle code
    [SerializeField] private GameObject ChickenFeatherExplosion;
    [SerializeField] private GameObject HenFeatherExplosion;

    //SlowEffect code
    private float SpeedEffectDuration;
    private float SpeedEffectPower = 0;
    private float SpeedEffectFadeOut;


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // _chickens = GameObject.FindGameObjectsWithTag("Chicken");

    }
    void FixedUpdate()
    {
        _chickens = GameObject.FindGameObjectsWithTag("Chicken");

        if (_chickens.Length > 0)
        {
            target = GetNearestChicken().gameObject;
            Walk();
        }

        RunSpeedEffectTick();
    }

    public GameObject GetNearestChicken()
    {
        GameObject nearestChicken = _chickens[0];
        float distanceToNearest = Vector3.Distance(transform.position, nearestChicken.transform.position);

        for (int i = 1; i < _chickens.Length; i++)
        {
            float distanceToCurrent = Vector3.Distance(transform.position, _chickens[i].transform.position);

            if (distanceToCurrent < distanceToNearest)
            {
                nearestChicken = _chickens[i];
                distanceToNearest = distanceToCurrent;
            }
        }
        return nearestChicken;
    }

    //Fina a Random Chicken
    void FindTarget()
    {
        target = GameObject.FindGameObjectWithTag("Chicken");
    }

    public void Walk()
    {
        if (_freezeTimer > 0)
        {
            Debug.Log("freezing");
            _freezeTimer -= Time.deltaTime;

            return;
        }
        Rigidbody2D targetRb = target.GetComponent<Rigidbody2D>();
        Vector3 pos = Vector3.MoveTowards(rb.position, targetRb.position, (speed + SpeedEffectPower) * Time.deltaTime);
        rb.MovePosition(pos);


        GetComponent<CircleCollider2D>().enabled = true;
        animator.SetBool("IsWalking", true);
        FlipSpriteToDirection(pos);
    }

    private void FlipSpriteToDirection(Vector3 pos)
    {
        if (pos.x > transform.position.x)
        {
            spriteRenderer.flipX = false;
        } else
        {

            spriteRenderer.flipX = true;
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Collision with " + other.gameObject.tag);
        if (other.gameObject.CompareTag("Chicken"))
        {
            if (animator.GetBool("IsWalking"))
            {
                target = null;
                CreateFeatherExplosion(transform.position, transform.rotation, other.gameObject);
                Destroy(other.gameObject);
                Eat();
                GetComponent<CircleCollider2D>().enabled = false;
            }

        }
    }

    private void CreateFeatherExplosion(Vector3 position, Quaternion rotaion, GameObject chicken)
    {
        ChickenWalk chickenWalk = chicken.GetComponent<ChickenWalk>();
        GameObject featherType;
        if (chickenWalk.IsChicken)
        {
            featherType = ChickenFeatherExplosion;
        }
        else
        {
            featherType = HenFeatherExplosion;
        }
        GameObject _exp = Instantiate(featherType, position, rotaion);
        Destroy(_exp, 1.5f);
    }
    private void Eat()
    {
        //load animation
        StopMoving(ChewingDuration);
        Debug.Log("Eat");
        SoundManager.instance.PlaySound2D("FoxEat");
    }

    public void TakeExplosionForce(int amount)
    {
        _freezeTimer = ExplosionStunDuration;
    }

    public void StopMoving(float duration)
    {
        _freezeTimer = duration;
        animator.SetBool("IsWalking", false);
    }

    public void Die()
    {
        throw new System.NotImplementedException();
    }
    
    public void ApplySpeedEffect(float speedEffectPower, int speedEffectDuration, float speedEffectFadeOut)
    {
        SpeedEffectPower = speedEffectPower;
        SpeedEffectDuration = speedEffectDuration;
        if (speedEffectFadeOut < SpeedEffectPower) 
        {
            SpeedEffectFadeOut = speedEffectFadeOut;
        }
        

    }

    public void RunSpeedEffectTick() 
    { 
        if(SpeedEffectDuration <= 0) 
        {
            SpeedEffectPower = 0;
            SpeedEffectFadeOut = 0;
            return;
        }
        
        SpeedEffectDuration -= 1f * Time.deltaTime;

        if (Mathf.Abs(SpeedEffectPower)/ Mathf.Abs(SpeedEffectFadeOut) <= SpeedEffectDuration) 
        { 
            float speedEffectPowerAbs = Mathf.Abs(SpeedEffectPower);
            speedEffectPowerAbs -= Mathf.Abs(SpeedEffectFadeOut) * Time.deltaTime;
            SpeedEffectPower = Mathf.Sign(SpeedEffectPower) * speedEffectPowerAbs;
        }

    }

}
