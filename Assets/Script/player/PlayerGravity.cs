using UnityEngine;

public class PlayerGravity : MonoBehaviour
{
    public Vector3 gravityDirection = Vector3.down;
    public float gravityForce = 20f;

    private Rigidbody rb;
    public System.Action OnGravityChanged;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false; // IMPORTANT
    }

    void FixedUpdate()
    {
        rb.AddForce(gravityDirection * gravityForce, ForceMode.Acceleration);
    }

    public void SetGravity(Vector3 newGravity)
    {
        gravityDirection = newGravity.normalized;
        OnGravityChanged?.Invoke();
        // Rotate player to align with new gravity
        Quaternion targetRotation = Quaternion.FromToRotation(transform.up, -gravityDirection) * transform.rotation;
        transform.rotation = targetRotation;
    }
}