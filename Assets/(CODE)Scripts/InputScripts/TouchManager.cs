using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.UI.Image;


public class TouchManager : MonoBehaviour
{
    private PlayerInput playerInput;

    private InputAction touchPositionAction;
    private InputAction doubleTapAction;
    private InputAction mouseAction;

    //raycast code
    public float CircleCastRadius = 1f;
    public bool ShowRadius = true;

    private int TapableLayerMaskNumber = 7;
    private int TapableLayerMask;
    [SerializeField] private Camera mainCamera;


    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();

        touchPositionAction = playerInput.actions.FindAction("TouchPosition");
        doubleTapAction = playerInput.actions.FindAction("DoubleTap");
        mouseAction = playerInput.actions.FindAction("MouseInteract");

        TapableLayerMask = 1 << TapableLayerMaskNumber;

    }

    private void OnEnable()
    {
        if (doubleTapAction == null || touchPositionAction == null || mouseAction == null)
        {
            Debug.Log("InputActions not found");
            return;
        }

        touchPositionAction.Enable();
        doubleTapAction.Enable();
        doubleTapAction.performed += OnDoubleTap;
        mouseAction.Enable();
        mouseAction.performed += mouseInteract;
    }

    private void OnDisable()
    {
        if (doubleTapAction == null || touchPositionAction == null)
            return;

        doubleTapAction.performed -= OnDoubleTap;
        touchPositionAction.Disable();
        doubleTapAction.Disable();
        mouseAction.performed -= mouseInteract;
        mouseAction.Disable();
        
    }


    private void OnDoubleTap(InputAction.CallbackContext ctx)
    {
        int tapCount = ctx.ReadValue<int>(); // V
        Debug.Log("TapCount: " + tapCount);


        //if (tapCount < 0)
        //{
        //    return;
        //}

        Vector2 screenPos = touchPositionAction.ReadValue<Vector2>();

        CastInteractRay(screenPos);

        Debug.Log(screenPos);


    }

    private void mouseInteract(InputAction.CallbackContext ctx) 
    {
        Vector2 screenPos = Mouse.current.position.ReadValue();

        CastInteractRay(screenPos);

        Debug.Log(screenPos);
    }

    private void CastInteractRay(Vector2 screenPos) 
    {
        Vector2 worldPos = mainCamera.ScreenToWorldPoint(screenPos);

        //Collider2D hit = Physics2D.OverlapPoint(worldPos,TapableLayerMask);

        Collider2D hit = Physics2D.OverlapCircle(worldPos, CircleCastRadius, TapableLayerMask);

        if (hit != null && hit.CompareTag("Chicken"))
        {
            //this play sound should probably go to the chickens
            SoundManager.instance.PlaySound2D("ChickenSound");
            hit.GetComponent<ExplosionForce>().Explode();
        }

        if (hit != null && hit.CompareTag("Spawner"))
        {
            //SoundManager.instance.PlaySound2D("ChickenSound");
            hit.GetComponent<ChickenSpawner>().SpawnBatch();
        }
    }

    private void OnDrawGizmos()
    {
        if (ShowRadius)
        {
            Vector3 gizomTransform = transform.position + new Vector3(0, 2, 0);
            Gizmos.DrawWireSphere(gizomTransform, CircleCastRadius);
        }
    }
}