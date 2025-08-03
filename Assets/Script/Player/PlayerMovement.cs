using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerMovement : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private Rigidbody2D rb;

    [Header("Movement")]
    [SerializeField] private float speed;
    [SerializeField] private float acceleration;
    [SerializeField] private float deceleration;
    [SerializeField] private float maxSpeed;

    [Header("Jump")]
    [SerializeField] private float jumpPower;
    [SerializeField] private float inputBufferTime;
    [SerializeField] private float coyoteTime;
    [SerializeField] private float cancelJump;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Vector2 groundCheckOffset;
    [SerializeField] private float boxWidth;
    [SerializeField] private float boxHeight;
    [SerializeField] private float groundCheckDistance;

    private bool isFacingRight = true;
    private float inputBuffer;
    private float coyote;
    private void Update()
    {
        if (!playerInput.IsDashing)
        {
            HandleFlip();
            HandleJump();
        }
    }

    private void FixedUpdate()
    {
        if (!playerInput.IsDashing)
        {
            Move(playerInput.HorizontalInput);
        }
    }

    private void HandleJump()
    {
        if (playerInput.JumpPressed) inputBuffer = inputBufferTime;
        if (playerInput.JumpReleased) inputBuffer = 0;

        if (inputBuffer > 0) inputBuffer -= Time.deltaTime; 
        else if (inputBuffer < 0)  inputBuffer = 0; 

        if (CheckGrounded())
        {
            coyote = coyoteTime;
        }

        if (coyote > 0) coyote -= Time.deltaTime; 
        else if (coyote < 0) coyote = 0;


        if (inputBuffer > 0 && coyote > 0)
        {
            playerInput.CanCancelJump = true;
            rb.velocity = new Vector2(rb.velocity.x, jumpPower);
            coyote = 0;
            inputBuffer = 0; 
        }

        if (playerInput.JumpReleased && rb.velocity.y > 0f && playerInput.CanCancelJump)
        {
            rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * cancelJump);
            coyote = 0;
            inputBuffer = 0;
        }

    }

    private void HandleFlip()
    {
        if ((playerInput.HorizontalInput > 0 && !isFacingRight) || (playerInput.HorizontalInput < 0 && isFacingRight))
        {
            isFacingRight = !isFacingRight;
            transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
        }
    }

    private void Move(float input)
    {
        float targetSpeed = input * speed;
        float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : deceleration;
        float speedDiff = targetSpeed - rb.velocity.x;
        float movement = speedDiff * accelRate * Time.fixedDeltaTime;

        float newVelX = Mathf.Clamp(rb.velocity.x + movement, -maxSpeed, maxSpeed);
        rb.velocity = new Vector2(newVelX, rb.velocity.y);
    }

    private bool CheckGrounded()
    {
        Vector2 boxSize = new Vector2(boxWidth, boxHeight);
        RaycastHit2D hit = Physics2D.BoxCast(
            (Vector2)transform.position + groundCheckOffset, 
            boxSize,
            0f,               
            Vector2.down,
            groundCheckDistance,
            groundLayer
        );
        return hit.collider != null;
    }
}
