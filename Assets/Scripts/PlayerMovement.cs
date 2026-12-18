using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 7f;
    public float sprintSpeed = 12f;
    public float groundDrag = 5f;
    [Tooltip("Multiplies the base acceleration force.")]
    public float accelerationForce = 10f;
    [Range(0f, 1f)]
    public float airMultiplier = 0.4f;

    [Header("Sprinting")]
    public KeyCode sprintKey = KeyCode.LeftShift;
    [Tooltip("If true, you can only start sprinting while moving forward.")]
    public bool sprintForwardOnly = true;

    [Header("Jumping")]
    public float jumpForce = 12f;
    public float jumpCooldown = 0.25f;
    public KeyCode jumpKey = KeyCode.Space;

    [Header("Ground Check")]
    public float playerHeight = 2f;
    public LayerMask whatIsGround;

    [Header("Slope Handling")]
    public float maxSlopeAngle = 45f;

    public Transform orientation;

    float horizontalInput;
    float verticalInput;

    float currentSpeed;
    bool sprinting;
    bool grounded;
    bool readyToJump = true;
    bool jumpRequested;
    bool exitingSlope;

    Vector3 moveDirection;
    RaycastHit slopeHit;

    Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        currentSpeed = walkSpeed;
    }

    private void Update()
    {
        CheckGround();
        MyInput();
        UpdateSpeed();

        rb.linearDamping = grounded ? groundDrag : 0f;
    }

    private void FixedUpdate()
    {
        MovePlayer();
        SpeedControl();

        if (jumpRequested)
        {
            jumpRequested = false;
            Jump();
        }
    }

    private void CheckGround()
    {
        grounded = Physics.Raycast(transform.position, Vector3.down,
            playerHeight * 0.5f + 0.2f, whatIsGround);

        // Green = grounded, red = not grounded (visible in the Scene view)
        Debug.DrawRay(transform.position, Vector3.down * (playerHeight * 0.5f + 0.2f),
            grounded ? Color.green : Color.red);
    }

    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        bool wantsSprint = Input.GetKey(sprintKey);
        bool hasMovementInput = horizontalInput != 0f || verticalInput != 0f;
        bool movingForward = verticalInput > 0f;

        sprinting = wantsSprint && hasMovementInput && (!sprintForwardOnly || movingForward);

        if (Input.GetKey(jumpKey) && readyToJump && grounded)
        {
            readyToJump = false;
            jumpRequested = true;
            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void UpdateSpeed()
    {
        if (grounded)
            currentSpeed = sprinting ? sprintSpeed : walkSpeed;
    }

    private void MovePlayer()
    {
        Vector3 forward = orientation.forward;
        Vector3 right = orientation.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        moveDirection = (forward * verticalInput + right * horizontalInput).normalized;

        float multiplier = grounded ? 1f : airMultiplier;
        bool onSlope = OnSlope();

        if (onSlope)
        {
            Vector3 slopeDir = Vector3.ProjectOnPlane(moveDirection, slopeHit.normal).normalized;
            rb.AddForce(slopeDir * currentSpeed * accelerationForce, ForceMode.Force);

            if (rb.linearVelocity.y > 0f)
                rb.AddForce(Vector3.down * 80f, ForceMode.Force);
        }
        else
        {
            rb.AddForce(moveDirection * currentSpeed * accelerationForce * multiplier, ForceMode.Force);
        }

        rb.useGravity = !onSlope;
    }

    private void SpeedControl()
    {
        if (OnSlope())
        {
            if (rb.linearVelocity.magnitude > currentSpeed)
                rb.linearVelocity = rb.linearVelocity.normalized * currentSpeed;
        }
        else
        {
            Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

            if (flatVel.magnitude > currentSpeed)
            {
                Vector3 limited = flatVel.normalized * currentSpeed;
                rb.linearVelocity = new Vector3(limited.x, rb.linearVelocity.y, limited.z);
            }
        }
    }

    private void Jump()
    {
        rb.useGravity = true;

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    private void ResetJump()
    {
        readyToJump = true;
    }

    private bool OnSlope()
    {
        if (!readyToJump)
            return false;

        if (Physics.Raycast(transform.position, Vector3.down, out slopeHit,
            playerHeight * 0.5f + 0.3f, whatIsGround))
        {
            float angle = Vector3.Angle(Vector3.up, slopeHit.normal);
            return angle < maxSlopeAngle && angle != 0f;
        }
        return false;
    }

    private void OnTriggerStay(Collider other)
    {
        if(other.tag == "Door")
        {
            if(other.GetComponent<AutomaticDoor>().Moving == false)
            {
                other.GetComponent<AutomaticDoor>().Moving = true;
            }
        }
    }
}