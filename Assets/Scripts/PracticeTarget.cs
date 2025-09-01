using System.Collections;
using UnityEngine;

public abstract class PracticeTarget : MonoBehaviour, IDamageable
{
    [Header("Base Target Settings")]
    [SerializeField] private float _regenTime;
    [SerializeField] private float _maxHealth;
    [SerializeField] private int _stoppingPower;
    
    public float Health { get; private set; }

    public bool IsAlive => Health > 0f;

    private void Start()
    {
        Health = _maxHealth;
    }
    
    private IEnumerator RegenSequence()
    {
        yield return new WaitForSeconds(_regenTime);
        Health = _maxHealth;
        OnRegen();
    }
    
    public void TakeDamage(float damage)
    {
        if (!IsAlive) return;
        Debug.Log("Damage taken");
        Health -= damage;
        Health = Mathf.Clamp(Health, 0, _maxHealth);
        if (!IsAlive)
        {
            StartCoroutine(RegenSequence());
            OnDeath();
        }
        else OnTakeDamage();
    }

    public int GetStoppingPower()
    {
        return _stoppingPower;
    }

    protected virtual void OnDeath() { }
    protected virtual void OnTakeDamage() { }
    protected virtual void OnRegen() { }
}
