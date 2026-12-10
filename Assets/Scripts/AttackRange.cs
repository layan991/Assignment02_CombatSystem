using UnityEngine;

public class AttackRange : MonoBehaviour
{
    [SerializeField] private EnemyController enemy;

    private void Awake()
    {
        if (enemy == null)
        {
            Debug.LogError(gameObject.name + ": AttackRange needs a reference to its EnemyController.");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (enemy == null) return;

        if (other.CompareTag(Tags.Player))
        {
            enemy.SetPlayerInRange(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (enemy == null) return;

        if (other.CompareTag(Tags.Player))
        {
            enemy.SetPlayerInRange(false);
        }
    }
}