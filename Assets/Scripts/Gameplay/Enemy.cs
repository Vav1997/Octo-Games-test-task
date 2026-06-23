using UnityEngine;

public class Enemy : GameplayEntity, IPoolable
{
    [SerializeField] private int maxHealth = 100;

    private int currentHealth;

    public int CurrentHealth => currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        ObjectPoolManager.ReturnObjectToPool(this);
    }

    public void ReInitialize()
    {
        currentHealth = maxHealth;
    }
}