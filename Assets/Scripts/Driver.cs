using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Security.Cryptography;


public class Driver : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float steerSpeed = 120f;
    [SerializeField] float boostSpeed = 10f;
    [SerializeField] float regularSpeed = 5f;
    [SerializeField] TMP_Text boostText;
    [SerializeField] int health = 5;
    [SerializeField] TMP_Text health_text;
    [SerializeField] SpriteRenderer vanSprite;

    void ResetColour()
    {
        vanSprite.color = Color.white;
    }
    void UpdateHealthText()
    {
    health_text.text = "Health: " + health;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boost"))
        {
            if (moveSpeed != boostSpeed)
            {
                moveSpeed = boostSpeed;                
                boostText.gameObject.SetActive(true);
                Destroy(collision.gameObject);
            }
            
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        moveSpeed = regularSpeed;
        boostText.gameObject.SetActive(false);

        vanSprite.color = Color.red;
        Invoke (nameof(ResetColour), 0.2f); 

        if (health > 0)
        {
            health = health - 1;
        } UpdateHealthText();

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boostText.gameObject.SetActive(false);
        UpdateHealthText();
    }

    // Update is called once per frame
    void Update()
    {
        float move = 0f;
        float steer = 0f;
        

        if (Keyboard.current.wKey.isPressed)
        {
            move = 1f;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            move = -1f;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            steer = 1f;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            steer = -1f;
        }

        float moveAmount = move * moveSpeed * Time.deltaTime;
        float steerAmount = steer * steerSpeed* Time.deltaTime;

        transform.Rotate(0, 0, steerAmount);
        transform.Translate(0, moveAmount, 0);
    }


}
