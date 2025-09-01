using UnityEngine;
using UnityEngine.InputSystem;

public class Turret : PawnPosition
{
    [Header("Weapon References")]
    [SerializeField] private MachineGun _machineGun;
    [SerializeField] private Transform _gunPivot;
    [SerializeField] private Transform _targetPoint;

    private Coroutine _shotLoop;
    
    private void Update()
    {
        if (!IsControlled) return;
        AimGun();
    }

    protected virtual void StartFire()
    {
        _machineGun.OnStartFire();
    }

    protected virtual void EndFire()
    {
        _machineGun.OnStopFire();
    }
    
    private void AimGun()
    {
        _gunPivot.LookAt(_targetPoint);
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
