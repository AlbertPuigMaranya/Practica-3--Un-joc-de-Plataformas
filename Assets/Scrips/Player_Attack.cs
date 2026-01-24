using UnityEngine;
using UnityEngine.InputSystem;


public class Player_Attack : MonoBehaviour
{
    [SerializeField] private Transform AreaAttack;
    [SerializeField] private float sizeAreaAttack;
    [SerializeField] private float attackCooldown = 0.5f;
    Animator anim;
    bool isAttacking = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        anim = GetComponent<Animator>();

        
    }

    // Update is called once per frame
    void Update()
    {
        Attack();
    }

    void Attack()
    {
        // F = atacar
        if (Keyboard.current.fKey.wasPressedThisFrame && !isAttacking)
        {
            
            Collider2D[] Hits = Physics2D.OverlapCircleAll(AreaAttack.position, sizeAreaAttack);

            // Aplicar daño a todos los enemigos detectados
            foreach (Collider2D hit in Hits)
            {
                if (hit.CompareTag("Enemy"))
                {
                    Enemy enemy = hit.GetComponent<Enemy>();
                    if (enemy != null)
                    {
                        enemy.TakeDamage(1);
                    }
                }
                
                if (hit.CompareTag("Enemy_Fly"))
                {
                    Enemy_Fly enemy = hit.GetComponent<Enemy_Fly>();
                    if (enemy != null)
                    {
                        enemy.TakeDamage(1);
                    }
                }
            }
       
            isAttacking = true;
            anim.Play("Attack");    
            Invoke("StopAttack", attackCooldown);

        }
    }

    void StopAttack()
    {
        isAttacking = false;
    }

    private void OnDrawGizmosSelected()
    {
        // Dibujar el rango de detección en la escena
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(AreaAttack.position, sizeAreaAttack);
    }
}
