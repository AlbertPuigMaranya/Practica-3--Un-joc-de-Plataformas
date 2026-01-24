using UnityEngine;

public class Enemy_Fly : MonoBehaviour
{
    int enemySpeed = 5;
    int enemyHealth = 1;
    int MaxHealth = 1;
    public int detectionRange;
    Rigidbody2D rb;
    Animator animator;
    public GameObject player;
    bool isDead = false;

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

    // Update is called once per frame
    void Update()
    {
        if (isDead)
            return;

        // Check if player is in detection range
        if (player != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);

            if (distanceToPlayer <= detectionRange)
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

                
                animator.Play("Fly_Clip");

  
            }
            else
            {
                // Player is out of range, stop
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                animator.Play("Fly_Clip");
            }
        }
        else
        {
            // Play Idle animation if no player found
            animator.Play("Fly_Clip");
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            
            Debug.Log("Enemy hit the Player!");
            Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("Sword"))
        {
            // El enemigo recibe daño
            TakeDamage(1);
            Debug.Log("Enemy hit! Health: " + enemyHealth);
        }

        if (collision.gameObject.CompareTag("DeathZone"))
        {
            Destroy(gameObject);
        }
    }
    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        enemyHealth -= damage;



        if (enemyHealth <= 0)
        {
            isDead = true;
            rb.linearVelocity = Vector2.zero;
            Destroy(gameObject);
        }
    }

}
