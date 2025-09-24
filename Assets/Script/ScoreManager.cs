using UnityEngine;
using TMPro; // Dùng cho TextMeshPro

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public int score = 0;
    public TextMeshProUGUI scoreText; // Thay vì UI.Text

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public void AddScore()
    {
        score++;
        if (scoreText != null)
            scoreText.text = "Score: " + score;
        Debug.Log("Score: " + score);
    }
}
