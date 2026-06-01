using UnityEngine;
using System;
using TMPro;

public class GameManager : MonoBehaviour
{
  public static GameManager Instance { get; private set; }

    [Header("Time Settings")]
    [SerializeField] private float tickRate = 1.0f; 

    [Header("UI Settings")]
    [SerializeField] private TextMeshProUGUI sunText;

    [Header("Plant Placement Mechanics")]
    [SerializeField] private GameObject selectedPlantPrefab; 
    [SerializeField] private int selectedPlantCost;          
    public int CurrentSun { get; private set; } = 0; 

    public event Action<int> OnSunChanged;
    public event Action OnTick;
    
    public bool isGamePaused = false;
    private float tickTimer;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        UpdateSunVisual(); 
    }

    private void Update()
    {
        if (isGamePaused) return;

        tickTimer += Time.deltaTime;
        if (tickTimer >= tickRate)
        {
            tickTimer -= tickRate;
            OnTick?.Invoke();
        }
    }

    public void AddSun(int amount) 
    {
        CurrentSun += amount;
        UpdateSunVisual(); 
        OnSunChanged?.Invoke(CurrentSun);
    }

    public void SpendSun(int amount) 
    {
        CurrentSun -= amount;
        UpdateSunVisual(); 
        OnSunChanged?.Invoke(CurrentSun);
    }

    private void UpdateSunVisual()
    {
        if (sunText != null)
        {
            sunText.text = CurrentSun.ToString();
        }
    }

    public void SelectPlant(GameObject plantPrefab, int cost)
{

    selectedPlantPrefab = plantPrefab;
    selectedPlantCost = cost;
}

public bool TryToPlacePlant()
{
    if (selectedPlantPrefab != null)
    {
        selectedPlantPrefab = null; 
        return true;
    }
    return false;
}

    public void TogglePause()
    {
        isGamePaused = !isGamePaused;
        Debug.Log("КЛИК ПО КНОПКЕ! Текущий статус паузы: " + isGamePaused);
    }
}