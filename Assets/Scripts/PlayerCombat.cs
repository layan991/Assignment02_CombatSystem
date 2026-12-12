using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    public PunchHitbox punchHitbox;

    private const string AttackState = "Attack";
    private const string IdleState = "Idle";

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
        }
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
        punchHitbox.StartNewPunch();

        animator.Play(AttackState, 0, 0f);

        yield return null;   // let the Animator actually switch state

        if (!animator.GetCurrentAnimatorStateInfo(0).IsName(AttackState))
        {
            Debug.LogError("Attack state is missing.");
            IsPunching = false;
            yield break;
        }

        // The hitbox collider is switched on and off by keyframes inside the Attack clip.
        // This loop only waits for the punch animation to finish.
        while (!health.IsDead() &&
               animator.GetCurrentAnimatorStateInfo(0).IsName(AttackState) &&
               animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }

        IsPunching = false;

        animator.Play(IdleState, 0, 0f);
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        if (punchHitbox != null)
            punchHitbox.EndPunch();

        IsPunching = false;
    }
}