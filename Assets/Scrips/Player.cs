using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    int playerLives = 3;
    int PlayerDamage = 1;
    int PlayerJumpHeight = 10;
    int PlayerSpeed = 5;

    Animator anim;
    Rigidbody2D rb;
    bool isAttacking = false;
    bool isjumping = false;
    bool istouchingGround = true;
    bool jumpPressed = false;

    void Start()
    {
        istouchingGround = true;
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Movement();
        Attack();
    }

    void Movement()
    {
        float h = 0f;

        // --- TUS CONTROLES ---
        if (Keyboard.current.aKey.isPressed )
        {
            anim.Play("Run");
            h -= 1f;   // atras
        }
    
        if (Keyboard.current.dKey.isPressed)
        {
            anim.Play("Run");
            h += 1f;   // atras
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

        // --- ROTAR SOLO EN EJE HORIZONTAL ---
        if (h < 0)
            transform.rotation = Quaternion.Euler(0, 180, 0);
        else if (h > 0)
            transform.rotation = Quaternion.Euler(0, 0, 0);

        // --- MOVER PERSONAJE ---
        if (move.sqrMagnitude > 0f)
            transform.Translate(move.normalized * PlayerSpeed * Time.deltaTime, Space.World);

  
    }

    void Attack()
    {
        // ESPACIO = atacar
        if (Keyboard.current.shiftKey.wasPressedThisFrame && !isAttacking)
        {
            isAttacking = true;
            anim.Play("Attack");
            StopAttack();

        }
    }

    void StopAttack()
    {
        
        isAttacking = false;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            istouchingGround = true;
            isjumping = false;
            anim.Play("Idle");
        }
    }
}
