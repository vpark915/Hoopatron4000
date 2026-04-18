using UnityEngine;
using System.Collections.Generic;

public class LabConveyor : MonoBehaviour
{
    [Header("Conveyor Settings")]
    [SerializeField] private bool moveRight = true; // True = right, False = left
    [SerializeField] private float forceStrength = 50f;
    [SerializeField] private ForceMode2D forceMode = ForceMode2D.Force;
    
    [Header("Debug")]
    [SerializeField] private bool enableDebugLogs = true;
    [SerializeField] private bool showForceRays = true;
    
    [Header("Optional Settings")]
    [SerializeField] private bool onlyAffectSpecificTags = false;
    [SerializeField] private string[] allowedTags = {"Player", "Box"};
    
    // Track objects currently colliding with the conveyor
    private HashSet<Rigidbody2D> collidingObjects = new HashSet<Rigidbody2D>();
    
    private void Start()
    {
        SetupConveyor();
    }
    
    private void Update()
    {
        // Basic debug - this should always print
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("SPACE pressed - 2D Script is working!");
            Debug.Log($"Conveyor position: {transform.position}");
            Debug.Log($"Conveyor has {collidingObjects.Count} tracked objects");
        }
    }
    
    private void SetupConveyor()
    {
        if (enableDebugLogs) Debug.Log("Setting up 2D LabConveyor...");
        
        // Check 2D collider
        Collider2D col = GetComponent<Collider2D>();
        if (col == null)
        {
            Debug.LogError("LabConveyor: No Collider2D found! Adding BoxCollider2D.");
            col = gameObject.AddComponent<BoxCollider2D>();
        }
        
        if (col.isTrigger)
        {
            Debug.LogWarning("LabConveyor: Collider2D is set as trigger! Collision events won't work. Disabling trigger.");
            col.isTrigger = false;
        }
        
        // Check 2D rigidbody
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("LabConveyor: No Rigidbody2D found! Adding kinematic Rigidbody2D.");
            rb = gameObject.AddComponent<Rigidbody2D>();
        }
        
        if (rb.bodyType != RigidbodyType2D.Kinematic)
        {
            Debug.LogWarning("LabConveyor: Rigidbody2D should be kinematic! Setting to kinematic.");
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
        
        if (enableDebugLogs)
        {
            Debug.Log($"2D LabConveyor setup complete:");
            Debug.Log($"- Collider2D: {col.GetType().Name}, IsTrigger: {col.isTrigger}");
            Debug.Log($"- Rigidbody2D: BodyType: {rb.bodyType}");
            Debug.Log($"- Force Direction: {(moveRight ? "RIGHT" : "LEFT")}");
            Debug.Log($"- Force Strength: {forceStrength}");
        }
    }
    
    private void FixedUpdate()
    {
        if (collidingObjects.Count > 0 && enableDebugLogs)
        {
            Debug.Log($"FixedUpdate: Applying 2D force to {collidingObjects.Count} objects");
        }
        
        // Apply force to all colliding objects
        List<Rigidbody2D> toRemove = new List<Rigidbody2D>();
        
        foreach (Rigidbody2D rb in collidingObjects)
        {
            if (rb == null || rb.gameObject == null)
            {
                toRemove.Add(rb);
                continue;
            }
            
            // Calculate force direction (using Vector2 for 2D)
            Vector2 forceDirection = moveRight ? Vector2.right : Vector2.left;
            Vector2 force = forceDirection * forceStrength;
            
            // Apply the 2D force
            rb.AddForce(force, forceMode);
            
            if (enableDebugLogs)
            {
                Debug.Log($"Applying 2D force {force} to {rb.name}");
            }
            
            // Visual debug (convert to 3D for Debug.DrawRay)
            if (showForceRays)
            {
                Vector3 pos3D = new Vector3(rb.transform.position.x, rb.transform.position.y, 0);
                Vector3 dir3D = new Vector3(forceDirection.x, forceDirection.y, 0);
                Debug.DrawRay(pos3D, dir3D * 3f, Color.yellow, 0.1f);
            }
        }
        
        // Clean up null references
        foreach (var rb in toRemove)
        {
            collidingObjects.Remove(rb);
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (enableDebugLogs)
        {
            Debug.Log($"OnCollisionEnter2D called with: {collision.collider.name}");
        }
        
        Rigidbody2D rb = collision.rigidbody;
        if (rb == null)
        {
            if (enableDebugLogs)
                Debug.Log($"No Rigidbody2D found on {collision.collider.name}");
            return;
        }
        
        // Check tag filtering
        if (onlyAffectSpecificTags && !IsAllowedTag(collision.collider.tag))
        {
            if (enableDebugLogs)
                Debug.Log($"Tag {collision.collider.tag} not allowed, ignoring {collision.collider.name}");
            return;
        }
        
        // Add to tracking
        bool added = collidingObjects.Add(rb);
        if (enableDebugLogs)
        {
            Debug.Log($"2D Object {collision.collider.name} {'(' + (added ? "ADDED" : "ALREADY TRACKED") + ')'} - Total tracked: {collidingObjects.Count}");
        }
    }
    
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (enableDebugLogs)
        {
            Debug.Log($"OnCollisionExit2D called with: {collision.collider.name}");
        }
        
        Rigidbody2D rb = collision.rigidbody;
        if (rb == null) return;
        
        bool removed = collidingObjects.Remove(rb);
        if (enableDebugLogs)
        {
            Debug.Log($"2D Object {collision.collider.name} {'(' + (removed ? "REMOVED" : "NOT FOUND") + ')'} - Total tracked: {collidingObjects.Count}");
        }
    }
    
    private bool IsAllowedTag(string tag)
    {
        if (!onlyAffectSpecificTags) return true;
        
        foreach (string allowedTag in allowedTags)
        {
            if (tag == allowedTag)
                return true;
        }
        return false;
    }
    
    // Gizmos for editor visualization
    private void OnDrawGizmos()
    {
        Gizmos.color = moveRight ? Color.green : Color.red;
        Vector3 direction = moveRight ? Vector3.right : Vector3.left;
        Vector3 start = transform.position;
        Vector3 end = start + direction * 2f;
        
        Gizmos.DrawLine(start, end);
        
        // Draw arrow head
        Vector3 arrowHead1 = end + Quaternion.Euler(0, 0, 135) * direction * 0.5f;
        Vector3 arrowHead2 = end + Quaternion.Euler(0, 0, -135) * direction * 0.5f;
        Gizmos.DrawLine(end, arrowHead1);
        Gizmos.DrawLine(end, arrowHead2);
        
        // Show 2D collider bounds
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);
        }
    }
}