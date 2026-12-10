using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float moveSpeed = 2f;
    private bool playerInRange;
    private Health health;
    private Rigidbody2D rb;
    private Transform player;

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
    }

    private void FixedUpdate()
    {
        if (player == null || rb == null) return;

        if (playerInRange)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 target = new Vector2(player.position.x, rb.position.y);
        Vector2 newPosition = Vector2.MoveTowards(rb.position, target, moveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(newPosition);
    }

    // Called by the player's PunchHitbox.
    // STUB: Phase 2 adds hurt/die animations and cancelling the attack coroutine.
    public void TakeHit(int damage)
    {
        if (health == null) return;

        health.TakeDamage(damage);
    }
    
    // Called by the AttackRange child trigger.
    public void SetPlayerInRange(bool inRange)
    {
        playerInRange = inRange;
        Debug.Log(gameObject.name + (inRange ? ": player entered range" : ": player left range"));
    }
}