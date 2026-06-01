using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LawnMower : MonoBehaviour
{
    public float speed = 5f;
    private bool isActive = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
       if (collision.CompareTag("Zombie"))
    {
        var zombie = collision.GetComponent<ZombieBase>();
        
        if (zombie != null)
        {
            zombie.Die(); 
            Debug.Log("Косилка уничтожила зомби!");
        }

        if (!isActive)
        {
            isActive = true;
            StartCoroutine(Drive());
        }
    }
    }

    private IEnumerator Drive()
    {
        while (transform.position.x < 15f) 
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
            yield return null;
        }
        Destroy(gameObject);
    }
}
