using UnityEngine;

public class Rat : MonoBehaviour
{
    [Header("Movement Settings")]
    public float minWorldX = -5f;
    public float maxWorldX = 5f;
    public float walkSpeed = 3f;
    
    [Header("Player Interaction")]
    public GameObject player; // Drag the player GameObject here
    public float knockbackForce = 10f;
    public float upwardForce = 5f;
    
    private Rigidbody2D rb;
    private bool movingRight = true;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Ensure the rat starts within bounds
        ClampToBounds();
    }
    
    void Update()
    {
        HandleMovement();
        CheckBounds();
    }
    
    void HandleMovement()
    {
        // Calculate horizontal movement
        float moveDirection = movingRight ? 1f : -1f;
        
        // Apply horizontal velocity while preserving vertical velocity (for ramps and gravity)
        rb.linearVelocity = new Vector2(moveDirection * walkSpeed, rb.linearVelocity.y);
        
        // Flip the sprite based on movement direction
        FlipSprite();
    }
    
    void CheckBounds()
    {
        // Check if we've reached the boundaries
        if (transform.position.x <= minWorldX && !movingRight)
        {
            movingRight = true;
        }
        else if (transform.position.x >= maxWorldX && movingRight)
        {
            movingRight = false;
        }
    }
    
    void ClampToBounds()
    {
        // Ensure the rat stays within the defined bounds
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minWorldX, maxWorldX);
        transform.position = pos;
    }
    
    void FlipSprite()
    {
        // Flip the sprite to face the movement direction
        Vector3 scale = transform.localScale;
        if (movingRight)
        {
            // Walking right: scale x to -1
            scale.x = -Mathf.Abs(scale.x);
        }
        else
        {
            // Walking left: scale x to 1
            scale.x = Mathf.Abs(scale.x);
        }
        transform.localScale = scale;
    }
    
    // Optional: Visualize the boundaries in the Scene view
    void OnDrawGizmosSelected()
    {
        // Draw boundary lines
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(minWorldX, transform.position.y - 2, 0), 
                       new Vector3(minWorldX, transform.position.y + 2, 0));
        Gizmos.DrawLine(new Vector3(maxWorldX, transform.position.y - 2, 0), 
                       new Vector3(maxWorldX, transform.position.y + 2, 0));
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if we collided with the player
        if (player != null && collision.gameObject == player)
        {
            // Get the player's Rigidbody2D
            Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
            
            if (playerRb != null)
            {
                // Apply force to send player flying left and slightly upward
                Vector2 knockbackDirection = new Vector2(-knockbackForce, upwardForce);
                playerRb.AddForce(knockbackDirection, ForceMode2D.Impulse);
                
                Debug.Log("Rat knocked the player left!");
            }
            else
            {
                Debug.LogWarning("Player doesn't have a Rigidbody2D component!");
            }
        }
    }
}