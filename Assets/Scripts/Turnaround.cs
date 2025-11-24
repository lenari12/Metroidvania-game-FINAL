using UnityEngine;

public class Turnaround : MonoBehaviour
{
   private void OnTriggerEnter2D(Collider2D collision)
   {
        if(collision.gameObject.tag == "Enemy")
        {
            collision.GetComponentInChildren<SpriteRenderer>().flipX = !collision.GetComponentInChildren<SpriteRenderer>().flipX;
            collision.GetComponent<Enemy>().goLeft = !collision.GetComponent<Enemy>().goLeft;
        }
   }
   //use the script in line9 to flip player character 
}
