using UnityEngine;

public class InputHandler : MonoBehaviour
{
    public PlayerMovement movement;
    public PlayerGravity gravity;

    [Header("Hologram")]
    public GameObject hologram;
    public Transform player;

    private Vector3 gravityPreview;
    private bool isPreviewActive = false;
    [Header("Hologram Offset")]
    public float forwardOffset = 2f;
    public float verticalOffset = 0.5f;
    void Start()
    {
        hologram.SetActive(false);
    }

    void Update()
    {
        HandleMovement();
        HandleGravityInput();
        UpdateHologram();
    }

    void HandleMovement()
    {
        float h = 0f;
        float v = 0f;

        if (Input.GetKey(KeyCode.A)) h = -1f;
        if (Input.GetKey(KeyCode.D)) h = 1f;
        if (Input.GetKey(KeyCode.W)) v = 1f;
       
        Vector3 move = player.forward * v + player.right * h;
        movement.Move(move);

        if (Input.GetKeyDown(KeyCode.Space))
            movement.Jump();
    }

    void HandleGravityInput()
    {
        // Up Arrow → FORWARD gravity
        if (Input.GetKeyDown(KeyCode.UpArrow))
            SetPreview(player.forward);

        // Down Arrow → BACKWARD gravity
        if (Input.GetKeyDown(KeyCode.DownArrow))
            SetPreview(-player.forward);

        // Left / Right unchanged
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            SetPreview(-player.right);

        if (Input.GetKeyDown(KeyCode.RightArrow))
            SetPreview(player.right);

        // Apply gravity
        if (Input.GetKeyDown(KeyCode.Return) && isPreviewActive)
        {
            gravity.SetGravity(gravityPreview);
            HidePreview();
        }
    }
    void SetPreview(Vector3 dir)
    {
        gravityPreview = dir.normalized;
        isPreviewActive = true;

        hologram.SetActive(true);
    }

    void UpdateHologram()
    {
        if (!isPreviewActive) return;

        // Base position in selected direction
        Vector3 basePosition = player.position + gravityPreview * forwardOffset;

        // Add slight lift so it doesn't clip into surface
        Vector3 offset = player.up * verticalOffset;

        Vector3 targetPos = basePosition + offset;

        hologram.transform.position = Vector3.Lerp(
            hologram.transform.position,
            targetPos,
            10f * Time.deltaTime
        );

        // Match final orientation
        Quaternion targetRot = Quaternion.FromToRotation(player.up, -gravityPreview) * player.rotation;
        hologram.transform.rotation = targetRot;
    }
    void HidePreview()
    {
        isPreviewActive = false;
        hologram.SetActive(false);
    }
}