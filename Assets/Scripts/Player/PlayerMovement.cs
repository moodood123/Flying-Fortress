using Unity.Cinemachine;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private PlayerMovementData _pmd;
    [SerializeField] private CinemachineCamera _playerCamera;
    [SerializeField] private Transform _platform;

    private CharacterController _cc;

    public Vector3 Velocity { get; private set; } = Vector3.zero;
    private Vector2 _walkInput = Vector2.zero;

    private Vector3 _lastPlatformPosition;
    private Quaternion _lastPlatformRotation;

    private void Awake()
    {
        _cc = GetComponent<CharacterController>();
        _lastPlatformPosition = _platform.position;
        _lastPlatformRotation = _platform.rotation;
    }

    private void Update()
    {
        ApplyPlatformMotion();

        // STEP 1: Get camera-relative movement direction
        Vector3 cameraForward = _playerCamera.transform.forward;
        Vector3 cameraRight = _playerCamera.transform.right;

        // STEP 2: Flatten camera vectors to platform's local plane
        Vector3 platformUp = _platform.up;

        Vector3 projectedForward = Vector3.ProjectOnPlane(cameraForward, platformUp).normalized;
        Vector3 projectedRight = Vector3.ProjectOnPlane(cameraRight, platformUp).normalized;

        // STEP 3: Combine input in camera-space, projected onto platform
        Vector3 moveDir = (projectedForward * _walkInput.y + projectedRight * _walkInput.x).normalized;
        Velocity = moveDir * _pmd.WalkSpeed;

        _cc.Move(Velocity * Time.deltaTime);
    }

    private void ApplyPlatformMotion()
    {
        Vector3 platformMovement = _platform.position - _lastPlatformPosition;
        Quaternion platformRotationDelta = _platform.rotation * Quaternion.Inverse(_lastPlatformRotation);

        // Rotate the player's position around the platform pivot
        Vector3 localPos = _platform.InverseTransformPoint(transform.position);
        Vector3 rotatedLocalPos = platformRotationDelta * localPos;
        Vector3 newWorldPos = _platform.TransformPoint(rotatedLocalPos);

        Vector3 totalPlatformDelta = newWorldPos - transform.position + platformMovement;

        _cc.Move(totalPlatformDelta);

        _lastPlatformPosition = _platform.position;
        _lastPlatformRotation = _platform.rotation;
    }

    public void Walk(Vector2 direction)
    {
        _walkInput = direction;
    }
}