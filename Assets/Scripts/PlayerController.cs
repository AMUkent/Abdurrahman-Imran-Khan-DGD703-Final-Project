
using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 7f;
    public float jumpForce = 12f;

    [Header("Dash Settings")]
    public float dashSpeed = 18f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 0.8f;

    [Header("Speed Boost")]
    public float boostedSpeed = 12f;
    public float boostDuration = 5f;

    [Header("Jump Boost")]
    public float boostedJumpForce = 17f;
    public float jumpBoostDuration = 5f;

    [Header("Notification")]
    public BuffNotificationUI notificationUI;

    private Rigidbody2D rb;
    private int jumpsRemaining = 2;

    private bool isDashing = false;
    private float dashTime;
    private float nextDashTime;
    private int dashDirection = 1;

    private float currentMoveSpeed;
    private float currentJumpForce;

    private Coroutine speedBoostCoroutine;
    private Coroutine jumpBoostCoroutine;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentMoveSpeed = moveSpeed;
        currentJumpForce = jumpForce;
    }

    private void Update()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");

        if (!isDashing)
        {
            rb.linearVelocity = new Vector2(
                moveInput * currentMoveSpeed,
                rb.linearVelocity.y
            );
        }

        if (Input.GetKeyDown(KeyCode.Space) && jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                currentJumpForce
            );

            jumpsRemaining--;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) &&
            Time.time >= nextDashTime)
        {
            if (moveInput > 0)
                dashDirection = 1;
            else if (moveInput < 0)
                dashDirection = -1;
            else
                dashDirection = rb.linearVelocity.x >= 0 ? 1 : -1;

            isDashing = true;
            dashTime = dashDuration;
            nextDashTime = Time.time + dashCooldown;
        }
    }

    private void FixedUpdate()
    {
        if (isDashing)
        {
            rb.linearVelocity = new Vector2(
                dashDirection * dashSpeed,
                0f
            );

            dashTime -= Time.fixedDeltaTime;

            if (dashTime <= 0)
            {
                isDashing = false;
            }
        }
    }

    public void ActivateSpeedBoost()
    {
        if (speedBoostCoroutine != null)
        {
            StopCoroutine(speedBoostCoroutine);
        }

        speedBoostCoroutine = StartCoroutine(SpeedBoostRoutine());

        if (notificationUI != null)
        {
            notificationUI.ShowNotification(
                "SPEED BOOST!",
                "Your running speed has increased!",
                new Color32(255, 116, 62, 255),
                boostDuration
            );
        }
    }

    private IEnumerator SpeedBoostRoutine()
    {
        currentMoveSpeed = boostedSpeed;

        yield return new WaitForSeconds(boostDuration);

        currentMoveSpeed = moveSpeed;
        speedBoostCoroutine = null;
    }

    public void ActivateJumpBoost()
    {
        if (jumpBoostCoroutine != null)
        {
            StopCoroutine(jumpBoostCoroutine);
        }

        jumpBoostCoroutine = StartCoroutine(JumpBoostRoutine());

        if (notificationUI != null)
        {
            notificationUI.ShowNotification(
                "JUMP BOOST!",
                "Your jumps are now higher!",
                new Color32(66, 189, 235, 255),
                jumpBoostDuration
            );
        }
    }

    private IEnumerator JumpBoostRoutine()
    {
        currentJumpForce = boostedJumpForce;

        yield return new WaitForSeconds(jumpBoostDuration);

        currentJumpForce = jumpForce;
        jumpBoostCoroutine = null;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpsRemaining = 2;
        }
    }
}
