using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;

    public Vector3 offset = new Vector3(0, 5, -6);

    public float smoothSpeed = 10f;
    public float rotationSmooth = 6f;

    [Header("Collision")]
    public float collisionRadius = 0.3f;
    public LayerMask collisionMask;

    private Quaternion currentRotation;

    void Start()
    {
        currentRotation = transform.rotation;
    }

    void LateUpdate()
    {
        // Desired camera position
        Vector3 desiredPos = target.position + target.rotation * offset;

        // Direction from player to camera
        Vector3 direction = desiredPos - target.position;
        float distance = direction.magnitude;

        direction.Normalize();

        RaycastHit hit;

        // 🔥 Camera collision detection
        if (Physics.SphereCast(
            target.position,
            collisionRadius,
            direction,
            out hit,
            distance,
            collisionMask))
        {
            // Move camera in front of wall
            desiredPos = hit.point - direction * collisionRadius;
        }

        // Smooth movement
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPos,
            smoothSpeed * Time.deltaTime
        );

        // Gravity aligned rotation
        Quaternion targetRotation = Quaternion.LookRotation(
            target.position - transform.position,
            target.up
        );

        currentRotation = Quaternion.Slerp(
            currentRotation,
            targetRotation,
            rotationSmooth * Time.deltaTime
        );

        transform.rotation = currentRotation;
    }
}