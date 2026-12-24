
using UnityEngine;

public class PlayerAnimatorSpeed : MonoBehaviour
{
    public Animator animator;
    public Rigidbody2D rb;

    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (rb == null)
            rb = GetComponentInParent<Rigidbody2D>();
    }

    void Update()
    {
        if (animator != null && rb != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        }
    }
}
