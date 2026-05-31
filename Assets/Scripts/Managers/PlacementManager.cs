using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlacementManager : MonoBehaviour
{
   public static PlacementManager Instance;

    private GameObject selectedPlantPrefab;
    private int currentCost; 

    private void Awake()
    {
        Instance = this;
    }

 public void SelectPlant(GameObject prefab, int cost)
{
    selectedPlantPrefab = prefab;
    currentCost = cost;
}

    public GameObject GetSelectedPlantPrefab() => selectedPlantPrefab;
    
    public int GetSelectedPlantCost() => currentCost;

    public void ClearSelection()
    {
        selectedPlantPrefab = null;
        currentCost = 0;
    }
}
