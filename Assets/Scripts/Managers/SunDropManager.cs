using UnityEngine;

public class SunDropManager : MonoBehaviour
{
    public static SunDropManager Instance; 
    public int TotalSun = 0;

    [SerializeField] private int ticksToSpawnSun = 10;
    private int currentTickCount = 0;
    [SerializeField] private GameObject sunPrefab;
    [SerializeField] private float minX = -6f;
    [SerializeField] private float maxX = 6f;
    [SerializeField] private float spawnY = 6f;
    [SerializeField] private float minYToStop = -3f;
    [SerializeField] private float maxYToStop = 2f;

    private void Awake()
    {
        Instance = this; 
    }

    private void Start()
    {
        GameManager.Instance.OnTick += HandleTick;
    }
    
    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnTick -= HandleTick;
        }
    }

    public void SubtractSun(int amount)
    {
        TotalSun -= amount;
    }

    private void HandleTick()
    {
        currentTickCount++;
        if (currentTickCount >= ticksToSpawnSun)
        {
            SpawnSun();
            currentTickCount = 0;
        }
    }

    private void SpawnSun()
    {
        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, -1f);

        GameObject newSun = Instantiate(sunPrefab, spawnPos, Quaternion.identity);
        
        Sun sunScript = newSun.GetComponent<Sun>();
        if (sunScript != null)
        {
            float randomStopY = Random.Range(minYToStop, maxYToStop);
            sunScript.SetupAsSkySun(randomStopY);
        }
    }

    public void AddSun(int amount)
{
    TotalSun += amount;
}
}