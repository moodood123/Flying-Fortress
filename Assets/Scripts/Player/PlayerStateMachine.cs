using System;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(PlayerMovement))]
public class PlayerStateMachine : StateMachine<PlayerStateType>
{
    private PlayerController _pc;
    private PlayerMovement _pm;

    public PlayerState CurrentState => StateGrid[CurrentStateType] as PlayerState;
    
    private void Awake()
    {
        _pc = GetComponent<PlayerController>();
        _pm = GetComponent<PlayerMovement>();
        SetupStateList();
    }

    public override void ChangeState(PlayerStateType state)
    {
        base.ChangeState(state);
    }

    private void SetupStateList()
    {
        StateGrid.Add(PlayerStateType.Walking, new PlayerWalkingState(_pc,_pm));
        StateGrid.Add(PlayerStateType.Spectating, new PlayerSpectatingState(_pc,_pm));
        StateGrid.Add(PlayerStateType.Piloting, new PlayerPilotingState(_pc, _pm));
    }
}

public enum PlayerStateType
{
    Walking,
    Spectating,
    Piloting
}