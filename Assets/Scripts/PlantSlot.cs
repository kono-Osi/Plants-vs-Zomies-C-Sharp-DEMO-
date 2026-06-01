using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlantSlot : MonoBehaviour, IPointerClickHandler
{
 [Header("Plant Settings")]
    [SerializeField] private GameObject plantPrefab;
    [SerializeField] private int plantCost = 50;

    public void OnPointerClick(PointerEventData eventData)
    {
        PlacementManager.Instance.SelectPlant(plantPrefab, plantCost);
    }
}
