using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerMover : MonoBehaviour

{
    //moving
   float horizontal;
    public float speed = 8f;
    bool isFacingRight;

    Rigidbody2D rb;

    //jumping
    public float jumpStrength = 8f;
    public Transform foot;
    public Vector2 footSize = new Vector2(0.5f,0.5f);
    public LayerMask groundLayer;
    public int maxJumps = 2;
    int remainingJumps;

    //inventory
    public bool hasKey; // you can put multiple keys here


    //health
    [SerializeField]
    int maxHealth;
    [SerializeField]
    int currentHealth;
    public TMP_Text healthText;
    public Transform startingPosition;


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputAction.CallbackContext movementValue)
    {
        Vector2 movementVector = movementValue.ReadValue<Vector2>();
        horizontal = movementVector.x;
    }

    public void OnJump(InputAction.CallbackContext movementValue)
    {
        if (remainingJumps > 0)
        {
            if (movementValue.performed) 
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x,jumpStrength);
                remainingJumps--;
            }
            else if (movementValue.canceled)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
                remainingJumps--;
            }
        }
    }
 
    private void FixedUpdate()
    {
        healthText.text = "Current HP: " +currentHealth.ToString();
        rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);

        if (IsGrounded())
        remainingJumps = maxJumps;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(foot.position,footSize);
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapBox(foot.position, footSize, 0, groundLayer);
    }

    public void AddKeyToInventory(string keyName)
    {
        if(keyName == "F1keycard")
        {
            hasKey = true;
        }
        //else if (keyName == "F2key")

    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        //check to see if the player died
        if(currentHealth < 0)
        {
            Debug.Log("You Died");
            currentHealth =maxHealth;
            gameObject.transform.position = startingPosition.position;
        }
    }

}
