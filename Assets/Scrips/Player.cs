using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using System;

public class Player : MonoBehaviour
{
    public int playerLives = 6;
    public int MaxHealth = 6;
    int PlayerJumpHeight = 10;
    int PlayerSpeed = 5;

    public Scrollbar barraVidas;

    Animator anim;
    Rigidbody2D rb;

    bool isjumping = false;
    bool istouchingGround = true;

    void Start()
    {
        istouchingGround = true;
        
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        
   
    }

    void Update()
    {
        Movement();
    }

    void Movement()
    {
        float h = 0f;

        
        if (Keyboard.current.aKey.isPressed )
        {
            anim.Play("Run");
            h -= 1f;   // atras
        }
    
        if (Keyboard.current.dKey.isPressed)
        {
            anim.Play("Run");
            h += 1f;   // adelante
        } 
        if (Keyboard.current.spaceKey.isPressed)
        {
            if (!isjumping && istouchingGround)
            {
                isjumping = true;
                istouchingGround = false;
                anim.Play("Jump");
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.gravityScale * PlayerJumpHeight);
            }
        }
      

        Vector3 move = new Vector3(h, 0f, 0f);

        if (h < 0)
            transform.rotation = Quaternion.Euler(0, 180, 0);
        else if (h > 0)
            transform.rotation = Quaternion.Euler(0, 0, 0);

        if (move.sqrMagnitude > 0f)
            transform.Translate(move.normalized * PlayerSpeed * Time.deltaTime, Space.World);

  
    }



    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            istouchingGround = true;
            isjumping = false;
            anim.Play("Idle");
        }

        if (collision.gameObject.CompareTag("DeathZone"))
        {
            
            Debug.Log("Player entered Death Zone");
            playerLives = 0;
            SceneManager.LoadScene("Sample_Scene");

        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            // Aqui puedes agregar logica para perder una vida
            playerLives -= 1;
            Debug.Log("Player hit by Enemy. Lives left: " + playerLives);
            
            // Actualizar la barra de vida
            if (barraVidas != null)
            {
                barraVidas.size = (float)playerLives / MaxHealth;
            }
            
            if (playerLives <= 0)
            {
                // Manejar game over
                Debug.Log("Game Over");
                
                // wait for animation to finish
                WaitForEndOfFrameforSeconds(1f);
                SceneManager.LoadScene("Sample_Scene");
            }
        }

        if (collision.gameObject.CompareTag("Enemy_Fly"))
        {
            // Aqui puedes agregar logica para perder una vida
            playerLives -= 3;
            Debug.Log("Player hit by Enemy. Lives left: " + playerLives);
            
            // Actualizar la barra de vida
            if (barraVidas != null)
            {
                barraVidas.size = (float)playerLives / MaxHealth;
            }
            
            if (playerLives <= 0)
            {
                // Manejar game over
                Debug.Log("Game Over");
                
                // wait for animation to finish
                WaitForEndOfFrameforSeconds(1f);
                SceneManager.LoadScene("Sample_Scene");
            }
        }

        if (collision.gameObject.CompareTag("House"))
        {
            // Aqui puedes agregar logica para ganar el juego
            Debug.Log("Level Completed!");
            // Cargar siguiente nivel o mostrar pantalla de victoria
            SceneManager.LoadScene("GameWinScene");
        }
    }

    private void WaitForEndOfFrameforSeconds(float v)
    {
        anim.Play("Dead");
        
    }
}
