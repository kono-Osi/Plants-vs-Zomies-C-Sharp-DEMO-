using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseZombie : ZombieBase
{
  private bool isEating = false;
    private PlantBase targetPlant; 

    [SerializeField] private int ticksBetweenEats = 1; 
    private int eatTickCounter = 0;

    private void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnTick += HandleTick;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnTick -= HandleTick;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGamePaused) return;

        if (!isEating)
        {
            Move();
        }
    }

    protected override void Move()
    {
        transform.Translate(Vector3.left * movementSpeed * Time.deltaTime);
    }

    private void HandleTick()
    {
        if (isEating)
        {
            eatTickCounter++;
            if (eatTickCounter >= ticksBetweenEats)
            {
                Attack();
                eatTickCounter = 0;
            }
        }
    }

    private void Attack()
    {
        if (targetPlant != null)
        {
            targetPlant.TakeDamage(attackDamage);
            
            if (targetPlant == null || targetPlant.Health <= 0)
            {
                isEating = false;
                targetPlant = null;
            }
        }
        else
        {
            isEating = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlantBase plant = collision.GetComponent<PlantBase>();
        
        if (plant != null)
        {
            isEating = true;
            targetPlant = plant; 
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        PlantBase plant = collision.GetComponent<PlantBase>();
        
        if (plant != null && plant == targetPlant)
        {
            isEating = false;
            targetPlant = null;
        }
    }
}
