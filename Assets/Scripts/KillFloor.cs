using UnityEngine;

public class KillFloor : MonoBehaviour
{
    

    public Transform startingPosition;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {collision.transform.position = startingPosition.position;}
    }
}
