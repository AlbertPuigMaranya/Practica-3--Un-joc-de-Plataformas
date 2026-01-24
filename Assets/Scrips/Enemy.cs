using UnityEngine;

public class Enemy : MonoBehaviour
{
    int enemySpeed = 3;
    int enemyHealth = 2;
    int MaxHealth = 2;
    public int detectionRange;
    Rigidbody2D rb;
    Animator animator;
    public GameObject player;
    bool isDead = false;
    bool isAttackingPlayer = false;

    void Awake()
    {
        enemyHealth = MaxHealth;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        if (isDead)
            return;

        // Check if player is in detection range
        if (player != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);

            if (distanceToPlayer <= detectionRange && !isAttackingPlayer)
            {
                // Player is in range, follow him 
                if (player.transform.position.x < transform.position.x)
                {
                    rb.linearVelocity = new Vector2(-enemySpeed, rb.linearVelocity.y);
                }
                else
                {
                    rb.linearVelocity = new Vector2(enemySpeed, rb.linearVelocity.y);
                }

                // Play Run animation
                animator.Play("Run_Clip");
            }

            if (distanceToPlayer > detectionRange && !isAttackingPlayer)
            {
                // Player is out of range, stop moving
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                animator.Play("Idle_Clip");
            }
        }
            else
            {
                // Play Idle animation if no player found
                animator.Play("Idle_Clip");
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            isAttackingPlayer = true;
            rb.linearVelocity = Vector2.zero;   
            Debug.Log("Enemy hit the Player!");
            
        }

        if (collision.gameObject.CompareTag("Sword"))
        {
            // El enemigo recibe daño
            TakeDamage(1);
            Debug.Log("Enemy hit! Health: " + enemyHealth);
        }

        if (collision.gameObject.CompareTag("DeathZone"))
        {
            // Destruir el enemigo al entrar en la zona de muerte
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        enemyHealth -= damage;
        // flashRed on hit 
        GetComponent<SpriteRenderer>().color = Color.red;
        Invoke("ResetColor", 0.1f);

       

        if (enemyHealth <= 0)
        {
            isDead = true;
            rb.linearVelocity = Vector2.zero;
            Destroy(gameObject);
        }
    }

}
