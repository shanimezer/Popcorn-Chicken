using UnityEngine;
using UnityEngine.InputSystem;

public class TouchManagerScript : MonoBehaviour
{
    private PlayerInput playerInput;

    private InputAction TouchPositionAction;
    private InputAction TouchPressAction;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        TouchPositionAction = playerInput.actions.FindAction("TouchPosition");
        TouchPressAction = playerInput.actions.FindAction("TouchPress");
    }

    private void OnEnable()
    {
        TouchPositionAction.performed += TouchPressAction_performed;
    }
    private void OnDisable()
    {
        TouchPositionAction.performed -= TouchPressAction_performed;
    }

    private void TouchPressAction_performed(InputAction.CallbackContext context)
    {
        Vector3 position = Camera.main.ScreenToWorldPoint(TouchPositionAction.ReadValue<Vector2>());

        Debug.Log($"touched at {position.x},{position.y}");
        

    }

    
}
