using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlaneController : MonoBehaviour
{
    [SerializeField] private float _pitchSensitivity = 30f;
    [SerializeField] private float _yawSensitivity = 30f;
    [SerializeField] private float _rollSensitivity = 30f;
    [SerializeField] private float _moveSpeed = 5f;

    private Rigidbody _rb;
    private Vector2 _lookInput;
    private Vector2 _moveInput;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.useGravity = false;
        _rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void FixedUpdate()
    {
        // Continuous forward motion (example)
        Vector3 forwardMovement = transform.forward * _moveSpeed * Time.fixedDeltaTime;
        _rb.MovePosition(_rb.position + forwardMovement);

        // Get current rotation
        Quaternion currentRotation = _rb.rotation;

        // Apply roll from input
        float rollInput = 0f;
        if (Keyboard.current.kKey.isPressed) rollInput = -1f;
        if (Keyboard.current.lKey.isPressed) rollInput = 1f;

        // Construct rotation deltas
        Quaternion pitch = Quaternion.AngleAxis(_lookInput.y * _pitchSensitivity * Time.fixedDeltaTime, transform.right);
        Quaternion yaw = Quaternion.AngleAxis(_lookInput.x * _yawSensitivity * Time.fixedDeltaTime, transform.up);
        Quaternion roll = Quaternion.AngleAxis(rollInput * _rollSensitivity * Time.fixedDeltaTime, transform.forward);

        // Combine rotation
        Quaternion targetRotation = currentRotation * yaw * pitch * roll;
        _rb.MoveRotation(targetRotation);
    }

    public void RelayInput(InputAction.CallbackContext context)
    {
        switch (context.action.name)
        {
            case "Look":
                _lookInput = context.ReadValue<Vector2>();
                break;
            case "Move":
                _moveInput = context.ReadValue<Vector2>();
                break;
        }
    }
}