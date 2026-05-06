using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator animator;

    [Header("Ground Check")]
    public float groundCheckDistance = 0.3f;
    public LayerMask groundMask;

    private bool isGrounded;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        CheckGround();

        bool isMoving =
            Input.GetKey(KeyCode.W) ||
            Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.D);

        // Falling
        if (!isGrounded)
        {
            animator.SetBool("IsGrounded", false);
            animator.SetBool("IsMoving", false);
        }
        else
        {
            animator.SetBool("IsGrounded", true);

            // Running / Idle
            animator.SetBool("IsMoving", isMoving);
        }
    }
    void CheckGround()
    {
        isGrounded = Physics.Raycast(
            transform.position,
            -transform.up,
            groundCheckDistance,
            groundMask
        );
    }
}