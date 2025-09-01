using UnityEngine.InputSystem;

public interface IPawn : IInteractable
{
    public void StartControl(AgentController controller);
    public void EndControl(AgentController controller);
    public void RelayInput(InputAction.CallbackContext context);
}
