using UnityEngine;

public class PunchHitbox : MonoBehaviour
{
    public int damage = 50;

    private Collider2D hitbox;
    private bool hasHit;

    private void Awake()
    {
        hitbox = GetComponent<Collider2D>();

        if (hitbox == null)
        {
            Debug.LogError("PunchHitbox needs a Collider2D.");
            return;
        }

        if (damage <= 0)
        {
            Debug.LogWarning("Damage must be positive.");
            damage = 50;
        }

        hitbox.enabled = false;   // starts off; the Attack animation switches it on and off
    }

    // Called at the start of every punch so the new punch can hit once.
    // The collider itself is enabled by the Attack animation.
    public void StartNewPunch()
    {
        hasHit = false;
    }

    // Safety net: forces the hitbox off (e.g. when the game ends in the middle of a punch).
    public void EndPunch()
    {
        if (hitbox != null)
            hitbox.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryHit(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryHit(other);
    }

    private void TryHit(Collider2D other)
    {
        if (hitbox == null || !hitbox.enabled || hasHit)
            return;

        if (!other.CompareTag(Tags.Enemy))
            return;

        EnemyController enemy =
            other.GetComponentInParent<EnemyController>();

        if (enemy != null)
        {
            hasHit = true;
            enemy.TakeHit(damage);
        }
    }
}