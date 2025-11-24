using UnityEngine;

public class Lock : MonoBehaviour
{
    public GameObject door;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //does the Player have the key?
        if(collision.GetComponent<PlayerMover>().hasKey)
        {

      
        //remove the box collider 2D from the door
        door.gameObject.GetComponent<BoxCollider2D>().enabled = false;

        //change the color of the door
        SpriteRenderer sprite = gameObject.GetComponentInParent<SpriteRenderer>();
        sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 0.25f);
        gameObject.GetComponentInParent<SpriteRenderer>().color = sprite.color;
        //remove the key?

        //disable the door sensor
        Destroy(this);
        }

        else 
        {
            Debug.Log("This Floor is Locked. I Need A KeyCard");
        }
    }
}
