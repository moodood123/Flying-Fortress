using System;
using System.Collections;
using UnityEngine;

public class MachineGun : Gun
{
    [SerializeField] private float _shotInterval = 0.1f;
    [SerializeField] private float _startDelay = 0.5f;
    
    private Coroutine _fireLoop;

    private IEnumerator FireLoop()
    {
        yield return new WaitForSeconds(_startDelay);
        while (true)
        {
            Fire();
            yield return new WaitForSeconds(_shotInterval);
            yield return null;
        }
    }
    
    public override void OnStartFire()
    {
        _fireLoop = StartCoroutine(FireLoop());
    }

    public override void OnStopFire()
    {
        if (_fireLoop != null) StopCoroutine(_fireLoop);
    }
}