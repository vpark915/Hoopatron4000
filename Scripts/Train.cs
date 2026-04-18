using UnityEngine;
using System.Collections;

public class Train : MonoBehaviour
{
    [Header("Movement Settings")]
    public float leftBound = -10f;        // Left edge of the range
    public float rightBound = 10f;        // Right edge of the range
    public float cyclePeriod = 5f;        // Total time for one complete cycle (seconds)
    public float movementDuration = 3f;   // Time spent moving (should be less than cyclePeriod)

    [Header("Collision Settings")]
    public GameObject playerObject;       // Reference to the player GameObject
    public GameObject trackObject;        // Reference to the track GameObject
    public float downwardForce = 500f;    // Force applied downward to player
    public float trackDisableDelay = 0.5f; // Time track collider stays disabled

    private float currentTime = 0f;
    private bool isMoving = false;
    private Vector3 startPosition;
    private Vector3 endPosition;
    private Rigidbody2D playerRigidbody;
    public Collider2D trackCollider;

    void Start()
    {
        // Set initial position to left bound
        transform.position = new Vector3(leftBound, transform.position.y, transform.position.z);

        // Set up start and end positions
        startPosition = new Vector3(leftBound, transform.position.y, transform.position.z);
        endPosition = new Vector3(rightBound, transform.position.y, transform.position.z);

        // Get references to player rigidbody and track collider
        if (playerObject != null)
        {
            playerRigidbody = playerObject.GetComponent<Rigidbody2D>();
            if (playerRigidbody == null)
            {
                Debug.LogWarning("Player GameObject does not have a Rigidbody2D component!");
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the collision is with the player
        if (other.gameObject == playerObject && playerRigidbody != null)
        {
            // Apply downward force to the player
            float xOffset = Random.Range(-0.5f, 0.5f); // adjust range for more/less lateral deviation
            Vector2 randomDirection = new Vector2(xOffset, -1f).normalized;
            playerRigidbody.AddForce(randomDirection * downwardForce, ForceMode2D.Force);

            // Disable track collider and re-enable after delay
            if (trackCollider != null)
            {
                StartCoroutine(DisableTrackTemporarily());
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Alternative collision detection method (use if train has a regular Collider2D instead of trigger)
        if (collision.gameObject == playerObject && playerRigidbody != null)
        {
            if (trackCollider != null)
            {
                StartCoroutine(DisableTrackTemporarily());
            }
            playerRigidbody.AddForce(Vector2.down * downwardForce, ForceMode2D.Force);
        }
    }

    private IEnumerator DisableTrackTemporarily()
    {
        // Disable the track collider
        trackCollider.enabled = false;

        // Wait for the specified delay
        yield return new WaitForSeconds(trackDisableDelay);

        // Re-enable the track collider
        trackCollider.enabled = true;

        if (trackObject != null)
        {
            trackCollider = trackObject.GetComponent<Collider2D>();
            if (trackCollider == null)
            {
                Debug.LogWarning("Track GameObject does not have a Collider2D component!");
            }
        }

        // Start the cycle
        currentTime = 0f;
        isMoving = true;
    }

    void Update()
    {
        currentTime += Time.deltaTime;

        if (isMoving)
        {
            // Calculate movement progress (0 to 1)
            float moveProgress = currentTime / movementDuration;

            if (moveProgress <= 1f)
            {
                // Interpolate between start and end positions
                transform.position = Vector3.Lerp(startPosition, endPosition, moveProgress);
            }
            else
            {
                // Movement complete - teleport to start and wait
                transform.position = startPosition;
                isMoving = false;
            }
        }
        else
        {
            // Waiting period
            if (currentTime >= cyclePeriod)
            {
                // Reset cycle
                currentTime = 0f;
                isMoving = true;
            }
        }
    }

    // Optional: Visualize the range in the Scene view
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 leftPoint = new Vector3(leftBound, transform.position.y, transform.position.z);
        Vector3 rightPoint = new Vector3(rightBound, transform.position.y, transform.position.z);

        // Draw the range line
        Gizmos.DrawLine(leftPoint, rightPoint);

        // Draw markers at each end
        Gizmos.DrawWireSphere(leftPoint, 0.2f);
        Gizmos.DrawWireSphere(rightPoint, 0.2f);
    }
}