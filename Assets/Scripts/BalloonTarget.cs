using PrimeTween;
using UnityEngine;

public class BalloonTarget : PracticeTarget
{
    [SerializeField] private Transform _balloonMesh;

    [SerializeField] private ShakeSettings _hitShakeSettings;
    [SerializeField] private TweenSettings<Vector3> _popSettings;
    [SerializeField] private TweenSettings<Vector3> _regenSettings;

    protected override void OnRegen()
    {
        Tween.Scale(_balloonMesh, _regenSettings);
    }

    protected override void OnTakeDamage()
    {
        //Tween.ShakeScale(_balloonMesh, _hitShakeSettings);
    }

    protected override void OnDeath()
    {
        Tween.StopAll(_balloonMesh);
        Tween.Scale(_balloonMesh, _popSettings);
    }
}
