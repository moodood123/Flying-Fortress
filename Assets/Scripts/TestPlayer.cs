using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(Rigidbody))]
public class TestPlayer : MonoBehaviour
{
    private PlayerInput _pi;
    private Rigidbody _rb;

    private void Awake()
    {
        _pi = GetComponent<PlayerInput>();
        _rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        _pi.onActionTriggered += OnInput;
    }

    private void OnDisable()
    {
        _pi.onActionTriggered -= OnInput;
    }

    private void LateUpdate()
    {
        
        
        
        
        
    }

    private void OnInput(InputAction.CallbackContext context)
    {
        switch (context.action.name)
        {
            case "Move":
                break;
        }
    }
}
