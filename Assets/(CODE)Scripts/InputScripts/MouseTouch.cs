using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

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


    //private int TapableLayerMaskNumber = 7;
    private int TapableLayerMask = 7;
    [SerializeField] private Camera mainCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //because masks are in bits then you have to convert it to a bit
        TapableLayerMask = 1 << TapableLayerMask;
    }

    // Update is called once per frame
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
            //SoundManager.instance.PlaySound2D("ChickenSound");
            hit.GetComponent<ExplosionForce>().Explode();
            return;
        }

        if (hit != null && hit.CompareTag("Spawner"))
        {
            //SoundManager.instance.PlaySound2D("ChickenSound");
            hit.GetComponent<ChickenSpawner>().SpawnBatch();
            return;
        }

        if (hit != null && hit.CompareTag("Egg"))
        {
            Debug.Log("egg hit");
            //the event needs to get the egg value and send it to the level manager
            EggObjectScript eggscript = hit.GetComponentInChildren<EggObjectScript>();
            
            float value = eggscript.GetEggValue();
            ReduceLevelTime.Invoke(value);
            Destroy(hit.gameObject);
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
}
