using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class TouchManagerScript : MonoBehaviour
{
    private PlayerInput playerInput;

    private InputAction TouchPositionAction;
    private InputAction TouchPressAction;

    private Ray ray;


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
        Debug.Log("touching");

        Vector3 position = Camera.main.ScreenToWorldPoint(TouchPositionAction.ReadValue<Vector2>());

        Debug.Log($"touched at {position.x},{position.y}");

        //CheckForCollider(position);

        //this will then preform a ray cast to catch a chickens hit box
        //then somehow gain it's object data, and activate a method on the OnTapExplosion script
        //then toss the data away hopefully



    }

    private void CheckForCollider(Vector3 position) 
    {
        ray = new Ray(position, transform.forward);
        Debug.Log("touching 2");
        if (Physics.Raycast(ray, out RaycastHit hit)) 
        {
            Debug.Log($"{hit.collider.gameObject.name}");
        }
        Debug.Log("touching 3");
    }

    
}
