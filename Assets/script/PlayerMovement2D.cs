using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovementNoLimitJump2D : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 12f;

    private Rigidbody2D rb;
    private float moveInput;
    private bool jumpRequested;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        if (moveInput > 0.01f)
            transform.localScale = new Vector3(1f, 1f, 1f);
        else if (moveInput < -0.01f)
            transform.localScale = new Vector3(-1f, 1f, 1f);

        if (Input.GetButtonDown("Jump"))
        {
            jumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
        float verticalVelocity = rb.linearVelocity.y;

        if (jumpRequested)
        {
            verticalVelocity = jumpForce;
            jumpRequested = false;
        }

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, verticalVelocity);
    }
}