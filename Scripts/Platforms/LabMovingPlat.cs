using UnityEngine;

public class LabMovingPlat : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float swayDistance = 5f;
    [SerializeField] private float swaySpeed = 2f;
    [SerializeField] private bool moveHorizontally = true;
    
    private Vector3 startPosition;
    private float timeOffset;
    private Rigidbody2D rb;
    
    void Start()
    {
        // Get the Rigidbody2D component
        rb = GetComponent<Rigidbody2D>();
        
        if (rb == null)
        {
            Debug.LogError("LabMovingPlat requires a Rigidbody2D component!");
            return;
        }
        
        // Configure Rigidbody2D for kinematic movement
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f; // Disable gravity since we're controlling movement
        
        // Store the initial position as our center point
        startPosition = transform.position;
        
        // Optional: Add a random time offset so multiple platforms don't sync
        timeOffset = Random.Range(0f, 2f * Mathf.PI);
    }

    void FixedUpdate()
    {
        if (rb == null) return;
        
        // Calculate the sway using sine wave for smooth movement
        float sway = Mathf.Sin(Time.fixedTime * swaySpeed + timeOffset) * swayDistance;
        
        // Calculate target position based on direction
        Vector2 targetPosition;
        if (moveHorizontally)
        {
            targetPosition = new Vector2(startPosition.x + sway, startPosition.y);
        }
        else
        {
            targetPosition = new Vector2(startPosition.x, startPosition.y + sway);
        }
        
        // Move the rigidbody to the target position
        rb.MovePosition(targetPosition);
    }
    
    void OnDrawGizmosSelected()
    {
        // Visual helper in the editor to show the movement range
        Vector3 center = Application.isPlaying ? startPosition : transform.position;
        
        Gizmos.color = Color.yellow;
        if (moveHorizontally)
        {
            Gizmos.DrawLine(
                new Vector3(center.x - swayDistance, center.y, center.z),
                new Vector3(center.x + swayDistance, center.y, center.z)
            );
        }
        else
        {
            Gizmos.DrawLine(
                new Vector3(center.x, center.y - swayDistance, center.z),
                new Vector3(center.x, center.y + swayDistance, center.z)
            );
        }
    }
}