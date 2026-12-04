using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.UIElements;

public class MouseTouch : MonoBehaviour
{
    private PlayerInput playerInput;

    private InputAction touchPositionAction;
    private InputAction doubleTapAction;
    private InputAction mouseAction;

    [Header ("Touch")]
    //raycast code
    public float CircleCastRadius = 1f;
    public bool ShowRadius = true;
    private Vector3 mousePos;

    [Header("reduce time")]
    public UnityEvent<float> ReduceLevelTime;


    [Header("Layer Mask")]
    //private int TapableLayerMaskNumber = 7;
    private int TapableLayerMask = 7;
    [SerializeField] private Camera mainCamera;

    [Header("Egg Particles")]
    [SerializeField] private GameObject EggParticle;

    void Start()
    {
        //because masks are in bits then you have to convert it to a bit
        TapableLayerMask = 1 << TapableLayerMask;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) 
        {
            //Debug.Log($"clackity{Input.mousePosition.x},{Input.mousePosition.y}");

            mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            CastInteractRay(mousePos);
            
        }
    }

    private void CastInteractRay(Vector2 screenPos)
    {
        //Vector2 worldPos = mainCamera.ScreenToWorldPoint(screenPos);

        //Collider2D hit = Physics2D.OverlapPoint(worldPos,TapableLayerMask);

        Collider2D hit = Physics2D.OverlapCircle(screenPos, CircleCastRadius, TapableLayerMask);

        if (hit != null && hit.CompareTag("Chicken"))
        {
            Debug.Log($"Chicken hit{hit.transform.position}");
            //this play sound should probably go to the chickens
            
            ExplosionForce explodeCode = hit.GetComponent<ExplosionForce>();

            if (explodeCode != null) 
            {
                SoundManager.instance.PlaySound2D("ChickenSound");
                explodeCode.Explode();
            }
            
            return;
        }

        if (hit != null && hit.CompareTag("Spawner"))
        {
            ChickenSpawner spawnerScript = hit.GetComponent<ChickenSpawner>();
            if (spawnerScript != null && spawnerScript.isActiveAndEnabled) 
            {
                SoundManager.instance.PlaySound2D("ChickenSound");
                spawnerScript.SpawnBatch();
            }
                
            return;
        }

        if (hit != null && hit.CompareTag("fox"))
        {
            Fox foxScript = hit.GetComponent<Fox>();
            if (foxScript != null && foxScript.isActiveAndEnabled)
            {
                foxScript.StunFox();
            }
            
            return;
        }

        if (hit != null && hit.CompareTag("Dummy"))
        {
            
            Debug.Log($"Dummy hit{hit.transform.position}");

            ExplosionForce explodeCode = hit.GetComponent<ExplosionForce>();

            if (explodeCode != null)
            {
                SoundManager.instance.PlaySound2D("ChickenSound");
                explodeCode.Explode();
            }

            return;
        }

        if (hit != null && hit.CompareTag("Egg"))
        {
            //Debug.Log("egg hit");
            //the event needs to get the egg value and send it to the level manager
            EggObjectScript eggscript = hit.GetComponentInChildren<EggObjectScript>();
            if (eggscript != null && eggscript.isActiveAndEnabled) 
            {
                float value = eggscript.GetEggValue();
                ReduceLevelTime.Invoke(value);
                SpawnEggParticle(hit.transform.position);
                Destroy(hit.gameObject);
                IncrementEggsCollected(eggscript.eggMoneyValue);
            }
            
            return;
        }
    }

    public void OnDrawGizmos()
    {
        if (ShowRadius) 
        {
            //Vector2 mousePos1 = mousePos;

            Gizmos.DrawWireSphere(mousePos, CircleCastRadius);
        }
        
    }

    private void IncrementEggsCollected(int eggMoneyValue) 
    {

        DataCollectorScript DataCollectorScript = FindAnyObjectByType<DataCollectorScript>();
        if(DataCollectorScript != null)
        {
            DataCollectorScript.EggsCollected += eggMoneyValue;
        }
    }

    private void SpawnEggParticle(Vector3 eggLocation) 
    {
        quaternion eggRotation = new quaternion();
        Instantiate(EggParticle,eggLocation,eggRotation);
    }
}
