using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Firefly : MonoBehaviour
{
    [Header("Light Settings")]
    public float minOuterRadius = 0.5f;
    public float maxOuterRadius = 3f;
    public float lightPulseSpeed = 2f;
    
    [Header("Movement Settings")]
    public Vector2 flyRangeMin = new Vector2(-10f, -5f);
    public Vector2 flyRangeMax = new Vector2(10f, 5f);
    public float moveSpeed = 2f;
    public float directionChangeInterval = 2f;
    public float smoothness = 0.5f; // How smooth the movement is
    
    private Light2D pointLight2D;
    private Vector3 targetPosition;
    private Vector3 currentVelocity;
    private float directionTimer;
    private float lightTimer;
    
    void Start()
    {
        // Get the Light2D component
        pointLight2D = GetComponent<Light2D>();
        
        if (pointLight2D == null)
        {
            Debug.LogError("No Light2D component found on " + gameObject.name);
            return;
        }
        
        // Initialize position within bounds
        Vector3 startPos = transform.position;
        startPos.x = Mathf.Clamp(startPos.x, flyRangeMin.x, flyRangeMax.x);
        startPos.y = Mathf.Clamp(startPos.y, flyRangeMin.y, flyRangeMax.y);
        transform.position = startPos;
        
        // Set initial target position
        GenerateNewTargetPosition();
    }
    
    void Update()
    {
        if (pointLight2D == null) return;
        
        AnimateLight();
        MoveFirefly();
    }
    
    void AnimateLight()
    {
        // Animate the outer radius using a sine wave
        lightTimer += Time.deltaTime * lightPulseSpeed;
        float normalizedSine = (Mathf.Sin(lightTimer) + 1f) * 0.5f; // Convert from -1,1 to 0,1
        pointLight2D.pointLightOuterRadius = Mathf.Lerp(minOuterRadius, maxOuterRadius, normalizedSine);
    }
    
    void MoveFirefly()
    {
        directionTimer += Time.deltaTime;
        
        // Generate new target position periodically
        if (directionTimer >= directionChangeInterval)
        {
            GenerateNewTargetPosition();
            directionTimer = 0f;
        }
        
        // Move towards target position with smooth movement
        Vector3 currentPos = transform.position;
        Vector3 direction = (targetPosition - currentPos).normalized;
        
        // Add some randomness to make movement more organic
        Vector3 randomOffset = new Vector3(
            Mathf.Sin(Time.time * 3f) * 0.3f,
            Mathf.Cos(Time.time * 2.5f) * 0.2f,
            0f
        );
        
        Vector3 desiredVelocity = (direction + randomOffset) * moveSpeed;
        
        // Smooth the velocity change
        currentVelocity = Vector3.Lerp(currentVelocity, desiredVelocity, smoothness * Time.deltaTime);
        
        // Apply movement
        Vector3 newPosition = currentPos + currentVelocity * Time.deltaTime;
        
        // Clamp to bounds and handle boundary bouncing
        if (newPosition.x < flyRangeMin.x || newPosition.x > flyRangeMax.x)
        {
            currentVelocity.x *= -0.8f; // Bounce with some energy loss
            newPosition.x = Mathf.Clamp(newPosition.x, flyRangeMin.x, flyRangeMax.x);
        }
        
        if (newPosition.y < flyRangeMin.y || newPosition.y > flyRangeMax.y)
        {
            currentVelocity.y *= -0.8f; // Bounce with some energy loss
            newPosition.y = Mathf.Clamp(newPosition.y, flyRangeMin.y, flyRangeMax.y);
        }
        
        transform.position = newPosition;
    }
    
    void GenerateNewTargetPosition()
    {
        // Generate a random target position within the allowed range
        targetPosition = new Vector3(
            Random.Range(flyRangeMin.x, flyRangeMax.x),
            Random.Range(flyRangeMin.y, flyRangeMax.y),
            transform.position.z // Keep the same Z position
        );
    }
    
    // Draw gizmos to visualize the fly range in the Scene view
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 center = new Vector3(
            (flyRangeMin.x + flyRangeMax.x) * 0.5f,
            (flyRangeMin.y + flyRangeMax.y) * 0.5f,
            transform.position.z
        );
        Vector3 size = new Vector3(
            flyRangeMax.x - flyRangeMin.x,
            flyRangeMax.y - flyRangeMin.y,
            0.1f
        );
        Gizmos.DrawWireCube(center, size);
        
        // Draw target position
        if (Application.isPlaying && targetPosition != Vector3.zero)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(targetPosition, 0.2f);
        }
    }
}