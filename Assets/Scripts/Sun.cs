using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Sun : MonoBehaviour, IPointerDownHandler
{
   [SerializeField] private int sunValue = 25;
    [SerializeField] private float fallSpeed = 2f;
    [SerializeField] private float lifetime = 10f;

    private float targetY;
    private bool isFalling = false;
    private float lifeTimer;
    private bool useTimer = false;

    public void SetupAsStationary()
    {
        isFalling = false;
        lifeTimer = lifetime;
        useTimer = true;
    }

    public void SetupAsSkySun(float stopAtY)
    {
        targetY = stopAtY;
        isFalling = true;
        useTimer = false;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGamePaused) return;

        if (isFalling)
        {
            transform.Translate(Vector2.down * fallSpeed * Time.deltaTime);
            if (transform.position.y <= targetY)
            {
                isFalling = false;
                lifeTimer = lifetime;
                useTimer = true;
            }
        }
        else if (useTimer)
        {
            lifeTimer -= Time.deltaTime;
            if (lifeTimer <= 0f) Destroy(gameObject);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (GameManager.Instance != null && GameManager.Instance.isGamePaused) return;

        GameManager.Instance.AddSun(sunValue);
        
        Destroy(gameObject);
    }
}
