using UnityEngine;

public class MovingEnemy : Enemy
{
   private void OnTriggerEnter2D(Collider2D collision)
   {

   if(collision.gameObject.tag == "Player")
   {
    TakeDamage(1);
    collision.gameObject.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(10, 5);
   }
   }
}
