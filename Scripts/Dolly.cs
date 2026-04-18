using UnityEngine;

public class Dolly : MonoBehaviour
{
    public Transform target;
    public float followSpeed = 2f;
    
    // Configuration values (relative to camera's starting position)
    private float characterRestOffset = -0.4f;  // Character offset from camera when at rest
    private float followTriggerOffset = 0.32f;  // Character offset from camera to start following
    
    // Store initial positions
    private float initialCameraY;
    private float initialCharacterY;
    private float originalOffset;
    
    private bool isFollowing = false;
    
    void Start()
    {
        if (target != null)
        {
            // Store initial positions
            initialCameraY = transform.position.y;
            initialCharacterY = target.position.y;
            
            // Calculate the original offset between camera and character
            originalOffset = initialCameraY - initialCharacterY;
        }
    }
    
    void LateUpdate()
    {
        if (target != null)
        {
            Vector3 currentPos = transform.position;
            
            // Calculate character's offset relative to camera's initial position
            float characterOffsetFromInitialCamera = target.position.y - initialCameraY;
            
            // Check if character has moved above the trigger point relative to initial camera position
            // and camera is still at its initial position
            if (characterOffsetFromInitialCamera > followTriggerOffset && 
                Mathf.Abs(currentPos.y - initialCameraY) < 0.01f)
            {
                isFollowing = true;
            }
            
            if (isFollowing)
            {
                // Calculate target camera position to maintain original offset
                float targetCameraY = target.position.y + originalOffset;
                
                // Smoothly move camera to maintain original offset
                float newY = Mathf.Lerp(currentPos.y, targetCameraY, followSpeed * Time.deltaTime);
                transform.position = new Vector3(currentPos.x, newY, currentPos.z);
                
                // Optional: Stop following when we're close enough to the target
                if (Mathf.Abs(newY - targetCameraY) < 0.01f)
                {
                    transform.position = new Vector3(currentPos.x, targetCameraY, currentPos.z);
                }
            }
        }
    }
    
    // Optional: Method to reset the following state
    public void ResetFollowing()
    {
        isFollowing = false;
        // Reset camera to initial position
        Vector3 currentPos = transform.position;
        transform.position = new Vector3(currentPos.x, initialCameraY, currentPos.z);
    }
}