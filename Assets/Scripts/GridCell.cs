using UnityEngine;
using UnityEngine.EventSystems;

public class GridCell : MonoBehaviour, IPointerClickHandler
{
    public int x;
    public int y;
    public bool isOccupied = false;

    public void OnPointerClick(PointerEventData eventData)
    {
       if (isOccupied) return;

    GameObject plantPrefab = PlacementManager.Instance.GetSelectedPlantPrefab();
    int cost = PlacementManager.Instance.GetSelectedPlantCost();

    if (plantPrefab == null) return;

   if (GameManager.Instance.CurrentSun >= cost)
{
    GameManager.Instance.SpendSun(cost);

    GameObject newPlant = Instantiate(plantPrefab, transform.position, Quaternion.identity, transform);

 var plantBase = newPlant.GetComponent<PlantBase>(); 

if (plantBase != null)
{
    newPlant.transform.localScale = plantBase.plantScale;
}
else
{
    newPlant.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
}

newPlant.transform.localPosition = new Vector3(0, 0, -1);

    isOccupied = true;
    PlacementManager.Instance.ClearSelection();
}

    }
}