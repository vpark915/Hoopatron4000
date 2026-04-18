using UnityEngine;

public class SquirrelGlasses : MonoBehaviour
{
    [Header("Animation")]
    public Animator animator;
    
    [Header("Movement Settings")]
    public float walkSpeed = 2f;
    public float minX = -5f;
    public float maxX = 5f;
    
    [Header("Timing Settings")]
    public float minInterval = 3f;
    public float maxInterval = 5f;
    
    private enum SquirrelState
    {
        Idle,
        Walking,
        Writing
    }
    
    private SquirrelState currentState;
    private float nextStateChangeTime;
    private int walkDirection = 1; // 1 for right, -1 for left
    private Vector3 startPosition;
    
    // Trigger names (these should match your Animator Controller trigger parameters)
    private const string IDLE_TRIGGER = "idle";
    private const string WALKING_TRIGGER = "walking";
    private const string WRITING_TRIGGER = "writing";
    
    void Start()
    {
        startPosition = transform.position;
        
        // Validate animator
        if (animator == null)
        {
            Debug.LogError("Animator is not assigned!");
            return;
        }
        
        ScheduleNextStateChange();
        SetRandomState();
    }
    
    void Update()
    {
        // Check if it's time to change state
        if (Time.time >= nextStateChangeTime)
        {
            SetRandomState();
            ScheduleNextStateChange();
        }
        
        // Handle walking movement
        if (currentState == SquirrelState.Walking)
        {
            HandleWalkingMovement();
        }
    }
    
    void SetRandomState()
    {
        // Get random state
        SquirrelState newState = (SquirrelState)Random.Range(0, 3);
        currentState = newState;
        
        // Trigger the appropriate animation
        switch (currentState)
        {
            case SquirrelState.Idle:
                TriggerAnimation(IDLE_TRIGGER);
                Debug.Log("Squirrel is now idle");
                break;
                
            case SquirrelState.Walking:
                TriggerAnimation(WALKING_TRIGGER);
                // Set random walking direction
                walkDirection = Random.Range(0, 2) == 0 ? -1 : 1;
                Debug.Log("Squirrel is now walking " + (walkDirection > 0 ? "right" : "left"));
                break;
                
            case SquirrelState.Writing:
                TriggerAnimation(WRITING_TRIGGER);
                Debug.Log("Squirrel is now writing");
                break;
        }
    }
    
    void TriggerAnimation(string triggerName)
    {
        if (animator == null)
        {
            Debug.LogError("Animator is null!");
            return;
        }
        
        // Set the trigger for the desired animation
        animator.SetTrigger(triggerName);
        Debug.Log($"Triggered animation: {triggerName}");
    }
    
    void HandleWalkingMovement()
    {
        // Calculate new position
        float deltaX = walkSpeed * walkDirection * Time.deltaTime;
        Vector3 newPosition = transform.position + Vector3.right * deltaX;
        
        // Check boundaries and reverse direction if needed
        if (newPosition.x <= minX)
        {
            newPosition.x = minX;
            walkDirection = 1; // Start walking right
        }
        else if (newPosition.x >= maxX)
        {
            newPosition.x = maxX;
            walkDirection = -1; // Start walking left
        }
        
        // Apply the movement
        transform.position = newPosition;
        
        // Flip sprite based on walking direction (2D sprite flipping)
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * walkDirection; // 1 for right, -1 for left
        transform.localScale = scale;
        
        // Update animator parameter for direction (optional)
        if (animator != null)
        {
            animator.SetFloat("WalkDirection", walkDirection);
            animator.SetBool("MovingRight", walkDirection > 0);
        }
    }
    
    void ScheduleNextStateChange()
    {
        float interval = Random.Range(minInterval, maxInterval);
        nextStateChangeTime = Time.time + interval;
        Debug.Log($"Next state change in {interval:F1} seconds");
    }
    
    // Methods to manually trigger specific states (useful for testing)
    [ContextMenu("Force Idle")]
    public void ForceIdle()
    {
        currentState = SquirrelState.Idle;
        TriggerAnimation(IDLE_TRIGGER);
    }
    
    [ContextMenu("Force Walking")]
    public void ForceWalking()
    {
        currentState = SquirrelState.Walking;
        TriggerAnimation(WALKING_TRIGGER);
        walkDirection = 1;
    }
    
    [ContextMenu("Force Writing")]
    public void ForceWriting()
    {
        currentState = SquirrelState.Writing;
        TriggerAnimation(WRITING_TRIGGER);
    }
    
    // Public methods to be called from other scripts or UI
    public void SetIdleState()
    {
        currentState = SquirrelState.Idle;
        TriggerAnimation(IDLE_TRIGGER);
        ScheduleNextStateChange();
    }
    
    public void SetWalkingState()
    {
        currentState = SquirrelState.Walking;
        TriggerAnimation(WALKING_TRIGGER);
        walkDirection = Random.Range(0, 2) == 0 ? -1 : 1;
        ScheduleNextStateChange();
    }
    
    public void SetWritingState()
    {
        currentState = SquirrelState.Writing;
        TriggerAnimation(WRITING_TRIGGER);
        ScheduleNextStateChange();
    }
    
    // Draw gizmos to show the walking boundaries
    void OnDrawGizmos()
    {
        // Set gizmo color
        Gizmos.color = Color.yellow;
        
        // Draw vertical lines at min and max X positions
        Vector3 center = transform.position;
        float gizmoHeight = 2f;
        
        // Left boundary
        Vector3 leftBottom = new Vector3(minX, center.y - gizmoHeight/2, center.z);
        Vector3 leftTop = new Vector3(minX, center.y + gizmoHeight/2, center.z);
        Gizmos.DrawLine(leftBottom, leftTop);
        
        // Right boundary
        Vector3 rightBottom = new Vector3(maxX, center.y - gizmoHeight/2, center.z);
        Vector3 rightTop = new Vector3(maxX, center.y + gizmoHeight/2, center.z);
        Gizmos.DrawLine(rightBottom, rightTop);
        
        // Draw horizontal line connecting the boundaries
        Gizmos.color = Color.green;
        Vector3 leftCenter = new Vector3(minX, center.y, center.z);
        Vector3 rightCenter = new Vector3(maxX, center.y, center.z);
        Gizmos.DrawLine(leftCenter, rightCenter);
        
        // Draw labels (only visible in scene view)
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(new Vector3(minX, center.y + 0.5f, center.z), Vector3.one * 0.1f);
        Gizmos.DrawWireCube(new Vector3(maxX, center.y + 0.5f, center.z), Vector3.one * 0.1f);
    }
    
    void OnDrawGizmosSelected()
    {
        // Additional gizmos when object is selected
        Gizmos.color = Color.red;
        
        // Draw the current walking range with more detail
        Vector3 center = transform.position;
        Vector3 rangeCenter = new Vector3((minX + maxX) / 2, center.y, center.z);
        Vector3 rangeSize = new Vector3(maxX - minX, 0.1f, 0.1f);
        
        Gizmos.DrawWireCube(rangeCenter, rangeSize);
        
        // Show current state in gizmos
        Gizmos.color = Color.cyan;
        Vector3 stateIndicator = center + Vector3.up * 1.5f;
        Gizmos.DrawWireCube(stateIndicator, Vector3.one * 0.2f);
    }
}