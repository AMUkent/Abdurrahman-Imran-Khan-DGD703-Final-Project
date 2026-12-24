
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerEffects : MonoBehaviour
{
    [Header("References")]
    public Transform visual;
    public Rigidbody2D rb;

    [Header("Animation")]
    public float runBounce = 0.06f;
    public float animationSpeed = 14f;
    public float jumpStretch = 1.15f;
    public float dashLean = 12f;

    [Header("Sound Effects")]
    public AudioSource audioSource;
    public AudioClip jumpSound;
    public AudioClip landSound;
    public AudioClip dashSound;
    public AudioClip runSound;

    private Vector3 originalScale;
    private float bounce;
    private bool wasGrounded;
    private float footstepTimer;

    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (visual == null)
            visual = transform;

        originalScale = visual.localScale;
        wasGrounded = rb.IsTouchingLayers();
    }

    void Update()
    {
        bool grounded = rb.IsTouchingLayers();
        float horizontal = Mathf.Abs(rb.linearVelocity.x);

        if (grounded && horizontal > 0.2f)
        {
            bounce = Mathf.Sin(Time.time * animationSpeed)
                     * runBounce;

            footstepTimer -= Time.deltaTime;

            if (footstepTimer <= 0f)
            {
                PlaySound(runSound);
                footstepTimer = 0.35f;
            }
        }
        else
        {
            bounce = 0f;
            footstepTimer = 0f;
        }

        if (Input.GetKeyDown(KeyCode.Space))
            PlaySound(jumpSound);

        if (Input.GetKeyDown(KeyCode.LeftShift))
            PlaySound(dashSound);

        if (grounded && !wasGrounded)
            PlaySound(landSound);

        wasGrounded = grounded;

        float targetY = originalScale.y;

        if (!grounded)
            targetY *= jumpStretch;

        visual.localScale = new Vector3(
            originalScale.x,
            targetY + bounce,
            originalScale.z
        );

        if (horizontal > 0.2f)
        {
            float direction = Mathf.Sign(rb.linearVelocity.x);
            visual.localRotation = Quaternion.Euler(
                0f, 0f, -direction * 3f
            );
        }
        else
        {
            visual.localRotation = Quaternion.identity;
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}
