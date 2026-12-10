using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
        if (health == null)
        {
            Debug.LogError(gameObject.name + ": EnemyController needs a Health component.");
        }
    }

    // Called by the player's PunchHitbox.
    // STUB: Phase 2 adds hurt/die animations and cancelling the attack coroutine.
    public void TakeHit(int damage)
    {
        if (health == null) return;

        health.TakeDamage(damage);
    }
}