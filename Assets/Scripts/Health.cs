using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private bool externalDeathHandling = false;

    public UnityEvent onDeath;
    public UnityEvent onHit;

    private int currentHealth;

    void Awake()
    {
        currentHealth = maxHealth;
    }
    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        onHit.Invoke();

        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        onDeath.Invoke();
        if (!externalDeathHandling)
            Destroy(gameObject);
    }
}