using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWalkingState : PlayerState
{
    public PlayerWalkingState(PlayerController pc, PlayerMovement pm) : base(pc, pm) { }

    public override void EnterState()
    {
        PC.ToggleCursor(false);
    }

    public override void OnInputRelayed(InputAction.CallbackContext context)
    {


        switch (context.action.name)
        {
            case "Move":
            {
                PM.Walk(context.ReadValue<Vector2>());
                break;
            }
            case "Interact":
            {
                if (PC.CanInteract)
                {
                    PC.StartInteractCooldown(); 
                    PC.TryInteract();
                }
                break;
            }
        }
    }
}