using UnityEngine;
using UnityEngine.InputSystem;

public class TouchManager : MonoBehaviour
{
    private PlayerInput playerInput;
    
   private InputAction touchPositionAction;
    private InputAction doubleTapAction;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        
        touchPositionAction = playerInput.actions.FindAction("TouchPosition");
        doubleTapAction = playerInput.actions.FindAction("DoubleTap");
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
        

        if (tapCount != 2)
        {
            return;
        }
        
        Vector2 screenPos = touchPositionAction.ReadValue<Vector2>();
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(screenPos);
        
        Collider2D hit = Physics2D.OverlapPoint(worldPos);
        
        if (hit != null && hit.CompareTag("Chicken"))
        {
            hit.GetComponent<ExplosionForce>().Explode();
        }
        


    }
}
