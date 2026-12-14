using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using static UnityEngine.GraphicsBuffer;
//using static UnityEditor.PlayerSettings;

public class Fox : MonoBehaviour, IDamagable
{
    public int health { get; set; }
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private CircleCollider2D EatHitCircle;

    [SerializeField] private GameObject target;
    private GameObject[] _chickenTargets;
    private GameObject[] _dummyTargets;
    
    [Header("Stats")]
    private float _freezeTimer;
    [SerializeField] private float speed;
    [SerializeField] private float ChewingDuration = 0.5f;
    [SerializeField] private float ExplosionStunDuration = 0.5f;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    public SpriteRenderer spriteRenderer;

    [Header("Particles")]
    [SerializeField] private GameObject ChickenFeatherExplosion;
    [SerializeField] private GameObject HenFeatherExplosion;
    [SerializeField] private GameObject BabyChickFeatherExplosion;
    [SerializeField] private GameObject DummyFeatherExplosion;
    private int _mudpitsEntered = 0;

    
    public float SpeedModifier = 0;
    [SerializeField] private FoxEffectsManager EffectsManager;
    [Header("Mud Power")]
    [SerializeField] private float MudSlowPower = -30000;
    [SerializeField] private int MudSlowDuration = 30;
    [Header("Stun Properties")]
    [SerializeField] private float StunPower = -30000;
    [SerializeField] private int StunDuration = 30;
    public bool WasStunned = false;
    private bool isStunned = false;
    //private float WhiledStunnedFriction = 3f;
    //private float StoredFriction;


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        EatHitCircle = GetComponent<CircleCollider2D>();
        animator = GetComponent<Animator>();
        // _chickens = GameObject.FindGameObjectsWithTag("Chicken");
        //StoredFriction = rb.linearDamping;
    }
    void FixedUpdate()
    {
        _chickenTargets = GameObject.FindGameObjectsWithTag("Chicken");
        _dummyTargets = GameObject.FindGameObjectsWithTag("Dummy");


        if (_chickenTargets.Length > 0)
        {
            target = GetNearestChicken().gameObject;
            Walk();
        }
    }

    public GameObject GetNearestChicken()
    {
        GameObject nearestChicken = _chickenTargets[0];
        float distanceToNearest = Vector3.Distance(transform.position, nearestChicken.transform.position);

        //find nearest chicken
        for (int i = 0; i < _chickenTargets.Length; i++)
        {
            float distanceToCurrent = Vector3.Distance(transform.position, _chickenTargets[i].transform.position);

            if (distanceToCurrent < distanceToNearest)
            {
                nearestChicken = _chickenTargets[i];
                distanceToNearest = distanceToCurrent;
            }
        }
        if(_dummyTargets.Length > 0) 
        {
            //find nearest dummy
            for (int i = 0; i < _dummyTargets.Length; i++)
            {
                float distanceToCurrent = Vector3.Distance(transform.position, _dummyTargets[i].transform.position);

                if (distanceToCurrent < distanceToNearest)
                {
                    nearestChicken = _dummyTargets[i];
                    distanceToNearest = distanceToCurrent;
                }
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
            //Debug.Log("freezing");
            _freezeTimer -= Time.deltaTime;

            return;
        }

        float cappedSpeedModifier = Mathf.Clamp(SpeedModifier, -speed, 100f);

        Rigidbody2D targetRb = target.GetComponent<Rigidbody2D>();
        Vector3 pos = Vector3.MoveTowards(rb.position, targetRb.position, (speed + cappedSpeedModifier) * Time.deltaTime);
        rb.MovePosition(pos);


        if (!EatHitCircle.enabled && !isStunned) 
        {
            EatHitCircle.enabled = true;
        }
        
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
        Debug.Log("Collision with" + other.gameObject.tag);
        if (other.gameObject.CompareTag("Chicken") || other.gameObject.CompareTag("Dummy"))
        {
            if (animator.GetBool("IsWalking"))
            {
                target = null;
                CreateFeatherExplosion(transform.position, transform.rotation, other.gameObject);
                Destroy(other.gameObject);
                Eat();
                EatHitCircle.enabled = false;
            }

        }
        if (other.gameObject.CompareTag("Mud"))
        {
            _mudpitsEntered++;
            EffectsManager.AddEffect("MudSlow", MudSlowDuration, MudSlowPower);
            SetParticleActive("MudTrail", true);
            SoundManager.instance.PlaySound2D("Mud");

        }
    }
    /*
    public void OnTriggerStay2D()
    {
       
    }
    */

    public void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Mud"))
        {
            EffectsManager.AddEffect("MudSlow", -MudSlowDuration, MudSlowPower);
            _mudpitsEntered = _mudpitsEntered - 1;
            if (_mudpitsEntered <= 0) 
            {
                SetParticleActive("MudTrail", false);
                _mudpitsEntered = 0;
            }
            
        }
    }


    private ParticleSystem SetParticleActive(string ParticleTag, bool SetActive) 
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            UnityEngine.Transform Element = transform.GetChild(i);
            if(Element.tag == ParticleTag) 
            {
                ParticleSystem childParticleSystem = Element.GetComponent<ParticleSystem>();
                if (SetActive == true) 
                {
                    Element.gameObject.SetActive(SetActive);
                    childParticleSystem.Play();
                }
                else 
                {

                    childParticleSystem.Stop();
                    if(Element.tag == "MudTrail") 
                    {
                        return childParticleSystem;
                    }
                    Element.gameObject.SetActive(SetActive);
                }
                return childParticleSystem;
            }
        }
        return null;
    }


    private void CreateFeatherExplosion(Vector3 position, Quaternion rotaion, GameObject chicken)
    {
        string FeatherTypeName = chicken.GetComponent<FeatherTypeData>().FeatherType;
        GameObject featherType = ChickenFeatherExplosion;
        switch (FeatherTypeName)
        {
            case "Chicken":
                featherType = ChickenFeatherExplosion;
                break;
            case "Hen":
                featherType = HenFeatherExplosion;
                break;
            case "BabyChick":
                featherType = BabyChickFeatherExplosion;
                break;
            case "Dummy":
                featherType = DummyFeatherExplosion;
                break;
        }
            
        
        GameObject _exp = Instantiate(featherType, position, rotaion);
        //Destroy(_exp, 1.5f);
    }

    public void StunFox() 
    {
        if (WasStunned) 
        {
            return;
        }

        //Debug.Log("stunning fox");
        //main effect
        EffectsManager.AddEffect("StunFox", StunDuration, StunPower);
        WasStunned = true;
        SetFoxToStunnedMode(true);
        


        //stun visual audio 
        ParticleSystem stunParticleSystem = SetParticleActive("FoxStun", true);
        var main = stunParticleSystem.main;
        main.startLifetime = StunDuration/50;
        SetParticleActive("FoxStunIndicator", false);
        SoundManager.instance.PlaySound2D("Zbang");
    }
    public void SetFoxToStunnedMode(bool isStunning)
    {

        isStunned = isStunning;
        EatHitCircle.enabled = !isStunning;
        animator.SetTrigger("StunTrigger");

        /*
        if (isStunning) 
        {
            rb.linearDamping = WhiledStunnedFriction;
        }
        else 
        {
            rb.linearDamping = StoredFriction;
        }
        */
    }
    private void Eat()
    {
        //load animation
        StopMoving(ChewingDuration);
        //Debug.Log("Eat");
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
    
    

}
