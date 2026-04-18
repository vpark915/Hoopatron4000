using UnityEngine;
using System.Collections;

public class AudioSwitcher : MonoBehaviour
{
    public AudioClip song;  
    public AudioSource source;
    [Range(0f, 1f)]
    public float fadeTime = 1f; // Fade duration
    
    private bool isSwitching = false;
    private bool playerInTrigger = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Continuously check if player is in trigger and songs don't match
        if (playerInTrigger && !isSwitching && source != null && source.clip != song)
        {
            SwitchToSong();
        }
    }

    void SwitchToSong()
    {
        // Prevent multiple simultaneous switches
        if (isSwitching || source == null || source.clip == song) return;
        
        StartCoroutine(SwitchSongSmooth());
    }
    
    IEnumerator SwitchSongSmooth()
    {
        isSwitching = true;
        
        // Fade out current music
        float startVolume = source.volume;
        for (float t = 0; t < fadeTime; t += Time.deltaTime)
        {
            source.volume = Mathf.Lerp(startVolume, 0, t / fadeTime);
            yield return null;
        }
        source.volume = 0;
        
        // Switch the clip
        source.Stop();
        source.clip = song;
        
        // Small delay to ensure clip is ready
        yield return new WaitForEndOfFrame();
        
        if (song != null)
        {
            source.Play();
            
            // Fade in new music
            for (float t = 0; t < fadeTime; t += Time.deltaTime)
            {
                source.volume = Mathf.Lerp(0, startVolume, t / fadeTime);
                yield return null;
            }
            source.volume = startVolume;
        }
        
        isSwitching = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the collider that entered is tagged as "Player"
        if (other.CompareTag("Player"))
        {
            playerInTrigger = true;
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        // Check if the collider that exited is tagged as "Player"
        if (other.CompareTag("Player"))
        {
            playerInTrigger = false;
        }
    }
}