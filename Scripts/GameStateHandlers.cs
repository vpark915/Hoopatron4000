using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameStateHandlers : MonoBehaviour
{
    public TextMeshProUGUI timerText;

    void Start()
    {
    }

    void Update()
    {
        int totalSeconds = Mathf.FloorToInt(GameManager.totalTime);
        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;

        string formatted = $"{hours:D2}:{minutes:D2}:{seconds:D2}";
        timerText.text = formatted;
    }

    public void Restart()
    {
        SceneManager.LoadScene("Main");
    }
}
