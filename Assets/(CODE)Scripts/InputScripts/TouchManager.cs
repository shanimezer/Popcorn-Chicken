using UnityEngine;
using UnityEngine.InputSystem;

public class TouchManager : MonoBehaviour
{
    private PlayerInput playerInput;
    
    private InputAction touchPositionAction;
    private InputAction doubleTapAction;


    //raycast code

    private int TapableLayerMaskNumber = 7;
    private int TapableLayerMask;
    [SerializeField]
    private Camera mainCamera;


    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        
        touchPositionAction = playerInput.actions.FindAction("TouchPosition");
        doubleTapAction = playerInput.actions.FindAction("DoubleTap");

        TapableLayerMask = 1 << TapableLayerMaskNumber;

    }

    private void OnEnable()
    {
        if (doubleTapAction == null || touchPositionAction == null)
        {
            Debug.Log("InputActions not found");
            return;
        }

        touchPositionAction.Enable();
        doubleTapAction.Enable();
        doubleTapAction.performed += OnDoubleTap;
    }
    
    private void OnDisable()
    {
        if (doubleTapAction == null || touchPositionAction == null)
            return;

        doubleTapAction.performed -= OnDoubleTap;
        touchPositionAction.Disable();
        doubleTapAction.Disable();
    }
    
    private void OnDoubleTap(InputAction.CallbackContext ctx)
    {
        int tapCount = ctx.ReadValue<int>(); // V
        Debug.Log("TapCount: " + tapCount);
        

        if (tapCount < 0)
        {
            return;
        }
        
        Vector2 screenPos = touchPositionAction.ReadValue<Vector2>();

        Debug.Log(screenPos);

        Vector2 worldPos = mainCamera.ScreenToWorldPoint(screenPos);

        Collider2D hit = Physics2D.OverlapPoint(worldPos,TapableLayerMask);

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
}
