using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.VFX;

#if UNITY_EDITOR
using UnityEditor;
#endif

public abstract class Gun : MonoBehaviour
{
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private Transform _bulletSpawnPoint;
    
    [Header("Events")] 
    [SerializeField] private UnityEvent _onFire;
    
    private void OnValidate()
    {
        if (!_bulletPrefab.TryGetComponent(out Bullet bullet))
        {
            Debug.LogError("Invalid bullet prefab");
            _bulletPrefab = null;
        }
    }

    protected void Fire()
    {
        if (Instantiate(_bulletPrefab, _bulletSpawnPoint.position, _bulletSpawnPoint.rotation)
            .TryGetComponent(out Bullet bullet))
        {
            bullet.Fire();
        }
        _onFire?.Invoke();
    }

    public virtual void OnStartFire() { }
    public virtual void OnStopFire() { }

    public virtual void DebugFireSingle() { }
    public virtual void DebugStartFireLoop() { }
    public virtual void DebugStopFireLoop() { }
}

#if UNITY_EDITOR
[CustomEditor(typeof(Gun))]
public class GunEditor : Editor
{
    private Gun _gun;

    private void Awake()
    {
        _gun = (Gun)target;
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (GUILayout.Button("Fire Single"))
        {
            _gun.DebugFireSingle();
        }
        if (GUILayout.Button("Start Fire Loop"))
        {
            _gun.DebugStartFireLoop();
        }
        if (GUILayout.Button("Stop Fire Loop"))
        {
            _gun.DebugStopFireLoop();
        }
    }
}
#endif