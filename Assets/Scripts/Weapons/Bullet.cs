using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float _bulletSpeed;
    [SerializeField] private float _bulletDamage;
    [SerializeField] private float _lifetime;
    
    private Rigidbody _rb;
    private Collider _col;
    
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _col = GetComponent<Collider>();

        _col.isTrigger = true;
    }
    
    public void Fire()
    {
        _rb.AddForce(transform.forward * _bulletSpeed, ForceMode.Impulse);
        StartCoroutine(Lifespan());
    }

    private IEnumerator Lifespan()
    {
        yield return new WaitForSeconds(_lifetime);
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Hit");
        if (other.TryGetComponent(out IDamageable damageable))
        {
            damageable.TakeDamage(_bulletDamage);
        }
    }
}
