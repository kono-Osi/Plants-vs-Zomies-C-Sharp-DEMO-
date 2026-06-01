using UnityEngine;

public class GridGenerator : MonoBehaviour
{
    public GameObject cellPrefab; 
    public int width = 11;
    public int height = 5;
    public float spacing = 1.0f; 

    [ContextMenu("Generate Grid")]
    public void GenerateGrid()
    {
        foreach (Transform child in transform)
        {
            DestroyImmediate(child.gameObject);
        }

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 position = new Vector3(x * spacing, y * spacing, 0) + transform.position;
                
                GameObject newCell = Instantiate(cellPrefab, position, Quaternion.identity, transform);
                newCell.name = $"Cell_{x}_{y}";
                
                GridCell cellScript = newCell.GetComponent<GridCell>();
                if (cellScript != null)
                {
                    cellScript.x = x;
                    cellScript.y = y;
                }
            }
        }
        Debug.Log("Grid generated");
    }
}