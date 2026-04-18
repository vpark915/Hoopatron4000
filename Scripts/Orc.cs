using UnityEngine;

public class Orc : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float walkRangeX = 10f; // X range for walking

    [Header("Timing Settings")]
    [SerializeField] private float minStateTime = 4f;
    [SerializeField] private float maxStateTime = 8f;

    [Header("Collision Settings")]
    [SerializeField] private float knockbackForceX = 20f; // Horizontal knockback force
    [SerializeField] private float knockbackForceY = 10f; // Vertical knockback force
    [SerializeField] private string playerTag = "Player"; // Tag to identify player

    [Header("Player Detection")]
    [SerializeField] private float detectionRange = 5f; // X distance to detect player
    [SerializeField] private GameObject playerReference; // Direct reference to player
    [SerializeField] private LayerMask obstacleLayerMask = -1; // What layers block line of sight

    private Animator animator;
    private float nextStateChangeTime;
    private bool isWalking = false;
    private bool isChasingPlayer = false; // New state for chasing
    private Vector3 startPosition;
    private Vector3 targetPosition;
    private float walkDirection = 1f; // 1 for right, -1 for left

    // Animation parameter names
    private const string IDLE_TRIGGER = "idle";
    private const string WALKING_TRIGGER = "walk";

    void Start()
    {
        // Get the Animator component
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError("Orc: No Animator component found!");
            return;
        }

        // Store starting position
        startPosition = transform.position;

        // Set initial state change time
        SetNextStateChangeTime();

        // Start with idle state
        SetIdleState();

        // Find player if not assigned
        if (playerReference == null)
        {
            GameObject foundPlayer = GameObject.FindGameObjectWithTag(playerTag);
            if (foundPlayer != null)
            {
                playerReference = foundPlayer;
                Debug.Log("Orc: Player reference found automatically");
            }
            else
            {
                Debug.LogWarning("Orc: No player found with tag '" + playerTag + "'");
            }
        }

        // Debug the walking range
        DebugWalkingRange();
    }

    void Update()
    {
        // Check for player detection first
        CheckPlayerDetection();

        // Handle behavior based on current state
        if (isChasingPlayer)
        {
            HandlePlayerChasing();
        }
        else
        {
            // Normal AI behavior - check if it's time to change state
            if (Time.time >= nextStateChangeTime)
            {
                ChangeState();
            }

            // Handle walking movement
            if (isWalking)
            {
                HandleWalkingMovement();
            }
        }
    }

    private void ChangeState()
    {
        // Randomly choose between walking and idling
        bool shouldWalk = Random.Range(0f, 1f) > 0.5f;

        if (shouldWalk && !isWalking)
        {
            SetWalkingState();
        }
        else if (!shouldWalk && isWalking)
        {
            SetIdleState();
        }
        else
        {
            // If already in the chosen state, change direction if walking
            if (isWalking)
            {
                ChangeWalkingDirection();
            }
        }

        SetNextStateChangeTime();
    }

    private void SetIdleState()
    {
        isWalking = false;
        animator.SetTrigger(IDLE_TRIGGER);
        Debug.Log($"Orc: Switching to IDLE state at {Time.time:F2}s");
    }

    private void SetWalkingState()
    {
        isWalking = true;
        animator.SetTrigger(WALKING_TRIGGER);

        // Choose random direction
        walkDirection = Random.Range(0f, 1f) > 0.5f ? 1f : -1f;
        SetWalkingTarget();

        Debug.Log($"Orc: Switching to WALKING state at {Time.time:F2}s, Direction: {(walkDirection > 0 ? "Right" : "Left")}");
    }

    private void ChangeWalkingDirection()
    {
        walkDirection *= -1f;
        SetWalkingTarget();
        Debug.Log($"Orc: Changing walking direction to {(walkDirection > 0 ? "Right" : "Left")}");
    }

    private void SetWalkingTarget()
    {
        // Calculate target position within the walking range
        float targetX = startPosition.x + (walkRangeX * 0.5f * walkDirection);
        targetPosition = new Vector3(targetX, transform.position.y, transform.position.z);
    }

    private void HandleWalkingMovement()
    {
        // Move towards target position
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, walkSpeed * Time.deltaTime);

        // Update sprite direction based on movement
        UpdateSpriteDirection();

        // Check if we've reached the boundary and need to turn around
        float distanceFromStart = transform.position.x - startPosition.x;

        if (Mathf.Abs(distanceFromStart) >= walkRangeX * 0.5f)
        {
            // We've reached the boundary, turn around
            walkDirection *= -1f;
            SetWalkingTarget();
            Debug.Log($"Orc: Reached boundary, turning around. New direction: {(walkDirection > 0 ? "Right" : "Left")}");
        }
    }

    private void SetNextStateChangeTime()
    {
        float randomTime = Random.Range(minStateTime, maxStateTime);
        nextStateChangeTime = Time.time + randomTime;
        Debug.Log($"Orc: Next state change in {randomTime:F2} seconds (at {nextStateChangeTime:F2}s)");
    }

    private void DebugWalkingRange()
    {
        float leftBoundary = startPosition.x - (walkRangeX * 0.5f);
        float rightBoundary = startPosition.x + (walkRangeX * 0.5f);

        Debug.Log($"Orc Walking Range - Left: {leftBoundary:F2}, Right: {rightBoundary:F2}, Total Range: {walkRangeX:F2}");
        Debug.Log($"Start Position: {startPosition}");
        Debug.Log($"Player Detection Range: {detectionRange:F2}");
        Debug.Log($"Obstacle Layer Mask: {obstacleLayerMask.value}");
    }

    private void CheckPlayerDetection()
    {
        if (playerReference == null) return;

        // Calculate X distance to player
        float distanceToPlayer = Mathf.Abs(transform.position.x - playerReference.transform.position.x);

        // Check if player is within detection range
        bool playerInRange = distanceToPlayer <= detectionRange;

        // Check if player's Y position is within 0.5 units of orc's Y position
        float yDistance = Mathf.Abs(transform.position.y - playerReference.transform.position.y);
        bool playerOnSameLevel = yDistance <= 0.5f;

        if (playerInRange && playerOnSameLevel && !isChasingPlayer)
        {
            // Start chasing player
            StartChasingPlayer();
        }
        else if ((!playerInRange || !playerOnSameLevel) && isChasingPlayer)
        {
            // Stop chasing player
            StopChasingPlayer();
        }
    }

    private bool CheckLineOfSight()
    {
        if (playerReference == null) return false;

        Vector2 orcPosition = transform.position;
        Vector2 playerPosition = playerReference.transform.position;
        Vector2 direction = (playerPosition - orcPosition).normalized;
        float distance = Vector2.Distance(orcPosition, playerPosition);

        // Cast a ray from orc to player
        RaycastHit2D hit = Physics2D.Raycast(orcPosition, direction, distance, obstacleLayerMask);

        // If ray hits something before reaching the player, line of sight is blocked
        bool lineOfSightClear = hit.collider == null || hit.collider.gameObject == playerReference;

        Debug.DrawRay(orcPosition, direction * distance, lineOfSightClear ? Color.green : Color.red, 0.1f);

        return lineOfSightClear;
    }

    private void StartChasingPlayer()
    {
        isChasingPlayer = true;
        isWalking = true;
        animator.SetTrigger(WALKING_TRIGGER);
        Debug.Log("Orc: Player detected! Starting chase mode");
    }

    private void StopChasingPlayer()
    {
        isChasingPlayer = false;
        Debug.Log("Orc: Player out of range, returning to normal AI behavior");

        // Resume normal AI behavior
        SetNextStateChangeTime();

        // Decide on a random state to return to
        bool shouldWalk = Random.Range(0f, 1f) > 0.5f;
        if (shouldWalk)
        {
            SetWalkingState();
        }
        else
        {
            SetIdleState();
        }
    }

    private void HandlePlayerChasing()
    {
        if (playerReference == null) return;

        // Determine direction to player
        float directionToPlayer = playerReference.transform.position.x > transform.position.x ? 1f : -1f;

        // Calculate target position (move towards player but stay within bounds)
        Vector3 targetPos = transform.position + new Vector3(directionToPlayer * walkSpeed * Time.deltaTime, 0, 0);

        // Clamp position to stay within walking range
        float leftBoundary = startPosition.x - (walkRangeX * 0.5f);
        float rightBoundary = startPosition.x + (walkRangeX * 0.5f);

        targetPos.x = Mathf.Clamp(targetPos.x, leftBoundary, rightBoundary);

        // Only move if we're not at the boundary or if we're moving away from the boundary
        bool canMove = true;
        if (targetPos.x <= leftBoundary && directionToPlayer < 0)
        {
            canMove = false; // At left boundary and trying to go left
        }
        else if (targetPos.x >= rightBoundary && directionToPlayer > 0)
        {
            canMove = false; // At right boundary and trying to go right
        }

        if (canMove)
        {
            transform.position = targetPos;
        }

        // Update walk direction for potential animation flipping
        walkDirection = directionToPlayer;

        // Update sprite direction based on movement
        UpdateSpriteDirection();

        // Debug info when hitting boundaries
        if (!canMove)
        {
            Debug.Log($"Orc: Reached boundary while chasing player. Direction: {(directionToPlayer > 0 ? "Right" : "Left")}");
        }
    }

    private void UpdateSpriteDirection()
    {
        // Get current scale
        Vector3 currentScale = transform.localScale;

        // Set X scale based on walk direction
        // Walking left (negative direction) = scale 1
        // Walking right (positive direction) = scale -1
        if (walkDirection < 0) // Walking left
        {
            currentScale.x = Mathf.Abs(currentScale.x); // Make positive (scale 1)
        }
        else if (walkDirection > 0) // Walking right
        {
            currentScale.x = -Mathf.Abs(currentScale.x); // Make negative (scale -1)
        }

        // Apply the scale
        transform.localScale = currentScale;
    }

    // Visualize the walking range and detection range in the Scene view
    private void OnDrawGizmosSelected()
    {
        Vector3 center = Application.isPlaying ? startPosition : transform.position;

        // Draw the walking range
        Gizmos.color = Color.yellow;
        Vector3 leftPoint = new Vector3(center.x - walkRangeX * 0.5f, center.y, center.z);
        Vector3 rightPoint = new Vector3(center.x + walkRangeX * 0.5f, center.y, center.z);

        // Draw range line
        Gizmos.DrawLine(leftPoint, rightPoint);

        // Draw boundary markers
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(leftPoint, 0.2f);
        Gizmos.DrawWireSphere(rightPoint, 0.2f);

        // Draw center point
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(center, 0.1f);

        // Draw player detection range
        Gizmos.color = Color.cyan;
        Vector3 currentPos = transform.position;
        Vector3 leftDetection = new Vector3(currentPos.x - detectionRange, currentPos.y, currentPos.z);
        Vector3 rightDetection = new Vector3(currentPos.x + detectionRange, currentPos.y, currentPos.z);

        // Draw detection range line
        Gizmos.DrawLine(leftDetection, rightDetection);

        // Draw detection boundary markers
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(leftDetection, 0.15f);
        Gizmos.DrawWireSphere(rightDetection, 0.15f);

        // Draw line to player if reference exists
        if (playerReference != null)
        {
            Gizmos.color = isChasingPlayer ? Color.red : Color.white;
            Gizmos.DrawLine(transform.position, playerReference.transform.position);
        }
    }

    // Handle collision with player
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the collided object is the player
        if (other.gameObject.CompareTag(playerTag))
        {
            LaunchPlayer(other.gameObject);
        }
    }

    private void LaunchPlayer(GameObject player)
    {
        // Get the player's Rigidbody2D component
        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();

        if (playerRb != null)
        {
            // Create knockback force vector (left direction with upward force)
            Vector2 knockbackForce = new Vector2(-knockbackForceX, knockbackForceY);

            // Apply the force
            playerRb.linearVelocity = Vector2.zero; // Reset current velocity
            playerRb.AddForce(knockbackForce, ForceMode2D.Impulse);

            Debug.Log($"Orc: Player launched with force {knockbackForce}!");
        }
        else
        {
            Debug.LogWarning("Orc: Player doesn't have a Rigidbody2D component!");
        }
    }
}