using UnityEngine;

public class Waterfall : MonoBehaviour
{
    [Header("Waterfall Settings")]
    [SerializeField] private float downwardForce = 10f;
    [SerializeField] private bool useConstantForce = true;
    
    private void Start()
    {
        // Ensure this GameObject has a Collider set as Trigger
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            Debug.LogWarning("Waterfall: No Collider found! Please add a Collider component and set it as Trigger.");
        }
        else if (!col.isTrigger)
        {
            Debug.LogWarning("Waterfall: Collider is not set as Trigger! Setting it now.");
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the object has a Rigidbody
        Rigidbody rb = other.GetComponent<Rigidbody>();
        
        if (rb != null)
        {
            // Apply downward force
            Vector3 force = Vector3.down * downwardForce;
            
            if (useConstantForce)
            {
                // Add constant downward force (good for continuous effect)
                rb.AddForce(force, ForceMode.Force);
            }
            else
            {
                // Add impulse force (one-time push)
                rb.AddForce(force, ForceMode.Impulse);
            }
            
            Debug.Log($"Applied downward force to: {other.name}");
        }
        else
        {
            Debug.Log($"Object {other.name} has no Rigidbody - cannot apply force");
        }
    }

    private void OnTriggerStay(Collider other)
    {
        // Continuously apply force while object is in trigger (only if using constant force)
        if (useConstantForce)
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 force = Vector3.down * downwardForce;
                rb.AddForce(force, ForceMode.Force);
            }
        }
    }
}