using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trophy : MonoBehaviour
{
   private GameObject endDemoPanel;
   
    public void Setup(GameObject panel)
    {
        endDemoPanel = panel;
    }

    private void OnMouseDown() 
    {
        if (endDemoPanel != null)
        {
            endDemoPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
