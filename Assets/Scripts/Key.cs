using UnityEngine;

public class Key : MonoBehaviour
{
    
    public string keyName = "F1keycard";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag ==  "Player");
        {
            //add key to player inventory
            collision.gameObject.GetComponent<PlayerMover>().AddKeyToInventory(keyName);
            // destroy key
            Destroy(gameObject);
        }
    }
}
