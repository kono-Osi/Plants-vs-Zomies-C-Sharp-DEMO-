using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Peashooter : PlantBase
{
   [Header("Peashooter Settings")]
    [SerializeField] private GameObject peaPrefab;
    [SerializeField] private Transform firePoint; 
    [SerializeField] private int ticksToShoot = 10; 
    
    private int tickCount = 0;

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

    private void HandleTick()
    {
        tickCount++;
        if (tickCount >= ticksToShoot)
        {
            Shoot();
            tickCount = 0;
        }
    }

    private void Shoot()
    {
        if (peaPrefab == null || firePoint == null)
        {
            Debug.LogWarning($"{gameObject.name}: Не настроен префаб горошины или точка выстрела!");
            return;
        }

        Instantiate(peaPrefab, firePoint.position, Quaternion.identity);
        
    }
}
