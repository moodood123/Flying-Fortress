using UnityEngine;

[CreateAssetMenu(fileName = "PlayerMovementData", menuName = "Data/PlayerMovementData")]
public class PlayerMovementData : ScriptableObject
{
    [field: SerializeField] public float WalkSpeed { get; private set; }
    [field: SerializeField] public float RunSpeed { get; private set; }
    [field: SerializeField] public float JumpSpeed { get; private set; }
    [field: SerializeField] public float Gravity { get; private set; }
    [field: SerializeField] public float AirControlFactor { get; private set; }
}
