using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PawnPosition : MonoBehaviour, IPawn
{
    [SerializeField] protected PawnCameraRig _cameraRig;
    [SerializeField] protected Transform _mountReference;
    [SerializeField] protected Transform _dismountReference;
    
    public bool IsControlled { get; private set; }
    
    public void Interact(AgentController controller) { }

    private void Start()
    {
        _cameraRig.Disable();
    }
    
    public void StartControl(AgentController controller)
    {
        _cameraRig.Enable();
        IsControlled = true;
    }

    public void EndControl(AgentController controller)
    {
        _cameraRig.Disable();
        IsControlled = false;
    }
    
    public virtual void RelayInput(InputAction.CallbackContext context) { }
}

[Serializable]
public class PawnCameraRig
{
    [field: SerializeField] public CinemachineCamera PawnCamera { get; private set; }
    [field: SerializeField] public CinemachinePanTilt PanTilt { get; private set; }

    public void Enable()
    {
        PawnCamera.Priority = 100;
        PanTilt.enabled = true;
    }

    public void Disable()
    {
        PawnCamera.Priority = -100;
        PanTilt.enabled = false;
    }
}
