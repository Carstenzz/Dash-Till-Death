using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Rigidbody2D rb;

    [SerializeField] private float offBeatDashPower;
    [SerializeField] private float onBeatDashPower;
    [SerializeField] private float offBeatDashCooldown;
    [SerializeField] private float onBeatDashCooldown;
    [SerializeField] private float dashTime;
    [SerializeField] private int comboWindowBeats;
    [SerializeField] private float onBeatBaseDamage;
    [SerializeField] private float offBeatBaseDamage;
    [SerializeField] private float comboBonusDamage;

    [SerializeField] private TextMeshProUGUI comboText;

    [SerializeField] private Animator animator;

    [SerializeField] private GameObject dashTrailPrefab;
    [SerializeField] private Animator dashRecoveryAnimator;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip canDashClip;

    private float damageAmount;
    private float dashPower;
    private float dashCooldown;
    private float originalGravityScale;

    private int currentComboCount = 0;
    private int beatSinceLastCombo = 0;
    private bool comboActive = false;

    private bool canDash = true;
    private bool hit;
    private bool isBouncing;

    private Vector2 dashDirection;


    private void Start()
    {
        originalGravityScale = rb.gravityScale; 
        RhythmManager.Instance.OnBeatEvent += OnBeat;
    }

    private void Update()
    {
        if ((playerInput.DashPressed) && canDash)
        {
            StartCoroutine(Dash());
        }
    }

    private IEnumerator Dash()
    {
        hit = false;
        canDash = false;
        dashRecoveryAnimator.SetBool("CanDash", false);

        float horizontalTemp = playerInput.HorizontalInput;
        float verticalTemp = playerInput.VerticalInput;

        Vector2 animDashDir = new Vector2(horizontalTemp, verticalTemp).normalized;
        Vector2 normalAnimDashDir = animDashDir;

        if (animDashDir.x < 0f) animDashDir.x *= -1f;
        if (animDashDir.x == 0 && animDashDir.y == 0) animDashDir.x = 1;

        animator.SetFloat("newX", animDashDir.x);
        animator.SetFloat("newY", animDashDir.y);

        dashPower = RhythmManager.Instance.IsOnBeat() ? onBeatDashPower : offBeatDashPower;
        dashCooldown = RhythmManager.Instance.IsOnBeat() ? onBeatDashCooldown : offBeatDashCooldown;
        
        playerInput.CanCancelJump = false;
        playerInput.IsDashing = true;

        rb.gravityScale = 0;

        if (horizontalTemp == 0 && verticalTemp == 0)
            rb.velocity = new Vector2(dashPower * transform.localScale.x, 0);
        else
        {
            Vector2 newval = new Vector2(horizontalTemp, verticalTemp).normalized;
            rb.velocity = new Vector2(dashPower * newval.x, dashPower * newval.y);
        }

        SpawnDashTrail(normalAnimDashDir, RhythmManager.Instance.IsOnBeat());

        if (RhythmManager.Instance.IsOnBeat())
        {
            if (!comboActive)
            {
                comboActive = true;
                currentComboCount = 1;
            }
            else
            {
                currentComboCount++;
            }

            beatSinceLastCombo = 0;
        }
        else
        {
            ResetCombo();
        }

        if (currentComboCount != 0) comboText.text = currentComboCount + " Beat";
        else comboText.text = "";

        if (!RhythmManager.Instance.IsOnBeat()) damageAmount = offBeatBaseDamage;
        else damageAmount = onBeatBaseDamage + (currentComboCount - 1) * comboBonusDamage;

        ScreenShake.Shake(0.1f, 0.03f * currentComboCount);

        dashDirection = rb.velocity;
        yield return new WaitForSeconds(dashTime);

        if (!hit)
        {
            playerInput.IsDashing = false;
            rb.gravityScale = originalGravityScale;
            rb.velocity = new Vector2(dashPower * horizontalTemp, dashPower * verticalTemp / 3f);

            yield return new WaitForSeconds(dashCooldown);
            dashRecoveryAnimator.SetBool("CanDash", true);
            canDash = true;
            audioSource.PlayOneShot(canDashClip);
        }
    }

    private void CheckBounce(Collision2D collision)
    {
        Vector2 hitNormal = collision.GetContact(0).normal;

        Vector2 newVel = Vector2.zero;

        // Horizontal wall: reverse X, maintain same dashSpeed
        if (hitNormal.x < -0.5f || hitNormal.x > 0.5f)
        {
            hit = true;
            float newX = -Mathf.Sign(dashDirection.x) * dashPower;
            float newY = (dashDirection.y > 0) ? dashPower / 2.5f : (dashDirection.y < 0) ? -dashPower / 3f : dashPower / 5f;
            newVel = new Vector2(newX, newY);
        }
        // Ceiling: reverse Y, keep dashSpeed
        else if (hitNormal.y < -0.5f)
        {
            hit = true;
            float newX = (dashDirection.x > 0) ? dashPower / 2 : (dashDirection.x < 0) ? -dashPower / 2 : 0;
            float newY = -dashPower / 1.5f;
            newVel = new Vector2(newX, newY);
        }
        // Ground: bounce up
        else if (hitNormal.y > 0.5f)
        {
            hit = true;
            float newX = (dashDirection.x > 0) ? dashPower / 2 : (dashDirection.x < 0) ? -dashPower / 2 : 0;
            float newY = dashPower / 1.5f;
            newVel = new Vector2(newX, newY);
        }

        animator.SetBool("isDashing", false);
        animator.Play("Idle");

        rb.velocity = newVel;
        StartCoroutine(BounceBack());
    }

    private IEnumerator BounceBack()
    {
        yield return new WaitForSeconds(dashTime / 2);

        playerInput.IsDashing = false;
        rb.gravityScale = originalGravityScale;
        dashRecoveryAnimator.SetBool("CanDash", true);
        canDash = true;
        audioSource.PlayOneShot(canDashClip);
    }

    private void OnBeat()
    {
        if (comboActive)
        {
            beatSinceLastCombo++;

            StartCoroutine(CheckResetCombo());
        }
    }

    private IEnumerator CheckResetCombo()
    {
        yield return new WaitForSeconds(0.2f);
        if (beatSinceLastCombo > comboWindowBeats)
        {
            ResetCombo();
        }
    }

    private void ResetCombo()
    {
        comboText.text = "";
        comboActive = false;
        currentComboCount = 0;
        beatSinceLastCombo = 0;
    }
    private void SpawnDashTrail(Vector2 dashDir, bool isOnBeat)
    {
        float angle = Mathf.Atan2(dashDir.y, dashDir.x) * Mathf.Rad2Deg;
        Quaternion rot = Quaternion.Euler(0, 0, angle);
        Vector2 forwardOffset = isOnBeat ? dashDir * 1f : dashDir * 0.25f;

        GameObject trail = Instantiate(dashTrailPrefab, (Vector2)transform.position + Vector2.up * 0.625f + forwardOffset, rot);

        Animator animator = trail.GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetBool("IsOnBeat", isOnBeat);
            animator.SetBool("IsDash", true);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (playerInput.IsDashing)
        {
            playerHealth.TakeDamageDash();

            if (collision.gameObject.CompareTag("Enemy"))
            {
                collision.gameObject.GetComponent<EnemyHealth>().TakeDamage(damageAmount);
            }

            CheckBounce(collision);
        }
        else
        {
            if (collision.gameObject.CompareTag("Enemy"))
            {
                playerHealth.TakeDamageInvisible(collision.transform);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("EnemyAttack") && !playerInput.IsDashing)
        {
            playerHealth.TakeDamageInvisible(collision.transform);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("EnemyAttack") && !playerInput.IsDashing)
        {
            playerHealth.TakeDamageInvisible(collision.transform);
        }
    }

}
