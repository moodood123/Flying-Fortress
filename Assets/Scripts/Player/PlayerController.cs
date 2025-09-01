using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerStateMachine))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerController : AgentController
{
    [SerializeField] private CinemachineCamera _playerCamera;
    [SerializeField] private float _interactDistance = 2f;
    [SerializeField] private float _interactCooldown = 1f;
    
    private PlayerStateMachine _psm;
    private PlayerInput _input;
    
    public IPawn CurrentPawn { get; private set; }

    public bool CanInteract { get; private set; } = true;
    
    private void Awake()
    {
        _psm = GetComponent<PlayerStateMachine>();
        _input = GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        _input.onActionTriggered += OnInputReceived;
    }

    private void OnDisable()
    {
        _input.onActionTriggered -= OnInputReceived;
    }

    public void ToggleCursor(bool showCursor)
    {
        Debug.Log($"ToggleCursor: {showCursor}");
        Cursor.visible = showCursor;
        Cursor.lockState = !showCursor ? CursorLockMode.Locked : CursorLockMode.None;
    }

    public void TryInteract()
    {
        if (Physics.Raycast(_playerCamera.transform.position, _playerCamera.transform.forward, out RaycastHit hit) &&
            hit.collider.TryGetComponent(out IInteractable interactable))
        {
            if (interactable as IPawn != null)
            {
                CurrentPawn = interactable as IPawn;
                _psm.ChangeState(PlayerStateType.Piloting);
            }
        }
    }

    public bool TryLeavePawn()
    {
        if (CurrentPawn != null)
        {
            _psm.ChangeState(PlayerStateType.Walking);
            CurrentPawn = null;
            return true;
        }
        return false;
    }

    public void StartInteractCooldown()
    {
        CanInteract = false;
        StartCoroutine(InteractCooldown());
    }
    
    private IEnumerator InteractCooldown()
    {
        yield return new WaitForSeconds(_interactCooldown);
        CanInteract = true;
    }

    private void OnInputReceived(InputAction.CallbackContext context) { _psm.CurrentState.OnInputRelayed(context); }
}
