using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class CharacterControl : MonoBehaviour
{
    [Header("Flight Settings")]
    [SerializeField] private float minMouseFrequency = 9f; // Minimum direction changes per second
    [SerializeField] private float upwardForce = 11f; // Force applied when flying conditions are met
    [SerializeField] private float horizontalForce = 5f; // Force applied when pressing A/D
    [SerializeField] private float maxFlightSpeed = 5f; // Maximum upward velocity while flying

    [Header("Stamina Settings")]
    public Image stamWheel;
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaDrainRate = 20f; // Stamina drained per second while flying
    [SerializeField] private float staminaRegenRate = 10f; // Stamina regenerated per second when not flying

    [Header("Mouse Tracking")]
    [SerializeField] private float trackingWindow = 1f; // Time window to calculate frequency
    [SerializeField] private float minDirectionChange = 10f; // Minimum mouse movement to count as direction change

    [Header("Animation")]
    [SerializeField] private Animator animator; // Reference to the Animator component

    // Components
    private Rigidbody2D rb;

    // Mouse tracking variables
    private Vector2 lastMousePosition;
    private Queue<float> directionChangeTimes;
    private float lastDirection = 0f; // -1 for left, 1 for right, 0 for no movement

    // Flight state
    private bool isFlying = false;
    private bool isAttemptingToFly = false;
    private float currentStamina;

    // Input
    private bool inputLeft = false;
    private bool inputRight = false;
    private bool leftClickHeld = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("MouseFlyController requires a Rigidbody2D component!");
            enabled = false;
            return;
        }

        // Get animator if not assigned
        if (animator == null)
        {
            animator = GetComponent<Animator>();
            if (animator == null)
            {
                Debug.LogWarning("No Animator component found! Animation triggers will not work.");
            }
        }

        lastMousePosition = Input.mousePosition;
        directionChangeTimes = new Queue<float>();
        currentStamina = maxStamina;
    }

    void Update()
    {
        TrackMouseMovement();
        HandleInput();
        UpdateFlightState();
        UpdateStamina();
        UpdateStamWheel();
        UpdateAnimations();
    }

    void FixedUpdate()
    {
        ApplyFlightForces();
    }

    void TrackMouseMovement()
    {
        Vector2 currentMousePosition = Input.mousePosition;
        Vector2 mouseDelta = currentMousePosition - lastMousePosition;

        // Track horizontal direction changes
        if (Mathf.Abs(mouseDelta.x) > minDirectionChange)
        {
            float currentDirection = Mathf.Sign(mouseDelta.x);

            // Check if direction changed
            if (lastDirection != 0 && currentDirection != lastDirection)
            {
                directionChangeTimes.Enqueue(Time.time);
            }

            lastDirection = currentDirection;
        }

        // Remove old direction change times outside the tracking window
        while (directionChangeTimes.Count > 0 && directionChangeTimes.Peek() < Time.time - trackingWindow)
        {
            directionChangeTimes.Dequeue();
        }

        lastMousePosition = currentMousePosition;
    }

    void HandleInput()
    {
        inputLeft = Input.GetKey(KeyCode.A);
        inputRight = Input.GetKey(KeyCode.D);
        leftClickHeld = Input.GetMouseButton(0); // 0 = left mouse button
    }

    void UpdateFlightState()
    {
        // Calculate current frequency (direction changes per second)
        float currentFrequency = directionChangeTimes.Count / trackingWindow;

        // Check if flight conditions are met
        bool frequencyConditionMet = currentFrequency >= minMouseFrequency;
        bool hasStamina = currentStamina > 0f;
        bool leftClickConditionMet = leftClickHeld; // Must hold left click

        // Player is attempting to fly if they're holding left click and have stamina
        isAttemptingToFly = leftClickConditionMet && hasStamina;

        // Player is flying if they meet the frequency requirement while attempting to fly
        isFlying = frequencyConditionMet && hasStamina && leftClickConditionMet;

        // Debug info (remove in production)
        if (Debug.isDebugBuild)
        {
            Debug.Log($"Frequency: {currentFrequency:F1} | Flying: {isFlying} | Attempting: {isAttemptingToFly} | Stamina: {currentStamina:F1}");
        }
    }

    void UpdateAnimations()
    {
        if (animator == null) return;

        // If player is attempting to fly, play thrust animation
        if (isAttemptingToFly)
        {
            animator.SetTrigger("thrust");
        }
        // Otherwise, play idle animation
        else
        {
            animator.SetTrigger("idle");
        }
    }

    void UpdateStamina()
    {
        if (isFlying)
        {
            // Drain stamina while flying
            currentStamina -= staminaDrainRate * Time.deltaTime;
            currentStamina = Mathf.Max(0f, currentStamina);
        }
        else
        {
            // Regenerate stamina when not flying
            currentStamina += staminaRegenRate * Time.deltaTime;
            currentStamina = Mathf.Min(maxStamina, currentStamina);
        }
    }

    void ApplyFlightForces()
    {
        if (isFlying)
        {
            // Apply upward force, but cap the maximum flight speed
            if (rb.linearVelocity.y < maxFlightSpeed)
            {
                rb.AddForce(Vector2.up * upwardForce, ForceMode2D.Force);
                
                // Clamp velocity if it exceeds max flight speed
                if (rb.linearVelocity.y > maxFlightSpeed)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxFlightSpeed);
                }
            }
        }

        // Apply horizontal forces based on input (only when flying)
        if (isFlying)
        {
            if (inputLeft)
            {
                rb.AddForce(Vector2.left * horizontalForce, ForceMode2D.Force);
            }
            if (inputRight)
            {
                rb.AddForce(Vector2.right * horizontalForce, ForceMode2D.Force);
            }
        }
    }

    void UpdateStamWheel()
    {
        if (stamWheel != null)
        {
            stamWheel.fillAmount = (float)currentStamina / (float)maxStamina;
        }
    }

    // Simple debug visualization
    void OnDrawGizmosSelected()
    {
        // Show attempting to fly state
        Gizmos.color = isAttemptingToFly ? Color.yellow : Color.white;
        Gizmos.DrawWireSphere(transform.position, 0.2f);
    }

    // Public methods for UI or other systems
    public bool IsFlying()
    {
        return isFlying;
    }

    public bool IsAttemptingToFly()
    {
        return isAttemptingToFly;
    }

    public bool IsLeftClickHeld()
    {
        return leftClickHeld;
    }

    public float GetStaminaPercentage()
    {
        return currentStamina / maxStamina;
    }

    public float GetCurrentStamina()
    {
        return currentStamina;
    }

    public float GetMaxStamina()
    {
        return maxStamina;
    }

    public float GetMouseFrequency()
    {
        return directionChangeTimes.Count / trackingWindow;
    }

    // Method to restore stamina (for power-ups, etc.)
    public void RestoreStamina(float amount)
    {
        currentStamina = Mathf.Min(maxStamina, currentStamina + amount);
    }

    // Method to set stamina directly
    public void SetStamina(float amount)
    {
        currentStamina = Mathf.Clamp(amount, 0f, maxStamina);
    }
}