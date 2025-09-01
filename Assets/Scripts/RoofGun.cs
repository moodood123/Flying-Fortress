using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RoofGun : PawnPosition
{
    [SerializeField] private Transform _gunPivot;
    [SerializeField] private Transform _disk;
    [SerializeField] private List<MachineGun> _guns = new List<MachineGun>();
    
    private void Update()
    {
        if (!IsControlled) return;
        _disk.localRotation = Quaternion.Euler(0f, _cameraRig.PanTilt.PanAxis.Value, 0f);
        _gunPivot.localRotation = Quaternion.Euler(_cameraRig.PanTilt.TiltAxis.Value, 0f, 0f);
    }
    
    protected virtual void StartFire()
    {
        foreach (MachineGun gun in _guns)
        {
            gun.OnStartFire();
        }
    }

    protected virtual void EndFire()
    {
        foreach (MachineGun gun in _guns) gun.OnStopFire();
    }

    public override void RelayInput(InputAction.CallbackContext context)
    {
        switch (context.action.name)
        {
            case "Fire":
                if (context.performed) StartFire();
                else EndFire();
                break;
        }
    }
}
