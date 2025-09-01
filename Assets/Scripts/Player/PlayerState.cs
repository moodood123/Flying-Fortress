using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerState : State
{
    protected PlayerController PC;
    protected PlayerMovement PM;

    public PlayerState(PlayerController pc, PlayerMovement pm)
    {
        PC = pc;
        PM = pm;
    }

    public virtual void OnInputRelayed(InputAction.CallbackContext context) { }
}