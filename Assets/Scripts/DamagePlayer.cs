using UnityEngine;

public class DamagePlayer : MonoBehaviour
{
    public int damage =1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            //deal damage to player
            collision.gameObject.GetComponent<PlayerMover>().TakeDamage(damage);
            //bump player out of way
            collision.gameObject.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(4, 4);
        }
    }
}
