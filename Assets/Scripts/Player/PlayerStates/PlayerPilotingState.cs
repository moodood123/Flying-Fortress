using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPilotingState : PlayerState
{
    public PlayerPilotingState(PlayerController pc, PlayerMovement pm) : base(pc, pm) { }
    
    public override void EnterState()
    {
        // Activate the pawn
        PC.CurrentPawn.StartControl(PC);

        // TODO: Reposition and calibrate the player

    }

    public override void ExitState()
    {
        // Deactivate the pawn
        PC.CurrentPawn.EndControl(PC);
    }

    public override void OnInputRelayed(InputAction.CallbackContext context)
    {
        switch (context.action.name)
        {
            case "Interact":
                if (PC.CanInteract)
                {
                    PC.StartInteractCooldown();
                    Debug.Log("Leave Pilotable");
                    PC.TryLeavePawn();
                }
                break;
            default:
                PC.CurrentPawn.RelayInput(context);
                break;
        }
    }
}
