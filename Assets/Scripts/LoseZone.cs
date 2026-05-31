using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoseZone : MonoBehaviour
{
    [SerializeField] private GameObject losePanel;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie"))
        {
            if (losePanel != null)
            {
                losePanel.SetActive(true);
            }
            
            Time.timeScale = 0f;
        }
    }
}
