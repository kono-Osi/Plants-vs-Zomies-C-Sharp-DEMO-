using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [SerializeField] private List<LevelData> allLevels;
    [SerializeField] private GameObject trophyPrefab;
    [SerializeField] private Transform trophySpawnPoint;
    [SerializeField] private GameObject endDemoPanel;
    
    [Header("Lawn Mower Settings")]
    [SerializeField] private GameObject lawnMowerPrefab;
    [SerializeField] private float lawnMowerX = -6.5f;   
    
    public int activeZombies = 0; 
    private bool allWavesSpawned = false; 

    private void Awake()
    {
        Instance = this; 
    }

    private void Start()
    {
        StartCoroutine(RunLevelLogic());
        SpawnLawnMowers();
    }

    public void RegisterZombie() => activeZombies++;

    public void UnregisterZombie() 
    {
        activeZombies--;
        Debug.Log($"Зомби убит. Осталось на поле: {activeZombies}. Все волны вышли: {allWavesSpawned}");
        
        if (allWavesSpawned && activeZombies <= 0)
        {
            SpawnTrophy();
        }
    }

    private IEnumerator RunLevelLogic()
    {
        int currentLevelIndex = DataSaveSystem.Instance.settings.CurrentLevel - 1;
        LevelData level = allLevels[currentLevelIndex];

        foreach (var wave in level.waves)
        {
            yield return new WaitForSeconds(wave.spawnDelay);
            for (int i = 0; i < wave.count; i++)
            {
                SpawnZombie(wave.zombiePrefab);
                yield return new WaitForSeconds(1.5f);
            }
        }

        allWavesSpawned = true; 
        Debug.Log("Все волны заспавнены!");
    }

   private void SpawnLawnMowers()
    {
        if (lawnMowerPrefab == null) 
        {
            Debug.LogError("Ты забыл перетащить префаб косилки в LevelManager!");
            return;
        }

        foreach (float y in laneYPositions)
        {
            Vector3 spawnPos = new Vector3(lawnMowerX, y, 0);
            Instantiate(lawnMowerPrefab, spawnPos, Quaternion.identity);
        }
    }

    private void SpawnTrophy()
    {
        if (trophyPrefab != null)
        {
            GameObject trophyInstance = Instantiate(trophyPrefab, trophySpawnPoint.position, Quaternion.identity);
            Trophy trophyScript = trophyInstance.GetComponent<Trophy>();
            if (trophyScript != null)
            {
                trophyScript.Setup(endDemoPanel); 
            }
            Debug.Log("Трофей появился!");
        }
    }

    [Header("Настройки линий")]
    [SerializeField] private float spawnX = 10f;
    [SerializeField] private float[] laneYPositions = { -2.0f, -0.5f, 1.0f, 2.5f, 4.0f };

    private void SpawnZombie(GameObject prefab)
    {
        int laneIndex = Random.Range(0, laneYPositions.Length);
        float targetY = laneYPositions[laneIndex];
        Vector3 spawnPos = new Vector3(spawnX, targetY, 0);
        
        GameObject zombie = Instantiate(prefab, spawnPos, Quaternion.identity);
        
        RegisterZombie();
    }
}