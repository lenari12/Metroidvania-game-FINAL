using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int maxHealth;
    public int currentHealth;
    public int speed;

    public Rigidbody2D rb;
    public bool goLeft;

    private void Awake()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
    }

     private void FixedUpdate()
   {
        Vector2 position = rb.position;
        if(goLeft)
        {
            position.x = position.x + speed * Time.deltaTime;
            
        }

        else
        {
            position.x = position.x - speed * Time.deltaTime;
        }
            rb.MovePosition(position);
   }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth < 0)
                Die();
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}
