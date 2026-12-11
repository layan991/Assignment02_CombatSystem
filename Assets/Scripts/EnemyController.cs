using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float moveSpeed = 2f;
    public int attackDamage = 30;
    public float attackCooldown = 2f;
    public float hitPoint = 0.5f;   // 0-1: how far into the attack animation the punch lands
    public float blinkDuration = 1f;   // total blink time, in seconds
    public int blinkCount = 4;         // how many times he flickers off and on
    private const string IdleState = "Idle";
    private const string AttackState = "Attack";
    private const string HurtState = "Hurt";
    private const string DeathState = "Death";

    private Health health;
    private Health playerHealth;
    private Rigidbody2D rb;
    private Collider2D bodyCollider;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Transform player;

    private Coroutine attackRoutine;
    private Coroutine hurtRoutine;

    private bool playerInRange;
    private bool isHurt;
    private bool isDead;

    private void Awake()
    {
        health = GetComponent<Health>();
        if (health == null)
        {
            Debug.LogError(gameObject.name + ": EnemyController needs a Health component.");
        }

        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError(gameObject.name + ": EnemyController needs a Rigidbody2D component.");
        }

        bodyCollider = GetComponent<Collider2D>();
        if (bodyCollider == null)
        {
            Debug.LogError(gameObject.name + ": EnemyController needs a Collider2D on the same object.");
        }

        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError(gameObject.name + ": EnemyController needs an Animator component.");
        }

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError(gameObject.name + ": EnemyController needs a SpriteRenderer component.");
        }

        if (attackCooldown < 0f)
        {
            Debug.LogWarning(gameObject.name + ": attackCooldown can't be negative, using 0.");
            attackCooldown = 0f;
        }
        hitPoint = Mathf.Clamp01(hitPoint);
        
        if (blinkDuration <= 0f || blinkCount < 1)
        {
            Debug.LogWarning(gameObject.name + ": blinkDuration and blinkCount must be positive, using defaults.");
            blinkDuration = 1f;
            blinkCount = 4;
        }
    }

    private void Start()
    {
        GameObject playerObject = GameObject.FindWithTag(Tags.Player);
        if (playerObject == null)
        {
            Debug.LogError(gameObject.name + ": No object tagged Player found in the scene.");
            return;
        }

        player = playerObject.transform;

        playerHealth = playerObject.GetComponent<Health>();
        if (playerHealth == null)
        {
            Debug.LogError(gameObject.name + ": The player has no Health component.");
        }

        PlayAnimation(IdleState);
    }

    private void FixedUpdate()
    {
        if (player == null || rb == null) return;

        if (isDead || isHurt || IsPlayerDead())
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        FacePlayer();

        if (playerInRange)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 target = new Vector2(player.position.x, rb.position.y);
        Vector2 newPosition = Vector2.MoveTowards(rb.position, target, moveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(newPosition);
    }

    // ---------- Called by other scripts ----------

    // Called by the AttackRange child trigger.
    public void SetPlayerInRange(bool inRange)
    {
        playerInRange = inRange;

        if (inRange)
        {
            StartAttacking();
        }
        else
        {
            StopAttacking();
            if (!isHurt && !isDead)
            {
                PlayAnimation(IdleState);
            }
        }
    }

    // Called by the player's PunchHitbox.
    public void TakeHit(int amount)
    {
        if (health == null || isDead) return;

        health.TakeDamage(amount);
        StopAttacking();   // getting hurt cancels the attack

        if (health.IsDead())
        {
            Die();
            return;
        }

        if (hurtRoutine != null)
        {
            StopCoroutine(hurtRoutine);
        }
        hurtRoutine = StartCoroutine(HurtRoutine());
    }

    // ---------- Attacking ----------

    private void StartAttacking()
    {
        if (isDead || isHurt || IsPlayerDead()) return;
        if (attackRoutine != null) return;   // already attacking

        attackRoutine = StartCoroutine(AttackLoop());
    }

    private void StopAttacking()
    {
        if (attackRoutine == null) return;

        StopCoroutine(attackRoutine);
        attackRoutine = null;
    }

    private IEnumerator AttackLoop()
    {
        while (playerInRange && !isDead && !isHurt && !IsPlayerDead())
        {
            yield return new WaitForSeconds(attackCooldown);

            PlayAnimation(AttackState);
            yield return null;   // let the Animator actually switch state

            while (GetAnimationProgress(AttackState) < hitPoint)
            {
                yield return null;
            }
            DealDamage();

            while (!IsAnimationFinished(AttackState))
            {
                yield return null;
            }
            PlayAnimation(IdleState);
        }

        attackRoutine = null;
    }

    private void DealDamage()
    {
        if (playerHealth == null) return;

        playerHealth.TakeDamage(attackDamage);

        if (playerHealth.IsDead() && GameManagerExists())
        {
            GameManager.Instance.PlayerLost();
        }
    }

    // ---------- Hurt and death ----------

    private IEnumerator HurtRoutine()
    {
        isHurt = true;
        PlayAnimation(HurtState);
        yield return null;

        while (!IsAnimationFinished(HurtState))
        {
            yield return null;
        }

        isHurt = false;
        PlayAnimation(IdleState);
        hurtRoutine = null;

        if (playerInRange)
        {
            StartAttacking();   // a brand-new loop, so the 2 second timer starts over
        }
    }

    private void Die()
    {
        isDead = true;

        StopAttacking();
        if (hurtRoutine != null)
        {
            StopCoroutine(hurtRoutine);
            hurtRoutine = null;
        }

        if (rb != null) rb.linearVelocity = Vector2.zero;
        if (bodyCollider != null) bodyCollider.enabled = false;

        PlayAnimation(DeathState);
        StartCoroutine(BlinkAndDisappear());
        if (GameManagerExists())
        {
            GameManager.Instance.PlayerWon();
        }
    }
    
    private IEnumerator BlinkAndDisappear()
    {
        yield return null;   // let the Animator actually switch to Death

        while (!IsAnimationFinished(DeathState))
        {
            yield return null;
        }

        if (spriteRenderer != null)
        {
            float interval = blinkDuration / (blinkCount * 2f);

            for (int i = 0; i < blinkCount; i++)
            {
                spriteRenderer.enabled = false;
                yield return new WaitForSeconds(interval);
                spriteRenderer.enabled = true;
                yield return new WaitForSeconds(interval);
            }
        }

        Destroy(gameObject);
    }

    // ---------- Helpers ----------

    private void FacePlayer()
    {
        if (spriteRenderer == null) return;

        spriteRenderer.flipX = player.position.x > transform.position.x;
    }

    private void PlayAnimation(string stateName)
    {
        if (animator == null) return;

        animator.Play(stateName, 0, 0f);   // always restart from the first frame
    }

    private float GetAnimationProgress(string stateName)
    {
        if (animator == null) return 1f;

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (!stateInfo.IsName(stateName)) return 0f;

        return stateInfo.normalizedTime;
    }

    private bool IsAnimationFinished(string stateName)
    {
        return GetAnimationProgress(stateName) >= 1f;
    }

    private bool IsPlayerDead()
    {
        return playerHealth != null && playerHealth.IsDead();
    }

    private bool GameManagerExists()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError(gameObject.name + ": No GameManager in the scene.");
            return false;
        }
        return true;
    }

    // TEMPORARY test helper: right-click the component header while playing. DELETE before submitting.
    [ContextMenu("TEST: Hit enemy for 50")]
    private void TestHit()
    {
        TakeHit(50);
    }
}