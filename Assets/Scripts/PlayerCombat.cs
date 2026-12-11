using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    public PunchHitbox punchHitbox;
    public float punchDuration = 0.2f;
    public float hitPoint = 0.5f;

    private Health health;
    private Animator animator;

    public bool IsPunching { get; private set; }

    private void Awake()
    {
        health = GetComponent<Health>();
        animator = GetComponent<Animator>();

        if (health == null ||
            animator == null ||
            punchHitbox == null)
        {
            Debug.LogError(
                "PlayerCombat: Missing required component.");
            enabled = false;
            return;
        }

        if (punchDuration <= 0f)
        {
            Debug.LogWarning(
                "Punch duration must be positive.");
            punchDuration = 0.2f;
        }

        hitPoint = Mathf.Clamp01(hitPoint);
    }

    private void Update()
    {
        if (health.IsDead() || IsPunching)
            return;

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            StartCoroutine(Punch());
        }
    }

    private IEnumerator Punch()
    {
        IsPunching = true;

        animator.Play("Attack", 0, 0f);

        yield return null;

        if (!animator.GetCurrentAnimatorStateInfo(0)
                     .IsName("Attack"))
        {
            Debug.LogError("Attack state is missing.");
            IsPunching = false;
            yield break;
        }

        while (!health.IsDead() &&
               animator.GetCurrentAnimatorStateInfo(0)
                       .normalizedTime < hitPoint)
        {
            yield return null;
        }

        if (!health.IsDead())
        {
            punchHitbox.BeginPunch();

            float elapsed = 0f;

            while (elapsed < punchDuration &&
                   !health.IsDead() &&
                   animator.GetCurrentAnimatorStateInfo(0)
                           .IsName("Attack") &&
                   animator.GetCurrentAnimatorStateInfo(0)
                           .normalizedTime < 1f)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            punchHitbox.EndPunch();
        }

        while (!health.IsDead() &&
               animator.GetCurrentAnimatorStateInfo(0)
                       .IsName("Attack") &&
               animator.GetCurrentAnimatorStateInfo(0)
                       .normalizedTime < 1f)
        {
            yield return null;
        }

        IsPunching = false;

        animator.Play("Idle", 0, 0f);
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        if (punchHitbox != null)
            punchHitbox.EndPunch();

        IsPunching = false;
    }
}