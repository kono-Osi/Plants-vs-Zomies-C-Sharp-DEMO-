using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sunflower : PlantBase
{
    [Header("Sunflower Settings")]
    [SerializeField] private int ticksToGenerateSun = 15;
    [SerializeField] private GameObject sunPrefab;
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
        if (tickCount >= ticksToGenerateSun)
        {
            SpawnSun();
            tickCount = 0;
        }
    }

    private void SpawnSun()
    {
        if (sunPrefab == null) return;

        Vector3 spawnPosition = transform.position + new Vector3(0.3f, -0.2f, -1.5f);
        GameObject newSun = Instantiate(sunPrefab, spawnPosition, Quaternion.identity);

        Sun sunScript = newSun.GetComponent<Sun>();
        if (sunScript != null)
        {
            sunScript.SetupAsStationary();
        }
    }
}
