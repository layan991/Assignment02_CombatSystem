using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Transform punchHitbox;

    private Rigidbody2D rb;
    private Health health;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private PlayerCombat combat;

    private float horizontalInput;
    private float hitboxDistance;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        combat = GetComponent<PlayerCombat>();

        if (rb == null ||
            health == null ||
            spriteRenderer == null ||
            animator == null ||
            combat == null ||
            punchHitbox == null)
        {
            Debug.LogError(
                "PlayerMovement: Missing required component.");
            enabled = false;
            return;
        }

        if (moveSpeed <= 0f)
        {
            Debug.LogWarning("Move speed must be positive.");
            moveSpeed = 5f;
        }

        hitboxDistance =
            Mathf.Abs(punchHitbox.localPosition.x);
    }

    private void Update()
    {
        horizontalInput = 0f;

        if (health.IsDead() || combat.IsPunching)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
        {
            horizontalInput -= 1f;
        }

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
        {
            horizontalInput += 1f;
        }

        if (horizontalInput != 0f)
        {
            FaceDirection();
            PlayAnimation("Run");
        }
        else
        {
            PlayAnimation("Idle");
        }
    }

    private void FixedUpdate()
    {
        if (combat.IsPunching || health.IsDead())
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = new Vector2(
            horizontalInput * moveSpeed, 0f);
    }

    private void FaceDirection()
    {
        bool facingLeft = horizontalInput < 0f;

        spriteRenderer.flipX = facingLeft;

        Vector3 position = punchHitbox.localPosition;

        position.x = facingLeft
            ? -hitboxDistance
            : hitboxDistance;

        punchHitbox.localPosition = position;
    }

    private void PlayAnimation(string stateName)
    {
        if (!animator.GetCurrentAnimatorStateInfo(0)
                     .IsName(stateName))
        {
            animator.Play(stateName, 0, 0f);
        }
    }
}