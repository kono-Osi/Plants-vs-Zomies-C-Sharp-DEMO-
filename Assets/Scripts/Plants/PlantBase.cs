using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PlantBase : MonoBehaviour, IDamageable
{
    [Header("Base Plant Settings")]
    [SerializeField] private int maxHealth = 300;
    private int currentHealth;
    public Vector3 plantScale = new Vector3(0.2f, 0.2f, 0.2f);
    public int Health => currentHealth;
    public int MaxHealth => maxHealth;

    public int GridX { get; private set; }
    public int GridY { get; private set; }

    protected virtual void Awake()
    {
        currentHealth = maxHealth;
    }

    public virtual void SetupGridPosition(int x, int y)
    {
        GridX = x;
        GridY = y;
    }

    public virtual void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damage;
        Debug.Log($"{gameObject.name} получил урон: {damage}. Осталось ХП: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

public virtual void Die()
{
    Debug.Log($"{gameObject.name} было съедено!");

    GridCell cell = transform.parent.GetComponent<GridCell>();

    if (cell != null)
    {
        cell.isOccupied = false;
        Debug.Log("Клетка освобождена!");
    }

    Destroy(gameObject);
}
}
