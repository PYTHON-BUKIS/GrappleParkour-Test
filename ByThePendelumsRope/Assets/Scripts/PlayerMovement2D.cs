using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement2D : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float torqueForce = 10f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Vector3 feetOffset = new Vector3(0f, -0.55f, 0f);
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private float jumpBufferTime = 0.15f;

    private Rigidbody2D rb;
    private DistanceJoint2D dj;
    private float horizontalInput;
    private bool isGrounded;
    private float jumpBufferCounter;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        dj = GetComponent<DistanceJoint2D>();
    }

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }
    }

    void FixedUpdate()
    {
        if (groundCheck != null)
        {
            Collider2D hit = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, whatIsGround);
            isGrounded = (hit != null);
        }

        float verticalVelocity = rb.linearVelocity.y;

        if (jumpBufferCounter > 0f && isGrounded)
        {
            verticalVelocity = jumpForce;
            jumpBufferCounter = 0f;
            isGrounded = false;
        }

        bool isSwinging = dj != null && dj.enabled;
        float targetX = isSwinging ? rb.linearVelocity.x : horizontalInput * moveSpeed;

        rb.linearVelocity = new Vector2(targetX, verticalVelocity);

        if (Mathf.Abs(horizontalInput) > 0.01f)
        {
            rb.AddTorque(-horizontalInput * torqueForce);
        }
    }

    void LateUpdate()
    {
        if (groundCheck != null)
        {
            groundCheck.position = transform.position + feetOffset;
            groundCheck.rotation = Quaternion.identity;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
