using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public float HorizontalInput { get; private set; }
    public float VerticalInput { get; private set; }

    public bool JumpPressed { get; private set; }
    public bool JumpReleased { get; private set; }
    public bool CanCancelJump { get; set; } = true;

    public bool IsDead { get; set; } = false;
    public bool IsWin { get; set; } = false;

    public bool DashPressed { get; private set; }

    private bool isCalledDead;

    [SerializeField] private Animator animatorController;
    [SerializeField] private Rigidbody2D rb;

    private void Update()
    {
        if (IsDead)
        {
            if (!isCalledDead)
            {
                isCalledDead = true;
                animatorController.Play("Dead");
            }

            HorizontalInput = 0f;
            VerticalInput = 0f;
            return;
        }

        if (IsWin)
        {
            HorizontalInput = 0f;
            VerticalInput = 0f;
            return;
        }

        HorizontalInput = Input.GetAxisRaw("Horizontal");
        VerticalInput = Input.GetAxisRaw("Vertical");

        JumpPressed = Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.X);
        JumpReleased = Input.GetButtonUp("Jump") || Input.GetKeyUp(KeyCode.X);

        DashPressed = Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.Z);

        animatorController.SetBool("isJumping", rb.velocity.y > 0.001f);
        animatorController.SetBool("isFalling", rb.velocity.y < -0.001f);
        animatorController.SetBool("isWalking", Mathf.Abs(HorizontalInput) > 0.1f);

    }

    private bool isInvisible;
    public bool IsInvisible
    {
        get => isInvisible;
        set
        {
            isInvisible = value;
            animatorController.SetBool("isHit", value);
        }
    }

    private bool isDashing;
    public bool IsDashing
    {
        get => isDashing;
        set
        {
            isDashing = value;
            animatorController.SetBool("isDashing", value);
        }
    }
}
