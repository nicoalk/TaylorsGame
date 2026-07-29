using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Depth (Z) Movement")]
    [SerializeField] private float depthSpeed = 3f;
    [SerializeField] private float minZ = -1f;
    [SerializeField] private float maxZ = 1f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;

    private Rigidbody rb;
    private PlayerControls controls;
    private Vector2 moveInput;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        controls = new PlayerControls();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
        controls.Player.Jump.performed += OnJump;
    }

    private void OnDisable()
    {
        controls.Player.Jump.performed -= OnJump;
        controls.Player.Disable();
    }

    private void Update()
    {
        // Only the X component of Move matters for a 2.5D side-scroller.
        moveInput = controls.Player.Move.ReadValue<Vector2>();

        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void FixedUpdate()
    {
        // X drives left/right (main lane). Y-input now drives limited Z depth
        // instead of being ignored, preserve current Y velocity (gravity/jump).
        Vector3 velocity = rb.linearVelocity;
        velocity.x = moveInput.x * moveSpeed;
        velocity.z = moveInput.y * depthSpeed;
        rb.linearVelocity = velocity;

        // Clamp Z position directly so the player can't drift past the
        // shallow depth lane, even under momentum or collisions.
        Vector3 position = rb.position;
        float clampedZ = Mathf.Clamp(position.z, minZ, maxZ);
        if (!Mathf.Approximately(position.z, clampedZ))
        {
            rb.position = new Vector3(position.x, position.y, clampedZ);
        }
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}