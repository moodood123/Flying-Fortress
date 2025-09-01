using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(FighterController))]
public class FighterMovement : MonoBehaviour
{
    [SerializeField] private Transform _rollApplicationTransform;
    [SerializeField] private Transform _pitchApplicationTransform;
    [SerializeField] private Transform _yawApplicationTransform;

    [Header("Burn Settings")] 
    [SerializeField] private Vector2 _speedRange;
    [SerializeField] private float _burnRate;
    
    [Header("Tuning")] 
    [SerializeField] private float _rollMag;
    [SerializeField] private float _pitchMag;
    [SerializeField] private float _yawMag;

    private float _speed;
    
    private float _burnInput;
    private float _rollInput;
    private float _pitchInput;
    private float _yawInput;
    
    private Rigidbody _rb;
    private FighterController _fc;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _fc = GetComponent<FighterController>();
    }

    private void OnEnable()
    {
        _fc.onBurn += OnBurn;
        _fc.onRoll += OnRoll;
        _fc.onPitch += OnPitch;
        _fc.onYaw += OnYaw;
    }

    private void OnDisable()
    {
        _fc.onBurn -= OnBurn;
        _fc.onRoll -= OnRoll;
        _fc.onPitch -= OnPitch;
        _fc.onYaw -= OnYaw;
    }

    private void Update()
    {
        _speed += _burnInput * _burnRate * Time.deltaTime;
        
        _speed = Mathf.Clamp(_speed, _speedRange.x, _speedRange.y);
    }

    private void FixedUpdate()
    {
        // Handle burn
        _rb.MovePosition(_rb.position + transform.forward * _speed * Time.fixedDeltaTime);

        // Handle roll
        //_rb.AddRelativeTorque(_rollApplicationTransform.forward * _rollInput * _rollMag, ForceMode.Acceleration);

        _rb.AddForceAtPosition(_rollApplicationTransform.up * _rollInput * _rollMag,
            _rollApplicationTransform.position - _rollApplicationTransform.right * 1f);
        _rb.AddForceAtPosition(-_rollApplicationTransform.up * _rollInput * _rollMag,
            _rollApplicationTransform.position + _rollApplicationTransform.right * 1f);
        
        
        // Handle pitch
        _rb.AddForceAtPosition(_pitchApplicationTransform.up * _pitchInput * _pitchMag,
            _pitchApplicationTransform.position, ForceMode.Acceleration);
        
        // Handle yaw
        _rb.AddForceAtPosition(_yawApplicationTransform.right * _yawInput * _yawMag,
            _yawApplicationTransform.position, ForceMode.Acceleration);


    }

    private void OnBurn(float input) { _burnInput = input; }
    private void OnRoll(float input) { _rollInput = input; }
    private void OnPitch(float input) { _pitchInput = input; }
    private void OnYaw(float input) { _yawInput = input; }
}
