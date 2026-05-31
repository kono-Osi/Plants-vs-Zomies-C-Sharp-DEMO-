using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pea : MonoBehaviour
{
   [SerializeField] private float speed = 5f;
    [SerializeField] private int damage = 20;
    [SerializeField] private float lifetime = 5f; 

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
       IDamageable target = collision.GetComponent<IDamageable>();
    
    if (target != null && !collision.CompareTag("Plant"))
    {
        target.TakeDamage(damage);
        Destroy(gameObject); 
    }
    }
}
