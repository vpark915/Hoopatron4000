using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class FinishLine : MonoBehaviour
{
    private float elapsedTime = 0f;
    public TextMeshProUGUI timerText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.totalTime = 0;
    }

    // Update is called once per frame
    void Update()
    {
        elapsedTime += Time.deltaTime;
        GameManager.totalTime = elapsedTime;
        int totalSeconds = Mathf.FloorToInt(GameManager.totalTime);
        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;

        string formatted = $"{hours:D2}:{minutes:D2}:{seconds:D2}";
        timerText.text = formatted;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Optional: check for a specific tag
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene("EndScreen");
        }
    }
}
