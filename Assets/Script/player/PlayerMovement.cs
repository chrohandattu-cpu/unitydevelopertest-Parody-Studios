using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;

    private Rigidbody rb;
    private Vector3 moveInput;
    private bool isGrounded;
    float airTime = 0f;
    public float maxAirTime = 3f;
    public float rotationSpeed = 10f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Move(Vector3 input)
    {
        moveInput = input;
    }
    void Update()
    {
        if (!isGrounded)
        {
            airTime += Time.deltaTime;

            if (airTime > maxAirTime)
            {
                GameManager.Instance.GameOver();
            }
        }
        else
        {
            airTime = 0f;
        }
    }
    public void Jump()
    {
        if (isGrounded)
        {
            rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        // Project movement onto current surface
        Vector3 projected = Vector3.ProjectOnPlane(
            moveInput,
            transform.up
        ).normalized;

        // Move player
        rb.MovePosition(
            rb.position + projected * moveSpeed * Time.fixedDeltaTime
        );

        // Rotate player smoothly
       if (projected.sqrMagnitude > 0.01f)
{
    Quaternion targetRotation = Quaternion.LookRotation(
        projected.normalized,
        transform.up
    );

    transform.rotation = Quaternion.Slerp(
        transform.rotation,
        targetRotation,
        rotationSpeed * Time.deltaTime
    );
}
    }

    private void OnCollisionStay(Collision collision)
    {
        isGrounded = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }
}