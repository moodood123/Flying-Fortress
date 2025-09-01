using System;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(FighterController))]
public class FighterWeaponHandler : MonoBehaviour
{
    [SerializeField] private List<WeaponSet> _weaponSets;

    private int _setIndex = 0;
    private WeaponSet CurrentSet => _weaponSets[_setIndex];
    
    private FighterController _fc;

    private void Awake()
    {
        _fc = GetComponent<FighterController>();
    }

    private void OnEnable()
    {
        _fc.onSwitchWeapon += SwitchWeaponSet;
        _fc.onStartShoot += StartShoot;
        _fc.onEndShoot += EndShoot;
    }

    private void OnDisable()
    {
        _fc.onSwitchWeapon -= SwitchWeaponSet;
        _fc.onStartShoot -= StartShoot;
        _fc.onEndShoot -= EndShoot;
    }

    private void StartShoot()
    {
        foreach (Gun gun in CurrentSet.Weapons)
        {
            gun.OnStartFire();
        }
    }

    private void EndShoot()
    {
        foreach (Gun gun in CurrentSet.Weapons)
        {
            gun.OnStopFire();
        }
    }

    private void SwitchWeaponSet(int switchIndex)
    {
        if (switchIndex - 1 < 0 || switchIndex - 1 >= _weaponSets.Count) return;

        foreach (Gun gun in CurrentSet.Weapons)
        {
            gun.OnStopFire();
        }
        
        _setIndex = switchIndex - 1;
    }
}

[Serializable]
public class WeaponSet
{
    [field: SerializeField] public List<Gun> Weapons { get; private set; }
}
