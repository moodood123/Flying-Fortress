using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(FighterWeaponHandler))]
public class FighterController : MonoBehaviour
{
    private PlayerInput _pi;

    public delegate void OnInputFloatBroadcast(float input);
    public event OnInputFloatBroadcast onBurn;
    public event OnInputFloatBroadcast onRoll;
    public event OnInputFloatBroadcast onPitch;
    public event OnInputFloatBroadcast onYaw;
    
    public delegate void OnInputIntBroadcast(int input);
    public event OnInputIntBroadcast onSwitchWeapon;

    public delegate void OnInputVoidBroadcast();
    public event OnInputVoidBroadcast onStartShoot;
    public event OnInputVoidBroadcast onEndShoot;
    
    private void Awake()
    {
        _pi = GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        _pi.onActionTriggered += OnInput;
    }

    private void OnDisable()
    {
        _pi.onActionTriggered -= OnInput;
    }

    private void OnInput(InputAction.CallbackContext context)
    {
        switch (context.action.name)
        {
            case "Move":
                Vector2 moveInput = context.ReadValue<Vector2>();
                onBurn?.Invoke(moveInput.y);
                onYaw?.Invoke(moveInput.x);
                break;
            case "Look":
                Vector2 lookInput = context.ReadValue<Vector2>();
                onPitch?.Invoke(lookInput.y);
                onRoll?.Invoke(lookInput.x);
                break;
            case "Fire":
                if (context.performed) onStartShoot?.Invoke();
                else onEndShoot?.Invoke();
                break;
            case "SwitchWeapon":
                if (int.TryParse(context.control.name, out int switchIndex))
                {
                    onSwitchWeapon?.Invoke(switchIndex);
                }
                break;
        }
    }
}
