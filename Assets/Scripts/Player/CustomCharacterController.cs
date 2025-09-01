using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class CustomCharacterController : MonoBehaviour
{
    public void Translate(Vector3 addition, Transform referenceFrame)
    {
        
    }

    public void Rotate(Quaternion newRotation)
    {
        
    }

    private void SetPosition(Vector3 position)
    {
        // Sweep from current position to target position
    }
}
