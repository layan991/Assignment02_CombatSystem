using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;

    private int currentHealth;

    private void Awake()
    {
        if (maxHealth <= 0)
        {
            Debug.LogError(gameObject.name + ": maxHealth must be greater than 0.");
        }

        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning(gameObject.name + ": TakeDamage got " + amount + ", ignoring it.");
            return;
        }

        if (IsDead())
        {
            return;
        }

        currentHealth = Mathf.Max(currentHealth - amount, 0);
        Debug.Log(gameObject.name + " health: " + currentHealth);
    }

    public bool IsDead()
    {
        return currentHealth <= 0;
    }
}