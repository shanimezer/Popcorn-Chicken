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
        TouchPressAction.performed += TouchPressAction_performed;
    }
    private void OnDisable()
    {
        TouchPressAction.performed -= TouchPressAction_performed;
    }

    private void TouchPressAction_performed(InputAction.CallbackContext context)
    {
        float value = context.ReadValue<float>();
        Debug.Log($"touched is {value}");
    }

    
}
