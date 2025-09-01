using UnityEngine;

public class AgentController : MonoBehaviour, IDamageable
{
    [SerializeField] private int _stoppingPower = 1;
    
    public float Health { get; private set; }
    
    public bool IsAlive => Health > 0f;

    public void TakeDamage(float damage)
    {
        Health -= damage;
    }

    public int GetStoppingPower() { return _stoppingPower; }
}
