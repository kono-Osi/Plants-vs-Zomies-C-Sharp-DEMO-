using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ZombieBase : MonoBehaviour, IDamageable
{
   [Header("Settings for base zombie")]

    [SerializeField] private int maxHealth = 200;

    private int currentHealth;

    [SerializeField] protected float movementSpeed = 0.5f;
    [SerializeField] protected int attackDamage = 20;

    public int Health => currentHealth;

    public int MaxHealth => maxHealth;

    protected int currentLine;

    protected virtual void Awake()
    {
        currentHealth = maxHealth;
    }

    public void SetLine(int lineIndex)
    {
        currentLine = lineIndex;
    }

    public virtual void TakeDamage(int damage)
    {

        if (currentHealth <= 0) return;

        currentHealth -= damage;

        Debug.Log($"Зомби {gameObject.name} получил урон: {damage}. Осталось ХП: {currentHealth}");

        if (currentHealth <= 0)

        {

            Die();

        }

    }

    public virtual void Die()

    {
        LevelManager.Instance.UnregisterZombie();
        Destroy(gameObject);
    }

    protected abstract void Move();
}
